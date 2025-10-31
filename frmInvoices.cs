using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBV
{
    public partial class frmInvoices : Form
    {
        public frmInvoices()
        {
            InitializeComponent();
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            
        }
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
        }
        private void LoadInvoices()
        {
            SqlConnection conn = Global.GetConnection();
            string query = "SELECT * FROM Invoice";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvInvoices.DataSource = dt;
            conn.Close();
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoices.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvInvoices.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }
        private void InvoicesLoad(object sender, EventArgs e)
        {
            LoadInvoices();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadInvoices(); // Tải lại danh sách từ cơ sở dữ liệu
            MessageBox.Show("Đã làm mới danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGenerateReport_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Global.GetConnection())
                {
                    // Adjust the schema or table name if needed, e.g., "dbo.Invoices" or "Invoice"
                    string query = "SELECT * FROM Invoice";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvInvoices.DataSource = dt;

                        if (dt.Rows.Count > 0)
                        {
                            string report = "BÁO CÁO HÓA ĐƠN (Ngày: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + ")\n\n";
                            report += "Tổng số hóa đơn: " + dt.Rows.Count + "\n";
                            decimal totalAmount = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                totalAmount += Convert.ToDecimal(row["Amount"]);
                            }
                            report += "Tổng tiền: " + totalAmount.ToString("N0") + " VNĐ\n\n";
                            report += "Chi tiết:\n";
                            foreach (DataRow row in dt.Rows)
                            {
                                report += $"Mã hóa đơn: {row["InvoiceID"]}, Bệnh nhân: {row["PatientID"]}, Số tiền: {Convert.ToDecimal(row["Amount"]).ToString("N0")} VNĐ, Ngày phát hành: {Convert.ToDateTime(row["IssueDate"]).ToString("dd/MM/yyyy")}, Trạng thái: {row["Status"]}\n";
                            }
                            MessageBox.Show(report, "Báo cáo Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu để tạo báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //SqlConnection conn = Global.GetConnection();
        //string query = "SELECT * FROM Invoices";
        //SqlDataAdapter da = new SqlDataAdapter(query, conn);
        //DataTable dt = new DataTable();
        //da.Fill(dt);
        //dgvInvoices.DataSource = dt;
        //conn.Close();
        //conn.Close(); if (dt.Rows.Count > 0)
        //{
        //    string report = "BÁO CÁO HÓA ĐƠN (Ngày: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + ")\n\n";
        //    report += "Tổng số hóa đơn: " + dt.Rows.Count + "\n";
        //    decimal totalAmount = 0;
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        totalAmount += Convert.ToDecimal(row["Amount"]);
        //    }
        //    report += "Tổng tiền: " + totalAmount.ToString("N0") + " VNĐ\n\n";
        //    report += "Chi tiết:\n";
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        report += $"Mã hóa đơn: {row["InvoiceID"]}, Bệnh nhân: {row["PatientID"]}, Số tiền: {Convert.ToDecimal(row["Amount"]).ToString("N0")} VNĐ, Ngày phát hành: {Convert.ToDateTime(row["IssueDate"]).ToString("dd/MM/yyyy")}, Trạng thái: {row["Status"]}\n";
        //    }
        //    MessageBox.Show(report, "Báo cáo Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //}
        //else
        //{
        //    MessageBox.Show("Không có dữ liệu để tạo báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //}
    }
    
}
