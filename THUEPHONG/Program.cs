using DataLayer;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace THUEPHONG
{
    static class Program
    {
        public static string connoi = "";

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cấu hình giao diện DevExpress
            BonusSkins.Register();
            SkinManager.EnableFormSkins();
            UserLookAndFeel.Default.SetSkinStyle("DevExpress Style");
           // Application.Run(new frmMain());
            if (File.Exists("connectdb.dba"))
            {
                string conStr = "";
                BinaryFormatter bf = new BinaryFormatter();
                connect cp;
                using (FileStream fs = File.Open("connectdb.dba", FileMode.Open, FileAccess.Read,FileShare.ReadWrite))
                    {
                    // Đọc (Deserialize) đối tượng lưu trữ thông tin kết nối từ file nhị phân
                     cp = (connect)bf.Deserialize(fs);
                     }   


                // Giải mã các thông số bằng khóa "qwertyuiop"
                string servername = Encryptor.Decrypt(cp.servername, "qwertyuiop", true);
                string username = Encryptor.Decrypt(cp.username, "qwertyuiop", true);
                string pass = Encryptor.Decrypt(cp.passwd, "qwertyuiop", true);
                string database = Encryptor.Decrypt(cp.database, "qwertyuiop", true);

                // Ghép chuỗi kết nối chuẩn SQL Server
                conStr += "Data Source=" + servername + "; Initial Catalog=" + database + "; User ID=" + username + "; Password = " + pass + ";";
                connoi = conStr;

                // Lưu lại các biến cấu hình dùng chung vào class myFunctions
                MyFuntions._srv = servername;
                MyFuntions._us = username;
                MyFuntions._pw = pass;
                MyFuntions._db = database;

                SqlConnection con = new SqlConnection(conStr);
                try
                {
                    con.Open();
                    // Kết nối thành công -> đóng kết nối kiểm tra và khởi chạy Form chính
                    con.Close();
                    Application.Run(new frmLogin());
                }
                catch
                {
                    // Kết nối thất bại (sai pass, đổi IP, server tắt...) -> mở Form cấu hình kết nối lại
                    MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu! Vui lòng kiểm tra lại cấu hình kết nối.",
                                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Run(new frmKetNoiDB());
                }
            }
            else
            {
                // Chưa có file connectdb.dba (lần đầu chạy ứng dụng) -> mở Form cấu hình kết nối
                Application.Run(new frmKetNoiDB());
            }
        }
    }
}

    

