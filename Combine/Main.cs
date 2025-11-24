using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;
using LibraryOFBabel;
using WinFormsApp4;

namespace Combine
{
    public partial class Main : Form
    {
        private const string CpuSchedTypeName = "WinFormsApp4.Form1";
        private const string DiskSchedTypeName = "LibraryOFBabel.Form1";

        private Form? cpuChildForm;
        private Form? diskChildForm;

        public Main()
        {
            InitializeComponent();

            // Preferred: direct instantiation (requires project references and correct namespaces)
            TryEmbedDirect(() => new WinFormsApp4.Form1(), panelCpuHost, out cpuChildForm, CpuSchedTypeName);
            TryEmbedDirect(() => new LibraryOFBabel.Form1(), panelDiskHost, out diskChildForm, DiskSchedTypeName);
        }

        private void Main_Load(object? sender, EventArgs e)
        {
            // No-op: designer subscribes to this
        }

        // Attempt direct instantiation; if it fails, fallback to the reflection loader
        private void TryEmbedDirect(Func<Form> ctor, Panel hostPanel, out Form? createdForm, string fallbackTypeName)
        {
            createdForm = null;
            try
            {
                var instance = ctor();
                EmbedForm(instance, hostPanel);
                createdForm = instance;
            }
            catch
            {
                // fallback to reflection-based loader (uses the fully-qualified name to disambiguate)
                HostExternalForm(fallbackTypeName, hostPanel, out createdForm);
            }
        }

        private void EmbedForm(Form child, Panel host)
        {
            if (child == null || host == null) return;

            host.Controls.Clear();

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.StartPosition = FormStartPosition.Manual;
            child.ShowInTaskbar = false;

            // Fill the host to avoid clipping
            child.Dock = DockStyle.Fill;

            host.Controls.Add(child);
            child.Parent = host;

            host.SizeChanged += (s, e) => CenterChildInHost(child, host);

            child.Show();
        }

        // Existing reflection-based loader (keeps it as fallback)
        private void HostExternalForm(string formTypeName, Panel hostPanel, out Form? createdForm)
        {
            createdForm = null;

            try
            {
                var type = FindTypeAcrossAssemblies(formTypeName);
                if (type == null)
                {
                    MessageBox.Show($"Form type '{formTypeName}' not found. Ensure referenced projects are built and their DLLs are in the application's output folder.", "Type not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!typeof(Form).IsAssignableFrom(type))
                {
                    MessageBox.Show($"Found type '{type.FullName}' but it's not a Form.", "Type mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // clear any previous content
                hostPanel.Controls.Clear();

                var instance = (Form)Activator.CreateInstance(type)!;

                instance.TopLevel = false;
                instance.FormBorderStyle = FormBorderStyle.None;
                instance.StartPosition = FormStartPosition.Manual;
                instance.ShowInTaskbar = false;

                instance.Dock = DockStyle.Fill;

                hostPanel.Controls.Add(instance);
                instance.Parent = hostPanel;
                createdForm = instance;

                hostPanel.SizeChanged += (s, e) => CenterChildInHost(instance, hostPanel);

                instance.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to instantiate form '{formTypeName}':\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Type? FindTypeAcrossAssemblies(string formTypeName)
        {
            // 1) Try currently loaded assemblies first
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var t = asm.GetTypes().FirstOrDefault(x => x.FullName == formTypeName || x.Name == formTypeName);
                    if (t != null) return t;
                }
                catch { /* ignore reflection load errors */ }
            }

            // 2) Look for DLLs in the app output directory and load them if needed
            var baseDir = AppContext.BaseDirectory;
            try
            {
                var dlls = Directory.EnumerateFiles(baseDir, "*.dll", SearchOption.TopDirectoryOnly);
                foreach (var dll in dlls)
                {
                    var fileName = Path.GetFileNameWithoutExtension(dll);
                    // Skip assemblies already loaded
                    if (AppDomain.CurrentDomain.GetAssemblies().Any(a => string.Equals(Path.GetFileNameWithoutExtension(a.Location), fileName, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    try
                    {
                        var asm = Assembly.LoadFrom(dll);
                        var t = asm.GetTypes().FirstOrDefault(x => x.FullName == formTypeName || x.Name == formTypeName);
                        if (t != null) return t;
                    }
                    catch { /* ignore failures to load or reflect */ }
                }
            }
            catch { /* ignore directory access issues */ }

            // 3) not found
            return null;
        }

        private void CenterChildInHost(Form child, Control host)
        {
            if (child == null || host == null) return;

            // If child is docked, do nothing — docking handles sizing.
            if (child.Dock != DockStyle.None) return;

            var w = Math.Min(child.Width, host.ClientSize.Width);
            var h = Math.Min(child.Height, host.ClientSize.Height);
            child.Size = new Size(Math.Max(1, w), Math.Max(1, h));

            var x = Math.Max(0, (host.ClientSize.Width - child.Width) / 2);
            var y = Math.Max(0, (host.ClientSize.Height - child.Height) / 2);

            child.Location = new Point(x, y);
            child.Anchor = AnchorStyles.None;
        }
    }
}
