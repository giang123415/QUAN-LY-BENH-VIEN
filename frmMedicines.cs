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
    public partial class frmMedicines : Form
    {
        public frmMedicines()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void LoadMedicines()
        {
            SqlConnection conn = Global.GetConnection();
            string query = "SELECT * FROM Medicines";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMedicines.DataSource = dt;
            conn.Close();
        }
        private void btnAddPrescription_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Global.GetConnection();
            string query = "INSERT INTO Medicines (MedicineName, Quantity, Unit, PricePerUnit) VALUES (@MedicineName, @Quantity, @Unit , @PricePerUnit)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MedicineName", txtMedicineName.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@Unit",txtUnit.Text);
            cmd.Parameters.AddWithValue("@PricePerUnit", txtPricePerUnit.Text);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMedicines(); // Tải lại danh sách
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            conn.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Global.GetConnection();
            string query = "UPDATE Medicines SET MedicineName = @MedicineName, Quantity = @Quantity, Unit = @Unit, PricePerUnit = @PricePerUnit WHERE MedicineID = @MedicineID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MedicineName", txtMedicineName.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@Unit", txtUnit.Text);
            cmd.Parameters.AddWithValue("@PricePerUnit", txtPricePerUnit.Text);
            try
            {

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Chỉnh sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMedicines();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            conn.Close();
        }

        private void btnDetele_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thuốc để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string medicineID = dgvMedicines.SelectedRows[0].Cells["MedicineID"].Value.ToString();
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa thuốc này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SqlConnection conn = Global.GetConnection();
                string query = "DELETE FROM Medicines WHERE MedicineID = @MedicineID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MedicineID", medicineID);
                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMedicines();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                conn.Close();
            }
        }
        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadMedicines(); // Tải lại danh sách từ cơ sở dữ liệu
            MessageBox.Show("Đã làm mới danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddPrescription_Click_1(object sender, EventArgs e)
        {
            SqlConnection conn = Global.GetConnection();
            string query = "INSERT INTO Prescriptions (PrescriptionID, PatientID, StaffID, MedicineList, Instructions, DateIssued) VALUES (@PrescriptionID, @PatientID, @StaffID, @MedicineList, @Instructions, @DateIssued)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@PrescriptionID", Guid.NewGuid().ToString()); // Tự động tạo ID
            cmd.Parameters.AddWithValue("@PatientID", cmbPatient.SelectedValue?.ToString());
            cmd.Parameters.AddWithValue("@StaffID", cmbStaff.SelectedValue?.ToString());
            cmd.Parameters.AddWithValue("@MedicineList", txtMedicineList.Text);
            cmd.Parameters.AddWithValue("@Instructions", txtInstructions.Text);
            cmd.Parameters.AddWithValue("@DateIssued", dtpDateIssued.Value);

            try
            {
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Thêm đơn thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            conn.Close();
        }
        
        
        private void MedicinesLoad(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        
    }
}
