using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using Microsoft.Win32;
using System.Diagnostics;

public class UninstallerForm : Form {
    private Button btnUninstall;
    private Label lblStatus;
    private ProgressBar progressBar;
    private string installDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MathApp");

    public UninstallerForm() {
        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch {}
        try { string regKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\MathApp"; using (RegistryKey key = Registry.CurrentUser.OpenSubKey(regKey)) { if (key != null) { string loc = key.GetValue("InstallLocation") as string; if (!string.IsNullOrEmpty(loc)) installDir = loc; } } } catch { }

        this.Text = "卸载 数学计算"; this.Size = new Size(400, 220); this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.BackColor = Color.White;

        lblStatus = new Label(); lblStatus.Text = "您确定要完全卸载 数学计算 吗？\n这将会删除所有的做题记录和错题本。"; lblStatus.Location = new Point(30, 30); lblStatus.Size = new Size(340, 40); lblStatus.Font = new Font("微软雅黑", 10); this.Controls.Add(lblStatus);
        progressBar = new ProgressBar(); progressBar.Location = new Point(30, 80); progressBar.Size = new Size(320, 20); this.Controls.Add(progressBar);
        btnUninstall = new Button(); btnUninstall.Text = "立即卸载"; btnUninstall.Location = new Point(150, 120); btnUninstall.Size = new Size(100, 35); btnUninstall.Font = new Font("微软雅黑", 10, FontStyle.Bold); btnUninstall.BackColor = Color.IndianRed; btnUninstall.ForeColor = Color.White; btnUninstall.FlatStyle = FlatStyle.Flat; btnUninstall.Click += new EventHandler(OnButtonClick); this.Controls.Add(btnUninstall);
    }

    private void OnButtonClick(object sender, EventArgs e) {
        if (MessageBox.Show("确定要卸载吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
        btnUninstall.Enabled = false; progressBar.Value = 30;
        try {
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\MathApp", false);
            File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "数学计算.lnk"));
            string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "数学计算");
            if (Directory.Exists(startMenuDir)) Directory.Delete(startMenuDir, true);
            progressBar.Value = 80;

            string batPath = Path.Combine(Path.GetTempPath(), "uninst_math.bat");
            File.WriteAllText(batPath, "@echo off\r\ntimeout /t 2 >nul\r\ndel /f /s /q \"" + installDir + "\\*.*\"\r\nrd /s /q \"" + installDir + "\"\r\ndel /f /q \"" + batPath + "\"\r\n");
            Process.Start(new ProcessStartInfo { FileName = batPath, WindowStyle = ProcessWindowStyle.Hidden, CreateNoWindow = true });

            progressBar.Value = 100; lblStatus.Text = "卸载成功！";
            MessageBox.Show("已完全卸载。", "卸载完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        } catch (Exception ex) { MessageBox.Show("卸载时出错: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); btnUninstall.Enabled = true; }
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new UninstallerForm()); }
}