using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBV
{
    internal class Invoice
    {
        public int InvoiceID { get; set; }

        public int PatientID { get; set; }

        public int StaffID { get; set; }

        public int RoomID { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentMethod { get; set; }

        public DateTime DateIssued { get; set; }
    }
}
