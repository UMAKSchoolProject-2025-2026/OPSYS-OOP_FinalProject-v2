using System.Windows.Forms;
using System.Drawing;

namespace Combine
{
    partial class Main
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControlMain;
        private TabPage tabCpuSched;
        private TabPage tabDiskSched;
        private Panel panelCpuHost;
        private Panel panelDiskHost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabCpuSched = new TabPage();
            panelCpuHost = new Panel();
            tabDiskSched = new TabPage();
            panelDiskHost = new Panel();
            tabControlMain.SuspendLayout();
            tabCpuSched.SuspendLayout();
            tabDiskSched.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabCpuSched);
            tabControlMain.Controls.Add(tabDiskSched);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1000, 700);
            tabControlMain.TabIndex = 0;
            // 
            // tabCpuSched
            // 
            tabCpuSched.Controls.Add(panelCpuHost);
            tabCpuSched.Location = new Point(4, 24);
            tabCpuSched.Name = "tabCpuSched";
            tabCpuSched.Size = new Size(992, 672);
            tabCpuSched.TabIndex = 0;
            tabCpuSched.Text = "CPU Sched";
            tabCpuSched.UseVisualStyleBackColor = true;
            // 
            // panelCpuHost
            // 
            panelCpuHost.BackColor = SystemColors.ControlDark;
            panelCpuHost.Dock = DockStyle.Fill;
            panelCpuHost.Location = new Point(0, 0);
            panelCpuHost.Name = "panelCpuHost";
            panelCpuHost.Size = new Size(992, 672);
            panelCpuHost.TabIndex = 0;
            // 
            // tabDiskSched
            // 
            tabDiskSched.Controls.Add(panelDiskHost);
            tabDiskSched.Location = new Point(4, 24);
            tabDiskSched.Name = "tabDiskSched";
            tabDiskSched.Size = new Size(192, 72);
            tabDiskSched.TabIndex = 1;
            tabDiskSched.Text = "Disk Sched";
            tabDiskSched.UseVisualStyleBackColor = true;
            // 
            // panelDiskHost
            // 
            panelDiskHost.BackColor = SystemColors.ControlDark;
            panelDiskHost.Dock = DockStyle.Fill;
            panelDiskHost.Location = new Point(0, 0);
            panelDiskHost.Name = "panelDiskHost";
            panelDiskHost.Size = new Size(192, 72);
            panelDiskHost.TabIndex = 0;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(tabControlMain);
            Name = "Main";
            Text = "NANAT / ORIAS - FINALS";
            // Start centered, and open maximized so hosted panels get the full viewport
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Load += this.Main_Load;
            tabControlMain.ResumeLayout(false);
            tabCpuSched.ResumeLayout(false);
            tabDiskSched.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
