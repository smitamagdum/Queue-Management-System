// -------------------------------------------------------------
// Project      : Hospital Queue Management System
// Controller   : UserController
// Description  : Handles user management, authentication,
//                privileges, Token generation
// Developer    : Smita Karadage
// Last Updated : 03-Jan-2025
// -------------------------------------------------------------


using System;
using System.Threading.Tasks;
using System.Web.Http;
using System.Configuration;
using HospitalQueueSystemObjects;
using HospitalQueueSystemDA;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using HospitalQueueSystemAPI.Hubs;
using System.Net;
using System.Net.Http;
using System.Web;

namespace HospitalQueueSystemAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/Patient")]
    public class UserController : ApiController
    {
        UserOTPRepository _repo = new UserOTPRepository();
        SmsService _sms = new SmsService();
        WhatsAppService _wa = new WhatsAppService();

        // ✔ Generate OTP
        [HttpPost]
        [Route("generateOTP")]
        public async Task<IHttpActionResult> GenerateOTP(GenerateOTPRequest req)
        {
            string otp = new Random().Next(100000, 999999).ToString();

            _repo.SaveOTP(req.CategoryId, req.SubCategoryId, req.MobileNumber, otp);

            string message = $"Your OTP is {otp}. Valid for 5 minutes.";

           // await _sms.SendSMS(req.MobileNumber, message);

            return Ok(new { Status = "Success", Message = "OTP sent successfully" });
        }

        // ✔ Verify OTP
        [HttpPost]
        [Route("verifyOTP")]
        public IHttpActionResult VerifyOTP(VerifyOTPRequest req)
        {
            var dt = _repo.VerifyOTP(req.CategoryId, req.SubCategoryId, req.MobileNumber, req.OTP);

            if (dt.Rows.Count == 0)
                return Ok(new { Status = "Failed", Message = "Invalid or expired OTP" });

            int id = Convert.ToInt32(dt.Rows[0]["Id"]);
            _repo.MarkOTPVerified(id);

            return Ok(new { Status = "Success", Message = "OTP Verified" });
        }

        public class SmsService
        {

            public async Task<bool> SendTokenSMS(string mobileNo, string categoryName, string tokenNo)
            {
                try
                {
                    string message =
                        $"Dear Sir/Madam, Welcome to Utkal Hospital. " +
                        $"Your token number for {categoryName} is {tokenNo}. Thank You.";

                    string baseUrl = "http://login.message160.com/api/mt/SendSMS";

                    using (HttpClient client = new HttpClient())
                    {
                        var query = HttpUtility.ParseQueryString(string.Empty);
                        query["user"] = "UTKALOTP";
                        query["password"] = "23112021";
                        query["senderid"] = "UTKALO";
                        query["channel"] = "Trans";
                        query["DCS"] = "8";
                        query["flashsms"] = "0";
                        query["route"] = "4";
                        query["number"] = mobileNo;
                        query["text"] = message;

                        // 🔐 DLT PARAMETERS (MANDATORY)
                        query["DLTTemplateId"] = "1707176700791072569";
                        query["DLTEntityId"] = "1201159565441422242";

                        string finalUrl = baseUrl + "?" + query.ToString();

                        HttpResponseMessage response = await client.GetAsync(finalUrl);
                        return response.IsSuccessStatusCode;
                    }
                }
                catch
                {
                    return false;
                }
            }


        }
        public class WhatsAppService
        {
            private readonly string _sid = ConfigurationManager.AppSettings["TwilioAccountSid"];
            private readonly string _token = ConfigurationManager.AppSettings["TwilioAuthToken"];
            private readonly string _from = ConfigurationManager.AppSettings["TwilioWhatsAppNumber"];

            public void SendWhatsApp(string mobile, string message)
            {
                TwilioClient.Init(_sid, _token);

                MessageResource.Create(
                    body: message,
                    from: new PhoneNumber("whatsapp:" + _from),
                    to: new PhoneNumber("whatsapp:" + mobile)
                );
            }
        }



        //-----------Generate Token for user by category, subcategory and mobile number
        [AllowAnonymous]
        [HttpPost]
        [Route("generateToken")]
        public async Task<IHttpActionResult> GenerateToken(TokenRequest req)
        {
            // -------------------------------
            // 1. Get API session / current user
            // -------------------------------
            var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

            // session invalid → return 401
            if (session == null)
            {
                return Content(
                    HttpStatusCode.Unauthorized,
                    new { message = "Token expired" }
                );
            }
            APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

            // -------------------------------
            // 2. Generate token 
            // -------------------------------
            var result = _repo.GenerateToken(
                req.CategoryId,
                req.SubCategoryId,
                req.MobileNumber,
                req.DeliveryMethod,
                api.UserId
            );

            if (result.Token == "SeriesNotConfigured")
                return BadRequest("Token series not configured.");
           


            // -------------------------------
            // 3. Build push notification payload
            // -------------------------------
            var pushData = new
            {
                Token = result.Token,
                CategoryId = result.CategoryId,
                CategoryName = result.CategoryName,
                SubCategoryId = result.SubCategoryId,
                SubCategoryName = result.SubCategoryName,
                // CounterId = result.CounterId,
                //CounterName = result.CounterName,
                CreatedOn = result.CreatedOn,
                Message = "New token generated"
            };

            // -------------------------------
            // 4. Optional: messaging (SMS/WhatsApp)
            // -------------------------------

            await _sms.SendTokenSMS(
              req.MobileNumber,
              result.SubCategoryName, // MAIN-OPD
              result.Token         // MAINOPD-002
          );

            // -------------------------------
            // 5. SUBCATEGORY-WISE PUSH 
            //    (Recommended & Clean)
            // -------------------------------
            NotificationHub.BroadcastTokenGenerated(result.SubCategoryId, pushData);

            System.Diagnostics.Debug.WriteLine(
                $"Token {result.Token} pushed to SubCategory_{result.SubCategoryId} at {DateTime.Now}"
            );

            // -------------------------------
            // 6. Return API response
            // -------------------------------
            return Ok(new
            {
                Token = result.Token,
                CategoryId = result.CategoryId,
                CategoryName = result.CategoryName,
                SubCategoryId = result.SubCategoryId,
                SubCategoryName = result.SubCategoryName,
                //CounterId = result.CounterId,
                //CounterName = result.CounterName,
                CreatedOn = result.CreatedOn,
                Delivery = req.DeliveryMethod,
                Message = "Token generated successfully"
            });
        }
       

    }
}