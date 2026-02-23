using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Cake_IDE;

namespace Cake_IDE
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
        }


        // ********************************************************************** LOAD SETTINGS
        private void Settings_Load(object sender, EventArgs e)
        {
            if (Cake_IDE.Properties.Settings.Default.AutoOpenLastFile == "ON")
            {
                checkBox1.Checked = true;
            }
            if (Cake_IDE.Properties.Settings.Default.AutoIndention == "ON")
            {
                checkBox2.Checked = true;
            }
            if (Cake_IDE.Properties.Settings.Default.WordWrap == "ON")
            {
                checkBox4.Checked = true;
            }
            if (Cake_IDE.Properties.Settings.Default.AutoTextSize == "ON")
            {
                checkBox3.Checked = true;
            }
            if (Cake_IDE.Properties.Settings.Default.AutoSave == "ON")
            {
                checkBox8.Checked = true;
            }

            
        }

        // ********************************************************************** SETTINGS
        // DEFAULT OPEN LAST FILE
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                Cake_IDE.Properties.Settings.Default.AutoOpenLastFile = "ON";
                Cake_IDE.Properties.Settings.Default.Save();
            }
            else
            {
                Cake_IDE.Properties.Settings.Default.AutoOpenLastFile = "OFF";
                Cake_IDE.Properties.Settings.Default.Save();
            }
        }
            
        // AUTO INDENTION
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                Cake_IDE.Properties.Settings.Default.AutoIndention = "ON";
                Cake_IDE.Properties.Settings.Default.Save();
            }
            else
            {
                Cake_IDE.Properties.Settings.Default.AutoIndention = "OFF";
                Cake_IDE.Properties.Settings.Default.Save();
            }
        }

        // WORD WRAP
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            {
                Cake_IDE.Properties.Settings.Default.WordWrap = "ON";
                Cake_IDE.Properties.Settings.Default.Save();
            }
            else
            {
                Cake_IDE.Properties.Settings.Default.WordWrap = "OFF";
                Cake_IDE.Properties.Settings.Default.Save();
            }
        }

        // ********************************************************************** COMPILER SETTINGS
        

        // SAVE TEXT SIZE
        private void checkBox3_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                Cake_IDE.Properties.Settings.Default.AutoTextSize = "ON";
                Cake_IDE.Properties.Settings.Default.Save();
            }
            else
            {
                Cake_IDE.Properties.Settings.Default.AutoTextSize = "OFF";
                Cake_IDE.Properties.Settings.Default.Save();
            }
        }

        // AUTO SAVE
        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox8.Checked == true)
            {
                Cake_IDE.Properties.Settings.Default.AutoSave = "ON";
                Cake_IDE.Properties.Settings.Default.Save();
            }
            else
            {
                Cake_IDE.Properties.Settings.Default.AutoSave = "OFF";
                Cake_IDE.Properties.Settings.Default.Save();
            }
        }     
    }
}
