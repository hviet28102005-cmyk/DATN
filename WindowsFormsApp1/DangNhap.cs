using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class DangNhap : Form
    {
        private bool isPasswordHidden = true;
        private string saveFilePath = Path.Combine(Application.StartupPath, "remember_me.txt");

        public DangNhap()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.DangNhap_Load);
        }

        // 1. TỰ ĐỘNG ĐIỀN TÀI KHOẢN KHI MỞ PHẦN MỀM
        private void DangNhap_Load(object sender, EventArgs e)
        {
            if (File.Exists(saveFilePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(saveFilePath);
                    if (lines.Length >= 2)
                    {
                        txtUsername.Text = lines[0];
                        txtUsername.ForeColor = Color.Black;

                        txtPassword.Text = lines[1];
                        txtPassword.ForeColor = Color.Black;
                        txtPassword.UseSystemPasswordChar = true;

                        // Tích chọn sẵn ô nhớ mật khẩu
                        chkRemember.Checked = true;
                    }
                }
                catch { }
            }
        }

        // 2. LOGIC NÚT NHỚ MẬT KHẨU
        private void chkRemember_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu người dùng CHỦ ĐỘNG BỎ TÍCH CHỌN, xóa ngay file lưu tài khoản trên máy
            if (!chkRemember.Checked)
            {
                if (File.Exists(saveFilePath))
                {
                    try
                    {
                        File.Delete(saveFilePath);
                    }
                    catch { }
                }
            }
        }

        // 3. Xử lý sự kiện khi click nút ĐĂNG NHẬP
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "Nhập tên đăng nhập" || password == "Nhập mật khẩu" ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Nếu đăng nhập đúng VÀ ô nhớ mật khẩu đang được tích -> Tiến hành lưu
                if (chkRemember.Checked)
                {
                    try
                    {
                        File.WriteAllLines(saveFilePath, new string[] { username, password });
                    }
                    catch { }
                }

                // Mở form Máy Ảnh
                MayAnh formMayAnh = new MayAnh();
                formMayAnh.Show();
                this.Hide();

                formMayAnh.FormClosed += (s, args) => this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Ẩn/hiển thị mật khẩu bằng nút 
        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != "Nhập mật khẩu")
            {
                isPasswordHidden = !isPasswordHidden;
                txtPassword.UseSystemPasswordChar = isPasswordHidden;
            }
        }

        // 5. Hiệu ứng chữ mờ 
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Nhập tên đăng nhập")
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Black;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Nhập tên đăng nhập";
                txtUsername.ForeColor = Color.Gray;
            }
        }

        // 6 Hiệu ứng chữ mờ 
        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Nhập mật khẩu")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                if (isPasswordHidden)
                {
                    txtPassword.UseSystemPasswordChar = true;
                }
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = "Nhập mật khẩu";
                txtPassword.ForeColor = Color.Gray;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}