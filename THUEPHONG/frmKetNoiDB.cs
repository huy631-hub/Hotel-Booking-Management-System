using DataLayer;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace THUEPHONG
{
    public partial class frmKetNoiDB : DevExpress.XtraEditors.XtraForm
    {
        public frmKetNoiDB()
        {
            InitializeComponent();
        }
        SqlConnection GetCon(string server, string username, string pass, string database)
        {
            return new SqlConnection("Data Source=" + server + ";Initial Catalog=" + database + "; User ID=" + username + ";Password=" + pass + ";");
        }

        private void frmKetNoiDB_Load(object sender, EventArgs e)
        {

        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            SqlConnection con = GetCon(txtServer.Text, txtUsername.Text, txtPassword.Text, cboDatabase.Text);
            try
            {
                con.Open();
                MessageBox.Show("Success!");
            }
            catch (Exception)
            {

                MessageBox.Show("Unsuccess!");

            }
        }

        
        private void btnLuu_Click(object sender, EventArgs e)
        {

            string enCryptServ = Encryptor.Encrypt(txtServer.Text, "qwertyuiop", true);
            string enCryptPass = Encryptor.Encrypt(txtPassword.Text, "qwertyuiop", true);
            string enCryptData = Encryptor.Encrypt(cboDatabase.Text, "qwertyuiop", true);
            string enCryptUser = Encryptor.Encrypt(txtUsername.Text, "qwertyuiop", true);
            connect cn = new connect(enCryptServ, enCryptUser, enCryptPass, enCryptData);
            cn.SaveFile();
            MessageBox.Show("Lưu file thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 1. Cập nhật lại các biến tĩnh dùng chung cho toàn bộ ứng dụng
            MyFuntions._srv = txtServer.Text.Trim();
            MyFuntions._us = txtUsername.Text.Trim();
            MyFuntions._pw = txtPassword.Text.Trim();
            MyFuntions._db = cboDatabase.Text.Trim();
            Program.connoi = $"Data Source={MyFuntions._srv}; Initial Catalog={MyFuntions._db}; User ID={MyFuntions._us}; Password={MyFuntions._pw};";

            // 2. Mở Form chính và đóng Form kết nối hiện tại
            this.Hide();
            frmMain main = new frmMain();
            main.ShowDialog();
            this.Close();

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cboDatabase_MouseClick(object sender, MouseEventArgs e)
        {
            cboDatabase.Items.Clear();
            string conn = "server=" + txtServer.Text + ";  User ID=" + txtUsername.Text + ";pwd=" + txtPassword.Text + ";";
            SqlConnection con = new SqlConnection(conn);
            con.Open();
            string qr = "SELECT NAME FROM SYS.DATABASES";
            SqlCommand cmd = new SqlCommand(qr, con);
            IDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cboDatabase.Items.Add(dr[0].ToString());
            }
        }
    }
}