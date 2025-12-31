using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tidal_ERP_System.Sales.Reports;

namespace MyClub
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var Documents = tabbedView1.Documents.ToList();
                foreach (var item in Documents)
                {
                    if (item.Control.Tag == "TableForm")
                        return;
                }

                Form TableForm = new TableForm();
                TableForm.Tag = "TableForm";
                tabbedView1.AddDocument(TableForm);
            }
            catch (Exception)
            {
            }
        }
        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var Documents = tabbedView1.Documents.ToList();
                foreach (var item in Documents)
                {
                    if (item.Control.Tag == "BookingForm")
                        return;
                }

                Form BookingForm = new BookingForm();
                BookingForm.Tag = "BookingForm";
                tabbedView1.AddDocument(BookingForm);
            }
            catch (Exception)
            {
            }
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            try
            {
                var Documents = tabbedView1.Documents.ToList();
                foreach (var item in Documents)
                {
                    if (item.Control.Tag == "PookingReportForm")
                        return;
                }

                Form PookingReportForm = new PookingReportForm();
                PookingReportForm.Tag = "PookingReportForm";
                tabbedView1.AddDocument(PookingReportForm);
            }
            catch (Exception)
            {
            }




          
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var Documents = tabbedView1.Documents.ToList();
                foreach (var item in Documents)
                {
                    if (item.Control.Tag == "BookingForm")
                        return;
                }

                Form BookingForm = new BookingForm();
                BookingForm.Tag = "BookingForm";
                tabbedView1.AddDocument(BookingForm);
            }
            catch (Exception)
            {
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show( "هل تريد الخروج؟","خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == System.Windows.Forms.DialogResult.Yes)
                {     

                    Process[] ps = Process.GetProcesses();
                    foreach (var p in ps)
                    {
                        if (p.ProcessName == "MyClub.vshost" || p.ProcessName == "MyClub.exe")
                        {
                            p.Kill();
                        }
                    }
                    Application.ExitThread();
                }

            }
            catch (Exception)
            {
            }
        }

       

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                this.WindowState = FormWindowState.Minimized;
            }
            catch (Exception)
            {


            }
        }

       

  
    }
}
