using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBV
{
    internal class MedicalHistory
    {
        public int MedicalHistoryID { get; set; }

        public int PatientID { get; set; }

        public int StaffID { get; set; }

        public int DepartmentID { get; set; }

        public string Diagnosis { get; set; }

        public string TreatmentPlan { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; }

        public string Notes { get; set; }
    }
}
