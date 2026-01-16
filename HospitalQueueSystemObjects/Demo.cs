using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace HospitalQueueSystemObjects
{
   public class Demo
    {
        public int id { get; set; }
       // [Required]
        public string GuestName { get; set; }
       // [Required]
        public string Phoneno { get; set; }
        //[Required]
        public string Emailid { get; set; }
       // [Required]
        public string OrganizationName { get; set; }
       // [Required]
        public List<int> Industryid { get; set; }
       
        public string OtherIndustryName { get; set; }
       // [Required]
        public string GuestquestionDescription { get; set; }
        public string IndustryName { get; set; }
        public  string ReferenceId { get; set; }
        public string SrcUrl { get; set; }


    }
    public class ContactUs
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Phoneno { get; set; }
        [Required]
        public string Emailid { get; set; }
        [Required]
        public string Message { get; set; }
    }
}
