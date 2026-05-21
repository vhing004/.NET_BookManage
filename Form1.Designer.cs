namespace Quanlysach
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            sáchToolStripMenuItem = new ToolStripMenuItem();
            độcGiảToolStripMenuItem = new ToolStripMenuItem();
            mượnTrảToolStripMenuItem = new ToolStripMenuItem();
            báoCáoToolStripMenuItem = new ToolStripMenuItem();
            trợGiúpToolStripMenuItem = new ToolStripMenuItem();
            tácGiảToolStripMenuItem = new ToolStripMenuItem();
            trợGiứpToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            buttonCancel = new Button();
            buttonSave = new Button();
            textBoxbookId = new TextBox();
            textBoxBookName = new TextBox();
            textBoxAuthor = new TextBox();
            textBoxpublishYear = new TextBox();
            textBoxpublisher = new TextBox();
            textBoxdescription = new TextBox();
            dataGridView1 = new DataGridView();
            ColumnOrder = new DataGridViewTextBoxColumn();
            ColumnBookID = new DataGridViewTextBoxColumn();
            ColumnBookName = new DataGridViewTextBoxColumn();
            ColumnAuthor = new DataGridViewTextBoxColumn();
            ColumnCat = new DataGridViewTextBoxColumn();
            ColumnPYear = new DataGridViewTextBoxColumn();
            ColumnPublish = new DataGridViewTextBoxColumn();
            ColumnDesc = new DataGridViewTextBoxColumn();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            comboBoxCat = new ComboBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            groupBox1 = new GroupBox();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            buttonSQLiteDelete = new Button();
            buttonSQLiteUpdate = new Button();
            buttonSQLiteADD = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            statusStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, sáchToolStripMenuItem, độcGiảToolStripMenuItem, mượnTrảToolStripMenuItem, báoCáoToolStripMenuItem, trợGiúpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(975, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, thoátToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(104, 22);
            openToolStripMenuItem.Text = "Mở";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(104, 22);
            saveToolStripMenuItem.Text = "Lưu";
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(104, 22);
            thoátToolStripMenuItem.Text = "Thoát";
            // 
            // sáchToolStripMenuItem
            // 
            sáchToolStripMenuItem.Name = "sáchToolStripMenuItem";
            sáchToolStripMenuItem.Size = new Size(44, 20);
            sáchToolStripMenuItem.Text = "Sách";
            // 
            // độcGiảToolStripMenuItem
            // 
            độcGiảToolStripMenuItem.Name = "độcGiảToolStripMenuItem";
            độcGiảToolStripMenuItem.Size = new Size(59, 20);
            độcGiảToolStripMenuItem.Text = "Độc giả";
            // 
            // mượnTrảToolStripMenuItem
            // 
            mượnTrảToolStripMenuItem.Name = "mượnTrảToolStripMenuItem";
            mượnTrảToolStripMenuItem.Size = new Size(77, 20);
            mượnTrảToolStripMenuItem.Text = "Mượn / Trả";
            // 
            // báoCáoToolStripMenuItem
            // 
            báoCáoToolStripMenuItem.Name = "báoCáoToolStripMenuItem";
            báoCáoToolStripMenuItem.Size = new Size(61, 20);
            báoCáoToolStripMenuItem.Text = "Báo cáo";
            // 
            // trợGiúpToolStripMenuItem
            // 
            trợGiúpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tácGiảToolStripMenuItem, trợGiứpToolStripMenuItem });
            trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            trợGiúpToolStripMenuItem.Size = new Size(62, 20);
            trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // tácGiảToolStripMenuItem
            // 
            tácGiảToolStripMenuItem.Name = "tácGiảToolStripMenuItem";
            tácGiảToolStripMenuItem.Size = new Size(117, 22);
            tácGiảToolStripMenuItem.Text = "Tác giả";
            // 
            // trợGiứpToolStripMenuItem
            // 
            trợGiứpToolStripMenuItem.Name = "trợGiứpToolStripMenuItem";
            trợGiứpToolStripMenuItem.Size = new Size(117, 22);
            trợGiứpToolStripMenuItem.Text = "Trợ giứp";
            // 
            // button1
            // 
            button1.Location = new Point(15, 22);
            button1.Name = "button1";
            button1.Size = new Size(96, 25);
            button1.TabIndex = 1;
            button1.Text = "Thêm phiếu mượn";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(117, 22);
            button2.Name = "button2";
            button2.Size = new Size(48, 25);
            button2.TabIndex = 1;
            button2.Text = "Sửa";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(171, 22);
            button3.Name = "button3";
            button3.Size = new Size(48, 25);
            button3.TabIndex = 1;
            button3.Text = "Xóa";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCancel.Location = new Point(643, 511);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(53, 27);
            buttonCancel.TabIndex = 2;
            buttonCancel.Text = "Hủy";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSave.Location = new Point(19, 511);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(53, 27);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Lưu";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // textBoxbookId
            // 
            textBoxbookId.Location = new Point(97, 26);
            textBoxbookId.Name = "textBoxbookId";
            textBoxbookId.Size = new Size(73, 23);
            textBoxbookId.TabIndex = 4;
            // 
            // textBoxBookName
            // 
            textBoxBookName.Location = new Point(282, 26);
            textBoxBookName.Name = "textBoxBookName";
            textBoxBookName.Size = new Size(241, 23);
            textBoxBookName.TabIndex = 4;
            // 
            // textBoxAuthor
            // 
            textBoxAuthor.Location = new Point(97, 55);
            textBoxAuthor.Name = "textBoxAuthor";
            textBoxAuthor.Size = new Size(73, 23);
            textBoxAuthor.TabIndex = 4;
            // 
            // textBoxpublishYear
            // 
            textBoxpublishYear.Location = new Point(97, 84);
            textBoxpublishYear.Name = "textBoxpublishYear";
            textBoxpublishYear.Size = new Size(73, 23);
            textBoxpublishYear.TabIndex = 4;
            // 
            // textBoxpublisher
            // 
            textBoxpublisher.Location = new Point(282, 84);
            textBoxpublisher.Name = "textBoxpublisher";
            textBoxpublisher.Size = new Size(222, 23);
            textBoxpublisher.TabIndex = 4;
            // 
            // textBoxdescription
            // 
            textBoxdescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxdescription.Location = new Point(18, 137);
            textBoxdescription.Multiline = true;
            textBoxdescription.Name = "textBoxdescription";
            textBoxdescription.Size = new Size(912, 63);
            textBoxdescription.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnOrder, ColumnBookID, ColumnBookName, ColumnAuthor, ColumnCat, ColumnPYear, ColumnPublish, ColumnDesc });
            dataGridView1.Location = new Point(18, 98);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.RowTemplate.Resizable = DataGridViewTriState.True;
            dataGridView1.Size = new Size(937, 166);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.RowEnter += dataGridView1_RowEnter;
            // 
            // ColumnOrder
            // 
            ColumnOrder.HeaderText = "STT";
            ColumnOrder.Name = "ColumnOrder";
            // 
            // ColumnBookID
            // 
            ColumnBookID.HeaderText = "Mã sách";
            ColumnBookID.Name = "ColumnBookID";
            // 
            // ColumnBookName
            // 
            ColumnBookName.HeaderText = "Tên sách";
            ColumnBookName.Name = "ColumnBookName";
            // 
            // ColumnAuthor
            // 
            ColumnAuthor.HeaderText = "Tác giả";
            ColumnAuthor.Name = "ColumnAuthor";
            // 
            // ColumnCat
            // 
            ColumnCat.HeaderText = "Thể loại";
            ColumnCat.Name = "ColumnCat";
            // 
            // ColumnPYear
            // 
            ColumnPYear.HeaderText = "Năm xuất Bản";
            ColumnPYear.Name = "ColumnPYear";
            // 
            // ColumnPublish
            // 
            ColumnPublish.HeaderText = "Nhà xuất bản";
            ColumnPublish.Name = "ColumnPublish";
            // 
            // ColumnDesc
            // 
            ColumnDesc.HeaderText = "Mô tả";
            ColumnDesc.Name = "ColumnDesc";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 29);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 6;
            label2.Text = "Mã sách";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(190, 34);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 6;
            label3.Text = "Tên sách";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 55);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 6;
            label4.Text = "Tác giả";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(190, 87);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 6;
            label5.Text = "Nhà xuất bản";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 113);
            label6.Name = "label6";
            label6.Size = new Size(38, 15);
            label6.TabIndex = 6;
            label6.Text = "Mô tả";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(205, 55);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 6;
            label7.Text = "Thể loại";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 84);
            label8.Name = "label8";
            label8.Size = new Size(82, 15);
            label8.TabIndex = 6;
            label8.Text = "Năm xuất bản";
            // 
            // comboBoxCat
            // 
            comboBoxCat.FormattingEnabled = true;
            comboBoxCat.Location = new Point(282, 52);
            comboBoxCat.Name = "comboBoxCat";
            comboBoxCat.Size = new Size(199, 23);
            comboBoxCat.TabIndex = 7;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 550);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(975, 22);
            statusStrip1.TabIndex = 8;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(99, 17);
            toolStripStatusLabel1.Text = "Tài khoản: Admin";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(112, 17);
            toolStripStatusLabel2.Text = "Hiển thị ngày tháng";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxbookId);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(textBoxdescription);
            groupBox1.Controls.Add(comboBoxCat);
            groupBox1.Controls.Add(textBoxBookName);
            groupBox1.Controls.Add(textBoxAuthor);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBoxpublishYear);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(textBoxpublisher);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(18, 279);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(937, 218);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chi tiết sách";
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button4.Location = new Point(80, 511);
            button4.Name = "button4";
            button4.Size = new Size(53, 27);
            button4.TabIndex = 2;
            button4.Text = "Mở file";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(148, 511);
            button5.Name = "button5";
            button5.Size = new Size(87, 27);
            button5.TabIndex = 10;
            button5.Text = "Lưu XML";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(244, 511);
            button6.Name = "button6";
            button6.Size = new Size(68, 27);
            button6.TabIndex = 11;
            button6.Text = "Mở XML";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(323, 511);
            button7.Name = "button7";
            button7.Size = new Size(91, 27);
            button7.TabIndex = 12;
            button7.Text = "Lưu JSON";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Location = new Point(420, 511);
            button8.Name = "button8";
            button8.Size = new Size(91, 27);
            button8.TabIndex = 12;
            button8.Text = "Mở JSON";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.Location = new Point(25, 22);
            button9.Name = "button9";
            button9.Size = new Size(80, 27);
            button9.TabIndex = 13;
            button9.Text = "Lấy dữ liệu";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(button3);
            groupBox2.Location = new Point(12, 27);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(235, 56);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thao tác với TXT";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(buttonSQLiteDelete);
            groupBox3.Controls.Add(buttonSQLiteUpdate);
            groupBox3.Controls.Add(buttonSQLiteADD);
            groupBox3.Controls.Add(button9);
            groupBox3.Location = new Point(275, 27);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(382, 55);
            groupBox3.TabIndex = 15;
            groupBox3.TabStop = false;
            groupBox3.Text = "SQLite";
            // 
            // buttonSQLiteDelete
            // 
            buttonSQLiteDelete.Location = new Point(283, 22);
            buttonSQLiteDelete.Name = "buttonSQLiteDelete";
            buttonSQLiteDelete.Size = new Size(75, 25);
            buttonSQLiteDelete.TabIndex = 15;
            buttonSQLiteDelete.Text = "Xóa";
            buttonSQLiteDelete.UseVisualStyleBackColor = true;
            buttonSQLiteDelete.Click += buttonSQLiteDelete_Click;
            // 
            // buttonSQLiteUpdate
            // 
            buttonSQLiteUpdate.Location = new Point(202, 22);
            buttonSQLiteUpdate.Name = "buttonSQLiteUpdate";
            buttonSQLiteUpdate.Size = new Size(75, 25);
            buttonSQLiteUpdate.TabIndex = 15;
            buttonSQLiteUpdate.Text = "Sửa";
            buttonSQLiteUpdate.UseVisualStyleBackColor = true;
            buttonSQLiteUpdate.Click += buttonSQLiteUpdate_Click;
            // 
            // buttonSQLiteADD
            // 
            buttonSQLiteADD.Location = new Point(111, 22);
            buttonSQLiteADD.Name = "buttonSQLiteADD";
            buttonSQLiteADD.Size = new Size(83, 25);
            buttonSQLiteADD.TabIndex = 14;
            buttonSQLiteADD.Text = "Thêm";
            buttonSQLiteADD.UseVisualStyleBackColor = true;
            buttonSQLiteADD.Click += buttonSQLiteADD_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(975, 572);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(groupBox1);
            Controls.Add(statusStrip1);
            Controls.Add(dataGridView1);
            Controls.Add(button4);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem sáchToolStripMenuItem;
        private ToolStripMenuItem độcGiảToolStripMenuItem;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private ToolStripMenuItem mượnTrảToolStripMenuItem;
        private ToolStripMenuItem báoCáoToolStripMenuItem;
        private ToolStripMenuItem trợGiúpToolStripMenuItem;
        private ToolStripMenuItem tácGiảToolStripMenuItem;
        private ToolStripMenuItem trợGiứpToolStripMenuItem;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button buttonCancel;
        private Button buttonSave;
        private TextBox textBoxbookId;
        private TextBox textBoxBookName;
        private TextBox textBoxAuthor;
        private TextBox textBoxpublishYear;
        private TextBox textBoxpublisher;
        private TextBox textBoxdescription;
        private DataGridView dataGridView1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox comboBoxCat;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn ColumnOrder;
        private DataGridViewTextBoxColumn ColumnBookID;
        private DataGridViewTextBoxColumn ColumnBookName;
        private DataGridViewTextBoxColumn ColumnAuthor;
        private DataGridViewTextBoxColumn ColumnCat;
        private DataGridViewTextBoxColumn ColumnPYear;
        private DataGridViewTextBoxColumn ColumnPublish;
        private DataGridViewTextBoxColumn ColumnDesc;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button buttonSQLiteDelete;
        private Button buttonSQLiteUpdate;
        private Button buttonSQLiteADD;
    }
}
