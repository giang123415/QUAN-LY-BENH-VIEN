using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBV
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Patients_Click(object sender, EventArgs e)
        {
            frmPatients frmPatients = new frmPatients();
            frmPatients.ShowDialog();

        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            frmAppointments frmAppointments = new frmAppointments();
            frmAppointments.ShowDialog();
        }

        private void btnInvoices_Click(object sender, EventArgs e)
        {
            frmInvoices frmInvoices = new frmInvoices();
            frmInvoices.ShowDialog();
        }

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            frmMedicines frmMedicines = new frmMedicines();
            frmMedicines.ShowDialog();
        }

        
    }
}
