using System;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;
using RemoteBackupTool;
using System.Net;
using System.IO;
//using Utilities;
using System.IO.Compression;
using System.Data;
using System.Data.SqlClient;
using posta;
using System.Collections.Generic;
using System.Management;

namespace BackupSQLServer
{
    public partial class FrmMain : Form
    {
        protected SQLLocalBackup _backupClass; // our backup class located in SQLLocalBackup.cs

        //private string[] DbsList = new BLL().GetDbNames();//gone into tick for fields usable..

        private string[] DbsList;
        public static string slas = "\\\\";

        private BackgroundWorker bw;

        public bool ErrorInBackup = false;

        //globalKeyboardHook gkh = new globalKeyboardHook();//to hide & show frm by key

        // ,"A very long string exceeding the dropdown width and forcing a scrollbar to appear to make the content viewable"};
        public FrmMain()
        {
            InitializeComponent();
            //backgroundWorker

            this.bw = new BackgroundWorker();
            this.bw.DoWork += new DoWorkEventHandler(bw_DoWork);
            this.bw.ProgressChanged += new ProgressChangedEventHandler(bw_ProgressChanged);
            this.bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
            this.bw.WorkerReportsProgress = true;


            // Manually add handler for when an item check state has been modified.
            cbxDbName.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.ccb_ItemCheck);
        }
        //////////////
        private static DataSet ds = new DataSet();

        private static DataView dv = new DataView();

        //////////////
        public string liszam;
        private void Form1_Load(object sender, EventArgs e)
        {
            {
                string result = "";
                try
                {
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
                    } label19.Text += result;
                }
                //PrivateAbsolutePath = "/AC:34:20:52:41:537934a609-c1bd-417c-af1e-8f707216701f.txt"
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                string sn = "7934a609-c1bd-417c-af1e-8f707216701f";
                result.Replace(":", "-");
                {


                    string FTPDosyaYolu = "ftp://45.84.204.27:21/" + result + sn + ".txt";
                    FTPDosyaYolu.Replace("      ", "");
                    //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(FTPDosyaYolu);
                    WebClient request = new WebClient();
                    //request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                    string username = "u195795672.mbd";
                    string password = "Tl5-Wf54Mbd*";
                    request.Credentials = new NetworkCredential(username, password);
                    try
                    {           //burdayým

                        byte[] newFileData = request.DownloadData(FTPDosyaYolu);
                        string fileString = System.Text.Encoding.UTF8.GetString(newFileData);
                        Console.WriteLine(fileString);
                        liszam = fileString;
                        DateTime a = Convert.ToDateTime(fileString);

                        if (a >= DateTime.Now)
                        {
                            string hesap = Convert.ToString(a - DateTime.Now);


                            label18.Text += a;
                            string gun = Convert.ToString(hesap);
                            gun = gun.Replace(":", "");
                            gun = gun.Substring(0, 3);
                            Console.Write(gun);
                            label16.Text = "Lisansýn Bitmesine " + gun + " Gün Kaldý...";
                            if (Convert.ToInt32(gun) <= 10)
                            {
                                MessageBox.Show("Lisansýnýz Bitmek Üzere " + label18.Text + "Gün Ýçinde Bizimle Ýletiþime Geçiniz", "Lisans Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                        }


                    }
                    catch (WebException ex)
                    {
                        MessageBox.Show(ex.Message);

                        //Application.Exit();
                    }
                }
            }
            this.groupBox3.Visible = false;
            this.timer1.Enabled = false;
                        
            WriteLog("Program Started");
            txtOut.AppendText("Program Started '"+DateTime.Now+"' \r\n");

            this.txtBackupPath.Text = this.folderBrowserDialog1.SelectedPath;
            
            this.gBoxDoIt.Enabled = false;
            this.GBoxFtp.Enabled = false;

            ///register a key to show & hide
            //gkh.HookedKeys.Add(Keys.Insert);
            //gkh.KeyDown += new KeyEventHandler(gkh_KeyDown);

            //////////////////LOAD XML FILE, SHOW data in PROFILE
            this.cboProfile.DataSource = SelectAll();

            txtMinutes.Text = "60";
        }

        //void gkh_KeyDown(object sender, KeyEventArgs e)
        //{
        //    //lstLog.Items.Add("Down\t" + e.KeyCode.ToString());
        //    if (this.Visible)
        //    {
        //        WriteLog("Hiden");
        //        this.Hide();
        //    }
        //    else
        //    {
        //        WriteLog("Shown");
        //        this.Show();
        //    }

        //    e.Handled = true;
        //}

        private void ccb_DropDownClosed(object sender, EventArgs e)
        {
            //txtOut.AppendText("DropdownClosed\r\n");
            //txtOut.AppendText(string.Format("value changed: {0}\r\n", cbxDbName.ValueChanged));
            //txtOut.AppendText(string.Format("value: {0}\r\n", cbxDbName.Text));
            // Display all checked items.
            
            StringBuilder sb = new StringBuilder("Selected DB's: ");
            foreach (CCBoxItem item in cbxDbName.CheckedItems)
            {
                sb.Append(item.Name).Append(cbxDbName.ValueSeparator);
            }
            sb.Remove(sb.Length - cbxDbName.ValueSeparator.Length, cbxDbName.ValueSeparator.Length);
            txtOut.AppendText(sb.ToString());
            txtOut.AppendText("\r\n");

            WriteLog(sb.ToString());
        }

        private void ccb_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            CCBoxItem item = cbxDbName.Items[e.Index] as CCBoxItem;
            WriteLog(string.Format("DB '{0}' is selected for backup{1}\r\n", item.Name, " " + e.NewValue.ToString().ToUpper()));
            txtOut.AppendText(string.Format("DB '{0}' is selected for backup{1}\r\n", item.Name, " "+e.NewValue.ToString().ToUpper()));
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            WriteLog("Program Exit\n\n");
            txtOut.AppendText("Program Exit at '" + DateTime.Now + "' \r\n");
        }

        private void btnBrows_Click(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                this.txtBackupPath.Text = this.folderBrowserDialog1.SelectedPath;
                WriteLog("Local Backup Path has been set to '" + this.folderBrowserDialog1.SelectedPath + "'");
                txtOut.AppendText("Local Backup Path has been set to '" + this.folderBrowserDialog1.SelectedPath + "' \r\n");
            }
        }


