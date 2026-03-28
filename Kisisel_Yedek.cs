using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BackupSQLServer
{
    public partial class Kişisel_Yedek : Form
    {
        public Kişisel_Yedek()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog Klasor = new FolderBrowserDialog();
            Klasor.RootFolder = Environment.SpecialFolder.MyComputer;
            Klasor.ShowDialog();
            string KlasorYolu;
            KlasorYolu = Klasor.SelectedPath;
           
        }

        private void Kişisel_Yedek_Load(object sender, EventArgs e)
        {
            foreach (var drive in System.IO.DriveInfo.GetDrives().Select(f => f.Name).ToArray())
            {
                treeView1.Nodes.Add(drive);
            }
            this.treeView1.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseDoubleClick);
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            e.Node.Nodes.Clear();
            foreach (var drive in System.IO.Directory.GetDirectories(e.Node.Text))
            {
                e.Node.Nodes.Add(drive);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //if(checkedListBox1.)
            //{

            //}
            string degis;
            degis = treeView1.SelectedNode.ToString();
            degis.Replace("TreeNode: ", "b");
            textBox1.Text = degis;

            checkedListBox1.Items.Add(degis);
        }
    }
}
