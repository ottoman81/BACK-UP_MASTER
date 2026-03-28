using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Net;
using System.Management;
using System.IO;

namespace BackupSQLServer {
    static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            FrmMain f = new FrmMain();
            Application.Run(f);
            ////pc ismi
            //string result = "";
            //try
            //{
            //    ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration");
            //    ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
            //    foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
            //    {
            //        ManagementObject managementObject = (ManagementObject)managementBaseObject;
            //        bool flag = managementObject["MacAddress"] != null;
            //        if (flag)
            //        {
            //            result = managementObject["MacAddress"].ToString();
            //        }
            //    }
            //}
            ////PrivateAbsolutePath = "/AC:34:20:52:41:537934a609-c1bd-417c-af1e-8f707216701f.txt"
            //catch (System.Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}

            //string sn = "7934a609-c1bd-417c-af1e-8f707216701f";
            //result.Replace(":", "-");
            //{


            //    string FTPDosyaYolu = "ftp://45.84.204.27:21/" + result + sn + ".txt";
            //    FTPDosyaYolu.Replace("      ", "");
            //    //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(FTPDosyaYolu);
            //    WebClient request = new WebClient();
            //    //request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            //    string username = "u195795672.mbd";
            //    string password = "Tl5-Wf54Mbd*";
            //    request.Credentials = new NetworkCredential(username, password);
            //    try
            //    {           //burdayým

            //        //request.GetResponse();
            //        byte[] newFileData = request.DownloadData(FTPDosyaYolu);
            //        string fileString = System.Text.Encoding.UTF8.GetString(newFileData);
            //        Console.WriteLine(fileString);
            //        DateTime a = Convert.ToDateTime(fileString);

            //        if (a >= DateTime.Now)
            //        {
            //            Console.Write(a);
            //            Application.SetCompatibleTextRenderingDefault(false);
            //            FrmMain f = new FrmMain();
            //            Application.Run(f);
            //        }
            //        else
            //        {
            //            Application.Run(new Lisansiletisim());
            //        }
            //    }
            //    catch (WebException ex)
            //    {
            //        Application.Run(new Lisansiletisim());

            //        //Application.Exit();
            //    }
            //}


        }
    }
}