        private bool chkValidFTP()
        {
            if (this.txtFtpServer.Text.Trim() != "")
            {
                if (this.txtFtpUserName.Text.Trim() != "")
                {
                    if (this.txtFtpPasswd.Text.Trim() != "")
                    {
                        if (txtFtpPort.Text.Trim()!="")
                        {
                            //AssignData();
                            return true;
                        }
                        else
                        {
                            this.txtFtpPort.Focus();
                            MessageBox.Show("Invalid");
                        }
                        
                    }
                    else
                    {
                        this.txtFtpPasswd.Focus();
                        MessageBox.Show("Invalid");
                    }
                }
                else
                {
                    this.txtFtpUserName.Focus();
                    MessageBox.Show("Invalid");
                }
            }
            else
            {
                this.txtFtpServer.Focus();
                MessageBox.Show("Invalid");
            }
            
            return false;
        }

        private bool ChkValidation()
        {
            if (this.txtDbServer.Text.Trim() != "")
            {
                if (this.txtSqlID.Text.Trim()!="")
                {
                    if (this.txtSqlPasswd.Text.Trim()!="")
                    {
                        if (this.txtRemoteDir.Text.Trim()!="")
                        {
                            return true;
                        }
                        else
                        {
                            this.txtRemoteDir.Focus();
                            MessageBox.Show("Invalid");
                        }
                    }
                    else
                    {
                        this.txtSqlPasswd.Focus();
                        MessageBox.Show("Invalid");
                    }
                }
                else
                {
                    this.txtSqlID.Focus();
                    MessageBox.Show("Invalid");
                }
            }
            else
            {
                this.txtDbServer.Focus();
                MessageBox.Show("Invalid");
            }
            gBoxDoIt.Enabled = false;
            return false;
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            //JUST FOT TESTING //DELETE IT
            //txtOut.AppendText("Checking if its time to Backup '" + DateTime.Now + "' \r\n");
            
                try
                {
                    ///set to only time DATE EXCLUDED
                    ///-1  if  t1 is shorter than t2.
                    //0   if  t1 is equal to t2.
                    //1   if  t1 is longer than t2.
                    //ErrorInBackup||

                    //JUST FOT TESTING //DELETE IT
                    //txtOut.AppendText("" + Convert.ToDateTime(DateTime.Now.ToLongTimeString()).TimeOfDay + "'," + Convert.ToDateTime(this.DateOfBackup.Value.ToLongTimeString()).TimeOfDay + " \r\n");



                    //if (ErrorInBackup || ((TimeSpan.Compare(Convert.ToDateTime(DateTime.Now.ToLongTimeString()).TimeOfDay, Convert.ToDateTime(this.DateOfBackup.Value.ToLongTimeString()).TimeOfDay)) == 0))//TO DO MORE WORK FOR ACURACY
                    //{

                        if (ChkValidation())
                        {
                            string dbMsg=new DAL().dbchk(AssignData());

                            if (dbMsg=="ok")
                            {
                                WriteLog("Ok its time to Backup. Trying to Backup.");
                                txtOut.AppendText("Ok its time to Backup. Trying to Backup. at '" + DateTime.Now + "'\r\n");

                                if (!this.bw.IsBusy)
                                {
                                    this.timer1.Enabled = false;
                                    this.bw.RunWorkerAsync();
                                }
                                else
                                {
                                    WriteLog("Backup is Already busy.");
                                    txtOut.AppendText("Backup is Already busy. " + DateTime.Now + " \r\n");
                                }
                            }
                            else
                            {
                                WriteLog(dbMsg + "\n");

                                txtOut.AppendText(dbMsg + ". " + DateTime.Now + " \r\n");
                                
                                gBoxDoIt.Enabled = false;

                                ErrorInBackup = true;
                            }

                        }
                        
                    //}
                }
                catch (Exception ex)
                {
                    ErrorInBackup = true;
                    this.timer1.Enabled = true;
                    WriteLog("ERROR IN BACKUP.");
                    txtOut.AppendText("ERROR IN BACKUP '" + DateTime.Now + "' \r\n " + ex.Message + " \r\n\n");
                }
            
        }

        private void dtBackup_ValueChanged(object sender, EventArgs e)
        {
            WriteLog("Backup Time has been set to '" + this.txtMinutes.Text + "'.");
            txtOut.AppendText("Backup Time has been set to '" + this.txtMinutes.Text + "' \r\n");
        }

        private void bw_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = (BackgroundWorker)sender;

