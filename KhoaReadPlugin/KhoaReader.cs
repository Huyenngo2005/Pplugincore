using Pplugincore;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KhoaReadPlugin
{
    public class KhoaReader : IPlugin
    {
       

        public string Name => "Đọc Kênh Phát Sóng"; // nếu truy vấn đạo diễn thì " Đọc đạo diễn "
        public string Description => "Truy xuất và hiển thị danh sách kênh từ CSDL";// nếu truy vấn đạo diễn thì "Truy xuất và hiển thị danh sách đạo diễn từ CSDL"

        public void Execute()
        {
            // Khởi tạo Form động
            Form frm = new Form();
            frm.Text = "Danh sách Kênh phát sóng";// nếu truy vấn đạo diễn thì "Danh sách Đạo diễn"
            frm.Size = new System.Drawing.Size(400, 300);
            frm.StartPosition = FormStartPosition.CenterScreen;

            // ListBox để chứa danh sách Kênh phát sóng
            ListBox lstKenh = new ListBox();
            lstKenh.Dock = DockStyle.Fill;
            frm.Controls.Add(lstKenh);

            // Chuỗi kết nối tới Database ChuongtrinhDB vừa tạo
            string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ChuongtrinhDB;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    //  Chỉ truy vấn cột KenhPhatSong, nếu truy vấn cột đạo diễn thì đổi thành SELECT DaoDien FROM Chuongtrinh
                    string query = "SELECT KenhPhatSong FROM Chuongtrinh";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lstKenh.Items.Add(reader["KenhPhatSong"].ToString());// nếu truy vấn cột đạo diễn thì đổi thành reader["DaoDien"].ToString()
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }

            frm.ShowDialog();
        }
    }
}
// build xong thì copy file KhoaReadPlugin.dll vào thư mục Plugins của HostApp để chạy thử