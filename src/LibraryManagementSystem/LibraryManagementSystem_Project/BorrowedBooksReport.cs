using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using System.IO;
using System.Drawing.Printing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public partial class BorrowedBooksReport : UserControl
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        private List<BorrowedReportModel> allRecords = new List<BorrowedReportModel>();

        public BorrowedBooksReport()
        {
            InitializeComponent();
            StyleDGV();
            LoadData();
        }

        // ── Load data from database ───────────────────────────────────
        private void LoadData()
        {
            allRecords.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    SELECT 
                        b.borrowedbook_id,
                        b.student_id,
                        b.member_id,
                        b.barcode,
                        bk.title,
                        b.borrowed_date,
                        b.return_status
                    FROM BorrowedBook b
                    LEFT JOIN Book bk ON b.barcode = bk.barcode
                    ORDER BY b.borrowedbook_id DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allRecords.Add(new BorrowedReportModel
                        {
                            BorrowID = Convert.ToInt32(reader["borrowedbook_id"]),
                            StudentID = reader["student_id"] == DBNull.Value ? null : reader["student_id"].ToString(),
                            MemberID = reader["member_id"] == DBNull.Value ? null : reader["member_id"].ToString(),
                            Barcode = reader["barcode"].ToString(),
                            Title = reader["title"] == DBNull.Value ? "" : reader["title"].ToString(),
                            BorrowedDate = Convert.ToDateTime(reader["borrowed_date"]),
                            Status = reader["return_status"].ToString()
                        });
                    }
                }
            }

            ApplyFilters();
        }

        // ── Apply all filters and populate DGV ───────────────────────
        private void ApplyFilters()
        {
            var filtered = allRecords.AsEnumerable();

            // ── Filter by radio: Student or Member ────────────────────
            if (radioStudent.Checked)
                filtered = filtered.Where(r => !string.IsNullOrEmpty(r.StudentID));
            else if (radioMember.Checked)
                filtered = filtered.Where(r => !string.IsNullOrEmpty(r.MemberID));

            // ── Filter by Status combo ────────────────────────────────
            if (CmbStatus.SelectedIndex > 0)
            {
                string selectedStatus = CmbStatus.SelectedItem.ToString();
                filtered = filtered.Where(r => r.Status == selectedStatus);
            }

            // ── Filter by TxtSearch ───────────────────────────────────
            string search = TxtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(search))
            {
                if (radioStudent.Checked)
                {
                    // Search by StudentID, Barcode, or Title
                    filtered = filtered.Where(r =>
                        (r.StudentID != null && r.StudentID.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        r.Barcode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        r.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
                }
                else if (radioMember.Checked)
                {
                    // Search by MemberID, Barcode, or Title
                    filtered = filtered.Where(r =>
                        (r.MemberID != null && r.MemberID.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        r.Barcode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        r.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    // No radio selected — search everything
                    filtered = filtered.Where(r =>
                        (r.StudentID != null && r.StudentID.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (r.MemberID != null && r.MemberID.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        r.Barcode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        r.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
                }
            }

            PopulateDGV(filtered.ToList());
        }

        // ── Populate DataGridView ─────────────────────────────────────
        private void PopulateDGV(List<BorrowedReportModel> records)
        {
            BorrowedBookReport_DGV.Rows.Clear();

            foreach (var r in records)
            {
                string borrowerID = !string.IsNullOrEmpty(r.StudentID) ? r.StudentID : r.MemberID;

                BorrowedBookReport_DGV.Rows.Add(
                    r.BorrowID,
                    borrowerID,
                    r.Barcode,
                    r.Title,
                    r.BorrowedDate.ToString("MM/dd/yyyy"),
                    r.Status
                );
            }
            lblRecordCount.Text = $"{records.Count}";
        }

        // ── Style DataGridView ────────────────────────────────────────
        private void StyleDGV()
        {
            BorrowedBookReport_DGV.Columns.Clear();
            BorrowedBookReport_DGV.Columns.Add("BorrowID", "Borrow ID");
            BorrowedBookReport_DGV.Columns.Add("BorrowerID", "Borrower ID");
            BorrowedBookReport_DGV.Columns.Add("Barcode", "Barcode");
            BorrowedBookReport_DGV.Columns.Add("Title", "Book Title");
            BorrowedBookReport_DGV.Columns.Add("BorrowedDate", "Borrow Date");
            BorrowedBookReport_DGV.Columns.Add("Status", "Status");

            BorrowedBookReport_DGV.AllowUserToAddRows = false;
            BorrowedBookReport_DGV.ReadOnly = true;
            BorrowedBookReport_DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BorrowedBookReport_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BorrowedBookReport_DGV.BorderStyle = BorderStyle.None;
            // ── Header styling ────────────────────────────────────────
            BorrowedBookReport_DGV.EnableHeadersVisualStyles = false;
            BorrowedBookReport_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            BorrowedBookReport_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            BorrowedBookReport_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            BorrowedBookReport_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            BorrowedBookReport_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // ── Row styling ───────────────────────────────────────────
            BorrowedBookReport_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            BorrowedBookReport_DGV.DefaultCellStyle.ForeColor = Color.White;
            BorrowedBookReport_DGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            BorrowedBookReport_DGV.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        // ── Radio changed: reload filters ─────────────────────────────
        private void radioStudent_CheckedChanged(object sender, EventArgs e)
        {
            if (radioStudent.Checked) ApplyFilters();
        }

        private void radioMember_CheckedChanged(object sender, EventArgs e)
        {
            if (radioMember.Checked) ApplyFilters();
        }

        // ── CmbStatus changed ─────────────────────────────────────────
        private void CmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // ── BtnSearch ─────────────────────────────────────────────────
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // ── BtnReset ──────────────────────────────────────────────────
        private void BtnReset_Click(object sender, EventArgs e)
        {
            radioStudent.Checked = false;
            radioMember.Checked = false;
            CmbStatus.SelectedIndex = 0;
            TxtSearch.Clear();
            ApplyFilters();
        }

        // ── BtnPDFExport ──────────────────────────────────────────────
        private void BtnPDFExport_Click(object sender, EventArgs e)
        {
            if (BorrowedBookReport_DGV.Rows.Count == 0)
            {
                MessageBox.Show("No records to export.", "Export PDF",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF File|*.pdf",
                FileName = $"BorrowedBooksReport_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                Document doc = new Document(PageSize.A4.Rotate(), 20f, 20f, 30f, 20f);
                PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                doc.Open();

                // ── Title ─────────────────────────────────────────────
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16,
                    new BaseColor(37, 103, 30));
                var subFont = FontFactory.GetFont(FontFactory.HELVETICA, 10,
                    new BaseColor(100, 100, 100));

                doc.Add(new Paragraph("Library Management System", titleFont)
                { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Borrowed Books Report", titleFont)
                { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}", subFont)
                { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(" "));

                // ── Table ─────────────────────────────────────────────
                PdfPTable table = new PdfPTable(BorrowedBookReport_DGV.Columns.Count)
                {
                    WidthPercentage = 100
                };

                // Header row
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10,
                    BaseColor.WHITE);
                BaseColor headerBg = new BaseColor(37, 103, 30);

                foreach (DataGridViewColumn col in BorrowedBookReport_DGV.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(col.HeaderText, headerFont))
                    {
                        BackgroundColor = headerBg,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 6f
                    };
                    table.AddCell(cell);
                }

                // Data rows
                var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                var returnedBg = new BaseColor(220, 255, 220);
                var notReturnedBg = new BaseColor(255, 235, 205);

                foreach (DataGridViewRow row in BorrowedBookReport_DGV.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString();
                    BaseColor rowBg = status == "Returned" ? returnedBg : notReturnedBg;

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        PdfPCell pdfCell = new PdfPCell(
                            new Phrase(cell.Value?.ToString() ?? "", cellFont))
                        {
                            BackgroundColor = rowBg,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Padding = 5f
                        };
                        table.AddCell(pdfCell);
                    }
                }

                doc.Add(table);

                // ── Footer ────────────────────────────────────────────
                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph($"Total Records: {BorrowedBookReport_DGV.Rows.Count}", subFont));
                doc.Close();

                MessageBox.Show("PDF exported successfully!", "Export PDF",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the file after export
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── BtnExcelExport ────────────────────────────────────────────
        private void BtnExcelExport_Click(object sender, EventArgs e)
        {
            if (BorrowedBookReport_DGV.Rows.Count == 0)
            {
                MessageBox.Show("No records to export.", "Export Excel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel File|*.xlsx",
                FileName = $"BorrowedBooksReport_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Borrowed Books Report");

                    // ── Title rows ────────────────────────────────────
                    ws.Cell(1, 1).Value = "Library Management System";
                    ws.Cell(2, 1).Value = "Borrowed Books Report";
                    ws.Cell(3, 1).Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";

                    ws.Range(1, 1, 1, BorrowedBookReport_DGV.Columns.Count).Merge();
                    ws.Range(2, 1, 2, BorrowedBookReport_DGV.Columns.Count).Merge();
                    ws.Range(3, 1, 3, BorrowedBookReport_DGV.Columns.Count).Merge();

                    ws.Cell(1, 1).Style.Font.Bold = true;
                    ws.Cell(1, 1).Style.Font.FontSize = 14;
                    ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromArgb(37, 103, 30);
                    ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(2, 1).Style.Font.Bold = true;
                    ws.Cell(2, 1).Style.Font.FontSize = 12;
                    ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(37, 103, 30);
                    ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(3, 1).Style.Font.FontColor = XLColor.Gray;
                    ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // ── Header row ────────────────────────────────────
                    int headerRow = 5;
                    for (int i = 0; i < BorrowedBookReport_DGV.Columns.Count; i++)
                    {
                        var cell = ws.Cell(headerRow, i + 1);
                        cell.Value = BorrowedBookReport_DGV.Columns[i].HeaderText;
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(37, 103, 30);
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    }

                    // ── Data rows ─────────────────────────────────────
                    for (int i = 0; i < BorrowedBookReport_DGV.Rows.Count; i++)
                    {
                        var dgvRow = BorrowedBookReport_DGV.Rows[i];
                        string status = dgvRow.Cells["Status"].Value?.ToString();
                        var rowColor = status == "Returned"
                            ? XLColor.FromArgb(220, 255, 220)
                            : XLColor.FromArgb(255, 235, 205);

                        for (int j = 0; j < BorrowedBookReport_DGV.Columns.Count; j++)
                        {
                            var cell = ws.Cell(headerRow + 1 + i, j + 1);
                            cell.Value = dgvRow.Cells[j].Value?.ToString() ?? "";
                            cell.Style.Fill.BackgroundColor = rowColor;
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        }
                    }

                    // ── Total records row ─────────────────────────────
                    int totalRow = headerRow + BorrowedBookReport_DGV.Rows.Count + 2;
                    ws.Cell(totalRow, 1).Value = $"Total Records: {BorrowedBookReport_DGV.Rows.Count}";
                    ws.Cell(totalRow, 1).Style.Font.Bold = true;

                    ws.Columns().AdjustToContents();
                    workbook.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Excel exported successfully!", "Export Excel",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting Excel: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── BtnPrint ──────────────────────────────────────────────────
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (BorrowedBookReport_DGV.Rows.Count == 0)
            {
                MessageBox.Show("No records to print.", "Print",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 1000,
                Height = 700,
                StartPosition = FormStartPosition.CenterScreen
            };

            int currentRow = 0;
            int rowHeight = 25;
            int headerH = 80;

            printDoc.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                float pageW = ev.MarginBounds.Width;
                float startX = ev.MarginBounds.Left;
                float startY = ev.MarginBounds.Top;

                // ── Title ─────────────────────────────────────────────
                var titleFont = new System.Drawing.Font("Arial", 14, FontStyle.Bold);
                var subFont = new System.Drawing.Font("Arial", 9, FontStyle.Regular);
                var headerFont = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                var cellFont = new System.Drawing.Font("Arial", 8, FontStyle.Regular);

                g.DrawString("Library Management System",
                    titleFont, Brushes.DarkGreen,
                    new RectangleF(startX, startY, pageW, 25),
                    new StringFormat { Alignment = StringAlignment.Center });

                g.DrawString("Borrowed Books Report",
                    new System.Drawing.Font("Arial", 11, FontStyle.Bold),
                    Brushes.DarkGreen,
                    new RectangleF(startX, startY + 22, pageW, 20),
                    new StringFormat { Alignment = StringAlignment.Center });

                g.DrawString($"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}",
                    subFont, Brushes.Gray,
                    new RectangleF(startX, startY + 44, pageW, 16),
                    new StringFormat { Alignment = StringAlignment.Center });

                float y = startY + headerH;

                // ── Column widths ─────────────────────────────────────
                int colCount = BorrowedBookReport_DGV.Columns.Count;
                float colWidth = pageW / colCount;

                // ── Header row ────────────────────────────────────────
                g.FillRectangle(new SolidBrush(Color.FromArgb(37, 103, 30)),
                    startX, y, pageW, rowHeight);

                for (int i = 0; i < colCount; i++)
                {
                    g.DrawString(
                        BorrowedBookReport_DGV.Columns[i].HeaderText,
                        headerFont, Brushes.White,
                        new RectangleF(startX + (i * colWidth), y, colWidth, rowHeight),
                        new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        });
                }

                y += rowHeight;

                // ── Data rows ─────────────────────────────────────────
                while (currentRow < BorrowedBookReport_DGV.Rows.Count)
                {
                    if (y + rowHeight > ev.MarginBounds.Bottom)
                    {
                        ev.HasMorePages = true;
                        return;
                    }

                    var dgvRow = BorrowedBookReport_DGV.Rows[currentRow];
                    string status = dgvRow.Cells["Status"].Value?.ToString();
                    Color rowBg = status == "Returned"
                        ? Color.FromArgb(220, 255, 220)
                        : Color.FromArgb(255, 235, 205);

                    g.FillRectangle(new SolidBrush(rowBg), startX, y, pageW, rowHeight);
                    g.DrawRectangle(Pens.LightGray, startX, y, pageW, rowHeight);

                    for (int i = 0; i < colCount; i++)
                    {
                        g.DrawString(
                            dgvRow.Cells[i].Value?.ToString() ?? "",
                            cellFont, Brushes.Black,
                            new RectangleF(startX + (i * colWidth) + 2, y, colWidth - 2, rowHeight),
                            new StringFormat
                            {
                                Alignment = StringAlignment.Center,
                                LineAlignment = StringAlignment.Center
                            });
                    }

                    y += rowHeight;
                    currentRow++;
                }

                // ── Total records ─────────────────────────────────────
                y += 10;
                g.DrawString($"Total Records: {BorrowedBookReport_DGV.Rows.Count}",
                    headerFont, Brushes.DarkGreen,
                    new RectangleF(startX, y, pageW, 20));

                ev.HasMorePages = false;
            };

            preview.ShowDialog();
        }

        // ── Refresh when navigating back to this form ─────────────────
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible) LoadData();
        }
    }

    // ── Report model ──────────────────────────────────────────────────
    public class BorrowedReportModel
    {
        public int BorrowID { get; set; }
        public string StudentID { get; set; }
        public string MemberID { get; set; }
        public string Barcode { get; set; }
        public string Title { get; set; }
        public DateTime BorrowedDate { get; set; }
        public string Status { get; set; }
    }
}