            try
            {
                Int32 qtyOfDb = cbxDbName.CheckedItems.Count + 1;
                string FileNameToUpload;

                foreach (CCBoxItem item in cbxDbName.CheckedItems)
                {
                    //make remote backup
                    _backupClass = new SQLLocalBackup(this.txtDbServer.Text, this.txtSqlID.Text, this.txtSqlPasswd.Text, item.Name);

                    //use remote backup to local drive
                    FileNameToUpload = _backupClass.DoLocalBackup(this.txtRemoteDir.Text, this.folderBrowserDialog1.SelectedPath);

                    ////compress file before uploading
                    BegingCompression(FileNameToUpload);

                    ////trim .bak from file name
                    //FileNameToUpload = FileNameToUpload.Replace(".bak", "");
                    File.Move(FileNameToUpload+".zip", FileNameToUpload.Replace(".bak", ".zip"));

                    if (cbxFTP.Checked)
                    {
                        ////upload to ftp
                        if (File.Exists(FileNameToUpload))
                        {

                            if (new FtpUpload().FTPUploadFile("ftp://" + this.txtFtpServer.Text + "/YEDEKLER/"+firmaad.Text+"/"+firmaad.Text +DateTime.Now.ToString()+ item.Name + "", "/"
                                + item.Name + Convert.ToString(DateTime.Now).Replace(':', '-').Replace('/', '-')
                                + ".zip", FileNameToUpload + ".zip", new NetworkCredential(this.txtFtpUserName.Text, this.txtFtpPasswd.Text)))
                            {
                                // report your progres
                                worker.ReportProgress(qtyOfDb = qtyOfDb - 1);

                                //delete .bak file we have .zip
                                File.Delete(FileNameToUpload);
                            }

                        }
                        else
                        {
                            // report your progres
                            worker.ReportProgress(0);
                        }
                    }
                    else
                    {

                    }

                }

                e.Result = "Backup Task Completed!";

           }
           catch (Exception ex)
           {
               ErrorInBackup = true;
               throw ex;
           }
           finally
           {
               this.timer2.Enabled = true;
           }
        }

        private void BegingCompression(string fileName)
        {
            var bytes = File.ReadAllBytes(fileName);
            using (FileStream fs = new FileStream(fileName+".zip", FileMode.CreateNew))
            using (GZipStream zipStream = new GZipStream(fs, CompressionMode.Compress, false))
            {
                zipStream.Write(bytes, 0, bytes.Length);
            }
        }

        private void bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            WriteLog("Backup has been completed successfuly of '" + e.ProgressPercentage.ToString() + "'DB. Total DB's to been backed up are '" + cbxDbName.CheckedItems.Count + "'.");
            txtOut.AppendText("Backup has been completed successfuly of '" + e.ProgressPercentage.ToString() + "'DB. Total DB's to been backed up are '" + cbxDbName.CheckedItems.Count + "'. at '" + DateTime.Now + "' \r\n");
        }

        private void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            WriteLog(e.Result.ToString()+"\n\n");
            txtOut.AppendText("" + e.Result.ToString() + " at '" + DateTime.Now + "' \r\n\n");
            this.timer2.Enabled = true;
            ErrorInBackup = false;
        }

        private static void WriteLog(string str, string filename="Log.txt")
        {
            File.AppendAllText(filename, DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + " - " + str + Environment.NewLine);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.timer1.Enabled)
            {
                WriteLog("Auto Backup Disabled at " + DateTime.Now + "\n\n");
                txtOut.AppendText("Auto Backup Disabled at " + DateTime.Now + "\n\n");

                this.timer1.Enabled = false;
                this.txtMinutes.Enabled = true;
            }
            else
            {
                if (Convert.ToInt32(this.txtMinutes.Text)>0)
                {
                    WriteLog("Auto Backup Enabled at " + DateTime.Now + "\n\n");
                    txtOut.AppendText("Auto Backup Enabled at " + DateTime.Now + "\n\n");

                    timer1.Interval = Convert.ToInt32(this.txtMinutes.Text) * 60*1000;
                    this.timer1.Enabled = true;
                    this.txtMinutes.Enabled = false;
                }

                
            }
            
        }

        private Obj AssignData()
        {
            Obj obj = new Obj();

            obj.ServerName = this.txtDbServer.Text;
            obj.SqlID = this.txtSqlID.Text;
            obj.SqlPasswd = this.txtSqlPasswd.Text;
            obj.RemoteDir = this.txtRemoteDir.Text;

            obj.FtpChk = this.cbxFTP.Checked;

            obj.ftpServerURI = this.txtFtpServer.Text;
            obj.ftpUserID = this.txtFtpUserName.Text;
            obj.ftpPassword = this.txtFtpPasswd.Text;

            obj.ftpPort = this.txtFtpPort.Text;

            return obj;
        }

        private Obj AssignEncData()
        {
            Obj obj = new Obj();

            obj.ServerName = this.txtDbServer.Text;
            obj.SqlID = Encrypt(this.txtSqlID.Text);
            obj.SqlPasswd = Encrypt(this.txtSqlPasswd.Text);
            obj.RemoteDir = Encrypt(this.txtRemoteDir.Text);

            obj.FtpChk = this.cbxFTP.Checked;

            obj.ftpServerURI = Encrypt(this.txtFtpServer.Text);
            obj.ftpUserID = Encrypt(this.txtFtpUserName.Text);
            obj.ftpPassword = Encrypt(this.txtFtpPasswd.Text);

            obj.ftpPort = Encrypt(this.txtFtpPort.Text);

            return obj;
        }


        //private void btnStep2_Click(object sender, EventArgs e)
        //{
        //    //this.cbxDbName.Items.Clear();

        //    if (ChkValidation())
        //    {
                

        //    }
        //}

        private void btnSqlAuth_Click(object sender, EventArgs e)
        {
            if (ChkValidation())
            {
                string chkDB = new DAL().dbchk(AssignData());

                if (chkDB == "ok")
                {
                    ////save profile
                    //sql data only
                    ////
                    WriteLog("DB is authanticated.\n");

                    txtOut.AppendText("Auth of SQL Server Successfuly! " + DateTime.Now + " \r\n");

                    gBoxDoIt.Enabled = true;

                    ////LOAD DROPDOWN WITH DBS.
                    DbsList = new BLL().GetDbNames(AssignData());
                    ////
                    this.cbxDbName.Items.Clear();
                    ////
                    for (int i = 0; i < DbsList.Length; i++)
                    {
                        CCBoxItem item = new CCBoxItem(DbsList[i], i);
                        cbxDbName.Items.Add(item);
                    }

                    // If more then 5 items, add a scroll bar to the dropdown.
                    cbxDbName.MaxDropDownItems = 5;

                    // Make the "Name" property the one to display, rather than the ToString() representation.
                    cbxDbName.DisplayMember = "name";
                    cbxDbName.ValueSeparator = ",";

                    // Check the first 2 items.
                    //cbxDbName.SetItemChecked(0, true);
                    //cbxDbName.SetItemChecked(1, true);

                    //ccb.SetItemCheckState(1, CheckState.Indeterminate);

                    this.cbxDbName.Focus();
                    MessageBox.Show("plz select DB that you want to get backup of");
                                        
                }
                else
                {
                    WriteLog(chkDB + "\n");

                    txtOut.AppendText(chkDB + ". " + DateTime.Now + " \r\n");

                    this.cbxDbName.Items.Clear();

                    gBoxDoIt.Enabled = false;
                }
            }
        }


        private void cbxFTP_CheckedChanged(object sender, EventArgs e)
        {
            if (this.cbxFTP.Checked)
            {
                this.GBoxFtp.Enabled = true;
                WriteLog("FTP Enabled.\n");
                txtOut.AppendText("FTP Enabled. " + DateTime.Now + " \r\n");
            }
            else
            {
                this.GBoxFtp.Enabled = false;
                WriteLog("FTP Disabled.\n");
                txtOut.AppendText("FTP Disabled. " + DateTime.Now + " \r\n");
            }
        }

        private void btnFtpAuth_Click(object sender, EventArgs e)
        {
            if (chkValidFTP())
            {
                string ftpMsg=new DAL().chkFtpAuth(AssignData());

                if (ftpMsg=="ok")
                {
                    WriteLog("FTP Auth success.\n");
                    txtOut.AppendText("FTP Auth success. "+DateTime.Now+" \r\n");
                }
                else
                {
                    WriteLog(""+ftpMsg+" \n");
                    txtOut.AppendText(ftpMsg+". " + DateTime.Now + " \r\n");
                }
                
            }
        }

        private void txtFtpPort_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboProfile_SelectedIndexChanged(object sender, EventArgs e)
        {

            bool flag = base.ActiveControl == null;
            bool flag11 = !flag;
            if (flag11)
            {
                bool flag2 = base.ActiveControl.Name != this.cboProfile.Name;
                bool flag12 = !flag2;
                if (flag12)
                {
                    this.AssignToCtrl();
                    this.BtnSaveProfile.Text = "Update Profile";
                    this.btnSqlAuth_Click(sender, e);
                    string[] lines = File.ReadAllLines(this.dosyayolu);
                    bool flag3 = lines.Length != 0;
                    bool flag13 = flag3;
                    if (flag13)
                    {
                        string @checked = lines[0];
                        bool flag4 = @checked == "1";
                        bool flag14 = flag4;
                        if (flag14)
                        {
                            this.checkBox1.Checked = true;
                        }
                        else
                        {
                            this.checkBox1.Checked = false;
                        }
                        string checked2 = lines[1];
                        bool flag5 = checked2 == "1";
                        bool flag15 = flag5;
                        if (flag15)
                        {
                            this.checkBox2.Checked = true;
                        }
                        else
                        {
                            this.checkBox2.Checked = false;
                        }
                        string checked3 = lines[2];
                        bool flag6 = checked3 == "1";
                        bool flag16 = flag6;
                        if (flag16)
                        {
                            this.checkBox3.Checked = true;
                        }
                        else
                        {
                            this.checkBox3.Checked = false;
                        }
                        string checked4 = lines[3];
                        bool flag7 = checked4 == "1";
                        bool flag17 = flag7;
                        if (flag17)
                        {
                            this.checkBox4.Checked = true;
                        }
                        else
                        {
                            this.checkBox4.Checked = false;
                        }
                        string checked5 = lines[4];
                        bool flag8 = checked5 == "1";
                        bool flag18 = flag8;
                        if (flag18)
                        {
                            this.checkBox5.Checked = true;
                        }
                        else
                        {
                            this.checkBox5.Checked = false;
                        }
                        string checked6 = lines[5];
                        bool flag9 = checked6 == "1";
                        bool flag19 = flag9;
                        if (flag19)
                        {
                            this.checkBox6.Checked = true;
                        }
                        else
                        {
                            this.checkBox6.Checked = false;
                        }
                        string checked7 = lines[6];
                        bool flag10 = checked7 == "1";
                        bool flag20 = flag10;
                        if (flag20)
                        {
                            this.checkBox7.Checked = true;
                        }
                        else
                        {
                            this.checkBox7.Checked = false;
                        }
                        this.saattxt.Text = lines[7];
                    }
                }
            }
        }

        private void AssignToCtrl()
        {
            this.txtDbServer.Text = dv[Convert.ToInt32(cboProfile.SelectedIndex)]["SqlServer"].ToString();
            this.txtSqlID.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["SqlUser"].ToString());
            this.txtSqlPasswd.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["SqlPassword"].ToString());
            this.txtRemoteDir.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["RemoteDIR"].ToString());

            if (dv[Convert.ToInt32(cboProfile.SelectedIndex)]["FtpChk"].ToString() == "1")
            {
                this.cbxFTP.Checked = true;
            }
            else
            {
                this.cbxFTP.Checked = false;
            }

            this.txtFtpServer.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["FtpServer"].ToString());
            this.txtFtpPort.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["FtpPort"].ToString());
            this.txtFtpUserName.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["FtpUser"].ToString());
            this.txtFtpPasswd.Text = Decrypt(dv[Convert.ToInt32(cboProfile.SelectedIndex)]["FtpPassword"].ToString());
        }

        public static DataView SelectAll()
        {
            ds.Clear();
            ds.ReadXml(Application.StartupPath + "\\DATA\\ProfileA.xml", XmlReadMode.ReadSchema);
            dv = ds.Tables[0].DefaultView;
            return dv;
        }

        public static void Delete(string categoryID)
        {

            dv.RowFilter = "SrNo='" + categoryID + "'";

            dv.Sort = "SrNo";

            dv.Delete(0);

            dv.RowFilter = "";

            save();

        }

        public static void save()
        {

            ds.WriteXml(Application.StartupPath + "\\DATA\\ProfileA.xml", XmlWriteMode.WriteSchema);

        }

        private void BtnDeleteProfile_Click(object sender, EventArgs e)
        {
            Delete(this.cboProfile.SelectedValue.ToString());
            this.cboProfile.Focus();

            if (cboProfile.SelectedIndex>=0)
            {
                cboProfile.SelectedIndex = 0;
            }
            
        }

        private void BtnNewProfile_Click(object sender, EventArgs e)
        {
            ClearFields();
            this.BtnSaveProfile.Text = "Save Profile";
            this.cbxDbName.Items.Clear();
        }

        private void ClearFields()
        {
            this.txtDbServer.Text = string.Empty;
            this.txtSqlID.Text = string.Empty;
            this.txtSqlPasswd.Text = string.Empty;
            this.txtRemoteDir.Text = string.Empty;
            
            this.cbxFTP.Checked = true;

            this.txtFtpServer.Text = string.Empty;
            this.txtFtpPort.Text = string.Empty;
            this.txtFtpUserName.Text = string.Empty;
            this.txtFtpPasswd.Text = string.Empty;

            groupBox1.Enabled = true;
            this.txtDbServer.Focus();
        }

        //add new
        public static void Insert(Obj obj, Int32 srNo)//string categoryID, string CategoryName
        {

            DataRow dr = dv.Table.NewRow();

            dr["SrNo"] = srNo;
            dr["SqlServer"] = obj.ServerName;
            dr["SqlUser"] = Encrypt(obj.SqlID);
            dr["SqlPassword"] = Encrypt(obj.SqlPasswd);
            dr["RemoteDIR"] = Encrypt(obj.RemoteDir);

            if (obj.FtpChk)
            {
                dr["FtpChk"] = "1";
            }
            else
            {
                dr["FtpChk"] = "0";
            }

             
            dr["FtpServer"] = Encrypt(obj.ftpServerURI);
            dr["FtpPort"] = Encrypt(obj.ftpPort);
            dr["FtpUser"] = Encrypt(obj.ftpUserID);
            dr["FtpPassword"] = Encrypt(obj.ftpPassword);

            dv.Table.Rows.Add(dr);

            save();

        }

        private void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            if (BtnSaveProfile.Text == "Save Profile")
            {
                if (ChkValidation())
                {
                    if (this.cbxFTP.Checked)
                    {
                        if (chkValidFTP())
                        {
                            ///get max from sr of profiles
                            DataTable firstTable = ds.Tables[0];

                            int minAccountLevel = int.MaxValue;
                            int maxAccountLevel = int.MinValue;
                            foreach (DataRow dr in firstTable.Rows)
                            {
                                int accountLevel = dr.Field<int>("SrNo");
                                minAccountLevel = Math.Min(minAccountLevel, accountLevel);
                                maxAccountLevel = Math.Max(maxAccountLevel, accountLevel);
                            }
                            ///get max from sr of profiles

                            //1 for first entry
                            if (maxAccountLevel < 0)
                            {
                                maxAccountLevel = 0;
                            }

                            ///insert entry.
                            Insert(AssignData(), maxAccountLevel + 1);
                            this.BtnSaveProfile.Text = "Save Profile";

                            ///auth check
                            btnSqlAuth_Click(sender, e);
                            btnFtpAuth_Click(sender, e);

                        }

                    }
                    else
                    {
                        ///get max from sr of profiles
                        DataTable firstTable = ds.Tables[0];

                        int minAccountLevel = int.MaxValue;
                        int maxAccountLevel = int.MinValue;
                        foreach (DataRow dr in firstTable.Rows)
                        {
                            int accountLevel = dr.Field<int>("SrNo");
                            minAccountLevel = Math.Min(minAccountLevel, accountLevel);
                            maxAccountLevel = Math.Max(maxAccountLevel, accountLevel);
                        }
                        ///get max from sr of profiles
                        ///insert entry.

                        if (maxAccountLevel<0)
                        {
                            maxAccountLevel = 0;
                        }

                        Insert(AssignData(), maxAccountLevel + 1);
                        this.BtnSaveProfile.Text = "Save Profile";

                        ///auth check
                        btnSqlAuth_Click(sender, e);
                    }

                }

            }
            else//update
            {
                if (ChkValidation())
                {
                    if (this.cbxFTP.Checked)
                    {
                        if (chkValidFTP())
                        {
                            Update(AssignEncData(), this.cboProfile.SelectedValue.ToString());
                            this.BtnSaveProfile.Text = "Save Profile";

                            ///auth check
                            btnSqlAuth_Click(sender, e);
                            btnFtpAuth_Click(sender, e);
                        }

                    }
                    else
                    {
                        Update(AssignEncData(), this.cboProfile.SelectedValue.ToString());
                        this.BtnSaveProfile.Text = "Save Profile";

                        ///auth check
                        btnSqlAuth_Click(sender, e);
                    }

                }
            }
            
        }

        public static void Update(Obj obj, string srNo)
        {

            DataRow dr = Select(srNo);

            dr["SrNo"] = srNo;
            dr["SqlServer"] = obj.ServerName;
            dr["SqlUser"] = obj.SqlID;
            dr["SqlPassword"] = obj.SqlPasswd;
            dr["RemoteDIR"] = obj.RemoteDir;

            if (obj.FtpChk)
            {
                dr["FtpChk"] = "1";
            }
            else
            {
                dr["FtpChk"] = "0";
            }
            
             
            dr["FtpServer"] = obj.ftpServerURI;
            dr["FtpPort"] = obj.ftpPort;
            dr["FtpUser"] = obj.ftpUserID;
            dr["FtpPassword"] = obj.ftpPassword;

            save();

        }

        //Search any data in dataview with specific primary key
        public static DataRow Select(string SrNo)
        {

            dv.RowFilter = "SrNo='" + SrNo + "'";

            dv.Sort = "SrNo";

            DataRow dr = null;

            if (dv.Count > 0)
            {
                dr = dv[0].Row;

            }

            dv.RowFilter = "";

            return dr;

        }

        public static string Encrypt(string input)
        {
            string sampleText = string.Empty;

            sampleText = EncDec.Encryption.Encrypt(input);

            sampleText = sampleText.Replace("+", "*1*2*");

            return (sampleText);
        }

        public static string Decrypt(string input)
        {
            string encryptedText = input;

            encryptedText = encryptedText.Replace("*1*2*", "+");

            return (EncDec.Encryption.Decrypt(encryptedText));
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;  
        }

        private void FrmMain_Resize(object sender, EventArgs e)
        {
            //if the form is minimized  
            //hide it from the task bar  
            //and show the system tray icon (represented by the NotifyIcon control)  
            if (this.WindowState == FormWindowState.Minimized)
            {
                Hide();
                notifyIcon1.Visible = true;
            }

            notifyIcon1.ShowBalloonTip(1000);
        }

        private void txtMinutes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMinutes_Leave(object sender, EventArgs e)
        {
            if (this.txtMinutes.Text=="")
            {
                this.txtMinutes.Text = "0";
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Kiþisel_Yedek a = new Kiþisel_Yedek();
            a.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool @checked = this.dosyayedek.Checked;
            bool flag = @checked;
            if (flag)
            {
                this.groupBox3.Visible = true;
            }
            else
            {
                this.groupBox3.Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyayol = new OpenFileDialog();
            dosyayol.Filter = " All files (*.*)|*.*";
            dosyayol.ShowDialog();
            string dosyayolu = dosyayol.FileName;
           // string degis = dosyayolu.Replace("\\", FrmMain.slas);
            this.checkedListBox1.Items.Add(dosyayolu);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (timer2.Enabled == false)
            {
                FrmMain.WriteLog("Auto Backup enabled at " + DateTime.Now + "\n\n", "Log.txt");
                this.txtOut.AppendText("Auto Backup enabled at " + DateTime.Now + "\n\n");
                timer2.Enabled = true;

            }
            else
            {
                FrmMain.WriteLog("Auto Backup Disabled at " + DateTime.Now + "\n\n", "Log.txt");
                this.txtOut.AppendText("Auto Backup Disabled at " + DateTime.Now + "\n\n");
                timer2.Enabled = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string BaglantiAdresi = string.Concat(new string[]
            {
                "Server=",
                this.txtDbServer.Text,
                ";Database=master",
                ";User Id=",
                this.txtSqlID.Text,
                ";Password=",
                this.txtSqlPasswd.Text,
                ";"
            });
            SqlConnection Baglanti = new SqlConnection(BaglantiAdresi);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Baglanti;
            Baglanti.Open();
            cmd.CommandText = "CREATE TABLE L_01_Backup( SID int IDENTITY(1,1) PRIMARY KEY, Pazar bit, Pazartesi bit , Salý bit, Çarþamba bit, Perþembe bit, Cuma  bit, Cumartesi bit, Saat varchar(100) )";
            cmd.ExecuteNonQuery();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult Silelim = MessageBox.Show("Silmek istiyormusunuz ?", "Uyarý", MessageBoxButtons.YesNo);
            bool flag = Silelim == DialogResult.Yes;
            bool flag2 = flag;
            bool flag5 = flag2;
            if (flag5)
            {
                string KartKodu = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                string BaglantiAdresi = string.Concat(new string[]
                {
                    "Server=",
                    this.txtDbServer.Text,
                    ";Database=master",
                    ";User Id=",
                    this.txtSqlID.Text,
                    ";Password=",
                    this.txtSqlPasswd.Text,
                    ";"
                });
                SqlConnection Baglanti = new SqlConnection(BaglantiAdresi);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = Baglanti;
                Baglanti.Open();
                string silsorgu = "DELETE from L_01_Backup Where SID='" + KartKodu + "'";
                cmd.CommandText = silsorgu;
                cmd.ExecuteNonQuery();
                Baglanti.Close();
                MessageBox.Show("Kart Silindi.");
                this.Grid_Doldur();
            }
            bool flag3 = Silelim == DialogResult.No;
            bool flag4 = flag3;
            bool flag6 = flag4;
            if (flag6)
            {
                MessageBox.Show("Ýþlem Ýptal Edildi");
            }
        }
        private string dosyayolu = "ayarlar.dll";
        private void button2_Click(object sender, EventArgs e)
        {
            bool flag = !File.Exists(this.dosyayolu);
            bool flag9 = flag;
            if (flag9)
            {
                File.Create(this.dosyayolu);
            }
            string bilgi = string.Concat(new string[]
            {
                this.checkBox1.Checked ? "1" : "0",
                "\n",
                this.checkBox2.Checked ? "1" : "0",
                "\n",
                this.checkBox3.Checked ? "1" : "0",
                "\n",
                this.checkBox4.Checked ? "1" : "0",
                "\n",
                this.checkBox5.Checked ? "1" : "0",
                "\n",
                this.checkBox6.Checked ? "1" : "0",
                "\n",
                this.checkBox7.Checked ? "1" : "0",
                "\n",
                this.saattxt.Text,
                "\n"
            });
            File.WriteAllText(this.dosyayolu, bilgi);
            Posta.Default.Rapor_Saati = this.saattxt.Text;
            bool @checked = this.checkBox1.Checked;
            bool flag2 = @checked;
            bool flag10 = flag2;
            if (flag10)
            {
                Posta.Default.Pazar = 1;
            }
            else
            {
                Posta.Default.Pazar = 0;
            }
            bool checked2 = this.checkBox2.Checked;
            bool flag3 = checked2;
            bool flag11 = flag3;
            if (flag11)
            {
                Posta.Default.Pazartesi = 1;
            }
            else
            {
                Posta.Default.Pazartesi = 0;
            }
            bool checked3 = this.checkBox3.Checked;
            bool flag4 = checked3;
            bool flag12 = flag4;
            if (flag12)
            {
                Posta.Default.Sali = 1;
            }
            else
            {
                Posta.Default.Sali = 0;
            }
            bool checked4 = this.checkBox4.Checked;
            bool flag5 = checked4;
            bool flag13 = flag5;
            if (flag13)
            {
                Posta.Default.Çarþamba = 1;
            }
            else
            {
                Posta.Default.Çarþamba = 0;
            }
            bool checked5 = this.checkBox5.Checked;
            bool flag6 = checked5;
            bool flag14 = flag6;
            if (flag14)
            {
                Posta.Default.Perþembe = 1;
            }
            else
            {
                Posta.Default.Perþembe = 0;
            }
            bool checked6 = this.checkBox6.Checked;
            bool flag7 = checked6;
            bool flag15 = flag7;
            if (flag15)
            {
                Posta.Default.Cuma = 1;
            }
            else
            {
                Posta.Default.Cuma = 0;
            }
            bool checked7 = this.checkBox7.Checked;
            bool flag8 = checked7;
            bool flag16 = flag8;
            if (flag16)
            {
                Posta.Default.Cumartesi = 1;
            }
            else
            {
                Posta.Default.Cumartesi = 0;
            }
            Posta.Default.Save();
            MessageBox.Show("Zaman Ayarlarý Kaydedildi");
            string BaglantiAdresi = string.Concat(new string[]
            {
                "Server=",
                this.txtDbServer.Text,
                ";Database=master",
                ";User Id=",
                this.txtSqlID.Text,
                ";Password=",
                this.txtSqlPasswd.Text,
                ";"
            });
            SqlConnection Baglanti = new SqlConnection(BaglantiAdresi);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Baglanti;
            Baglanti.Open();
            string SorguKayit = "INSERT into L_01_Backup(";
            SorguKayit += "[Pazar],[Pazartesi],[Salý],[Çarþamba],[Perþembe],[Cuma],[Cumartesi],[Saat]) Values(";
            SorguKayit = string.Concat(new string[]
            {
                SorguKayit,
                "'",
                this.checkBox1.Checked ? "1" : "0",
                "','",
                this.checkBox2.Checked ? "1" : "0",
                "','",
                this.checkBox3.Checked ? "1" : "0",
                "','",
                this.checkBox4.Checked ? "1" : "0",
                "','",
                this.checkBox5.Checked ? "1" : "0",
                "','",
                this.checkBox6.Checked ? "1" : "0",
                "','",
                this.checkBox7.Checked ? "1" : "0",
                "','",
                this.saattxt.Text,
                "')"
            });
            cmd.CommandText = SorguKayit;
            cmd.ExecuteNonQuery();
            MessageBox.Show("Rapor Kayýt Edildi!", "Rapor 5", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            this.Grid_Doldur();
        }
        public void Grid_Doldur()
        {
            string BaglantiAdresi = string.Concat(new string[]
            {
                "Server=",
                this.txtDbServer.Text,
                ";Database=master",
                ";User Id=",
                this.txtSqlID.Text,
                ";Password=",
                this.txtSqlPasswd.Text,
                ";"
            });
            SqlConnection Baglanti = new SqlConnection(BaglantiAdresi);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Baglanti;
            Baglanti.Open();
            DataTable Hareket = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT [SID],[Pazar],[Pazartesi],[Salý],[Çarþamba],[Perþembe],[Cuma],[Cumartesi],[Saat] From L_01_Backup", Baglanti);
            da.Fill(Hareket);
            this.dataGridView1.DataSource = Hareket;
            this.dataGridView1.Refresh();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Grid_Doldur();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            string BaglantiAdresi = string.Concat(new string[]
                {
                    "Server=",
                    this.txtDbServer.Text,
                    ";Database=master",
                    ";User Id=",
                    this.txtSqlID.Text,
                    ";Password=",
                    this.txtSqlPasswd.Text,
                    ";"
                });
            SqlConnection Baglanti = new SqlConnection(BaglantiAdresi);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Baglanti;
            string[] days = new string[]
                { "Pazar","Pazartesi","Salý","Çarþamba","Perþembe","Cuma","Cumartesi"};
            var day = days[(int)DateTime.Now.DayOfWeek];
            var time = DateTime.Now.Hour + ":" + DateTime.Now.Minute;
            cmd.CommandText = "SELECT * FROM L_01_Backup  WHERE Saat = '" + time + "' AND " + day + " = 1";

            DataTable Hareket = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(Hareket);

            if (Hareket.Rows.Count >0)
            {
                try
                {
                    bool flag = this.ChkValidation();
                    bool flag3 = flag;
                    if (flag3)
                    {
                        FrmMain.WriteLog("Ok its time to Backup. Trying to Backup.", "Log.txt");
                        this.txtOut.AppendText("Ok its time to Backup. Trying to Backup. at '" + DateTime.Now + "'\r\n");
                        bool flag2 = !this.bw.IsBusy;
                        bool flag4 = flag2;
                        if (flag4)
                        {
                            this.timer2.Enabled = false;
                            this.bw.RunWorkerAsync();
                            System.Threading.Thread.Sleep(10000);
                            this.kisiseldosyaup();
                        }
                        else
                        {
                            FrmMain.WriteLog("Backup is Already busy.", "Log.txt");
                            this.txtOut.AppendText("Backup is Already busy. \r\n");
                        }
                    }
                }
                catch (Exception ex)
                {
                    this.ErrorInBackup = true;
                    this.timer2.Enabled = true;
                    FrmMain.WriteLog("ERROR IN BACKUP.", "Log.txt");
                    this.txtOut.AppendText(string.Concat(new object[]
                    {
                    "ERROR IN BACKUP '",
                    DateTime.Now,
                    "' \r\n ",
                    ex.Message,
                    " \r\n\n"
                    }));
                }




            }
            
                   
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                bool flag = this.ChkValidation();
                bool flag3 = flag;
                if (flag3)
                {
                    FrmMain.WriteLog("Ok its time to Backup. Trying to Backup.", "Log.txt");
                    this.txtOut.AppendText("Ok its time to Backup. Trying to Backup. at '" + DateTime.Now + "'\r\n");
                    bool flag2 = !this.bw.IsBusy;
                    bool flag4 = flag2;
                    if (flag4)
                    {
                        this.timer1.Enabled = false;
                        this.bw.RunWorkerAsync();
                    }
                    else
                    {
                        FrmMain.WriteLog("Backup is Already busy.", "Log.txt");
                        this.txtOut.AppendText("Backup is Already busy. \r\n");
                    }
                }
            }
            catch (Exception ex)
            {
                this.ErrorInBackup = true;
                this.timer1.Enabled = true;
                FrmMain.WriteLog("ERROR IN BACKUP.", "Log.txt");
                this.txtOut.AppendText(string.Concat(new object[]
                {
                    "ERROR IN BACKUP '",
                    DateTime.Now,
                    "' \r\n ",
                    ex.Message,
                    " \r\n\n"
                }));
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
            List<string> dosyalar = new List<string>();
            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                dosyalar.Add(checkedListBox1.CheckedItems[i].ToString());
                Console.WriteLine(dosyalar[i].ToString());
                FileInfo fileInf = new FileInfo(dosyalar[i]);
                FtpWebRequest reqFTP;
                
                string uri = "ftp://" + this.txtFtpServer.Text + "/" + "YEDEKLER/" + firmaad.Text+"/"+"Kiþisel Yedek"+"/" + fileInf.Name;
                

                // Create FtpWebRequest object from the Uri provided
                reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + this.txtFtpServer.Text + "/"+"YEDEKLER/"+firmaad.Text+ "/" + "Kiþisel Yedek" + "/" + fileInf.Name));

                // Provide the WebPermission Credintials
                reqFTP.Credentials = new NetworkCredential(this.txtFtpUserName.Text, this.txtFtpPasswd.Text);

                // By default KeepAlive is true, where the control connection is not closed
                // after a command is executed.
                reqFTP.KeepAlive = false;

                // Specify the command to be executed.
                reqFTP.Method = WebRequestMethods.Ftp.UploadFile;

                // Specify the data transfer type.
                reqFTP.UseBinary = true;

                // Notify the server about the size of the uploaded file
                reqFTP.ContentLength = fileInf.Length;

                // The buffer size is set to 2kb
                FileStream fs = File.OpenRead(dosyalar[i]);
               
                byte[] buff = new byte[fs.Length];
                int contentLen;

                // Opens a file stream (System.IO.FileStream) to read the file to be uploaded
               

                try
                {
                    // Stream to which the file to be upload is written
                    Stream strm = reqFTP.GetRequestStream();

                    // Read from the file stream 2kb at a time
                    contentLen = fs.Read(buff, 0, buff.Length);

                    // Till Stream content ends
                    while (contentLen != 0)
                    {
                        // Write Content from the file stream to the FTP Upload Stream
                        strm.Write(buff, 0, contentLen);
                        contentLen = fs.Read(buff, 0, buff.Length);
                    }

                    // Close the file stream and the Request Stream
                    strm.Close();
                    fs.Close();
                }
                catch (WebException ex)
                {
                    String status = ((FtpWebResponse)ex.Response).StatusDescription;

                    Console.WriteLine("Error in FTPUploadFile - " + status);

                }






                //UploadFileToFTP(dosyalar[i].ToString());
               

            }

            
        }
        public void kisiseldosyaup()
        {
            List<string> dosyalar = new List<string>();
            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                dosyalar.Add(checkedListBox1.CheckedItems[i].ToString());
                Console.WriteLine(dosyalar[i].ToString());
                FileInfo fileInf = new FileInfo(dosyalar[i]);
                FtpWebRequest reqFTP;

                string uri = "ftp://" + this.txtFtpServer.Text + "/" + "YEDEKLER/" + firmaad.Text + "/" + fileInf.Name;


                // Create FtpWebRequest object from the Uri provided
                reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + this.txtFtpServer.Text + "/" + "YEDEKLER/" + firmaad.Text +"/" + fileInf.Name));

                // Provide the WebPermission Credintials
                reqFTP.Credentials = new NetworkCredential(this.txtFtpUserName.Text, this.txtFtpPasswd.Text);

                // By default KeepAlive is true, where the control connection is not closed
                // after a command is executed.
                reqFTP.KeepAlive = false;

                // Specify the command to be executed.
                reqFTP.Method = WebRequestMethods.Ftp.UploadFile;

                // Specify the data transfer type.
                reqFTP.UseBinary = true;

                // Notify the server about the size of the uploaded file
                reqFTP.ContentLength = fileInf.Length;

                // The buffer size is set to 2kb
                FileStream fs = File.OpenRead(dosyalar[i]);

                byte[] buff = new byte[fs.Length];
                int contentLen;

                // Opens a file stream (System.IO.FileStream) to read the file to be uploaded


                try
                {
                    // Stream to which the file to be upload is written
                    Stream strm = reqFTP.GetRequestStream();

                    // Read from the file stream 2kb at a time
                    contentLen = fs.Read(buff, 0, buff.Length);

                    // Till Stream content ends
                    while (contentLen != 0)
                    {
                        // Write Content from the file stream to the FTP Upload Stream
                        strm.Write(buff, 0, contentLen);
                        contentLen = fs.Read(buff, 0, buff.Length);
                    }

                    // Close the file stream and the Request Stream
                    strm.Close();
                    fs.Close();
                }
                catch (WebException ex)
                {
                    String status = ((FtpWebResponse)ex.Response).StatusDescription;

                    Console.WriteLine("Error in FTPUploadFile - " + status);

                }






                //UploadFileToFTP(dosyalar[i].ToString());
                System.Threading.Thread.Sleep(1000);

            }

        }
        public void UploadFileToFTP(string source)
        {
            String sourcefilepath = source;
            String ftpurl = "ftp://" + this.txtFtpServer.Text+ "/YEDEKLER/" +firmaad.Text  + "/K/" ;
            String ftpusername = this.txtFtpUserName.Text; // e.g. username
            String ftppassword = this.txtFtpPasswd.Text;
            try
            {
                string filename = Path.GetFileName(source);
                string ftpfullpath = ftpurl;
                 
 
               
                FtpWebRequest ftp = (FtpWebRequest)FtpWebRequest.Create(ftpfullpath);
                ftp.Credentials = new NetworkCredential(ftpusername, ftppassword);

                ftp.KeepAlive = true;
                ftp.UseBinary = true;
                ftp.Method = WebRequestMethods.Ftp.UploadFile;

                FileStream fs = File.OpenRead(source);
                byte[] buffer = new byte[fs.Length];
                fs.Read(buffer, 0, buffer.Length);
               

                Stream ftpstream = ftp.GetRequestStream();
                ftpstream.Write(buffer, 0, buffer.Length);
                ftpstream.Close();
                fs.Close();
            }
            catch (WebException e)
            {
                String status = ((FtpWebResponse)e.Response).StatusDescription;

                Console.WriteLine("Error in FTPUploadFile - " + status);
            }
        }

        private static bool FTPMakeDir(Uri serverUri, NetworkCredential Cred)
        {
            bool retVal = false;
            FtpWebResponse response = null;
            try
            {
                string[] ar = serverUri.ToString().Split('/');
                string makeDirUri = ar[0] + "//" + ar[2] + "/";
                for (int i = 3; i < ar.GetUpperBound(0); i++)
                {
                    makeDirUri += ar[i] + "/";
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(new Uri(makeDirUri));
                    request.KeepAlive = true;
                    request.Method = WebRequestMethods.Ftp.MakeDirectory;
                    request.Credentials = Cred;

                    try
                    {
                        response = (FtpWebResponse)request.GetResponse();
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message != "The remote server returned an error: (550) File unavailable (e.g., file not found, no access).")
                        {
                            retVal = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in FTPMakeDir - " + ex.Message);

                retVal = false;
                if (response != null)
                {
                    response.Close();
                }
            }
            return retVal;
        }
        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int sayý = checkedListBox1.CheckedItems.Count;

                for (int i = 0; i < sayý + 1; i++)
                {
                    checkedListBox1.SetItemChecked(sayý, true);

                }

            }
            catch {
                MessageBox.Show("Lütfen listeye ekleme yapýn");
            }
            
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                checkedListBox1.Items.Remove(checkedListBox1.SelectedItem.ToString());
            }
            catch
            {
                MessageBox.Show("Listeden eleman seçin yada listede silinecek eleman yok");

            }
        }

        private void label15_Click(object sender, EventArgs e)
        {
            
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            
            DateTime a = Convert.ToDateTime(liszam);
            if (a <= DateTime.Now)
            {

                Application.Exit();
            }
        }
    }
}