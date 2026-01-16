using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace HospitalQueueSystemObjects
{
    public class GenerateOTPRequest
    {
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string MobileNumber { get; set; }
    }
    public class VerifyOTPRequest
    {
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string MobileNumber { get; set; }
        public string OTP { get; set; }
    }

    public class TokenRequest
    {
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string MobileNumber { get; set; }
        public string DeliveryMethod { get; set; }  // SMS or WhatsApp
    }
    public class TokenResponse
    {
        public string Token { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        //public int CounterId { get; set; }
       // public string CounterName { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}
