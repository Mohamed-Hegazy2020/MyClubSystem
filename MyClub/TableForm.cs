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
    public partial class TableForm : DevExpress.XtraEditors.XtraForm
    {
        public TableForm()
        {
            InitializeComponent();
        }

        private void bbiSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (spinEdit1.EditValue != null && !string.IsNullOrEmpty(spinEdit1.EditValue.ToString()) && int.Parse(spinEdit1.EditValue.ToString()) > 0 && spinEdit2.EditValue != null && !string.IsNullOrEmpty(spinEdit2.EditValue.ToString()) && int.Parse(spinEdit2.EditValue.ToString()) > 0 && gridLookUpEdit1.EditValue != null && !string.IsNullOrEmpty(gridLookUpEdit1.EditValue.ToString()))
                {
                    var dbContext = new MyClubDbContext();
                    int number= int.Parse(spinEdit1.EditValue.ToString());
                    int price = int.Parse(spinEdit2.EditValue.ToString());
                    int type= int.Parse(gridLookUpEdit1.EditValue.ToString());
                    var oldTable = dbContext.Tables.Where(x => x.Number == number).FirstOrDefault();
                    if (oldTable==null)
                    {
                        dbContext.Tables.Add(new Table() { Number = number, Type = type,HourPrice=price });
                        dbContext.SaveChanges();
                        XtraMessageBox.Show("تم الحفظ", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        var TablesList = dbContext.Tables.ToList();
                        bindingSource1.DataSource = TablesList;


                    }
                    else
                    {
                        XtraMessageBox.Show("رقم الطاولة مسجل من قبل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                 
                }
                else
                {
                    XtraMessageBox.Show("يجب إدخال رقم ونوع الطاولة وسعر الساعة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                

            }
            catch (Exception)
            {
                
                throw;
            }
        }

        private void TableForm_Load(object sender, EventArgs e)
        {
            try
            {
                var dbContext = new MyClubDbContext();
                //var tablsTypes = dbContext.TablesTypes.ToList();
                var tablsTypes = Enum.GetValues(typeof(MyClub.Helper.TablesTypes))
               .Cast<MyClub.Helper.TablesTypes>().Select(x => new 
               {
                   Id = (int)x,
                   Name = MyClub.Helper.GetDescription(x)
               }).ToList();
                gridLookUpEdit1.Properties.DataSource = tablsTypes;
                gridLookUpEdit1.Properties.ValueMember = "Id";
                gridLookUpEdit1.Properties.DisplayMember = "Name";
                gridLookUpEdit1.EditValue = 0;

                repositoryItemGridLookUpEdit1.DataSource = tablsTypes;
                repositoryItemGridLookUpEdit1.ValueMember = "Id";
                repositoryItemGridLookUpEdit1.DisplayMember = "Name";

                var TablesList = dbContext.Tables.ToList();
                bindingSource1.DataSource = TablesList;

                spinEdit1.Tag = 0;
                spinEdit1.EditValue = 0;
                spinEdit2.EditValue = 0;
                gridLookUpEdit1.EditValue = 0;

            }
            catch (Exception)
            {
                
                throw;
            }

        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                int Number = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, colNumber));
                spinEdit1.EditValue = Number;
                //var dbContext = new MyClubDbContext();
                //var c = dbContext.Tables.Where(x => x.Id == id).FirstOrDefault();
                //if (c != null)
                //{
                //    spinEdit1.Tag = id;
                //    spinEdit1.EditValue = c.Number;
                //    gridLookUpEdit1.EditValue = c.Type;
                //}
                //else
                //{
                //    spinEdit1.EditValue = 0;
                //    spinEdit1.Tag = 0;
                //}

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void spinEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var dbContext = new MyClubDbContext();
                int id = int.Parse(spinEdit1.EditValue.ToString());
                var c = dbContext.Tables.Where(x => x.Number == id).FirstOrDefault();
                if (c != null)
                {
                    spinEdit1.EditValue = c.Number;
                    spinEdit2.EditValue = c.HourPrice;
                    gridLookUpEdit1.EditValue = c.Type;
                }            


            }
            catch (Exception ex)
            {

                XtraMessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (spinEdit1.EditValue != null && !string.IsNullOrEmpty(spinEdit1.EditValue.ToString()) && int.Parse(spinEdit1.EditValue.ToString()) > 0 && gridLookUpEdit1.EditValue != null && !string.IsNullOrEmpty(gridLookUpEdit1.EditValue.ToString()))
                {
                    var dbContext = new MyClubDbContext();
                    int number = int.Parse(spinEdit1.EditValue.ToString());
                    var oldTable = dbContext.Tables.Where(x => x.Number == number).FirstOrDefault();
                    if (oldTable != null)
                    {
                        oldTable.Number = int.Parse(spinEdit1.EditValue.ToString());
                        oldTable.HourPrice = int.Parse(spinEdit2.EditValue.ToString());
                        oldTable.Type = int.Parse(gridLookUpEdit1.EditValue.ToString());                       
                        dbContext.SaveChanges();
                        XtraMessageBox.Show("تم التعديل", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        var TablesList = dbContext.Tables.ToList();
                        bindingSource1.DataSource = TablesList;

                    }
                    else
                    {
                        XtraMessageBox.Show("رقم الطاولة مسجل من قبل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                else
                {
                    XtraMessageBox.Show("يجب إدخال رقم ونوع الطاولة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            spinEdit1.Tag = 0;
            spinEdit1.EditValue = 0;
            spinEdit2.EditValue = 0;
            gridLookUpEdit1.EditValue = 0;
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (spinEdit1.EditValue != null && !string.IsNullOrEmpty(spinEdit1.EditValue.ToString()) && int.Parse(spinEdit1.EditValue.ToString()) > 0 && gridLookUpEdit1.EditValue != null && !string.IsNullOrEmpty(gridLookUpEdit1.EditValue.ToString()))
                {
                    var dbContext = new MyClubDbContext();
                    int number = int.Parse(spinEdit1.EditValue.ToString());
                    int type = int.Parse(gridLookUpEdit1.EditValue.ToString());
                    var oldTable = dbContext.Tables.Where(x => x.Number == number && x.Type == type).FirstOrDefault();
                    if (oldTable != null)
                    {
                        dbContext.Tables.Remove(oldTable);
                        dbContext.SaveChanges();
                        XtraMessageBox.Show("تم الحذف", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        var TablesList = dbContext.Tables.ToList();
                        bindingSource1.DataSource = TablesList;

                    }
                    else
                    {
                        XtraMessageBox.Show("رقم الطاولة غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                else
                {
                    XtraMessageBox.Show("يجب إدخال رقم ونوع الطاولة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
