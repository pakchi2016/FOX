using System.IO;
using System.Reflection;
using System.Security.Policy;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using static FOX.Hexagram.Grimoire.Index;

namespace FOX.Hexagram
{
    public class Grimoire
    {
        public readonly record struct Index(string FileName, List<BookMarkInfo> BookMark)
        {
            public Index(string _fileName, string[] Param) : this(_fileName, new List<BookMarkInfo>(Param.Select(b => new BookMarkInfo(b.Split(':'))))) { }
        }
        public readonly record struct BookMarkInfo(string Setting, string Value)
        {
            public BookMarkInfo(string[] args) : this(args[0], args[1]) { }
        }
        private static string HOME_PATH = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        private static string Default_PATH = Path.Combine(HOME_PATH, "FOX");
        private string ini = Path.Combine(Default_PATH, "path.ini");
        public string FOX_PATH { get; private set; } = Default_PATH;

        public Grimoire()
        {
            Initialize();

        }
        // 初期化メソッド
        public void Initialize()
        {
            Directory.CreateDirectory(Default_PATH);
            if (File.Exists(ini))
            {
                FOX_PATH = File.ReadAllText(ini);
            }
            else
            {
                


            }
        }

        // 不足するファイルをデプロイするメソッド
        private void DeploymentSettings()
        {
            string[] assemblyFiles = Assembly.GetExecutingAssembly().GetManifestResourceNames().Where(a => a.StartsWith("FOX.Library") && a.EndsWith(".ini")).ToArray();
            string[] preFiles = Directory.GetFiles(FOX_PATH).Where(p => p.EndsWith(".ini")).ToArray();

            foreach(string preFile in preFiles.Select(p => Path.GetFileName(p)))
            {
                foreach (var assemblyFile in assemblyFiles.Select(a => a[12..]))
                {

                }
            }



            IEnumerable<Index> assemblyParams = assemblyFiles.Select(a => Decipher(a));
            if (assemblyParams == null) return;

            
            IEnumerable<Index> FileParams = preFiles.Select(p => Decipher(p));
            if (FileParams == null) return;

            foreach(Index AssemblyIndex in assemblyParams)
            {
                    
            }

        }
        private Index Decipher(string FullName)
        {
            string[] Lines;
            string FileName;
            if(FullName.StartsWith("FOX"))
            {
                using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(FullName);
                using StreamReader reader = new StreamReader(stream);
                Lines = reader.ReadToEnd().Split("\r\n");
                FileName = FullName.Split('.')[2];
            }
            else
            {
                Lines = File.ReadLines(FullName).ToArray();
                FileName = Path.GetFileNameWithoutExtension(FullName);
            }
            return new Index(FileName, Lines.Select(line =>
            {
                string returnLine = line;
                
                if (returnLine.IndexOf('#') is int count and >= 0) returnLine = returnLine.Substring(0, count - 1);
                if (string.IsNullOrWhiteSpace(returnLine)) returnLine = "";
                return returnLine;
                
            }).Where(line => line != "").ToArray());

        }

        public bool ChangeFoxPath(string newPath)
        {
            if (string.IsNullOrWhiteSpace(newPath)) return false;

            // パスを正規化
            string normalizedNew = Path.TrimEndingDirectorySeparator(Path.GetFullPath(newPath));
            string normalizedOld = string.IsNullOrEmpty(FOX_PATH) ? string.Empty : Path.TrimEndingDirectorySeparator(Path.GetFullPath(FOX_PATH));

            // 移動先と移動元が同じなら何もしない
            if (string.Equals(normalizedNew, normalizedOld, StringComparison.OrdinalIgnoreCase)) return false;

            // 1. 移動先フォルダを用意する
            Directory.CreateDirectory(normalizedNew);

            // 2. 変更元が存在するときだけ、path.ini を除いたファイルをコピーする
            if (!string.IsNullOrEmpty(normalizedOld) && Directory.Exists(normalizedOld))
            {
                string normalizedIni = Path.GetFullPath(ini);
                foreach (string filePath in Directory.GetFiles(normalizedOld))
                {
                    if (string.Equals(Path.GetFullPath(filePath), normalizedIni, StringComparison.OrdinalIgnoreCase)) continue;

                    string destPath = Path.Combine(normalizedNew, Path.GetFileName(filePath));
                    // 移動先に既にある設定を誤って潰さないようスキップ（上書きしたいなら overwrite: true）
                    if (!File.Exists(destPath)) File.Copy(filePath, destPath);
                }
            }

            // 3. コピー成功後に ini を更新する
            if (Path.GetDirectoryName(ini) is { Length: > 0 } iniDir) Directory.CreateDirectory(iniDir);
            File.WriteAllText(ini, normalizedNew);

            // 4. 最後にメモリ上のパスを更新する
            FOX_PATH = normalizedNew;
            return true;
        }
        

        public void GetDefaultPath()
        {
            Directory.CreateDirectory(Default_PATH);

        }
    }
}
