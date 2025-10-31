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
    public partial class frmPatients : Form
    {
        private object dtpDateOfBirth;
        private int selectedPatientID = -1;

        public frmPatients()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
            selectedPatientID = Convert.ToInt32(row.Cells["PatientID"].Value); // lấy ID từ dòng chọn
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            dtpDateTimePicker.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            txtGender.Text = row.Cells["Gender"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value.ToString();
            textBox4.Text = row.Cells["InsuranceID"].Value.ToString();
            textBox5.Text = row.Cells["EmergencyContact"].Value.ToString();
        }

        

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
       
        private void LoadPatient()
        {
            SqlConnection conn = Global.GetConnection();
            string query = "SELECT * FROM Patient";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvPatients.DataSource = dt;
            conn.Close();

            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvPatients.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }
        private void PatientLoad(object sender, EventArgs e)
        {
            LoadPatient();
        }

        private void btnLoadBn_Click(object sender, EventArgs e)
        {
            LoadPatient();
            
        }
        private void btnAddBN_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Global.GetConnection();
            string query = "INSERT INTO Patient (FullName, DateOfBirth, Gender, Address, PhoneNumber, InsuranceID, EmergencyContact) " +
                           "VALUES (@FullName, @DateOfBirth, @Gender, @Address, @PhoneNumber, @InsuranceID, @EmergencyContact)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
            cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateTimePicker.Value);
            cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
            cmd.Parameters.AddWithValue("@InsuranceID", textBox4.Text);
            cmd.Parameters.AddWithValue("@EmergencyContact", textBox5.Text);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatient();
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
            
        }
        private void btnDetele_Click(object sender, EventArgs e)
        {
            
        }
            
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPatient(); // Tải lại danh sách từ cơ sở dữ liệu
            MessageBox.Show("Đã làm mới danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }



        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnUpdateBN_Click(object sender, EventArgs e)
        {
            if (selectedPatientID == -1)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = Global.GetConnection();
            string query = "UPDATE Patient SET FullName = @FullName, DateOfBirth = @DateOfBirth, Gender = @Gender, Address = @Address, PhoneNumber = @PhoneNumber, InsuranceID = @InsuranceID, EmergencyContact = @EmergencyContact WHERE PatientID = @PatientID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
            cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateTimePicker.Value);
            cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
            cmd.Parameters.AddWithValue("@InsuranceID", textBox4.Text);
            cmd.Parameters.AddWithValue("@EmergencyContact", textBox5.Text);
            cmd.Parameters.AddWithValue("@PatientID", selectedPatientID);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatient();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            conn.Close();
        }

        private void btnDeleteBN_Click(object sender, EventArgs e)
        {
            if (selectedPatientID == -1)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bệnh nhân này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            SqlConnection conn = Global.GetConnection();
            string query = "DELETE FROM Patient WHERE PatientID = @PatientID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@PatientID", selectedPatientID);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatient();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            conn.Close();
        }
    }
}


