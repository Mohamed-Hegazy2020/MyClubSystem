using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyClub
{
    public partial class LogIn : DevExpress.XtraEditors.XtraForm
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void LogIn_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
              try
            {

                if (txtUserName.Text.Trim() == string.Empty)
                {
                    XtraMessageBox.Show("يجب ادخال اسم المستخدم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (txtPassword.Text.Trim() == string.Empty)
                {
                    XtraMessageBox.Show("يجب ادخال كلمة المرور", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var dbContext = new MyClubDbContext();
                var user = dbContext.Users.AsNoTracking().Where(x => x.UserName == txtUserName.Text && x.Password == txtPassword.Text).FirstOrDefault();



                if (user!=null)
                {
                    Form1 ff = new Form1();
                    ff.Show();
                    this.Hide();

                }
                else
                {                    
                    XtraMessageBox.Show("خطأ فى اسم المستخدم او كلمة المرور", "تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                }

            }
            catch (Exception ex)
            {
                string inerEx = "";
                inerEx = ex.InnerException != null ? ex.InnerException.ToString() : "";
                XtraMessageBox.Show(ex.Message + "\n" + inerEx, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
