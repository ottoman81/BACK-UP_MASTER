namespace BackupSQLServer {
    partial class FrmMain {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && ( components != null )) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.txtOut = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.txtBackupPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnBrows = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.txtDbServer = new System.Windows.Forms.TextBox();
            this.txtRemoteDir = new System.Windows.Forms.TextBox();
            this.txtFtpServer = new System.Windows.Forms.TextBox();
            this.txtFtpPort = new System.Windows.Forms.TextBox();
            this.txtMinutes = new System.Windows.Forms.TextBox();
            this.txtFtpUserName = new System.Windows.Forms.TextBox();
            this.txtFtpPasswd = new System.Windows.Forms.TextBox();
            this.gBoxDoIt = new System.Windows.Forms.GroupBox();
            this.btnAutoBackupDate = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSqlPasswd = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSqlID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSqlAuth = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.GBoxFtp = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.btnFtpAuth = new System.Windows.Forms.Button();
            this.cbxFTP = new System.Windows.Forms.CheckBox();
            this.cboProfile = new System.Windows.Forms.ComboBox();
            this.BtnDeleteProfile = new System.Windows.Forms.Button();
            this.BtnNewProfile = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.firmaad = new System.Windows.Forms.TextBox();
            this.dosyayedek = new System.Windows.Forms.CheckBox();
            this.BtnSaveProfile = new System.Windows.Forms.Button();
#pragma warning disable CS0618 // Type or member is obsolete
            this.checkedListBoxArray1 = new Microsoft.VisualBasic.Compatibility.VB6.CheckedListBoxArray(this.components);
#pragma warning restore CS0618 // Type or member is obsolete
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button9 = new System.Windows.Forms.Button();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.saattxt = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.button3 = new System.Windows.Forms.Button();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.button2 = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.cbxDbName = new BackupSQLServer.CheckedComboBox();
            this.gBoxDoIt.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.GBoxFtp.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkedListBoxArray1)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtOut
            // 
            this.txtOut.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtOut.ForeColor = System.Drawing.SystemColors.Window;
            this.txtOut.Location = new System.Drawing.Point(7, 624);
            this.txtOut.Margin = new System.Windows.Forms.Padding(4);
            this.txtOut.Multiline = true;
            this.txtOut.Name = "txtOut";
            this.txtOut.ReadOnly = true;
            this.txtOut.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOut.Size = new System.Drawing.Size(536, 378);
            this.txtOut.TabIndex = 9;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(5, 26);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(144, 17);
            this.label17.TabIndex = 0;
            this.label17.Text = "Veri Tabaný Seçimi";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 604);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 17);
            this.label1.TabIndex = 8;
            this.label1.Text = "Bilgi";
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.RootFolder = System.Environment.SpecialFolder.MyComputer;
            this.folderBrowserDialog1.SelectedPath = "D:\\";
            // 
            // txtBackupPath
            // 
            this.txtBackupPath.Enabled = false;
            this.txtBackupPath.Location = new System.Drawing.Point(9, 94);
            this.txtBackupPath.Margin = new System.Windows.Forms.Padding(4);
            this.txtBackupPath.Name = "txtBackupPath";
            this.txtBackupPath.Size = new System.Drawing.Size(301, 22);
            this.txtBackupPath.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 74);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Yedek Dosya Yolu";
            // 
            // btnBrows
            // 
            this.btnBrows.Location = new System.Drawing.Point(320, 90);
            this.btnBrows.Margin = new System.Windows.Forms.Padding(4);
            this.btnBrows.Name = "btnBrows";
            this.btnBrows.Size = new System.Drawing.Size(100, 28);
            this.btnBrows.TabIndex = 4;
            this.btnBrows.Text = "Brows Dir";
            this.btnBrows.UseVisualStyleBackColor = true;
            this.btnBrows.Click += new System.EventHandler(this.btnBrows_Click);
            // 
            // btnBackup
            // 
            this.btnBackup.Location = new System.Drawing.Point(426, 77);
            this.btnBackup.Margin = new System.Windows.Forms.Padding(4);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(91, 47);
            this.btnBackup.TabIndex = 5;
            this.btnBackup.Text = "Yedeði Þimdi Al";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 132);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 17);
            this.label3.TabIndex = 6;
            this.label3.Text = "Kaç Dakikada ?";
            // 
            // txtDbServer
            // 
            this.txtDbServer.Location = new System.Drawing.Point(8, 44);
            this.txtDbServer.Margin = new System.Windows.Forms.Padding(4);
            this.txtDbServer.Name = "txtDbServer";
            this.txtDbServer.Size = new System.Drawing.Size(221, 22);
            this.txtDbServer.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtDbServer, "Server Domain Name Or IP");
            // 
            // txtRemoteDir
            // 
            this.txtRemoteDir.Location = new System.Drawing.Point(8, 98);
            this.txtRemoteDir.Margin = new System.Windows.Forms.Padding(4);
            this.txtRemoteDir.Name = "txtRemoteDir";
            this.txtRemoteDir.Size = new System.Drawing.Size(121, 22);
            this.txtRemoteDir.TabIndex = 7;
            this.txtRemoteDir.Text = "D:\\";
            this.toolTip1.SetToolTip(this.txtRemoteDir, "THIS DIR WILL BE USED TO MAKE BACKUP FILES AT REMOTE SQL SERVER. WATCH OUT SQL WR" +
        "ITE PERMITIONS FOR THE SELECTED PATH OF SERVER.");
            // 
            // txtFtpServer
            // 
            this.txtFtpServer.Location = new System.Drawing.Point(12, 50);
            this.txtFtpServer.Margin = new System.Windows.Forms.Padding(4);
            this.txtFtpServer.Name = "txtFtpServer";
            this.txtFtpServer.Size = new System.Drawing.Size(133, 22);
            this.txtFtpServer.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtFtpServer, "Domain or IP with Port eg: 111.222.333.444:22");
            // 
            // txtFtpPort
            // 
            this.txtFtpPort.Location = new System.Drawing.Point(155, 50);
            this.txtFtpPort.Margin = new System.Windows.Forms.Padding(4);
            this.txtFtpPort.Name = "txtFtpPort";
            this.txtFtpPort.Size = new System.Drawing.Size(64, 22);
            this.txtFtpPort.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtFtpPort, "Domain or IP with Port eg: 111.222.333.444:22");
            this.txtFtpPort.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFtpPort_KeyPress);
            // 
            // txtMinutes
            // 
            this.txtMinutes.Location = new System.Drawing.Point(13, 150);
            this.txtMinutes.Margin = new System.Windows.Forms.Padding(4);
            this.txtMinutes.Name = "txtMinutes";
            this.txtMinutes.Size = new System.Drawing.Size(172, 22);
            this.txtMinutes.TabIndex = 11;
            this.toolTip1.SetToolTip(this.txtMinutes, "Enter Minutes. 0 for nothing");
            this.txtMinutes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMinutes_KeyPress);
            this.txtMinutes.Leave += new System.EventHandler(this.txtMinutes_Leave);
            // 
            // txtFtpUserName
            // 
            this.txtFtpUserName.Location = new System.Drawing.Point(248, 50);
            this.txtFtpUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFtpUserName.Name = "txtFtpUserName";
            this.txtFtpUserName.Size = new System.Drawing.Size(135, 22);
            this.txtFtpUserName.TabIndex = 5;
            // 
            // txtFtpPasswd
            // 
            this.txtFtpPasswd.Location = new System.Drawing.Point(391, 50);
            this.txtFtpPasswd.Margin = new System.Windows.Forms.Padding(4);
            this.txtFtpPasswd.Name = "txtFtpPasswd";
            this.txtFtpPasswd.Size = new System.Drawing.Size(125, 22);
            this.txtFtpPasswd.TabIndex = 7;
            this.txtFtpPasswd.UseSystemPasswordChar = true;
            // 
            // gBoxDoIt
            // 
            this.gBoxDoIt.BackColor = System.Drawing.SystemColors.ControlLight;
            this.gBoxDoIt.Controls.Add(this.txtMinutes);
            this.gBoxDoIt.Controls.Add(this.btnAutoBackupDate);
            this.gBoxDoIt.Controls.Add(this.txtBackupPath);
            this.gBoxDoIt.Controls.Add(this.label3);
            this.gBoxDoIt.Controls.Add(this.cbxDbName);
            this.gBoxDoIt.Controls.Add(this.label17);
            this.gBoxDoIt.Controls.Add(this.btnBackup);
            this.gBoxDoIt.Controls.Add(this.label2);
            this.gBoxDoIt.Controls.Add(this.btnBrows);
            this.gBoxDoIt.Location = new System.Drawing.Point(7, 409);
            this.gBoxDoIt.Margin = new System.Windows.Forms.Padding(4);
            this.gBoxDoIt.Name = "gBoxDoIt";
            this.gBoxDoIt.Padding = new System.Windows.Forms.Padding(4);
            this.gBoxDoIt.Size = new System.Drawing.Size(537, 191);
            this.gBoxDoIt.TabIndex = 7;
            this.gBoxDoIt.TabStop = false;
            this.gBoxDoIt.Text = "Step 2:";
            // 
            // btnAutoBackupDate
            // 
            this.btnAutoBackupDate.Location = new System.Drawing.Point(299, 132);
            this.btnAutoBackupDate.Margin = new System.Windows.Forms.Padding(4);
            this.btnAutoBackupDate.Name = "btnAutoBackupDate";
            this.btnAutoBackupDate.Size = new System.Drawing.Size(220, 59);
            this.btnAutoBackupDate.TabIndex = 8;
            this.btnAutoBackupDate.Text = "Otomatik Yedeklemeyi Baþlat/Durdur";
            this.btnAutoBackupDate.UseVisualStyleBackColor = true;
            this.btnAutoBackupDate.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 25);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "SQL Server:";
            // 
            // txtSqlPasswd
            // 
            this.txtSqlPasswd.Location = new System.Drawing.Point(367, 44);
            this.txtSqlPasswd.Margin = new System.Windows.Forms.Padding(4);
            this.txtSqlPasswd.Name = "txtSqlPasswd";
            this.txtSqlPasswd.Size = new System.Drawing.Size(160, 22);
            this.txtSqlPasswd.TabIndex = 5;
            this.txtSqlPasswd.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(364, 23);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "SQL Password:";
            // 
            // txtSqlID
            // 
            this.txtSqlID.Location = new System.Drawing.Point(237, 44);
            this.txtSqlID.Margin = new System.Windows.Forms.Padding(4);
            this.txtSqlID.Name = "txtSqlID";
            this.txtSqlID.Size = new System.Drawing.Size(121, 22);
            this.txtSqlID.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(233, 23);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 17);
            this.label6.TabIndex = 2;
            this.label6.Text = "SQL ID:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(4, 78);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "Kaydedilecek Yol:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox1.Controls.Add(this.btnSqlAuth);
            this.groupBox1.Controls.Add(this.txtRemoteDir);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtSqlID);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtSqlPasswd);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtDbServer);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(8, 80);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(537, 132);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Step 1:";
            // 
            // btnSqlAuth
            // 
            this.btnSqlAuth.Location = new System.Drawing.Point(379, 96);
            this.btnSqlAuth.Margin = new System.Windows.Forms.Padding(4);
            this.btnSqlAuth.Name = "btnSqlAuth";
            this.btnSqlAuth.Size = new System.Drawing.Size(149, 28);
            this.btnSqlAuth.TabIndex = 8;
            this.btnSqlAuth.Text = "Kontrol Et";
            this.btnSqlAuth.UseVisualStyleBackColor = true;
            this.btnSqlAuth.Click += new System.EventHandler(this.btnSqlAuth_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(387, 31);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(116, 17);
            this.label10.TabIndex = 6;
            this.label10.Text = "FTP Password:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(245, 30);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(122, 17);
            this.label9.TabIndex = 4;
            this.label9.Text = "FTP UserName:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(8, 30);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 17);
            this.label8.TabIndex = 0;
            this.label8.Text = "FTP Server:";
            // 
            // GBoxFtp
            // 
            this.GBoxFtp.BackColor = System.Drawing.SystemColors.ControlLight;
            this.GBoxFtp.Controls.Add(this.button1);
            this.GBoxFtp.Controls.Add(this.label11);
            this.GBoxFtp.Controls.Add(this.txtFtpPort);
            this.GBoxFtp.Controls.Add(this.btnFtpAuth);
            this.GBoxFtp.Controls.Add(this.txtFtpUserName);
            this.GBoxFtp.Controls.Add(this.label8);
            this.GBoxFtp.Controls.Add(this.txtFtpPasswd);
            this.GBoxFtp.Controls.Add(this.txtFtpServer);
            this.GBoxFtp.Controls.Add(this.label10);
            this.GBoxFtp.Controls.Add(this.label9);
            this.GBoxFtp.Location = new System.Drawing.Point(8, 256);
            this.GBoxFtp.Margin = new System.Windows.Forms.Padding(4);
            this.GBoxFtp.Name = "GBoxFtp";
            this.GBoxFtp.Padding = new System.Windows.Forms.Padding(4);
            this.GBoxFtp.Size = new System.Drawing.Size(537, 124);
            this.GBoxFtp.TabIndex = 6;
            this.GBoxFtp.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 83);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(207, 27);
            this.button1.TabIndex = 9;
            this.button1.Text = "Kiþisel Dosya Yedek Ayarlarý";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(151, 30);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 17);
            this.label11.TabIndex = 2;
            this.label11.Text = "FTP Port:";
            // 
            // btnFtpAuth
            // 
            this.btnFtpAuth.Location = new System.Drawing.Point(417, 82);
            this.btnFtpAuth.Margin = new System.Windows.Forms.Padding(4);
            this.btnFtpAuth.Name = "btnFtpAuth";
            this.btnFtpAuth.Size = new System.Drawing.Size(100, 28);
            this.btnFtpAuth.TabIndex = 8;
            this.btnFtpAuth.Text = "FTP Kontrolü";
            this.btnFtpAuth.UseVisualStyleBackColor = true;
            this.btnFtpAuth.Click += new System.EventHandler(this.btnFtpAuth_Click);
            // 
            // cbxFTP
            // 
            this.cbxFTP.AutoSize = true;
            this.cbxFTP.Location = new System.Drawing.Point(16, 234);
            this.cbxFTP.Margin = new System.Windows.Forms.Padding(4);
            this.cbxFTP.Name = "cbxFTP";
            this.cbxFTP.Size = new System.Drawing.Size(60, 21);
            this.cbxFTP.TabIndex = 5;
            this.cbxFTP.Text = "FTP:";
            this.cbxFTP.UseVisualStyleBackColor = true;
            this.cbxFTP.CheckedChanged += new System.EventHandler(this.cbxFTP_CheckedChanged);
            // 
            // cboProfile
            // 
            this.cboProfile.DisplayMember = "SqlServer";
            this.cboProfile.FormattingEnabled = true;
            this.cboProfile.Location = new System.Drawing.Point(16, 38);
            this.cboProfile.Margin = new System.Windows.Forms.Padding(4);
            this.cboProfile.Name = "cboProfile";
            this.cboProfile.Size = new System.Drawing.Size(160, 24);
            this.cboProfile.TabIndex = 0;
            this.cboProfile.ValueMember = "SrNo";
            this.cboProfile.SelectedIndexChanged += new System.EventHandler(this.cboProfile_SelectedIndexChanged);
            // 
            // BtnDeleteProfile
            // 
            this.BtnDeleteProfile.Location = new System.Drawing.Point(192, 36);
            this.BtnDeleteProfile.Margin = new System.Windows.Forms.Padding(4);
            this.BtnDeleteProfile.Name = "BtnDeleteProfile";
            this.BtnDeleteProfile.Size = new System.Drawing.Size(119, 28);
            this.BtnDeleteProfile.TabIndex = 1;
            this.BtnDeleteProfile.Text = "Kayýtlý Profili Sil";
            this.BtnDeleteProfile.UseVisualStyleBackColor = true;
            this.BtnDeleteProfile.Click += new System.EventHandler(this.BtnDeleteProfile_Click);
            // 
            // BtnNewProfile
            // 
            this.BtnNewProfile.Location = new System.Drawing.Point(311, 36);
            this.BtnNewProfile.Margin = new System.Windows.Forms.Padding(4);
            this.BtnNewProfile.Name = "BtnNewProfile";
            this.BtnNewProfile.Size = new System.Drawing.Size(119, 28);
            this.BtnNewProfile.TabIndex = 2;
            this.BtnNewProfile.Text = "Yeni Profil";
            this.BtnNewProfile.UseVisualStyleBackColor = true;
            this.BtnNewProfile.Click += new System.EventHandler(this.BtnNewProfile_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(16, 18);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 17);
            this.label12.TabIndex = 10;
            this.label12.Text = "Profil:";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.notifyIcon1.BalloonTipText = "sql server Auto backup";
            this.notifyIcon1.BalloonTipTitle = "running in background";
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "sql server Auto backup";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.firmaad);
            this.groupBox2.Controls.Add(this.dosyayedek);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.GBoxFtp);
            this.groupBox2.Controls.Add(this.BtnSaveProfile);
            this.groupBox2.Controls.Add(this.cbxFTP);
            this.groupBox2.Controls.Add(this.BtnNewProfile);
            this.groupBox2.Controls.Add(this.cboProfile);
            this.groupBox2.Controls.Add(this.BtnDeleteProfile);
            this.groupBox2.Location = new System.Drawing.Point(0, 6);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(552, 386);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Profile";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(160, 216);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(115, 17);
            this.label13.TabIndex = 13;
            this.label13.Text = "Firma Ýsmi Giriniz";
            // 
            // firmaad
            // 
            this.firmaad.Location = new System.Drawing.Point(163, 234);
            this.firmaad.Name = "firmaad";
            this.firmaad.Size = new System.Drawing.Size(212, 22);
            this.firmaad.TabIndex = 12;
            // 
            // dosyayedek
            // 
            this.dosyayedek.AutoSize = true;
            this.dosyayedek.Location = new System.Drawing.Point(413, 234);
            this.dosyayedek.Name = "dosyayedek";
            this.dosyayedek.Size = new System.Drawing.Size(114, 21);
            this.dosyayedek.TabIndex = 11;
            this.dosyayedek.Text = "Dosya Yedek";
            this.dosyayedek.UseVisualStyleBackColor = true;
            this.dosyayedek.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // BtnSaveProfile
            // 
            this.BtnSaveProfile.Location = new System.Drawing.Point(429, 36);
            this.BtnSaveProfile.Margin = new System.Windows.Forms.Padding(4);
            this.BtnSaveProfile.Name = "BtnSaveProfile";
            this.BtnSaveProfile.Size = new System.Drawing.Size(119, 28);
            this.BtnSaveProfile.TabIndex = 3;
            this.BtnSaveProfile.Text = "Profili Kaydet";
            this.BtnSaveProfile.UseVisualStyleBackColor = true;
            this.BtnSaveProfile.Click += new System.EventHandler(this.BtnSaveProfile_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button9);
            this.groupBox3.Controls.Add(this.checkBox8);
            this.groupBox3.Controls.Add(this.button8);
            this.groupBox3.Controls.Add(this.button7);
            this.groupBox3.Controls.Add(this.button6);
            this.groupBox3.Controls.Add(this.button5);
            this.groupBox3.Controls.Add(this.dataGridView1);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.saattxt);
            this.groupBox3.Controls.Add(this.button4);
            this.groupBox3.Controls.Add(this.checkBox7);
            this.groupBox3.Controls.Add(this.checkBox5);
            this.groupBox3.Controls.Add(this.checkBox6);
            this.groupBox3.Controls.Add(this.checkBox3);
            this.groupBox3.Controls.Add(this.checkBox4);
            this.groupBox3.Controls.Add(this.checkBox2);
            this.groupBox3.Controls.Add(this.checkBox1);
            this.groupBox3.Controls.Add(this.button3);
            this.groupBox3.Controls.Add(this.checkedListBox1);
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Location = new System.Drawing.Point(570, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(525, 609);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Kiþisel Dosya Yedek";
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(401, 42);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(108, 26);
            this.button9.TabIndex = 38;
            this.button9.Text = "Sil";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Location = new System.Drawing.Point(3, 21);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(103, 21);
            this.checkBox8.TabIndex = 37;
            this.checkBox8.Text = "tümünü seç";
            this.checkBox8.UseVisualStyleBackColor = true;
            this.checkBox8.CheckedChanged += new System.EventHandler(this.checkBox8_CheckedChanged);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(401, 150);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(104, 34);
            this.button8.TabIndex = 36;
            this.button8.Text = "yükle";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(20, 274);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(75, 50);
            this.button7.TabIndex = 35;
            this.button7.Text = "Gridi yenile";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(369, 287);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(120, 31);
            this.button6.TabIndex = 34;
            this.button6.Text = "baþlat/ durdur";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(342, 323);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 49);
            this.button5.TabIndex = 33;
            this.button5.Text = "Ayarlarý Sil";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 384);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(503, 219);
            this.dataGridView1.TabIndex = 32;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(142, 340);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 17);
            this.label14.TabIndex = 31;
            this.label14.Text = "Saat:";
            // 
            // saattxt
            // 
            this.saattxt.Location = new System.Drawing.Point(204, 337);
            this.saattxt.Name = "saattxt";
            this.saattxt.Size = new System.Drawing.Size(125, 22);
            this.saattxt.TabIndex = 30;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(20, 330);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 33);
            this.button4.TabIndex = 29;
            this.button4.Text = "Vt Reset";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(261, 256);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(93, 21);
            this.checkBox7.TabIndex = 28;
            this.checkBox7.Text = "Cumartesi";
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(342, 211);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(94, 21);
            this.checkBox5.TabIndex = 27;
            this.checkBox5.Text = "Perþembe";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(161, 256);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(66, 21);
            this.checkBox6.TabIndex = 26;
            this.checkBox6.Text = "Cuma";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(174, 211);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(53, 21);
            this.checkBox3.TabIndex = 25;
            this.checkBox3.Text = "Salý";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(235, 211);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(94, 21);
            this.checkBox4.TabIndex = 24;
            this.checkBox4.Text = "Çarþamba";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(79, 212);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(89, 21);
            this.checkBox2.TabIndex = 23;
            this.checkBox2.Text = "Pazartesi";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(6, 211);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(67, 21);
            this.checkBox1.TabIndex = 22;
            this.checkBox1.Text = "Pazar";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(401, 74);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(104, 57);
            this.button3.TabIndex = 21;
            this.button3.Text = "...Listeye Ekle";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(0, 42);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(395, 157);
            this.checkedListBox1.TabIndex = 20;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(423, 324);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(82, 48);
            this.button2.TabIndex = 17;
            this.button2.Text = "Ayarlarý Kaydet";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // timer2
            // 
            this.timer2.Interval = 32000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label15.Location = new System.Drawing.Point(570, 667);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(162, 25);
            this.label15.TabIndex = 16;
            this.label15.Text = "Lisans Süresi : ";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label16.Location = new System.Drawing.Point(570, 718);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(289, 25);
            this.label16.TabIndex = 17;
            this.label16.Text = "Lisans Son Kullaným Tarihi : ";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label18.Location = new System.Drawing.Point(738, 667);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(0, 25);
            this.label18.TabIndex = 18;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label19.Location = new System.Drawing.Point(570, 769);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(122, 25);
            this.label19.TabIndex = 19;
            this.label19.Text = "Mac Adresi: ";
            // 
            // timer3
            // 
            this.timer3.Enabled = true;
            this.timer3.Interval = 1000;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // cbxDbName
            // 
            this.cbxDbName.CheckOnClick = true;
            this.cbxDbName.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbxDbName.DropDownHeight = 1;
            this.cbxDbName.FormattingEnabled = true;
            this.cbxDbName.IntegralHeight = false;
            this.cbxDbName.Location = new System.Drawing.Point(9, 46);
            this.cbxDbName.Margin = new System.Windows.Forms.Padding(4);
            this.cbxDbName.Name = "cbxDbName";
            this.cbxDbName.Size = new System.Drawing.Size(517, 23);
            this.cbxDbName.TabIndex = 1;
            this.cbxDbName.ValueSeparator = ", ";
            this.cbxDbName.DropDownClosed += new System.EventHandler(this.ccb_DropDownClosed);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 1043);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gBoxDoIt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOut);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SQL Server Backup";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.FrmMain_Resize);
            this.gBoxDoIt.ResumeLayout(false);
            this.gBoxDoIt.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GBoxFtp.ResumeLayout(false);
            this.GBoxFtp.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkedListBoxArray1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CheckedComboBox cbxDbName;
        private System.Windows.Forms.TextBox txtOut;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox txtBackupPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBrows;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.GroupBox gBoxDoIt;
        private System.Windows.Forms.TextBox txtDbServer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSqlPasswd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSqlID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRemoteDir;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtFtpServer;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtFtpUserName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtFtpPasswd;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnSqlAuth;
        private System.Windows.Forms.Button btnAutoBackupDate;
        private System.Windows.Forms.GroupBox GBoxFtp;
        private System.Windows.Forms.CheckBox cbxFTP;
        private System.Windows.Forms.Button btnFtpAuth;
        private System.Windows.Forms.TextBox txtFtpPort;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboProfile;
        private System.Windows.Forms.Button BtnDeleteProfile;
        private System.Windows.Forms.Button BtnNewProfile;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.TextBox txtMinutes;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button BtnSaveProfile;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox dosyayedek;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.TextBox firmaad;
#pragma warning disable CS0618 // Type or member is obsolete
        private Microsoft.VisualBasic.Compatibility.VB6.CheckedListBoxArray checkedListBoxArray1;
#pragma warning restore CS0618 // Type or member is obsolete
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox saattxt;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Timer timer3;
    }
}

