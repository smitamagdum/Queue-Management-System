using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemObjects
{
    public class Address
    {
        public int Id { get; set; }
        [Required]
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string CityName { get; set; }
       
        public int City { get; set; }
        public string DistrictName { get; set; }
        
        public int DistrictId { get; set; }
        public string StateName { get; set; }
        [Required]
        public int StateId { get; set; }
        public string CountryName { get; set; }
        [Required]
        public int CountryId { get; set; }
        
        public int Pin { get; set; }
    }

}
