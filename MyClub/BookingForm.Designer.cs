namespace MyClub
{
    partial class BookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject5 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject6 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject7 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject8 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject9 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject10 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject11 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject12 = new DevExpress.Utils.SerializableAppearanceObject();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.bookingModelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTotalCoast = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTableId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTableNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTableType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colHourPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFromTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTimeEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit();
            this.colToTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTimeEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit();
            this.colPeriod = new DevExpress.XtraGrid.Columns.GridColumn();
            this.startColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.startButtonEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.stopColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.endButtonEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.saveColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.saveButtonEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookingModelBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTimeEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTimeEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.startButtonEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.endButtonEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveButtonEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.bookingModelBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.LookAndFeel.SkinName = "VS2010";
            this.gridControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.startButtonEdit1,
            this.endButtonEdit2,
            this.saveButtonEdit1,
            this.repositoryItemTimeEdit1,
            this.repositoryItemTimeEdit2});
            this.gridControl1.Size = new System.Drawing.Size(1227, 489);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // bookingModelBindingSource
            // 
            this.bookingModelBindingSource.DataSource = typeof(MyClub.BookingModel);
            // 
            // gridView1
            // 
            this.gridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Gainsboro;
            this.gridView1.Appearance.HeaderPanel.BackColor2 = System.Drawing.Color.Silver;
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003;
            this.gridView1.ColumnPanelRowHeight = 40;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTotalCoast,
            this.colId,
            this.colTableId,
            this.colTableNumber,
            this.colTableType,
            this.colHourPrice,
            this.colFromTime,
            this.colToTime,
            this.colPeriod,
            this.startColumn1,
            this.stopColumn2,
            this.saveColumn1});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.RowHeight = 40;
            this.gridView1.CustomRowCellEdit += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.gridView1_CustomRowCellEdit);
            this.gridView1.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.gridView1_ShowingEditor);
            // 
            // colTotalCoast
            // 
            this.colTotalCoast.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colTotalCoast.AppearanceCell.Options.UseFont = true;
            this.colTotalCoast.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCoast.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTotalCoast.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colTotalCoast.AppearanceHeader.Options.UseFont = true;
            this.colTotalCoast.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalCoast.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTotalCoast.Caption = "الاجمالي";
            this.colTotalCoast.FieldName = "TotalCoast";
            this.colTotalCoast.Name = "colTotalCoast";
            this.colTotalCoast.OptionsColumn.AllowEdit = false;
            this.colTotalCoast.OptionsColumn.AllowMove = false;
            this.colTotalCoast.OptionsColumn.AllowShowHide = false;
            this.colTotalCoast.OptionsColumn.AllowSize = false;
            this.colTotalCoast.OptionsColumn.ReadOnly = true;
            this.colTotalCoast.Visible = true;
            this.colTotalCoast.VisibleIndex = 6;
            // 
            // colId
            // 
            this.colId.AppearanceCell.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            this.colId.AppearanceCell.Options.UseFont = true;
            this.colId.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            this.colId.AppearanceHeader.Options.UseFont = true;
            this.colId.FieldName = "Id";
            this.colId.Name = "colId";
            // 
            // colTableId
            // 
            this.colTableId.AppearanceCell.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            this.colTableId.AppearanceCell.Options.UseFont = true;
            this.colTableId.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            this.colTableId.AppearanceHeader.Options.UseFont = true;
            this.colTableId.FieldName = "TableId";
            this.colTableId.Name = "colTableId";
            // 
            // colTableNumber
            // 
            this.colTableNumber.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colTableNumber.AppearanceCell.Options.UseFont = true;
            this.colTableNumber.AppearanceCell.Options.UseTextOptions = true;
            this.colTableNumber.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTableNumber.AppearanceHeader.BackColor = System.Drawing.Color.Silver;
            this.colTableNumber.AppearanceHeader.BackColor2 = System.Drawing.Color.Silver;
            this.colTableNumber.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colTableNumber.AppearanceHeader.Options.UseBackColor = true;
            this.colTableNumber.AppearanceHeader.Options.UseFont = true;
            this.colTableNumber.AppearanceHeader.Options.UseTextOptions = true;
            this.colTableNumber.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTableNumber.Caption = "رقم الطاولة";
            this.colTableNumber.FieldName = "TableNumber";
            this.colTableNumber.Name = "colTableNumber";
            this.colTableNumber.OptionsColumn.AllowEdit = false;
            this.colTableNumber.OptionsColumn.AllowFocus = false;
            this.colTableNumber.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colTableNumber.OptionsColumn.AllowMove = false;
            this.colTableNumber.OptionsColumn.AllowShowHide = false;
            this.colTableNumber.OptionsColumn.AllowSize = false;
            this.colTableNumber.OptionsColumn.ReadOnly = true;
            this.colTableNumber.Visible = true;
            this.colTableNumber.VisibleIndex = 0;
            this.colTableNumber.Width = 128;
            // 
            // colTableType
            // 
            this.colTableType.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colTableType.AppearanceCell.Options.UseFont = true;
            this.colTableType.AppearanceCell.Options.UseTextOptions = true;
            this.colTableType.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTableType.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colTableType.AppearanceHeader.Options.UseFont = true;
            this.colTableType.AppearanceHeader.Options.UseTextOptions = true;
            this.colTableType.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTableType.Caption = "نوع الطاولة";
            this.colTableType.FieldName = "TableType";
            this.colTableType.Name = "colTableType";
            this.colTableType.OptionsColumn.AllowEdit = false;
            this.colTableType.OptionsColumn.AllowFocus = false;
            this.colTableType.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colTableType.OptionsColumn.AllowMove = false;
            this.colTableType.OptionsColumn.AllowShowHide = false;
            this.colTableType.OptionsColumn.AllowSize = false;
            this.colTableType.OptionsColumn.ReadOnly = true;
            this.colTableType.Visible = true;
            this.colTableType.VisibleIndex = 1;
            this.colTableType.Width = 128;
            // 
            // colHourPrice
            // 
            this.colHourPrice.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colHourPrice.AppearanceCell.Options.UseFont = true;
            this.colHourPrice.AppearanceCell.Options.UseTextOptions = true;
            this.colHourPrice.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colHourPrice.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colHourPrice.AppearanceHeader.Options.UseFont = true;
            this.colHourPrice.AppearanceHeader.Options.UseTextOptions = true;
            this.colHourPrice.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colHourPrice.Caption = "سعر الساعة";
            this.colHourPrice.FieldName = "HourPrice";
            this.colHourPrice.Name = "colHourPrice";
            this.colHourPrice.OptionsColumn.AllowEdit = false;
            this.colHourPrice.OptionsColumn.AllowMove = false;
            this.colHourPrice.OptionsColumn.AllowShowHide = false;
            this.colHourPrice.OptionsColumn.AllowSize = false;
            this.colHourPrice.OptionsColumn.ReadOnly = true;
            this.colHourPrice.Visible = true;
            this.colHourPrice.VisibleIndex = 5;
            // 
            // colFromTime
            // 
            this.colFromTime.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colFromTime.AppearanceCell.Options.UseFont = true;
            this.colFromTime.AppearanceCell.Options.UseTextOptions = true;
            this.colFromTime.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFromTime.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colFromTime.AppearanceHeader.Options.UseFont = true;
            this.colFromTime.AppearanceHeader.Options.UseTextOptions = true;
            this.colFromTime.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFromTime.Caption = "من";
            this.colFromTime.ColumnEdit = this.repositoryItemTimeEdit1;
            this.colFromTime.DisplayFormat.FormatString = "t";
            this.colFromTime.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFromTime.FieldName = "FromTime";
            this.colFromTime.Name = "colFromTime";
            this.colFromTime.OptionsColumn.AllowEdit = false;
            this.colFromTime.OptionsColumn.AllowFocus = false;
            this.colFromTime.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colFromTime.OptionsColumn.AllowMove = false;
            this.colFromTime.OptionsColumn.AllowShowHide = false;
            this.colFromTime.OptionsColumn.AllowSize = false;
            this.colFromTime.OptionsColumn.ReadOnly = true;
            this.colFromTime.UnboundType = DevExpress.Data.UnboundColumnType.DateTime;
            this.colFromTime.Visible = true;
            this.colFromTime.VisibleIndex = 2;
            this.colFromTime.Width = 128;
            // 
            // repositoryItemTimeEdit1
            // 
            this.repositoryItemTimeEdit1.AutoHeight = false;
            this.repositoryItemTimeEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemTimeEdit1.DisplayFormat.FormatString = "t";
            this.repositoryItemTimeEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemTimeEdit1.EditFormat.FormatString = "d";
            this.repositoryItemTimeEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemTimeEdit1.Mask.EditMask = "g";
            this.repositoryItemTimeEdit1.Name = "repositoryItemTimeEdit1";
            // 
            // colToTime
            // 
            this.colToTime.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colToTime.AppearanceCell.Options.UseFont = true;
            this.colToTime.AppearanceCell.Options.UseTextOptions = true;
            this.colToTime.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colToTime.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colToTime.AppearanceHeader.Options.UseFont = true;
            this.colToTime.AppearanceHeader.Options.UseTextOptions = true;
            this.colToTime.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colToTime.Caption = "الي";
            this.colToTime.ColumnEdit = this.repositoryItemTimeEdit2;
            this.colToTime.FieldName = "ToTime";
            this.colToTime.Name = "colToTime";
            this.colToTime.OptionsColumn.AllowEdit = false;
            this.colToTime.OptionsColumn.AllowFocus = false;
            this.colToTime.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colToTime.OptionsColumn.AllowMove = false;
            this.colToTime.OptionsColumn.AllowShowHide = false;
            this.colToTime.OptionsColumn.AllowSize = false;
            this.colToTime.OptionsColumn.ReadOnly = true;
            this.colToTime.Visible = true;
            this.colToTime.VisibleIndex = 3;
            this.colToTime.Width = 128;
            // 
            // repositoryItemTimeEdit2
            // 
            this.repositoryItemTimeEdit2.AutoHeight = false;
            this.repositoryItemTimeEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemTimeEdit2.Mask.EditMask = "t";
            this.repositoryItemTimeEdit2.Name = "repositoryItemTimeEdit2";
            // 
            // colPeriod
            // 
            this.colPeriod.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colPeriod.AppearanceCell.Options.UseFont = true;
            this.colPeriod.AppearanceCell.Options.UseTextOptions = true;
            this.colPeriod.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPeriod.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.colPeriod.AppearanceHeader.Options.UseFont = true;
            this.colPeriod.AppearanceHeader.Options.UseTextOptions = true;
            this.colPeriod.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPeriod.Caption = "المدة";
            this.colPeriod.FieldName = "Period";
            this.colPeriod.Name = "colPeriod";
            this.colPeriod.OptionsColumn.AllowEdit = false;
            this.colPeriod.OptionsColumn.AllowFocus = false;
            this.colPeriod.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colPeriod.OptionsColumn.AllowMove = false;
            this.colPeriod.OptionsColumn.AllowShowHide = false;
            this.colPeriod.OptionsColumn.AllowSize = false;
            this.colPeriod.OptionsColumn.ReadOnly = true;
            this.colPeriod.Visible = true;
            this.colPeriod.VisibleIndex = 4;
            // 
            // startColumn1
            // 
            this.startColumn1.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startColumn1.AppearanceCell.Options.UseFont = true;
            this.startColumn1.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.startColumn1.AppearanceHeader.Options.UseFont = true;
            this.startColumn1.Caption = "وقت البدء";
            this.startColumn1.ColumnEdit = this.startButtonEdit1;
            this.startColumn1.Name = "startColumn1";
            this.startColumn1.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.startColumn1.OptionsColumn.AllowMove = false;
            this.startColumn1.OptionsColumn.AllowShowHide = false;
            this.startColumn1.OptionsColumn.AllowSize = false;
            this.startColumn1.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.startColumn1.OptionsColumn.FixedWidth = true;
            this.startColumn1.Visible = true;
            this.startColumn1.VisibleIndex = 7;
            this.startColumn1.Width = 105;
            // 
            // startButtonEdit1
            // 
            this.startButtonEdit1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.startButtonEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, global::MyClub.Properties.Resources.media_32x32, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "strart", null, null, true)});
            this.startButtonEdit1.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003;
            this.startButtonEdit1.Name = "startButtonEdit1";
            this.startButtonEdit1.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.startButtonEdit1.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.startButtonEdit1_ButtonClick);
            this.startButtonEdit1.Click += new System.EventHandler(this.startButtonEdit1_Click);
            // 
            // stopColumn2
            // 
            this.stopColumn2.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stopColumn2.AppearanceCell.Options.UseFont = true;
            this.stopColumn2.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.stopColumn2.AppearanceHeader.Options.UseFont = true;
            this.stopColumn2.Caption = "وقت الانتهاء";
            this.stopColumn2.ColumnEdit = this.endButtonEdit2;
            this.stopColumn2.Name = "stopColumn2";
            this.stopColumn2.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.stopColumn2.OptionsColumn.AllowMove = false;
            this.stopColumn2.OptionsColumn.AllowShowHide = false;
            this.stopColumn2.OptionsColumn.AllowSize = false;
            this.stopColumn2.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.stopColumn2.OptionsColumn.FixedWidth = true;
            this.stopColumn2.Visible = true;
            this.stopColumn2.VisibleIndex = 8;
            this.stopColumn2.Width = 133;
            // 
            // endButtonEdit2
            // 
            this.endButtonEdit2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.endButtonEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, global::MyClub.Properties.Resources.historyitem_32x32, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject5, serializableAppearanceObject6, serializableAppearanceObject7, serializableAppearanceObject8, "stop", null, null, true)});
            this.endButtonEdit2.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003;
            this.endButtonEdit2.Name = "endButtonEdit2";
            this.endButtonEdit2.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.endButtonEdit2.Click += new System.EventHandler(this.endButtonEdit2_Click);
            // 
            // saveColumn1
            // 
            this.saveColumn1.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveColumn1.AppearanceCell.Options.UseFont = true;
            this.saveColumn1.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.saveColumn1.AppearanceHeader.Options.UseFont = true;
            this.saveColumn1.AppearanceHeader.Options.UseTextOptions = true;
            this.saveColumn1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.saveColumn1.Caption = "حفظ";
            this.saveColumn1.ColumnEdit = this.saveButtonEdit1;
            this.saveColumn1.Name = "saveColumn1";
            this.saveColumn1.OptionsColumn.AllowMove = false;
            this.saveColumn1.OptionsColumn.AllowShowHide = false;
            this.saveColumn1.OptionsColumn.AllowSize = false;
            this.saveColumn1.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.saveColumn1.OptionsColumn.FixedWidth = true;
            this.saveColumn1.Visible = true;
            this.saveColumn1.VisibleIndex = 9;
            this.saveColumn1.Width = 107;
            // 
            // saveButtonEdit1
            // 
            this.saveButtonEdit1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.saveButtonEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, global::MyClub.Properties.Resources.saveto_32x32, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject9, serializableAppearanceObject10, serializableAppearanceObject11, serializableAppearanceObject12, "save", null, null, true)});
            this.saveButtonEdit1.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003;
            this.saveButtonEdit1.Name = "saveButtonEdit1";
            this.saveButtonEdit1.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.saveButtonEdit1.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.saveButtonEdit1_ButtonClick);
            // 
            // BookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1227, 489);
            this.ControlBox = false;
            this.Controls.Add(this.gridControl1);
            this.Name = "BookingForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "حجز طاولة";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BookingForm_FormClosing);
            this.Load += new System.EventHandler(this.BookingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookingModelBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTimeEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTimeEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.startButtonEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.endButtonEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveButtonEdit1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.BindingSource bookingModelBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colId;
        private DevExpress.XtraGrid.Columns.GridColumn colTableId;
        private DevExpress.XtraGrid.Columns.GridColumn colTableNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colTableType;
        private DevExpress.XtraGrid.Columns.GridColumn colFromTime;
        private DevExpress.XtraGrid.Columns.GridColumn colToTime;
        private DevExpress.XtraGrid.Columns.GridColumn colPeriod;
        private DevExpress.XtraGrid.Columns.GridColumn startColumn1;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit startButtonEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn stopColumn2;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit endButtonEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn saveColumn1;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit saveButtonEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit repositoryItemTimeEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit repositoryItemTimeEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colHourPrice;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalCoast;
    }
}