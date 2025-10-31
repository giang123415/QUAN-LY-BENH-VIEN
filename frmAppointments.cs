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
    public partial class frmAppointments : Form
    {
        public object Value { get; private set; }

        public frmAppointments()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbStaff_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btnEditAppointment_Click(object sender, EventArgs e)
        {

        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
    
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadAppointments();
        }
        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
            dtpAppointmentDate.Value = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
            cmbPatient.Text = row.Cells["Patient"].Value.ToString();
            cmbStaff.Text = row.Cells["Staff"].Value.ToString();
            cmbStatus.Text = row.Cells["Status"].Value.ToString();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmAppointments_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }
        private void LoadAppointments()
        {
            SqlConnection conn = Global.GetConnection();
            string query = "SELECT * FROM Appointment";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvAppointments.DataSource = dt;
            conn.Close();
        }
        private void AppointmentsLoad(object sender, EventArgs e)
        {
            LoadAppointments();
        }
        private void btnLoadAppointments_Click(object sender, EventArgs e)
        {
            LoadAppointments();
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvAppointments.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Global.GetConnection();
            string query = "UPDATE Appointment SET PatientID = @PatientID, StaffID = @StaffID, AppointmentDate = @AppointmentDate, Status = @Status,Department = @Department WHERE AppointmentID = @AppointmentID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@PatientID", cmbPatient.Text);
            cmd.Parameters.AddWithValue("@StaffID", cmbStaff.Text);
            cmd.Parameters.AddWithValue("@AppointmentDate", dtpAppointmentDate.Value);
            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
            cmd.Parameters.AddWithValue("@Department", cmbDepartment.Text);
            try
            {
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Chỉnh sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointments();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            conn.Close();

        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadAppointments(); // Tải lại danh sách từ cơ sở dữ liệu
            MessageBox.Show("Đã làm mới danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
