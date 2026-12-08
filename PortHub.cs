using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;

internal static class DesktopHub {
    private static string Browser() {
        string[] roots = { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) };
        foreach (string relative in new[] { @"Microsoft\Edge\Application\msedge.exe", @"Google\Chrome\Application\chrome.exe" }) {
            foreach (string root in roots) {
                string path = Path.Combine(root, relative);
                if (File.Exists(path)) return path;
            }
        }
        return null;
    }

    private static string ExtractPage(string directory) {
        Directory.CreateDirectory(directory);
        using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("hub.html"))
        using (SHA256 sha = SHA256.Create()) {
            string hash = BitConverter.ToString(sha.ComputeHash(resource)).Replace("-", "");
            string page = Path.Combine(directory, "hub-" + hash + ".html");
            if (File.Exists(page)) {
                using (FileStream existing = File.OpenRead(page)) {
                    if (BitConverter.ToString(sha.ComputeHash(existing)).Replace("-", "") == hash) return page;
                }
            }
            resource.Position = 0;
            string staging = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try {
                using (FileStream output = new FileStream(staging, FileMode.CreateNew, FileAccess.Write)) resource.CopyTo(output);
                if (File.Exists(page)) File.Replace(staging, page, null);
                else {
                    try { File.Move(staging, page); }
                    catch (IOException) { if (!File.Exists(page)) throw; }
                }
                return page;
            } finally { if (File.Exists(staging)) File.Delete(staging); }
        }
    }

    [STAThread]
    private static int Main() {
        try {
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACVRHubPreview");
            string page = ExtractPage(directory);
            string browser = Browser();
            if (browser == null) Process.Start(new ProcessStartInfo(page) { UseShellExecute = true });
            else {
                string arguments = "--no-first-run --no-default-browser-check --user-data-dir=\"" + Path.Combine(directory,"Browser") +
                    "\" --app=\"" + new Uri(page).AbsoluteUri + "\" --window-size=1250,820";
                Process.Start(new ProcessStartInfo(browser, arguments) { UseShellExecute = false });
            }
            return 0;
        } catch (Exception e) {
            MessageBox.Show(e.Message, "Assassin’s Creed VR Port Hub", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
