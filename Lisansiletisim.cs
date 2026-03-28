using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace BackupSQLServer
{
    public partial class Lisansiletisim : Form
    {
        public Lisansiletisim()
        {
           
            InitializeComponent();
        }
        public string prgadi = "SQL Server Backup Master";
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           string result="";
            ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
            foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
            {
                ManagementObject managementObject = (ManagementObject)managementBaseObject;
                bool flag = managementObject["MacAddress"] != null;
                if (flag)
                {
                   result = managementObject["MacAddress"].ToString();
                }
            }
            System.Diagnostics.Process.Start("mailto:destek@logodestekonline.com?subject=LisansAlmakİstiyorum"+"Lisans Verilecek Bilgisayar="+result+ "(bu kısmı silmeyin)&body= Lisans Hakkında Bilgi Almak İstiyorum...Programın İsmi= "+prgadi);
        }

        
        }
    }

