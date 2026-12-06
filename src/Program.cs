using System;
using System.Windows.Forms;
using System.Drawing;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;
using System.Net;
using System.Text;
using System.Threading;
using System.Diagnostics;

public class MathAppForm : Form {
    public const string AppVersion = "1.0.2";
    public WebBrowser browser;
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();

    public MathAppForm() {
        SetProcessDPIAware();
        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch {}
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.TopMost = true;
        this.BackColor = Color.FromArgb(255, 204, 0);
        this.Text = "数学计算";
        this.KeyPreview = true;
        this.SuspendLayout();
        browser = new WebBrowser();
        browser.Dock = DockStyle.Fill;
        browser.IsWebBrowserContextMenuEnabled = false;
        browser.WebBrowserShortcutsEnabled = false;
        browser.ScriptErrorsSuppressed = true;
        browser.AllowWebBrowserDrop = false;
        browser.ObjectForScripting = new ScriptBridge(this);
        try {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream("MathApp.index.html");
            if (stream != null) browser.DocumentStream = stream;
            else browser.DocumentText = "<h1 style='color:red;text-align:center;margin-top:20%'>未找到网页资源</h1>";
        } catch (Exception ex) {
            browser.DocumentText = "<h1 style='color:red;text-align:center;margin-top:20%'>加载出错: " + ex.Message + "</h1>";
        }
        this.Controls.Add(browser);
        this.ResumeLayout(true);
    }

    public void RunScript(string name, string arg) {
        try {
            if (browser != null && browser.Document != null) browser.Document.InvokeScript(name, new object[] { arg });
        } catch {}
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        if (keyData == (Keys.Alt | Keys.F4)) return true;
        if (keyData == (Keys.Alt | Keys.Space)) return true;
        if (keyData == (Keys.Control | Keys.W)) return true;
        if (keyData == (Keys.Control | Keys.F4)) return true;
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e) {
        if (!ScriptBridge.AllowClose) e.Cancel = true;
        base.OnFormClosing(e);
    }
}

[ComVisible(true)]
public class ScriptBridge {
    public static bool AllowClose = false;
    private MathAppForm form;
    public ScriptBridge(MathAppForm f) { form = f; }

    public string GetVersion() { return MathAppForm.AppVersion; }
    public string GetDataPath() { return Path.Combine(Application.StartupPath, "data.json"); }
    public string ReadData(string path) { try { if (File.Exists(path)) return File.ReadAllText(path, System.Text.Encoding.UTF8); } catch {} return ""; }
    public void WriteData(string path, string content) { try { File.WriteAllText(path, content, System.Text.Encoding.UTF8); } catch {} }
    public void ExitApp() { AllowClose = true; form.BeginInvoke(new Action(() => form.Close())); }

    public void CheckUpdateAsync() {
        ThreadPool.QueueUserWorkItem(delegate(object state) {
            string result = "{\"ok\":false}";
            try {
                string json = DownloadText("https://raw.githubusercontent.com/Josh-20131205/Maths/main/version.json");
                string tag = GetJsonValue(json, "version");
                string notes = GetJsonValue(json, "notes");
                string url = GetJsonValue(json, "url");
                if (string.IsNullOrEmpty(tag)) {
                    json = DownloadText("https://api.github.com/repos/Josh-20131205/Maths/releases/latest");
                    tag = GetJsonValue(json, "tag_name");
                    notes = GetJsonValue(json, "body");
                    url = GetDownloadUrl(json);
                }
                if (!string.IsNullOrEmpty(tag) && !string.IsNullOrEmpty(url)) {
                    result = "{\"ok\":true,\"version\":\"" + EscapeJson(tag) + "\",\"url\":\"" + EscapeJson(url) + "\",\"notes\":\"" + EscapeJson(notes) + "\"}";
                }
            } catch (Exception) {}
            form.BeginInvoke(new Action(delegate() { form.RunScript("onUpdateChecked", result); }));
        });
    }

    private static string DownloadText(string address) {
        try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch {}
        HttpWebRequest req = (HttpWebRequest)WebRequest.Create(address);
        req.Timeout = 7000;
        req.ReadWriteTimeout = 7000;
        req.UserAgent = "MathApp-Updater";
        req.Accept = "application/vnd.github+json";
        using (WebResponse resp = req.GetResponse()) {
            using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8)) return sr.ReadToEnd();
        }
    }

    public void DownloadAndInstall(string url) {
        ThreadPool.QueueUserWorkItem(delegate(object state) {
            string msg = "";
            try {
                if (string.IsNullOrEmpty(url) || !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) throw new Exception("下载地址无效");
                try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch {}
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 20000;
                req.ReadWriteTimeout = 40000;
                req.UserAgent = "MathApp-Updater";
                string path = Path.Combine(Path.GetTempPath(), "MathApp_Setup.exe");
                using (WebResponse resp = req.GetResponse()) {
                    using (Stream rs = resp.GetResponseStream()) {
                        using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write)) rs.CopyTo(fs);
                    }
                }
                ProcessStartInfo psi = new ProcessStartInfo(path);
                psi.UseShellExecute = true;
                Process.Start(psi);
                AllowClose = true;
                form.BeginInvoke(new Action(delegate() { form.Close(); }));
                return;
            } catch (Exception ex) { msg = ex.Message; }
            form.BeginInvoke(new Action(delegate() { form.RunScript("onUpdateInstallFailed", EscapeJson(msg)); }));
        });
    }

    private static string GetJsonValue(string json, string key) {
        string mark = "\"" + key + "\"";
        int p = json.IndexOf(mark);
        if (p < 0) return "";
        int c = json.IndexOf(':', p + mark.Length);
        if (c < 0) return "";
        int q = json.IndexOf('"', c + 1);
        if (q < 0) return "";
        int r = json.IndexOf('"', q + 1);
        if (r <= q) return "";
        return json.Substring(q + 1, r - q - 1);
    }

    private static string GetDownloadUrl(string json) {
        string mark = "\"browser_download_url\"";
        int p = 0;
        while (p >= 0) {
            p = json.IndexOf(mark, p);
            if (p < 0) break;
            string url = GetJsonValue(json.Substring(p), "browser_download_url");
            if (url.ToLower().EndsWith("setup.exe")) return url;
            p += mark.Length;
        }
        return "";
    }

    private static string EscapeJson(string s) {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n");
    }
}

static class Program {
    [STAThread]
    static void Main() {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MathAppForm());
    }
}
