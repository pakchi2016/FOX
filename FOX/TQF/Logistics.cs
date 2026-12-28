using System.IO;

namespace FOX.TQF
{
    class Logistics
    {
        private static string iniPath => Path.Combine(Armory.Agent.DEFAULT_PATH, "path.ini");

        public static void SetConfig()
        {
            if (!File.Exists(iniPath)) return;

            string newPath = File.ReadAllText(iniPath).Trim();
            if (!string.IsNullOrWhiteSpace(newPath))
            {
                Armory.Agent.FOX_PATH = newPath;
            }
        }

        public static void ChangePath(string newPath)
        {
            string trimmed = newPath?.Trim() ?? string.Empty;
            if (!TryCreateDirectory(trimmed, out string? error))
            {
                throw new ArgumentException(error);
            }

            string sourceDir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Armory.Agent.FOX_PATH));
            string targetDir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(trimmed));

            if (string.Equals(sourceDir, targetDir, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (Directory.Exists(sourceDir))
            {
                foreach (string json in Directory.GetFiles(sourceDir, "*.json"))
                {
                    string destFilePath = Path.Combine(targetDir, Path.GetFileName(json));
                    if (!File.Exists(destFilePath))
                    {
                        File.Copy(json, destFilePath);
                    }
                }
            }

            Directory.CreateDirectory(Armory.Agent.DEFAULT_PATH);
            File.WriteAllText(iniPath, targetDir);
            Armory.Agent.FOX_PATH = targetDir;
        }

        public static bool TryCreateDirectory(string path, out string? errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(path))
            {
                errorMessage = "フォルダパスが空です。";
                return false;
            }

            try
            {
                Directory.CreateDirectory(path);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "フォルダを作成する権限がありません。";
            }
            catch (IOException ex)
            {
                errorMessage = $"I/Oエラー（同名のファイルが存在するか、ドライブが無効です）: {ex.Message}";
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                errorMessage = $"パスが不正です: {ex.Message}";
            }

            return false;
        }
    }
}