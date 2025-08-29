using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using NLog;
using Newtonsoft.Json.Bson;

namespace mkxecutor
{
    public partial class executor : Form
    {
        private bool dragging = false;
        private Point dragOffset;
        private bool isinjected;
        private RichTextBox ConsoleBox;


        private int maxLogLines = 1000;

        private void load()
        {
            Toolbox.Text = "Disabled";   
        
        }

        private void sendLogToConsole(string message)
        {
            if (consoleBox.InvokeRequired)
            {
                consoleBox.Invoke(new Action(() => sendLogToConsole(message)));
                return;
            }

            consoleBox.AppendText(message + Environment.NewLine);
            consoleBox.ScrollToCaret();
        }


        private async Task InitializeEditorAsync()
        {
            try
            {
                await Editor.EnsureCoreWebView2Async(null);
                var editorPath = Path.Combine(Directory.GetCurrentDirectory(), "Editor", "index.html");
                Editor.CoreWebView2.Navigate(new Uri(editorPath).AbsoluteUri);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing WebView2:\n{ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public executor()
        {
            
            InitializeComponent();
        }
   
        private void executor_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void executor_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                this.Location = new Point(
                    this.Location.X + e.X - dragOffset.X,
                    this.Location.Y + e.Y - dragOffset.Y
                );
            }
            }




        private void executor_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragOffset = e.Location;
        }

        private  async void executor_Load(object sender, EventArgs e)
        {
          await InitializeEditorAsync();
            CloudyApi.Api.Internal.CreateCLDYWorkspace();
          
            CloudyApi.Api.misc.SetDiscordRpc("Mkxecutor", "1411101927638564976", null, "Watching");
            sendLogToConsole("Initialized Sucessfuly!");
        }

        private async void runcode_Click(object sender, EventArgs e)
        {
            string scriptToExecute = await Editor.ExecuteScriptAsync("GetText();");
            string rawScript = JsonConvert.DeserializeObject<string>(scriptToExecute);
            CloudyApi.Api.External.execute(rawScript);
            sendLogToConsole("Sending Execution Resquest.");
        }

        private void Attach_Click(object sender, EventArgs e)
        {
            try
            {
                CloudyApi.Api.External.inject();
                isinjected = CloudyApi.Api.External.IsInjected();
                sendLogToConsole("Sucess On Attaching");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during injection: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                sendLogToConsole("Error On Injection.");
            }
        }

        private void auto_CheckedChanged(object sender, EventArgs e)
        {
            CloudyApi.Api.External.AutoInject(auto.Checked);
            if (auto.Checked)
            {
                Attach.Visible = false;
            }
            if (!auto.Checked)
            {
                Attach.Visible = true;
               
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!isinjected)
            {
                executorthing.BackColor = Color.Yellow;
            }
            if (isinjected) 
            {
                executorthing.BackColor = Color.DarkGreen;            
            }
        }

        private void CloseTheExecutor_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MinimizeTheExecutor_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
