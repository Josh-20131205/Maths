using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using Microsoft.Win32;
using System.Diagnostics;
using System.Reflection;

public class InstallerForm : Form {
    private Button btnInstall, btnBrowse;
    private Label lblStatus;
    private TextBox txtPath;
    private ProgressBar progressBar;
    
    private string installDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MathApp");

    public InstallerForm() {
        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch {}
        this.Text = "安装 数学计算"; this.Size = new Size(450, 260); this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.BackColor = Color.White;

        lblStatus = new Label(); lblStatus.Text = "请选择安装位置，或直接点击“立即安装”。"; lblStatus.Location = new Point(30, 20); lblStatus.Size = new Size(380, 25); lblStatus.Font = new Font("微软雅黑", 10); this.Controls.Add(lblStatus);

        txtPath = new TextBox(); txtPath.Text = installDir; txtPath.Location = new Point(30, 55); txtPath.Size = new Size(280, 25); txtPath.Font = new Font("微软雅黑", 9); txtPath.ReadOnly = true; this.Controls.Add(txtPath);

        btnBrowse = new Button(); btnBrowse.Text = "浏览..."; btnBrowse.Location = new Point(320, 54); btnBrowse.Size = new Size(80, 26); btnBrowse.Font = new Font("微软雅黑", 9); btnBrowse.Click += new EventHandler(OnBrowseClick); this.Controls.Add(btnBrowse);

        progressBar = new ProgressBar(); progressBar.Location = new Point(30, 100); progressBar.Size = new Size(370, 20); this.Controls.Add(progressBar);

        btnInstall = new Button(); btnInstall.Text = "立即安装"; btnInstall.Location = new Point(160, 145); btnInstall.Size = new Size(110, 40); btnInstall.Font = new Font("微软雅黑", 11, FontStyle.Bold); btnInstall.BackColor = Color.LightGreen; btnInstall.FlatStyle = FlatStyle.Flat; btnInstall.Click += new EventHandler(OnButtonClick); this.Controls.Add(btnInstall);
    }

    private void OnBrowseClick(object sender, EventArgs e) {
        using (FolderBrowserDialog fbd = new FolderBrowserDialog()) {
            fbd.Description = "请选择 数学计算 的安装文件夹"; fbd.SelectedPath = "C:\\";
            if (fbd.ShowDialog() == DialogResult.OK) { installDir = Path.Combine(fbd.SelectedPath, "MathApp"); txtPath.Text = installDir; }
        }
    }

    private void OnButtonClick(object sender, EventArgs e) {
        btnInstall.Enabled = false; btnBrowse.Enabled = false; progressBar.Value = 30;
        try {
            if (!Directory.Exists(installDir)) Directory.CreateDirectory(installDir);
            ExtractResource("MathApp.exe", Path.Combine(installDir, "MathApp.exe")); progressBar.Value = 50;
            ExtractResource("Uninstall.exe", Path.Combine(installDir, "Uninstall.exe")); progressBar.Value = 70;

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            CreateShortcut(Path.Combine(desktopPath, "数学计算.lnk"), Path.Combine(installDir, "MathApp.exe"));
            string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "数学计算");
            if (!Directory.Exists(startMenuDir)) Directory.CreateDirectory(startMenuDir);
            CreateShortcut(Path.Combine(startMenuDir, "数学计算.lnk"), Path.Combine(installDir, "MathApp.exe"));
            CreateShortcut(Path.Combine(startMenuDir, "卸载 数学计算.lnk"), Path.Combine(installDir, "Uninstall.exe"));

            string regKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\MathApp";
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(regKey)) {
                if (key != null) {
                    key.SetValue("DisplayName", "数学计算 (Math App)"); key.SetValue("DisplayIcon", Path.Combine(installDir, "MathApp.exe"));
                    key.SetValue("DisplayVersion", "1.0.2"); key.SetValue("Publisher", "家庭自研");
                    key.SetValue("UninstallString", "\"" + Path.Combine(installDir, "Uninstall.exe") + "\""); key.SetValue("InstallLocation", installDir);
                }
            }
            progressBar.Value = 100; lblStatus.Text = "安装成功！";
            MessageBox.Show("安装完成！桌面已创建快捷方式。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (MessageBox.Show("是否立即启动？", "启动", MessageBoxButtons.YesNo) == DialogResult.Yes) Process.Start(Path.Combine(installDir, "MathApp.exe"));
            Application.Exit();
        } catch (Exception ex) { MessageBox.Show("安装失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); btnInstall.Enabled = true; btnBrowse.Enabled = true; }
    }

    private void ExtractResource(string resourceName, string destPath) {
        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)) {
            if (stream != null) using (FileStream fs = new FileStream(destPath, FileMode.Create, FileAccess.Write)) stream.CopyTo(fs);
            else throw new Exception("缺少内部文件：" + resourceName);
        }
    }
    private void CreateShortcut(string shortcutPath, string targetPath) {
        try { dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")); var shortcut = shell.CreateShortcut(shortcutPath); shortcut.TargetPath = targetPath; shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath); shortcut.Save(); } catch { }
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new InstallerForm()); }
}