using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBV
{
    internal class Medicine
    {
        public int MedicineID { get; set; }

        public string MedicineName { get; set; }

        public int Quantity { get; set; }

        public string Unit { get; set; }

        public decimal PricePerUnit { get; set; }
    }
}
