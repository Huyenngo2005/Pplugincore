using Pplugincore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HostApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadPlugins_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            string pluginPath = Path.Combine(Application.StartupPath, "Plugins");
            if (!Directory.Exists(pluginPath))
            {
                Directory.CreateDirectory(pluginPath);
                MessageBox.Show("Đã tạo thư mục Plugins tại: " + pluginPath + "\nHãy copy file .dll của plugin vào đây!");
                return;
            }

            string[] dllFiles = Directory.GetFiles(pluginPath, "*.dll");
            foreach (string file in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(file);
                    foreach (Type type in assembly.GetTypes())
                    {
                        if (typeof(IPlugin).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                        {
                            IPlugin plugin = (IPlugin)Activator.CreateInstance(type);

                            Button btnPlugin = new Button();
                            btnPlugin.Text = plugin.Name;
                            btnPlugin.Width = 150;
                            btnPlugin.Height = 40;
                            btnPlugin.Click += (s, args) => plugin.Execute();

                            flowLayoutPanel1.Controls.Add(btnPlugin);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi nạp plugin: " + ex.Message);
                }
            }
        }
    }
}

