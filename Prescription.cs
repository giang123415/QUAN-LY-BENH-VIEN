using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBV
{
    internal class Prescription
    {
        public int PrescriptionID { get; set; }

        public int PatientID { get; set; }

        public int StaffID { get; set; }

        public DateTime DateIssued { get; set; }

        public string MedicineList { get; set; }

        public string Instructions { get; set; }
    }
}
