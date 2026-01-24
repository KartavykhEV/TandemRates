using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TandemRates
{


    public partial class Form1 : Form
    {
        private winItem[] winItems;


        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private void scanWinList()
        {
            List<WindowManager.WindowInfo> windows = WindowManager.GetAllWindows();
            Console.WriteLine($"Found {windows.Count} windows:");

            winItems = windows.Where(i => !string.IsNullOrEmpty(i.Title)).
                Select(i => new winItem() { Title = i.Title, ClassName = i.ClassName, Handle = i.Handle }).ToArray();

            comboBoxWindows.BeginUpdate();
            IntPtr? selected = ((winItem)comboBoxWindows.SelectedItem)?.Handle;
            comboBoxWindows.Items.Clear();
            comboBoxWindows.Items.AddRange(winItems);
            if(selected != null)
                comboBoxWindows.SelectedItem = winItems.FirstOrDefault(i => i.Handle == selected);

            comboBoxWindows.EndUpdate();
        }

        public Form1()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi; // Или AutoScaleMode.Font
            InitializeComponent();
            // Example usage in a console or GUI application
            scanWinList();

        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            IntPtr win = (comboBoxWindows.SelectedItem as winItem).Handle;
            int tabCount = 0;
            if (!Int32.TryParse(textBoxTabsCount.Text, out tabCount))
            {
                MessageBox.Show("Указано нечитаемое значение кол-ва переходов"); return;
            }

            if (win != IntPtr.Zero)
            {
                SetForegroundWindow(win);
                foreach (var line in textBoxValues.Lines)
                {
                    foreach (var item in line) SendKeys.SendWait(item.ToString());
                    for (int i = 0; i < tabCount; i++)
                        SendKeys.SendWait("{TAB}");
                }


                //SendKeys.SendWait("{ENTER}");
                SendKeys.Flush();
            }
        }

        private void comboBoxWindows_DropDown(object sender, EventArgs e)
        {
            scanWinList();
        }
    }


    internal class winItem
    {
        public IntPtr Handle { get; set; }
        public String Title { get; set; }
        public String ClassName { get; set; }

        public override string ToString() => Title;

    }

}
