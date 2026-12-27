#Requires -RunAsAdministrator
<#
.SYNOPSIS
    Excelのバージョン・ビット数を自動検知し、VBA参照設定用のC# COMブリッジを
    出力・ビルド・COM登録します（標準Windows 10環境 / PowerShell 5.1 対応）。

.EXAMPLE
    # 単体動作確認用（コアDLL未指定・スタブ実装で登録）
    .\Build-ExcelVbaBridge.ps1

.EXAMPLE
    # コアDLLを参照してビルド・登録（編集済みのブリッジ.csを保持）
    .\Build-ExcelVbaBridge.ps1 -CoreDllPath "C:\path\to\MyCore.dll" -KeepSource

.EXAMPLE
    # COM登録の解除
    .\Build-ExcelVbaBridge.ps1 -Unregister
#>
param(
    [string]$OutputDir    = '',
    [string]$AssemblyName = 'ExcelVbaBridge',
    [string]$CoreDllPath  = '',
    [switch]$KeepSource,
    [switch]$Unregister
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# 出力ディレクトリの解決
if ([string]::IsNullOrEmpty($OutputDir)) {
    $baseDir = if ([string]::IsNullOrEmpty($PSScriptRoot)) { (Get-Location).Path } else { $PSScriptRoot }
    $OutputDir = Join-Path $baseDir 'ExcelVbaBridge'
}
if (-not (Test-Path -LiteralPath $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
}
$OutputDir = (Resolve-Path -LiteralPath $OutputDir).Path

function Get-PeArchitecture {
    param([Parameter(Mandatory = $true)][string]$FilePath)

    $fs = [System.IO.File]::OpenRead($FilePath)
    $br = New-Object System.IO.BinaryReader($fs)
    try {
        $mz = $br.ReadUInt16()
        if ($mz -ne 0x5A4D) {
            throw "有効なPE実行ファイルではありません: $FilePath"
        }
        $fs.Seek(0x3C, [System.IO.SeekOrigin]::Begin) | Out-Null
        $peOffset = $br.ReadUInt32()
        $fs.Seek($peOffset, [System.IO.SeekOrigin]::Begin) | Out-Null
        $peSig = $br.ReadUInt32()
        if ($peSig -ne 0x00004550) {
            throw "PEシグネチャが不正です: $FilePath"
        }
        $machine = $br.ReadUInt16()
        switch ($machine) {
            0x014C { return 'x86' }
            0x8664 { return 'x64' }
            0xAA64 { return 'ARM64' }
            default { throw ('未対応のアーキテクチャです (0x{0:X4}): {1}' -f $machine, $FilePath) }
        }
    }
    finally {
        $br.Close()
        $fs.Close()
    }
}

function Get-ExcelInfo {
    $excelPath = $null

    # 1. App Paths から取得（通常版 / WOW6432Node / ストア版）
    $appPathKeys = @(
        'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\excel.exe',
        'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths\excel.exe',
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\App Paths\excel.exe'
    )
    foreach ($key in $appPathKeys) {
        if (Test-Path -LiteralPath $key) {
            $val = (Get-ItemProperty -LiteralPath $key -ErrorAction SilentlyContinue).'(default)'
            if (-not [string]::IsNullOrEmpty($val) -and (Test-Path -LiteralPath $val)) {
                $excelPath = $val
                break
            }
        }
    }

    # 2. フォールバック: Excel.Application の CLSID -> LocalServer32
    if (-not $excelPath) {
        $clsidKey = 'Registry::HKEY_CLASSES_ROOT\Excel.Application\CLSID'
        if (Test-Path -LiteralPath $clsidKey) {
            $clsid = (Get-ItemProperty -LiteralPath $clsidKey -ErrorAction SilentlyContinue).'(default)'
            if (-not [string]::IsNullOrEmpty($clsid)) {
                $serverKey = "Registry::HKEY_CLASSES_ROOT\CLSID\$clsid\LocalServer32"
                if (Test-Path -LiteralPath $serverKey) {
                    $raw = (Get-ItemProperty -LiteralPath $serverKey -ErrorAction SilentlyContinue).'(default)'
                    if ($raw -match '^\s*"([^"]+?\.exe)"') {
                        $candidate = $matches[1]
                    } elseif ($raw -match '^\s*(.+?\.exe)(?:\s|$)') {
                        $candidate = $matches[1]
                    } else {
                        $candidate = $null
                    }
                    if ($candidate -and (Test-Path -LiteralPath $candidate)) {
                        $excelPath = $candidate
                    }
                }
            }
        }
    }

    if (-not $excelPath) {
        throw 'EXCEL.EXE のインストールパスを検出できませんでした。'
    }

    $verInfo = (Get-Item -LiteralPath $excelPath).VersionInfo
    $major = $verInfo.FileMajorPart
    $arch = Get-PeArchitecture -FilePath $excelPath

    switch ($major) {
        16 { $label = 'Excel 2016 / 2019 / 2021 / 2024 / 365' }
        15 { $label = 'Excel 2013' }
        14 { $label = 'Excel 2010' }
        12 { $label = 'Excel 2007' }
        11 { $label = 'Excel 2003' }
        default { $label = "Excel (Major: $major)" }
    }

    return [PSCustomObject]@{
        Path           = $excelPath
        MajorVersion   = $major
        ProductVersion = $verInfo.ProductVersion
        Label          = $label
        Architecture   = $arch
    }
}

function Get-DotNetTools {
    param(
        [Parameter(Mandatory = $true)][int]$ExcelMajorVersion,
        [Parameter(Mandatory = $true)][string]$ExcelArch
    )

    $netRoot = Join-Path $env:WINDIR 'Microsoft.NET'
    if ($ExcelArch -eq 'x64') {
        $frameworkBase = Join-Path $netRoot 'Framework64'
        $platformFlag  = 'x64'
    } elseif ($ExcelArch -eq 'x86') {
        $frameworkBase = Join-Path $netRoot 'Framework'
        $platformFlag  = 'x86'
    } else {
        throw "このスクリプトは x86 / x64 版 Excel のみ対応しています（検出: $ExcelArch）。"
    }

    # Excel 2010 (14.0) 以降は .NET Framework 4.x を使用。
    # それ以前は v2.0.50727 が入っていれば優先し、なければ Win10 標準の v4.0.30319 を選択。
    if ($ExcelMajorVersion -ge 14) {
        $preferredDirs = @('v4.0.30319')
    } else {
        $preferredDirs = @('v2.0.50727', 'v4.0.30319')
    }

    $selectedDir = $null
    foreach ($verDir in $preferredDirs) {
        $candidate = Join-Path $frameworkBase $verDir
        if ((Test-Path -LiteralPath (Join-Path $candidate 'csc.exe')) -and
            (Test-Path -LiteralPath (Join-Path $candidate 'RegAsm.exe'))) {
            $selectedDir = $candidate
            break
        }
    }

    if (-not $selectedDir) {
        throw "対応する csc.exe / RegAsm.exe が見つかりません: $frameworkBase ($($preferredDirs -join ', '))"
    }

    return [PSCustomObject]@{
        ClrDir       = $selectedDir
        CscPath      = Join-Path $selectedDir 'csc.exe'
        RegAsmPath   = Join-Path $selectedDir 'RegAsm.exe'
        PlatformFlag = $platformFlag
    }
}

function Test-FileLocked {
    param([Parameter(Mandatory = $true)][string]$Path)
    if (-not (Test-Path -LiteralPath $Path)) { return $false }
    try {
        $stream = [System.IO.File]::Open($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
        $stream.Close()
        return $false
    } catch {
        return $true
    }
}

# =====================================================================
# 1. Excel バージョン・ビット数の自動検知
# =====================================================================
Write-Host '[1/4] Excel を検出中...' -ForegroundColor Cyan
$excel = Get-ExcelInfo
Write-Host ("  Excel    : {0} ({1})" -f $excel.Label, $excel.ProductVersion)
Write-Host ("  ビット数 : {0}" -f $excel.Architecture)
Write-Host ("  実行パス : {0}" -f $excel.Path)

# =====================================================================
# 2. Excel に応じた csc.exe / RegAsm.exe パスの決定
# =====================================================================
Write-Host '[2/4] .NET Framework ツールを選択中...' -ForegroundColor Cyan
$tools = Get-DotNetTools -ExcelMajorVersion $excel.MajorVersion -ExcelArch $excel.Architecture
Write-Host ("  csc.exe    : {0}" -f $tools.CscPath)
Write-Host ("  RegAsm.exe : {0}" -f $tools.RegAsmPath)
Write-Host ("  Platform   : {0}" -f $tools.PlatformFlag)

$csPath  = Join-Path $OutputDir "$AssemblyName.cs"
$dllPath = Join-Path $OutputDir "$AssemblyName.dll"
$tlbPath = Join-Path $OutputDir "$AssemblyName.tlb"

# 登録解除モード
if ($Unregister) {
    if (-not (Test-Path -LiteralPath $dllPath)) {
        throw "登録解除対象のDLLが見つかりません: $dllPath"
    }
    Write-Host 'COM登録を解除中...' -ForegroundColor Yellow
    $prevPref = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        & $tools.RegAsmPath $dllPath /unregister "/tlb:$tlbPath"
        $exitCode = $LASTEXITCODE
    } finally {
        $ErrorActionPreference = $prevPref
    }
    if ($exitCode -ne 0) {
        throw "RegAsm による登録解除に失敗しました (ExitCode: $exitCode)。"
    }
    Write-Host 'COM登録を解除しました。' -ForegroundColor Green
    exit 0
}

# 既存DLLがExcel等にロックされていないか確認
if (Test-FileLocked -Path $dllPath) {
    throw "DLLが他のプロセス（おそらくExcel）に使用されています。Excelを終了してから再実行してください: $dllPath"
}

# =====================================================================
# 3. ブリッジ用ソースコード出力 & ビルド
# =====================================================================
Write-Host '[3/4] ブリッジ用ソースコード出力 & ビルド中...' -ForegroundColor Cyan

if ($KeepSource -and (Test-Path -LiteralPath $csPath)) {
    Write-Host ("  既存のソースコードを保持します: {0}" -f $csPath)
} else {
    $bridgeTemplate = @'
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

[assembly: AssemblyTitle("__ASSEMBLY_NAME__")]
[assembly: AssemblyDescription("COM Bridge Library for Excel VBA")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: ComVisible(false)]
// 複数種類のブリッジを同居させる場合は、以下の3つのGUIDを [guid]::NewGuid() で作り直してください。
[assembly: Guid("D1A7E2B4-6F38-4C91-9A5E-8B2F4D6C1001")]

namespace ExcelVbaBridge
{
    [ComVisible(true)]
    [Guid("D1A7E2B4-6F38-4C91-9A5E-8B2F4D6C1002")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IVbaBridge
    {
        /// <summary>
        /// 文字列をコア処理へ渡し、結果文字列を返します。
        /// </summary>
        string SendString(string input);

        /// <summary>
        /// 1次元・2次元配列（VBAのVariant配列 / String配列 / Range.Value等）をコア処理へ渡し、結果文字列を返します。
        /// </summary>
        string SendArray(object values);

        /// <summary>
        /// 1次元配列をコア処理へ渡し、加工後の配列をVBAへ返します。
        /// </summary>
        object TransformArray(object values);

        /// <summary>
        /// 直近に発生した例外の詳細メッセージを返します。
        /// </summary>
        string LastError { get; }
    }

    [ComVisible(true)]
    [Guid("D1A7E2B4-6F38-4C91-9A5E-8B2F4D6C1003")]
    [ProgId("ExcelVbaBridge.VbaBridge")]
    [ClassInterface(ClassInterfaceType.None)]
    public class VbaBridge : IVbaBridge
    {
        private static readonly object ResolveLock = new object();
        private static bool _resolverRegistered;
        private static string _baseDirectory;

        private string _lastError = string.Empty;

        static VbaBridge()
        {
            RegisterAssemblyResolver();
        }

        public VbaBridge()
        {
            _lastError = string.Empty;
        }

        public string LastError
        {
            get { return _lastError; }
        }

        public string SendString(string input)
        {
            _lastError = string.Empty;
            try
            {
                string safeInput = input ?? string.Empty;
                return CoreAdapter.ProcessString(safeInput);
            }
            catch (Exception ex)
            {
                _lastError = ex.ToString();
                throw new COMException(ex.Message, ex);
            }
        }

        public string SendArray(object values)
        {
            _lastError = string.Empty;
            try
            {
                if (values == null || values == DBNull.Value)
                {
                    return CoreAdapter.ProcessArray(new string[0]);
                }

                Array arr = values as Array;
                if (arr == null)
                {
                    // 単一セルの値やスカラー値は要素1の配列として扱う
                    return CoreAdapter.ProcessArray(new string[] { ToStringInvariant(values) });
                }

                if (arr.Rank == 1)
                {
                    return CoreAdapter.ProcessArray(ConvertTo1DStringArray(arr));
                }

                if (arr.Rank == 2)
                {
                    return CoreAdapter.ProcessMatrix(ConvertTo2DStringArray(arr));
                }

                throw new ArgumentException("3次元以上の配列には対応していません (Rank=" + arr.Rank + ")。");
            }
            catch (Exception ex)
            {
                _lastError = ex.ToString();
                throw new COMException(ex.Message, ex);
            }
        }

        public object TransformArray(object values)
        {
            _lastError = string.Empty;
            try
            {
                if (values == null || values == DBNull.Value)
                {
                    return new string[0];
                }

                Array arr = values as Array;
                if (arr == null)
                {
                    return CoreAdapter.Transform1D(new string[] { ToStringInvariant(values) });
                }

                if (arr.Rank == 1)
                {
                    return CoreAdapter.Transform1D(ConvertTo1DStringArray(arr));
                }

                throw new ArgumentException("TransformArray は1次元配列のみ対応しています (Rank=" + arr.Rank + ")。");
            }
            catch (Exception ex)
            {
                _lastError = ex.ToString();
                throw new COMException(ex.Message, ex);
            }
        }

        private static string[] ConvertTo1DStringArray(Array arr)
        {
            int lb = arr.GetLowerBound(0);
            int len = arr.GetLength(0);
            string[] result = new string[len];
            for (int i = 0; i < len; i++)
            {
                result[i] = ToStringInvariant(arr.GetValue(lb + i));
            }
            return result;
        }

        private static string[,] ConvertTo2DStringArray(Array arr)
        {
            int rowLb = arr.GetLowerBound(0);
            int colLb = arr.GetLowerBound(1);
            int rows = arr.GetLength(0);
            int cols = arr.GetLength(1);
            string[,] result = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    result[r, c] = ToStringInvariant(arr.GetValue(rowLb + r, colLb + c));
                }
            }
            return result;
        }

        private static string ToStringInvariant(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static void RegisterAssemblyResolver()
        {
            lock (ResolveLock)
            {
                if (_resolverRegistered)
                {
                    return;
                }
                string location = typeof(VbaBridge).Assembly.Location;
                _baseDirectory = string.IsNullOrEmpty(location)
                    ? AppDomain.CurrentDomain.BaseDirectory
                    : Path.GetDirectoryName(location);

                AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(OnAssemblyResolve);
                _resolverRegistered = true;
            }
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            if (string.IsNullOrEmpty(_baseDirectory))
            {
                return null;
            }
            AssemblyName requestedName = new AssemblyName(args.Name);
            string candidatePath = Path.Combine(_baseDirectory, requestedName.Name + ".dll");
            if (File.Exists(candidatePath))
            {
                return Assembly.LoadFrom(candidatePath);
            }
            return null;
        }
    }

    /// <summary>
    /// コアライブラリとの接続点。
    /// -CoreDllPath を指定してビルド後、各メソッドの中身を実クラスの呼び出しに差し替えてください。
    /// </summary>
    internal static class CoreAdapter
    {
        public static string ProcessString(string input)
        {
            // TODO: return MyCore.MyProcessor.ProcessText(input);
            return "[Core受信:String] " + input;
        }

        public static string ProcessArray(string[] items)
        {
            // TODO: return MyCore.MyProcessor.ProcessItems(items);
            StringBuilder sb = new StringBuilder();
            sb.Append("[Core受信:1D Array count=").Append(items.Length).Append("] ");
            sb.Append(string.Join(", ", items));
            return sb.ToString();
        }

        public static string ProcessMatrix(string[,] matrix)
        {
            // TODO: return MyCore.MyProcessor.ProcessMatrix(matrix);
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            StringBuilder sb = new StringBuilder();
            sb.Append("[Core受信:2D Array ").Append(rows).Append("x").Append(cols).Append("]");
            for (int r = 0; r < rows; r++)
            {
                sb.AppendLine();
                for (int c = 0; c < cols; c++)
                {
                    if (c > 0) sb.Append(" | ");
                    sb.Append(matrix[r, c]);
                }
            }
            return sb.ToString();
        }

        public static string[] Transform1D(string[] items)
        {
            // TODO: return MyCore.MyProcessor.Transform(items);
            string[] output = new string[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                output[i] = "[" + i + "]" + items[i];
            }
            return output;
        }
    }
}
'@
    $bridgeCode = $bridgeTemplate.Replace('__ASSEMBLY_NAME__', $AssemblyName)
    $utf8Bom = New-Object System.Text.UTF8Encoding($true)
    [System.IO.File]::WriteAllText($csPath, $bridgeCode, $utf8Bom)
    Write-Host ("  ソース出力完了: {0}" -f $csPath)
}

$cscArgs = @(
    '/nologo'
    '/target:library'
    "/platform:$($tools.PlatformFlag)"
    '/optimize+'
    "/out:$dllPath"
)

if (-not [string]::IsNullOrEmpty($CoreDllPath)) {
    if (-not (Test-Path -LiteralPath $CoreDllPath)) {
        throw "指定された CoreDllPath が見つかりません: $CoreDllPath"
    }
    $resolvedCore = (Resolve-Path -LiteralPath $CoreDllPath).Path
    $copiedCore = Join-Path $OutputDir ([System.IO.Path]::GetFileName($resolvedCore))
    if ([System.IO.Path]::GetFullPath($resolvedCore) -ne [System.IO.Path]::GetFullPath($copiedCore)) {
        Copy-Item -LiteralPath $resolvedCore -Destination $copiedCore -Force
    }
    $cscArgs += "/reference:$copiedCore"
    Write-Host ("  コアDLL参照   : {0}" -f $copiedCore)
}

$cscArgs += $csPath

$prevPref = $ErrorActionPreference
$ErrorActionPreference = 'Continue'
try {
    & $tools.CscPath @cscArgs
    $cscExit = $LASTEXITCODE
} finally {
    $ErrorActionPreference = $prevPref
}

if ($cscExit -ne 0) {
    throw "csc.exe によるビルドに失敗しました (ExitCode: $cscExit)。"
}
Write-Host ("  ビルド完了    : {0}" -f $dllPath)

# =====================================================================
# 4. COM登録 & タイプライブラリ (.tlb) の出力・登録
# =====================================================================
Write-Host '[4/4] COM登録とTLB生成を実行中...' -ForegroundColor Cyan

# RegAsm は /codebase 使用時に未署名警告 (RA0000) を stderr に出すため Continue で実行し ExitCode 判定する
$prevPref = $ErrorActionPreference
$ErrorActionPreference = 'Continue'
try {
    & $tools.RegAsmPath $dllPath /codebase "/tlb:$tlbPath"
    $regExit = $LASTEXITCODE
} finally {
    $ErrorActionPreference = $prevPref
}

if ($regExit -ne 0) {
    throw "RegAsm.exe によるCOM登録に失敗しました (ExitCode: $regExit)。"
}

Write-Host ''
Write-Host '=== 完了 ===' -ForegroundColor Green
Write-Host ("  DLL    : {0}" -f $dllPath)
Write-Host ("  TLB    : {0}" -f $tlbPath)
Write-Host '  ProgID : ExcelVbaBridge.VbaBridge'
Write-Host '  VBAの VBE -> [ツール] -> [参照設定] から上記タイトル（ExcelVbaBridge）にチェックを入れてね。'