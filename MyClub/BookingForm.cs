using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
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
    public partial class BookingForm : DevExpress.XtraEditors.XtraForm
    {
        RepositoryItemButtonEdit btnEnabled;
        RepositoryItemButtonEdit btnDisabled;
        public BookingForm()
        {
            InitializeComponent();
            //btnEnabled = new RepositoryItemButtonEdit();
            //btnEnabled.TextEditStyle = TextEditStyles.HideTextEditor;
            //btnEnabled.Buttons[0].Caption = "Start";
            //btnEnabled.ButtonClick += btnEnabled_ButtonClick;

            //btnDisabled = new RepositoryItemButtonEdit();
            //btnDisabled.TextEditStyle = TextEditStyles.HideTextEditor;
            //btnDisabled.Buttons[0].Caption = "Start";
            //btnDisabled.Buttons[0].Enabled = false;

            //gridControl1.RepositoryItems.AddRange(
            //    new RepositoryItem[] { btnEnabled, btnDisabled });

            //colStartButton.ColumnEdit = btnEnabled;
        }

        private void BookingForm_Load(object sender, EventArgs e)
        {
            try
            {
                var dbContext = new MyClubDbContext();
                List<BookingModel> tablesList = new List<MyClub.BookingModel>();
                var tables = dbContext.Tables.ToList();
                foreach (var t in tables)
                {
                    var tbl = new BookingModel();
                    tbl.TableId = t.Id;
                    tbl.TableNumber = t.Number.Value;
                    tbl.TableType = MyClub.Helper.GetDescription((MyClub.Helper.TablesTypes)t.Type);
                    tbl.HourPrice = t.HourPrice.HasValue?t.HourPrice.Value :0;
                    tbl.FromTime = null;
                    tbl.ToTime = null;
                    tablesList.Add(tbl);
                }

                bookingModelBindingSource.DataSource = tablesList;
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void startButtonEdit1_Click(object sender, EventArgs e)
        {
            if (gridView1.RowCount >0)
            {
                gridView1.SetFocusedRowCellValue(colFromTime, DateTime.Now);
                gridView1.SetFocusedRowCellValue(colToTime, "");
                gridView1.SetFocusedRowCellValue(colPeriod, 0);
                gridView1.SetFocusedRowCellValue(colTotalCoast, 0);
                //var xx = sender as ButtonEdit;
                //xx.ReadOnly = true;
                //xx.Enabled = false;
                //xx.Properties.Buttons[0].Enabled = false;
                //startButtonEdit1.ReadOnly = true;
                //startButtonEdit1.Enabled = false;
                //startButtonEdit1.Buttons[0].Enabled = false;
                 //gridView1.RefreshRow(0);
           

            }
        }

        private void endButtonEdit2_Click(object sender, EventArgs e)
        {
            if (gridView1.RowCount >0)
            {
                gridView1.SetFocusedRowCellValue(colToTime, DateTime.Now);
                startButtonEdit1.ReadOnly = true;
                BookingModel row = null;
                row = gridView1.GetRow(gridView1.FocusedRowHandle) as BookingModel;
                if (row != null)
                {
                    if (row.FromTime != null)
                    {
                        var from = Convert.ToDateTime(row.FromTime);
                        var to = Convert.ToDateTime(row.ToTime);
                        var price = Convert.ToDecimal(row.HourPrice);
                        var period = (to - from).TotalHours;
                        gridView1.SetFocusedRowCellValue(colPeriod,Math.Round(period,1));
                        gridView1.SetFocusedRowCellValue(colTotalCoast, Math.Round((decimal)period * price, 1));


                    }

                }

            }
        }

        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            //if (e.Column == colStartBtnClicked && e.RowHandle >= 0)
            //{
            //    bool started = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, "StartBtnClicked"));
            //    startButtonEdit1.Enabled = false;
            //    if (e.Column == colStartBtnClicked && e.RowHandle >= 0)
            //    {
            //        bool isStarted = Convert.ToBoolean(
            //            gridView1.GetRowCellValue(e.RowHandle, "StartBtnClicked"));

            //        e.RepositoryItem = isStarted ? btnDisabled : btnEnabled;
            //    }
            //}
            
         
        }

       

        private void startButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            //try
            //{
            //    if (e.Button.Index == 0)
            //    {
            //        var row = gridView1.GetFocusedRow() as GridRow;
                  
            //    }

            //}
            //catch (Exception ex)
            //{


            //}
        }

        private void gridView1_ShowingEditor(object sender, CancelEventArgs e)
        {
            //if (gridView1.FocusedColumn.Name == startColumn1.Name)
            //{
            //    bool started = Convert.ToBoolean(
            //        gridView1.GetFocusedRowCellValue("StartBtnClicked"));

            //    gridView1.FocusedColumn.ColumnEdit.ReadOnly = true;
            //    gridView1.FocusedColumn.ColumnEdit.AllowFocused = false;
            //    gridView1.RefreshRow(0);
            //    //gridView1.FocusedColumn.ColumnEdit. = false;
            //    if (true)
            //        e.Cancel = true;
            //}
        }

        private void saveButtonEdit1_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            try
            {
                var row = gridView1.GetFocusedRow() as BookingModel;
                if (row!=null)
                {
                    BookingTransaction t = new BookingTransaction();
                    t.TableId = row.TableId;
                    t.FromTime = row.FromTime;
                    t.ToTime = row.ToTime;
                    t.HourPrice = row.HourPrice;
                    var dbContext = new MyClubDbContext();
                    dbContext.BookingTransactions.Add(t);
                    dbContext.SaveChanges();

                    gridView1.SetFocusedRowCellValue(colFromTime, "");
                    gridView1.SetFocusedRowCellValue(colToTime, "");
                    gridView1.SetFocusedRowCellValue(colPeriod, 0);
                    gridView1.SetFocusedRowCellValue(colTotalCoast, 0);

                }

                


            }
            catch (Exception)
            {
                
                throw;
            }
        }

        private void BookingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }
    }
}
