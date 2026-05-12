using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_win
{
    public partial class Form1 : Form
    {
        // CHUỖI KẾT NỐI SQL
        string chuoiKetNoi =
            @"Data Source=PHUOC\SQL;Initial Catalog=QLyRapPhim;Integrated Security=True";

        SqlConnection conn;

        string maDangChon = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(chuoiKetNoi);

            // Combobox thể loại
            cb_TheLoai.Items.Add("Hành động");
            cb_TheLoai.Items.Add("Kinh dị");
            cb_TheLoai.Items.Add("Tình cảm");
            cb_TheLoai.Items.Add("Hoạt hình");
            cb_TheLoai.Items.Add("Hài");

            cb_TheLoai.DropDownStyle = ComboBoxStyle.DropDownList;

            // DataGridView
            dgv_phim.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv_phim.MultiSelect = false;

            dgv_phim.AllowUserToAddRows = false;
            dgv_phim.AllowUserToDeleteRows = false;
            dgv_phim.ReadOnly = true;

            TaiDuLieu();
        }

        // LOAD DỮ LIỆU
        private void TaiDuLieu()
        {
            try
            {
                conn.Open();

                string sql = "SELECT * FROM Phim";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv_phim.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        // KIỂM TRA
        private bool KiemTraDuLieu()
        {
            if (txt_MaPhim.Text.Trim() == "")
            {
                MessageBox.Show("Mã phim không được để trống");
                return false;
            }

            if (txt_TenPhim.Text.Trim() == "")
            {
                MessageBox.Show("Tên phim không được để trống");
                return false;
            }

            if (cb_TheLoai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn thể loại");
                return false;
            }

            if (numericUpDown_ThoiLuong.Value <= 0)
            {
                MessageBox.Show("Thời lượng phải lớn hơn 0");
                return false;
            }

            return true;
        }

        // THÊM
        private void btn_them_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            try
            {
                conn.Open();

                // CHECK TRÙNG MÃ PHIM
                string checkSql =
                    "SELECT COUNT(*) FROM Phim WHERE MaPhim = @MaPhim";

                SqlCommand checkCmd =
                    new SqlCommand(checkSql, conn);

                checkCmd.Parameters.AddWithValue(
                    "@MaPhim",
                    txt_MaPhim.Text.Trim()
                );

                int dem = (int)checkCmd.ExecuteScalar();

                if (dem > 0)
                {
                    MessageBox.Show("Mã phim đã tồn tại");

                    conn.Close();
                    return;
                }

                // THÊM DỮ LIỆU
                string sql =
                    @"INSERT INTO Phim
            VALUES (@MaPhim, @TenPhim, @TheLoai, @ThoiLuong)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@MaPhim",
                    txt_MaPhim.Text.Trim()
                );

                cmd.Parameters.AddWithValue(
                    "@TenPhim",
                    txt_TenPhim.Text.Trim()
                );

                cmd.Parameters.AddWithValue(
                    "@TheLoai",
                    cb_TheLoai.Text
                );

                cmd.Parameters.AddWithValue(
                    "@ThoiLuong",
                    numericUpDown_ThoiLuong.Value
                );

                cmd.ExecuteNonQuery();

                conn.Close();

                TaiDuLieu();

                MessageBox.Show("Thêm phim thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        // CLICK DÒNG
        private void dgv_phim_CellClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex < 0)
                return;

            maDangChon =
                dgv_phim.Rows[e.RowIndex]
                .Cells["MaPhim"]
                .Value
                .ToString();

            txt_MaPhim.Text =
                dgv_phim.Rows[e.RowIndex]
                .Cells["MaPhim"]
                .Value
                .ToString();

            txt_TenPhim.Text =
                dgv_phim.Rows[e.RowIndex]
                .Cells["TenPhim"]
                .Value
                .ToString();

            cb_TheLoai.Text =
                dgv_phim.Rows[e.RowIndex]
                .Cells["TheLoai"]
                .Value
                .ToString();

            numericUpDown_ThoiLuong.Value =
                Convert.ToInt32(
                    dgv_phim.Rows[e.RowIndex]
                    .Cells["ThoiLuong"]
                    .Value
                );
        }

        // SỬA
        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (maDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn phim cần sửa");
                return;
            }

            if (!KiemTraDuLieu())
                return;

            try
            {
                conn.Open();

                string sql =
                    @"UPDATE Phim
                    SET
                        TenPhim = @TenPhim,
                        TheLoai = @TheLoai,
                        ThoiLuong = @ThoiLuong
                    WHERE MaPhim = @MaPhim";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@MaPhim",
                    txt_MaPhim.Text.Trim()
                );

                cmd.Parameters.AddWithValue(
                    "@TenPhim",
                    txt_TenPhim.Text.Trim()
                );

                cmd.Parameters.AddWithValue(
                    "@TheLoai",
                    cb_TheLoai.Text
                );

                cmd.Parameters.AddWithValue(
                    "@ThoiLuong",
                    numericUpDown_ThoiLuong.Value
                );

                cmd.ExecuteNonQuery();

                conn.Close();

                TaiDuLieu();

                MessageBox.Show("Sửa phim thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        // XÓA
        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (maDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn phim cần xóa");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Thông báo",
                MessageBoxButtons.YesNo
            );

            if (kq == DialogResult.No)
                return;

            try
            {
                conn.Open();

                string sql =
                    "DELETE FROM Phim WHERE MaPhim = @MaPhim";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@MaPhim",
                    maDangChon
                );

                cmd.ExecuteNonQuery();

                conn.Close();

                TaiDuLieu();

                txt_MaPhim.Clear();
                txt_TenPhim.Clear();

                cb_TheLoai.SelectedIndex = -1;

                numericUpDown_ThoiLuong.Value = 1;

                maDangChon = "";

                MessageBox.Show("Xóa thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        // TÌM
        private void btn_tim_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string sql =
                    @"SELECT * FROM Phim
                    WHERE TenPhim LIKE @TenPhim";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@TenPhim",
                    "%" + txt_Tim.Text.Trim() + "%"
                );

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv_phim.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }
    }
}