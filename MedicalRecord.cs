using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBV
{
    internal class MedicalRecord
    {
        public int MedicalRecordID { get; set; }

        public int PatientID { get; set; }

        public string Diagnosis { get; set; }

        public string TreatmentPlan { get; set; }

        public int StaffID { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
