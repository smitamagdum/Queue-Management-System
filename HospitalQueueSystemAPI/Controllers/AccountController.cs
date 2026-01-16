// -------------------------------------------------------------
// Project      : Hospital Queue Management System
// Controller   : AccountController
// Description  : Handles user accounts, registration, privileges,
//                token operations, etc.
// Developer    : Smita Karadage
// Last Updated : 15-Dec-2025
// -------------------------------------------------------------

using System;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.Web.Http.Description;
using System.Collections.Generic;
using System.Web;
using System.ComponentModel.DataAnnotations;
using HospitalQueueSystemAPI;
using HospitalQueueSystemLog;
using HospitalQueueSystemObjects;
using HospitalQueueSystemDA;
using System.Transactions;
using System.Linq;

namespace HospitalQueueSystemAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/Account")]
    public class AccountController : ApiController
    {
        private const string LocalLoginProvider = "Local";
        HQSLog4Net MMlog4net = new HQSLog4Net();
        private readonly AccountDA.UserCategoryRepository _repo;

        public AccountController()
        {
            _repo = new AccountDA.UserCategoryRepository(
                ConfigurationManager.ConnectionStrings["Production"].ConnectionString);
        }


        [AllowAnonymous]
        [Route("registerorganization")]
        [HttpPost]
        public Task<HttpResponseMessage> Registerorganization(Organization val)
        {
            try
            {
                //Super Admin Regisrtation Process
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                if (val == null)
                    return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Please fill all the Details"));
                AccountDA oda = new AccountDA();
                int msg = oda.RegisterOrganization(val);

                if (msg != 0)
                    return Task.FromResult(Request.CreateResponse(HttpStatusCode.OK, msg));
                else
                    return Task.FromResult(Request.CreateResponse(HttpStatusCode.BadRequest, msg));
            }
            catch (Exception ex)
            {
                return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace));
            }

        }

        [AllowAnonymous]
        [Route("validatesubscription")]
        public Task<HttpResponseMessage> ValidateOrgSubscrpiton(string id)
        {
            try
            {
                IAccountDA oda = new AccountDA();
                UserSub us = oda.ValidateOrganization(id);
                return Task.FromResult(Request.CreateResponse(HttpStatusCode.OK, us));

            }
            catch (Exception ex)
            {
                return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace));
            }
        }

        [AllowAnonymous]
        [Route("updateuserdetails")]
        [HttpPost]
        public Task<HttpResponseMessage> UpdateUserDetails(UserDetail val)
        {
            try
            {
                // val = null;
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                //APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                AccountDA oda = new AccountDA();
                NewUser v = oda.UpdateUserDetails(val);
                return Task.FromResult(Request.CreateResponse(HttpStatusCode.OK, v));
            }
            catch (Exception ex)
            {
                return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace));
            }

        }

        [AllowAnonymous]
        [Route("validatelogin")]
        public Task<HttpResponseMessage> ValidateLogin(Login log)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                User u = new User();
                u.UserId = log.Username;
                u.Password = log.Password;
                IAccountDA oda = new AccountDA();
                AuthUser us = oda.ValidateLogin(u);


                if (us == null)
                {
                    return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Invalid Username or Password"));
                }

                string stid = us.StatusId.ToString();
                switch (stid)
                {
                    case "Inactive":
                        return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.NotFound, "Account Is Inactive"));
                    case null:
                        return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Invalid Username or Password"));
                    default:
                        string Accesstoken;
                        string RefreshToken = string.Empty;

                        if (us.CompState >= 2)
                        {
                            createToken(us, out Accesstoken, ref RefreshToken, true);
                            us.RefreshToken = RefreshToken;
                            us.AccessToken = Accesstoken;
                        }
                        return Task.FromResult(Request.CreateResponse(HttpStatusCode.OK, us));
                }


            }
            catch (Exception ex)
            {
                return Task.FromResult(Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace));
            }
        }
        private void createToken(AuthUser user, out string AccessToken, ref string RefreshToken, bool isNewRequest)
        {
            string clientAddress = HttpContext.Current.Request.UserAgent;
            //Set issued at date
            DateTime issuedAt = DateTime.UtcNow;
            //set the time when it expires
            DateTime expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(ConfigurationManager.AppSettings["AccessTokenExpireMinute"]));
            user.AccessTokenExpire = expires;
            DateTime RefreshTokenexpires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(ConfigurationManager.AppSettings["RefreshTokenExpireMinute"]));
            user.RefreshtokenExpire = RefreshTokenexpires;
            //http://stackoverflow.com/questions/18223868/how-to-encrypt-jwt-security-token
            var tokenHandler = new JwtSecurityTokenHandler();

            //create a identity and add claims to the user which we want to log in
            ClaimsIdentity claimsIdentity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, user.Id)
            });

            string sec = ConfigurationManager.AppSettings["TokenKey"];
            var now = DateTime.UtcNow;
            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.Default.GetBytes(sec));
            var signingCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature);
            //create the jwt
            var token =
                (JwtSecurityToken)
                    tokenHandler.CreateJwtSecurityToken(issuer: ConfigurationManager.AppSettings["weburl"], audience: ConfigurationManager.AppSettings["weburl"],
                        subject: claimsIdentity, notBefore: issuedAt, expires: expires, signingCredentials: signingCredentials);
            AccessToken = tokenHandler.WriteToken(token);
            RefreshToken = HelperDA.saveAPISession(AccessToken, RefreshToken, user.Id, user.UserType, issuedAt, expires, RefreshTokenexpires, isNewRequest);
        }

        [AllowAnonymous]
        [Route("createuser")]
        [HttpPost]
        [ResponseType(typeof(NewUser))]
        public HttpResponseMessage CreateUser(UserData userData)
        {
            try
            {

                AccountDA oda = new AccountDA();
                // validate session
                var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

                // session invalid → return 401
                if (session == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.Unauthorized,
                        new { message = "Token expired" }
                    );
                }
                userData.OrgId = session.OrgId;
                NewUser newUser = oda.AdminCreateUser(userData);
                if (newUser.NewUserId == "LimiteCrosser")
                {
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, "Cross User Add Limits");
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, newUser);
                }



            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }

        [AllowAnonymous]
        [Route("UpdatePassword")]
        [HttpPost]
        public async Task<HttpResponseMessage> UpdatePassword(string UserId, string password)
        {
            try
            {
                AccountDA oda = new AccountDA();
                string result = oda.ValidatePassword(UserId, password);
                if (result == "Password updated")
                {
                    return Request.CreateResponse(HttpStatusCode.Created, "Password updated");
                }
                else if (result == "Error occured")
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Error occured");
                }
                else if (result == "Existing password")
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Existing password");
                }
                else if (result == "URL Expired")
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "URL Expired");
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Try Again");
                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }

        [AllowAnonymous]
        [Route("UpdateNormalUserPassword")]
        [HttpPost]
        public async Task<HttpResponseMessage> UpdateNormalUserPassword(string UserId, string oldpassword, string newpassword)
        {
            try
            {
                AccountDA oda = new AccountDA();
                string result = oda.UpdateNormalUserPassword(UserId, oldpassword, newpassword);
                if (result == "Password updated")
                {
                    return Request.CreateResponse(HttpStatusCode.Created, "Password updated");
                }
                else if (result == "User Not Found")
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "User Not Found");
                }
                else if (result == "Incorrect Old Password")
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Incorrect Old Password");
                }
                else if (result == "URL Expired")
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "URL Expired");
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Try Again");
                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }

        [AllowAnonymous]
        [Route("UpdateUserActive")]
        [HttpPost]
        public async Task<HttpResponseMessage> UpdateUserStatus(string UserId, bool IsActive)
        {
            try
            {
                AccountDA oda = new AccountDA();
                string result = oda.UpdateUserStatus(UserId, IsActive);
                return Request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }

        [AllowAnonymous]
        [Route("UpdateNormalUserDetails")]
        [HttpPost]
        public Task<HttpResponseMessage> UpdateNormalUserDetails(UserData val)
        {
            try
            {
                AccountDA oda = new AccountDA();
                string userId = oda.UpdateNormalUserDetails(val);

                if (string.IsNullOrEmpty(userId))
                {
                    return Task.FromResult(
                        Request.CreateResponse(HttpStatusCode.BadRequest, new
                        {
                            Message = "User update failed"
                        })
                    );
                }

                return Task.FromResult(
                    Request.CreateResponse(HttpStatusCode.OK, new
                    {
                        UserId = userId,
                        Message = "User data is updated"
                    })
                );
            }
            catch (Exception ex)
            {
                return Task.FromResult(
                    Request.CreateErrorResponse(
                        HttpStatusCode.ExpectationFailed,
                        ex.Message
                    )
                );
            }
        }




        //---------------------User Previlege
        // CREATE ----------------------
        [AllowAnonymous]
        [HttpPost]
        [Route("UserPrevilege/create")]
        public IHttpActionResult Create(UserCategoryRequest req)
        {
            if (req == null || req.Categories == null || !req.Categories.Any())
                return BadRequest("Invalid request");

            using (var scope = new TransactionScope())
            {
                foreach (var category in req.Categories)
                {
                    int ucId = _repo.CreateUserCategory(new UserCategory
                    {
                        UserId = req.UserId,
                        CategoryId = category.CategoryId
                    });

                    foreach (var sub in category.SubCategories)
                    {
                        int uSubId = _repo.CreateUserSubCategory(ucId, sub.SubCategoryId);

                        foreach (var counter in sub.Counters)
                        {
                            _repo.CreateCounter(uSubId, counter.CounterId);
                        }
                    }
                }

                scope.Complete();
            }

            return Ok("Created Successfully");
        }


        // GET ALL ----------------------
        [AllowAnonymous]
        [HttpGet]
        [Route("UserPrevilege/all")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

                if (session == null)
                {
                    return Content(
                        HttpStatusCode.Unauthorized,
                        new { message = "Token expired" }
                    );
                }

                int orgId = session.OrgId;
                var data = _repo.GetAllUsersData(orgId);

                if (data == null)
                    return NotFound();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET BY USERID ----------------
        [AllowAnonymous]
        [HttpGet]
        [Route("UserPrevilege/get/{userId}")]
        public IHttpActionResult GetUserData(string userId)
        {
            try
            {
                var result = _repo.GetUserCategoryData(userId);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        // UPDATE ------------------------
        [AllowAnonymous]
        [HttpPost]
        [Route("UserPrevilege/update")]
        public IHttpActionResult Update(UserCategoryRequest req)
        {
            _repo.Update(req);  // DELETE OLD
            Create(req);        // INSERT NEW

            return Ok("Updated Successfully");
        }

        // DELETE ------------------------
        [AllowAnonymous]
        [HttpPost]
        [Route("deleteUserPrevilege/{userId}")]
        public IHttpActionResult Delete(string userId)
        {
            _repo.DeleteUser(userId);
            return Ok("Deleted Successfully");
        }

        //----------Access Token and Refresh Token Expiry configurable implemetation

        [AllowAnonymous]
        [HttpPost]
        [Route("TokenExpiryConfiguration")]
        public IHttpActionResult Generate(TokenRequestModel model)
        {
            // Handle optional values
            int atDays = model.AccessTokenDays.GetValueOrDefault(0);
            int atHours = model.AccessTokenHours.GetValueOrDefault(0);
            int atMinutes = model.AccessTokenMinutes.GetValueOrDefault(0);

            int rtDays = model.RefreshTokenDays.GetValueOrDefault(0);
            int rtHours = model.RefreshTokenHours.GetValueOrDefault(0);
            int rtMinutes = model.RefreshTokenMinutes.GetValueOrDefault(0);

            DateTime accessExpiry = DateTime.UtcNow
                                        .AddDays(atDays)
                                        .AddHours(atHours)
                                        .AddMinutes(atMinutes);

            DateTime refreshExpiry = DateTime.UtcNow
                                        .AddDays(rtDays)
                                        .AddHours(rtHours)
                                        .AddMinutes(rtMinutes);

            // update in USERS TABLE
            _repo.UpdateUserExpiry(model.UserId, accessExpiry, refreshExpiry);

            return Ok(new
            {
                UserId = model.UserId,
                AccessExpiry = accessExpiry,
                RefreshExpiry = refreshExpiry,
                Message = "AccessExpiry and RefreshExpiry generated"
            });
        }

        //---------Token Prefix configuration
        [AllowAnonymous]
        [HttpGet, Route("TokenPrefixGetAll")]
        public IHttpActionResult GetTokenPrefixAll()
        {
            var dt = _repo.GetTokenPrefixAll();
            return Ok(dt);
        }
        [AllowAnonymous]
        [HttpGet, Route("TokenPrefix/Get/{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var row = _repo.GetById(id);
            if (row == null) return NotFound();
            return Ok(row);
        }
        [AllowAnonymous]
        [HttpPost, Route("TokenPrefix/Create")]
        public IHttpActionResult Create(NumberSeriesModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var newId = _repo.Insert(model, User?.Identity?.Name);
            return Ok(new { Id = newId });
        }

        // GET: api/prefixSeries/get?categoryId=36&subCategoryId=42
        [AllowAnonymous]
        [HttpGet]
        [Route("GetTokenPrefixSeries")]
        public IHttpActionResult GetPrefixSeries(int? categoryId = null, int? subCategoryId = null)
        {
            try
            {
                var data = _repo.GetTokenPrefixSeries(categoryId, subCategoryId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [AllowAnonymous]
        [HttpPut, Route("TokenPrefix/Update")]
        public IHttpActionResult Update(NumberSeriesModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _repo.Update(model, User?.Identity?.Name);
            return Ok("Updated");
        }

        [AllowAnonymous]
        [HttpDelete, Route("TokenPrefix/Delete/{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            _repo.Delete(id);

            return Ok("Deleted");
        }

        [AllowAnonymous]
        [HttpGet, Route("TokenPrefix/Generate/{categoryId:int}/{subCategoryId:int}")]
        public IHttpActionResult Generate(int categoryId, int subCategoryId)
        {
            var result = _repo.GenerateNumber(categoryId, subCategoryId);
            if (result.GeneratedNumber == null) return NotFound();
            return Ok(new { result.GeneratedNumber, result.RunningNo });
        }

    }
}