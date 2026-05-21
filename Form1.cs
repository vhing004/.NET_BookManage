using System.Data;
using Microsoft.Data.Sqlite; // Nếu dùng System.Data.SQLite

namespace Quanlysach
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // thêm sách
            //Cách xủa lý thêm text từ textbox vào datagridview

            // khi nhấp nút thêm sách
            // nhập các thông tin sách từ các textbox vào gridview             string bookId = textBox2.Text;


            string bookId = textBoxBookName.Text;
            string bookName = textBoxBookName.Text;
            string author = textBoxAuthor.Text;
            string category = comboBoxCat.Text;//comboBoxCat.SelectedItem?.ToString() ?? "";
            string publishYear = textBoxpublishYear.Text;
            string publisher = textBoxpublisher.Text;
            string description = textBoxdescription.Text;
            //string BookCat = comboBoxCat.Text;
            // Kiểm tra nếu các thông tin bắt buộc đã được nhập
            if (string.IsNullOrWhiteSpace(bookId) || string.IsNullOrWhiteSpace(bookName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã sách và Tên sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            // Thêm một dòng mới vào DataGridView
            int newRowIndex = dataGridView1.Rows.Add();
            DataGridViewRow newRow = dataGridView1.Rows[newRowIndex];
            // tính STT
            string ColOrder = (dataGridView1.RowCount - 1).ToString();

            newRow.Cells["ColumnOrder"].Value = ColOrder;
            newRow.Cells["ColumnBookID"].Value = bookId;
            newRow.Cells["ColumnBookID"].Value = bookId;
            newRow.Cells["ColumnBookName"].Value = bookName;
            newRow.Cells["ColumnAuthor"].Value = author;
            newRow.Cells["ColumnCat"].Value = category;
            newRow.Cells["ColumnPYear"].Value = publishYear; // Mặc định trạng thái là "Sẵn sàng"
                                                             // số cột chưa đúng

            // Xoá trắng các textbox sau khi thêm
            textBoxbookId.Clear();
            textBoxBookName.Clear();
            textBoxAuthor.Clear();
            comboBoxCat.SelectedIndex = -1; // Reset combobox
            textBoxpublishYear.Clear();
            textBoxpublisher.Clear();
            textBoxdescription.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // sửa sách cập nhật thông tin sách dòng hiện tại trong datagridview
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                // Cập nhật thông tin từ các textbox vào dòng đã chọn
                selectedRow.Cells["ColumnBookID"].Value = textBoxbookId.Text;
                selectedRow.Cells["ColumnBookName"].Value = textBoxBookName.Text;
                selectedRow.Cells["ColumnAuthor"].Value = textBoxAuthor.Text;
                selectedRow.Cells["ColumnCat"].Value = comboBoxCat.SelectedItem?.ToString() ?? "";
                selectedRow.Cells["ColumnPYear"].Value = textBoxpublishYear.Text;
                selectedRow.Cells["ColumnPublish"].Value = textBoxpublisher.Text;
                selectedRow.Cells["ColumnDesc"].Value = textBoxdescription.Text;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // xóa sách xóa dòng hiện tại trong datagridview
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.Remove(row);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Chưa chọn dòng, không phải chọn cell", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // lưu dữ liệu datagridview vào file text tab delimited
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Lưu dữ liệu sách";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                        {
                            // Ghi tiêu đề cột
                            List<string> columnNames = new List<string>();
                            foreach (DataGridViewColumn column in dataGridView1.Columns)
                            {
                                columnNames.Add(column.HeaderText);
                            }
                            writer.WriteLine(string.Join("\t", columnNames));
                            // Ghi dữ liệu từng dòng
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (!row.IsNewRow) // Bỏ qua dòng mới
                                {
                                    List<string> cellValues = new List<string>();
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        cellValues.Add(cell.Value?.ToString() ?? "");
                                    }
                                    writer.WriteLine(string.Join("\t", cellValues));
                                }
                            }
                        }
                        MessageBox.Show("Dữ liệu đã được lưu thành công.", "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận trước khi đóng form
            var result = MessageBox.Show(
                "Bạn có thực sự muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Cảm ơn bạn đã sử dụng ứng dụng! Hẹn gặp lại.", "Tạm biệt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // tải file text tab delimited vào datagridview
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.Title = "Mở dữ liệu sách";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        dataGridView1.Rows.Clear(); // Xoá dữ liệu hiện tại trong DataGridView
                        using (StreamReader reader = new StreamReader(openFileDialog.FileName))
                        {
                            string headerLine = reader.ReadLine(); // Đọc dòng tiêu đề cột
                            if (headerLine != null)
                            {
                                string[] headers = headerLine.Split('\t');
                                // Kiểm tra nếu số cột trong file khớp với số cột trong DataGridView
                                if (headers.Length == dataGridView1.Columns.Count)
                                {
                                    string line;
                                    while ((line = reader.ReadLine()) != null)
                                    {
                                        string[] values = line.Split('\t');
                                        if (values.Length == dataGridView1.Columns.Count)
                                        {
                                            dataGridView1.Rows.Add(values);
                                        }
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Số cột trong file không khớp với số cột trong bảng.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        MessageBox.Show("Dữ liệu đã được tải thành công.", "Tải thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            // lấy dữ liệu từ dòng hiện tại trong datagridview vào các textbox
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                textBoxbookId.Text = selectedRow.Cells["ColumnBookID"].Value?.ToString() ?? "";
                textBoxBookName.Text = selectedRow.Cells["ColumnBookName"].Value?.ToString() ?? "";
                textBoxAuthor.Text = selectedRow.Cells["ColumnAuthor"].Value?.ToString() ?? "";
                comboBoxCat.SelectedItem = selectedRow.Cells["ColumnCat"].Value?.ToString() ?? "";
                textBoxpublishYear.Text = selectedRow.Cells["ColumnPYear"].Value?.ToString() ?? "";
                textBoxpublisher.Text = selectedRow.Cells["ColumnPublish"].Value?.ToString() ?? "";
                textBoxdescription.Text = selectedRow.Cells["ColumnDesc"].Value?.ToString() ?? "";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Lưu dữ liệu datagridview vào file xml kèm schema
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveFileDialog.Title = "Lưu dữ liệu sách dưới dạng XML";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataTable dataTable = new DataTable("Books");

                        // Thêm các cột vào DataTable
                        foreach (DataGridViewColumn column in dataGridView1.Columns)
                        {
                            dataTable.Columns.Add(column.HeaderText, typeof(string));
                        }
                        // Thêm các dòng từ DataGridView vào DataTable
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow) // Bỏ qua dòng mới
                            {
                                DataRow dataRow = dataTable.NewRow();
                                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                                {
                                    dataRow[i] = row.Cells[i].Value?.ToString() ?? "";
                                }
                                dataTable.Rows.Add(dataRow);
                            }
                        }
                        // Ghi DataTable vào file XML kèm schema
                        dataTable.WriteXml(saveFileDialog.FileName, XmlWriteMode.WriteSchema);
                        MessageBox.Show("Dữ liệu đã được lưu thành công dưới dạng XML.", "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void button6_Click(object sender, EventArgs e)
        {
            // mở file xml vào datagridview
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openFileDialog.Title = "Mở dữ liệu sách từ file XML";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //try
                    //{
                    DataTable dataTable = new DataTable();
                    dataTable.ReadXml(openFileDialog.FileName);

                    if (dataTable.Columns.Count == 0)
                    {
                        MessageBox.Show("File XML không hợp lệ hoặc không có dữ liệu.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    dataGridView1.Rows.Clear(); // Xoá dữ liệu hiện tại trong DataGridView

                    // Kiểm tra nếu số cột trong file khớp với số cột trong DataGridView
                    if (dataTable.Columns.Count == dataGridView1.Columns.Count)
                    {
                        foreach (DataRow dataRow in dataTable.Rows)
                        {
                            List<string> cellValues = new List<string>();
                            foreach (var item in dataRow.ItemArray)
                            {
                                cellValues.Add(item?.ToString() ?? "");
                            }
                            dataGridView1.Rows.Add(cellValues.ToArray());
                        }
                        MessageBox.Show("Dữ liệu đã được tải thành công từ file XML.", "Tải thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Số cột trong file không khớp với số cột trong bảng.\nHãy kiểm tra lại cấu trúc file XML.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    /*        }

                    catch (Exception ex)
                        {
                            MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}\nCó thể file XML không có schema hoặc cấu trúc không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    */
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // lưu dữ liêu datagridview vào file json
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                saveFileDialog.Title = "Lưu dữ liệu sách dưới dạng JSON";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<Dictionary<string, string>> rowsList = new List<Dictionary<string, string>>();
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow) // Bỏ qua dòng mới
                            {
                                Dictionary<string, string> rowDict = new Dictionary<string, string>();
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    string columnName = dataGridView1.Columns[cell.ColumnIndex].HeaderText;
                                    rowDict[columnName] = cell.Value?.ToString() ?? "";
                                }
                                rowsList.Add(rowDict);
                            }
                        }
                        string jsonString = System.Text.Json.JsonSerializer.Serialize(rowsList, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(saveFileDialog.FileName, jsonString);
                        MessageBox.Show("Dữ liệu đã được lưu thành công dưới dạng JSON.", "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // mở file json vào datagridview
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                openFileDialog.Title = "Mở dữ liệu sách từ file JSON";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string jsonString = File.ReadAllText(openFileDialog.FileName);
                        var rowsList = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(jsonString);
                        if (rowsList == null || rowsList.Count == 0)
                        {
                            MessageBox.Show("File JSON không hợp lệ hoặc không có dữ liệu.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        dataGridView1.Rows.Clear(); // Xoá dữ liệu hiện tại trong DataGridView
                        // Kiểm tra nếu số cột trong file khớp với số cột trong DataGridView
                        if (rowsList[0].Count == dataGridView1.Columns.Count)
                        {
                            foreach (var rowDict in rowsList)
                            {
                                List<string> cellValues = new List<string>();
                                foreach (DataGridViewColumn column in dataGridView1.Columns)
                                {
                                    rowDict.TryGetValue(column.HeaderText, out string value);
                                    cellValues.Add(value ?? "");
                                }
                                dataGridView1.Rows.Add(cellValues.ToArray());
                            }
                            MessageBox.Show("Dữ liệu đã được tải thành công từ file JSON.", "Tải thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Số cột trong file không khớp với số cột trong bảng.\nHãy kiểm tra lại cấu trúc file JSON.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}\nCó thể file JSON không đúng định dạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            /*
             * SELECT "_rowid_",* FROM "main"."Book" LIMIT 0, 4999;
             * 
             * INSERT INTO "main"."Book"("STT","MASACH","TENSACH","TACGIA","THELOAI","NAMXUATBAN","NHAXUATBAN","MOTA") VALUES (NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL);
UPDATE "main"."Book" SET "MASACH"=? WHERE "_rowid_"='2'
UPDATE "main"."Book" SET "TENSACH"=? WHERE "_rowid_"='2'
UPDATE "main"."Book" SET "TACGIA"=? WHERE "_rowid_"='2'
UPDATE "main"."Book" SET "THELOAI"=? WHERE "_rowid_"='2'
UPDATE "main"."Book" SET "NAMXUATBAN"=? WHERE "_rowid_"='2'
UPDATE "main"."Book" SET "NHAXUATBAN"=? WHERE "_rowid_"='2'
UPDATE "main"."Book" SET "MOTA"=? WHERE "_rowid_"='2'*/

            // kết nối db sach.db sqlite3   bảng Book tải dữ liệu từ db vào datagridview
            //string dbPath = "quanlysach.db"; // Đường dẫn đến file cơ sở dữ liệu SQLite

            //xóa hết các cột cũ của datagridview nếu cột khác sẽ báo lỗi, các cột mới đúng tên truòng

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            // Thêm các cột vào DataGridView
            //INSERT INTO "main"."Book"("STT","MASACH","TENSACH","TACGIA","THELOAI","NAMXUATBAN","NHAXUATBAN","MOTA") VALUES (NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL);
            dataGridView1.Columns.Add("ColumnOrder", "STT");

            dataGridView1.Columns.Add("ColumnBookID", "MASACH");
            dataGridView1.Columns.Add("ColumnBookName", "TENSACH");
            dataGridView1.Columns.Add("ColumnAuthor", "TACGIA");
            dataGridView1.Columns.Add("ColumnCat", "THELOAI");
            dataGridView1.Columns.Add("ColumnPYear", "NAMXUATBAN");
            dataGridView1.Columns.Add("ColumnPublish", "NHAXUATBAN");
            dataGridView1.Columns.Add("ColumnDesc", "MOTA");


            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quanlysach.db"); // Đường dẫn đầy đủ đến file cơ sở dữ liệu SQLite
            if (!File.Exists(dbPath))
            {
                MessageBox.Show("Không tìm thấy file cơ sở dữ liệu SQLite tại đường dẫn: " + dbPath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string connectionString = $"Data Source={dbPath}";

            using (var connection = new SqliteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM Book";
                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        dataGridView1.Rows.Clear();
                        // Đọc dữ liệu từng dòng
                        while (reader.Read())
                        {
                            var cellValues = new List<string>();
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                string columnName = dataGridView1.Columns[i].HeaderText;
                                cellValues.Add(reader[columnName]?.ToString() ?? "");
                            }
                            dataGridView1.Rows.Add(cellValues.ToArray());
                        }
                    }
                    MessageBox.Show("Dữ liệu đã được tải thành công từ cơ sở dữ liệu SQLite.", "Tải thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải dữ liệu từ cơ sở dữ liệu SQLite: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSQLiteADD_Click(object sender, EventArgs e)
        {
            // lấy thông tin từ textbox thêm vào db sqlite3
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quanlysach.db"); // Đường dẫn đầy đủ đến file cơ sở dữ liệu SQLite
            if (!File.Exists(dbPath))
            {
                MessageBox.Show("Không tìm thấy file cơ sở dữ liệu SQLite tại đường dẫn: " + dbPath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string connectionString = $"Data Source={dbPath}";
            using (var connection = new SqliteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string insertQuery = "INSERT INTO Book (MASACH, TENSACH, TACGIA, THELOAI, NAMXUATBAN, NHAXUATBAN, MOTA) " +
                                         "VALUES (@MASACH, @TENSACH, @TACGIA, @THELOAI, @NAMXUATBAN, @NHAXUATBAN, @MOTA)";
                    using (var command = new SqliteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@MASACH", textBoxbookId.Text);
                        command.Parameters.AddWithValue("@TENSACH", textBoxBookName.Text);
                        command.Parameters.AddWithValue("@TACGIA", textBoxAuthor.Text);
                        command.Parameters.AddWithValue("@THELOAI", comboBoxCat.SelectedItem?.ToString() ?? "");
                        command.Parameters.AddWithValue("@NAMXUATBAN", textBoxpublishYear.Text);
                        command.Parameters.AddWithValue("@NHAXUATBAN", textBoxpublisher.Text);
                        command.Parameters.AddWithValue("@MOTA", textBoxdescription.Text);
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã thêm sách vào cơ sở dữ liệu SQLite thành công.", "Thêm thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không thể thêm sách vào cơ sở dữ liệu SQLite.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    // lấy dữ liệu mới nhất từ db vào datagridview
                    button9_Click(sender, e);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi thêm sách vào cơ sở dữ liệu SQLite: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void buttonSQLiteUpdate_Click(object sender, EventArgs e)
        {
            // cập nhật thông tin sách từ textbox vào db sqlite3 dựa vào MASACH
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quanlysach.db"); // Đường dẫn đầy đủ đến file cơ sở dữ liệu SQLite
            if (!File.Exists(dbPath))
            {
                MessageBox.Show("Không tìm thấy file cơ sở dữ liệu SQLite tại đường dẫn: " + dbPath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string connectionString = $"Data Source={dbPath}";
            using (var connection = new SqliteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string updateQuery = "UPDATE Book SET TENSACH = @TENSACH, TACGIA = @TACGIA, THELOAI = @THELOAI, " +
                                         "NAMXUATBAN = @NAMXUATBAN, NHAXUATBAN = @NHAXUATBAN, MOTA = @MOTA " +
                                         "WHERE MASACH = @MASACH";
                    using (var command = new SqliteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@MASACH", textBoxbookId.Text);
                        command.Parameters.AddWithValue("@TENSACH", textBoxBookName.Text);
                        command.Parameters.AddWithValue("@TACGIA", textBoxAuthor.Text);
                        command.Parameters.AddWithValue("@THELOAI", comboBoxCat.SelectedItem?.ToString() ?? "");
                        command.Parameters.AddWithValue("@NAMXUATBAN", textBoxpublishYear.Text);
                        command.Parameters.AddWithValue("@NHAXUATBAN", textBoxpublisher.Text);
                        command.Parameters.AddWithValue("@MOTA", textBoxdescription.Text);
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã cập nhật sách trong cơ sở dữ liệu SQLite thành công.", "Cập nhật thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không thể tìm thấy sách để cập nhật trong cơ sở dữ liệu SQLite.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    // lấy dữ liệu mới nhất từ db vào datagridview
                    button9_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi cập nhật sách trong cơ sở dữ liệu SQLite: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // lấy dữ liệu mới nhất từ db vào datagridview
            button9_Click(sender, e);

        }

        private void buttonSQLiteDelete_Click(object sender, EventArgs e)
        {
            // xóa sách từ db sqlite3 dựa vào MASACH
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quanlysach.db"); // Đường dẫn đầy đủ đến file cơ sở dữ liệu SQLite
            if (!File.Exists(dbPath))
            {
                MessageBox.Show("Không tìm thấy file cơ sở dữ liệu SQLite tại đường dẫn: " + dbPath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string connectionString = $"Data Source={dbPath}";
            using (var connection = new SqliteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string deleteQuery = "DELETE FROM Book WHERE MASACH = @MASACH";
                    using (var command = new SqliteCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@MASACH", textBoxbookId.Text);
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã xóa sách khỏi cơ sở dữ liệu SQLite thành công.", "Xóa thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không thể tìm thấy sách để xóa trong cơ sở dữ liệu SQLite.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    // lấy dữ liệu mới nhất từ db vào datagridview
                    button9_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa sách khỏi cơ sở dữ liệu SQLite: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // lấy dữ liệu mới nhất từ db vào datagridview
            button9_Click(sender, e);
        }
    }
}
