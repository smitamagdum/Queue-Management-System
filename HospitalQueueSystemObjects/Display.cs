using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemObjects
{
    public class DisplayScreen
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public List<DisplayItem> DisplayList { get; set; }
    }

    public class DisplayItem
    {
        public string Token { get; set; }
        public int? CounterId { get; set; }
        public string CounterName { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public DateTime DateTimeValue { get; set; }
    }

    public class DisplayScreenResponse
    {
        public List<DisplayScreen> Screens { get; set; }
    }


}
