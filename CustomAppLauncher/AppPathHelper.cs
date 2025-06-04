using System;
using System.IO; // 雖然此處不用File/Directory.Exists，但有時會一起使用，保留也無妨

namespace CustomAppLauncher
{
    public static class AppPathHelper
    {
        /// <summary>
        /// 判斷給定的路徑字符串是否為一個已知的 URI Scheme (URL)。
        /// </summary>
        /// <param name="path">要判斷的路徑字符串。</param>
        /// <returns>如果是已知的 URI Scheme 則返回 true，否則返回 false。</returns>
        public static bool IsUriScheme(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            Uri uriResult;
            // 嘗試將 path 解析為絕對 URI。
            // UriKind.Absolute 確保它是一個完整的 URL (e.g., http://, steam://, com.epicgames.launcher://)
            bool isValidUri = Uri.TryCreate(path, UriKind.Absolute, out uriResult);

            if (isValidUri)
            {
                // 您可以在這裡擴展或修改您認為有效的 URI Scheme 列表
                // 現在預留您提過的和常見的
                string scheme = uriResult.Scheme.ToLowerInvariant(); // 轉換為小寫進行比較

                switch (scheme)
                {
                    case "http":
                    case "https":
                    case "ftp": // 例如 FTP
                    case "mailto": // 例如 mailto:
                    case "steam": // 您預留的 Steam URL
                    case "com.epicgames.launcher": // 您預留的 Epic Games Launcher URL
                        return true;
                    // 您可以在這裡添加更多您想支援的 URI Scheme
                    // case "discord":
                    // case "zoommtg":
                    // case "tel":
                    // case "callto":
                    default:
                        // 如果 URI Scheme 存在但不匹配以上任何一個，您需要決定是否認為它有效。
                        // 目前我們只認可明確列出的。
                        return false;
                }
            }

            return false; // 不是有效的絕對 URI
        }

        // 為了方便起見，也可以在這裡提供一個綜合判斷路徑是否可啟動的方法
        // 這個方法可以取代 UC_AppPage.LoadApps 和 UC_mytool.SetupButtonAndVisuals 中對 isValidPath 的複雜判斷
        public static bool IsPathLaunchable(string path)
        {
            // 如果是 URI Scheme，直接認為可啟動
            if (IsUriScheme(path))
            {
                return true;
            }

            var (exePath, _) = ParseExecutableAndArgs(path);
            // 如果不是 URI Scheme，則判斷是否為實際的檔案或資料夾存在
            // 注意：這裡只檢查原始 path 的檔案或資料夾存在性，不處理參數分離
            // 這是因為對於啟動，我們通常會直接嘗試啟動整個 path，讓 OS 或 Process.Start 處理參數
            return File.Exists(path) || Directory.Exists(path) || File.Exists(exePath);
        }

        public static (string exePath, string arguments) ParseExecutableAndArgs(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
                return (string.Empty, string.Empty);

            rawPath = rawPath.Trim();

            string exePath = rawPath;
            string arguments = "";

            if (rawPath.StartsWith("\""))
            {
                int endQuote = rawPath.IndexOf('"', 1);
                if (endQuote > 0)
                {
                    exePath = rawPath.Substring(1, endQuote - 1);
                    arguments = rawPath.Substring(endQuote + 1).Trim();
                }
                else
                {
                    exePath = rawPath.Trim('\"');
                    arguments = "";
                }
            }
            else
            {
                int spaceIndex = rawPath.IndexOf(' ');
                if (spaceIndex > 0)
                {
                    string possiblePath = rawPath.Substring(0, spaceIndex);

                    // 這邊改成判斷檔案或資料夾是否存在（也可以依需求改成判斷路徑格式）
                    if (File.Exists(possiblePath) || Directory.Exists(possiblePath))
                    {
                        exePath = possiblePath;
                        arguments = rawPath.Substring(spaceIndex + 1).Trim();
                    }
                    else
                    {
                        // 不是有效路徑的話就當整串是路徑，避免誤切
                        exePath = rawPath;
                        arguments = "";
                    }
                }
                else
                {
                    exePath = rawPath;
                    arguments = "";
                }
            }

            return (exePath, arguments);
        }

    }
}