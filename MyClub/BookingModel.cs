using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClub
{
   public class BookingModel
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public int TableNumber { get; set; }
        public string TableType { get; set; }
        public decimal Period { get; set; }
        public DateTime? Day { get; set; }
        public DateTime? FromTime { get; set; }
        public DateTime? ToTime { get; set; }
        public decimal HourPrice { get; set; }
        public decimal TotalCoast { get; set; }       


    }
}
