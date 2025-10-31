using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBV
{
    internal class Room
    {
        public int RoomID { get; set; }

        public string RoomName { get; set; }

        public string RoomType { get; set; }

        public int Capacity { get; set; }

        public string Status { get; set; }

        public decimal PricePerDay { get; set; }
    }
}
