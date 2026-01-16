// -------------------------------------------------------------
// Project      : Hospital Queue Management System
// Controller   : CounterController
// Description  : Handles CRUD for counters linked to categories
//                and subcategories, used in token assignment.
// Developer    : Smita Karadage
// Last Updated : 05-Dec-2025
// -------------------------------------------------------------


using System;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using HospitalQueueSystemObjects;
using HospitalQueueSystemDA;
using System.Net;
using HospitalQueueSystemLog;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.Collections.Generic;
using System.Web.Http.Description;
using System.Data;
using System.Web;
using System.IO;
using System.Data.SqlClient;
using HospitalQueueSystemAPI.Hubs;

namespace HospitalQueueSystemAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/Counter")]
    public class CounterController : ApiController
    {
        //--------Counter
        [AllowAnonymous]
        [Route("addCounter")]
        [HttpPost]
        public HttpResponseMessage AddCounter(Counter us)
        {
            try
            {
                ICounterDA oda = new CounterDA();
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
                int pid = oda.InsertCounter(us, HelperDA.TryRetrieveToken(Request));

                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("GetCounter")]
        [HttpGet]
        public HttpResponseMessage GetCounter()
        {
            try
            {
                ICounterDA oda = new CounterDA();
                var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

                // session invalid → return 401
                if (session == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.Unauthorized,
                        new { message = "Token expired" }
                    );
                }

                int orgId = session.OrgId;
                IEnumerable<CategoryItem> pid = oda.GetCounter(orgId);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("GetCounterDetailsById")]
        [HttpGet]
        public HttpResponseMessage GetCounterDetailsById(int CounterId)
        {
            try
            {
                ICounterDA oda = new CounterDA();
                var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

                // session invalid → return 401
                if (session == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.Unauthorized,
                        new { message = "Token expired" }
                    );
                }
                GetCounter pid = oda.GetCounterDetailsById(CounterId);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("GetCounterdetailsbycategoryid")]
        [HttpGet]
        public HttpResponseMessage getCounterdetailsbycategoryid(int SubCatid)
        {
            try
            {
                ICounterDA oda = new CounterDA();
                IEnumerable<GetCounterBySubCatID> pid = oda.GetCounterdetailsbycategoryid(SubCatid);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("DeleteCounter")]
        [HttpPost]
        public HttpResponseMessage DeleteCounter(int Id)
        {
            try
            {
                ICounterDA oda = new CounterDA();
                bool pid = oda.DeleteCounter(Id);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("UpdateCounterActive")]
        [HttpPost]
        public async Task<HttpResponseMessage> UpdateCounterActive(string Id, bool IsActive)
        {
            try
            {
                CounterDA oda = new CounterDA();
                string result = oda.UpdateCounterActive(Id, IsActive);
                return Request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }
        //[AllowAnonymous]
        //[Route("GetTokenBySubCatagoryId")]
        //[HttpGet]
        //public HttpResponseMessage GetTokenBySubCatagoryId(int CategoryId, int SubCategoryId, int CounterId)
        //{
        //    try
        //    {
        //        var oda = new CounterDA();
        //        var list = oda.GetTokenBySubCatagoryId(CategoryId, SubCategoryId, CounterId);

        //        return Request.CreateResponse(HttpStatusCode.OK, list);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
        //    }

        //}
        [AllowAnonymous]
        [HttpGet]
        [Route("GetPagedTokens")]
        public IHttpActionResult GetPagedTokens(
    int? categoryId = null,
    int? subCategoryId = null,
     int? CounterId = null,
    int pageIndex = 1,
    int pageSize = 20)
        {
            var oda = new CounterDA();
            var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

            if (session == null)
            {
                return Content(
                    HttpStatusCode.Unauthorized,
                    new { message = "Token expired" }
                );
            }
            var ds = oda.GetPagedTokens(session.OrgId, categoryId, subCategoryId, CounterId, pageIndex, pageSize);

            if (ds == null || ds.Tables[0].Rows.Count == 0)
                return Ok(new { message = "No active tokens found" });

            return Ok(new
            {
                Tokens = ds.Tables[0],
                TotalRecords = ds.Tables[1].Rows[0]["TotalRecords"]
            });
        }

        [AllowAnonymous]
        [Route("AddTokenVisitDetails")]
        [HttpPost]
        public HttpResponseMessage AddTokenVisitDetails(TokenStatusRequest obj)
        {
            try
            {
                ICounterDA oda = new CounterDA();
                var session = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));

                // session invalid → return 401
                if (session == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.Unauthorized,
                        new { message = "Token expired" }
                    );
                }


                TokenStatusResponse res = oda.AddTokenVisitDetails(obj, session.UserId);

                // -------------------------------------------
                // GROUP NAME (SubCategoryX)
                // -------------------------------------------
                string subGroup = $"SubCategory_{obj.SubCategoryId}";
                string counterGroup = $"Counter_{obj.CounterId}";

                // -------------------------------------------
                // 1️⃣ PUSH STATUS UPDATE TO ALL SCREENS OF SUBCATEGORY
                // -------------------------------------------
                NotificationHub.BroadcastStatusChanged(obj.SubCategoryId, new
                {
                    Token = obj.Token,
                    CategoryId = obj.CategoryId,
                    SubCategoryId = obj.SubCategoryId,
                    CounterId = obj.CounterId,
                    StatusId = obj.StatusId,
                    Remarks = obj.Remarks,
                    UpdatedBy = session.UserId,
                    Message = "Token status updated"
                });

                // -------------------------------------------
                // 2️⃣ PUSH ONLY TO SPECIFIC COUNTER
                // -------------------------------------------
                NotificationHub.BroadcastToCounter(obj.CounterId, new
                {
                    Token = obj.Token,
                    StatusId = obj.StatusId,
                    CounterId = obj.CounterId
                });

                // -------------------------------------------
                // 3️⃣ PUSH DISPLAY REFRESH EVENT
                //     (Display screen will call API again)
                // -------------------------------------------
                NotificationHub.BroadcastTokenGenerated(obj.SubCategoryId, new
                {
                    RefreshDisplay = true,
                    SubCategoryId = obj.SubCategoryId,
                    Message = "Refresh display screen"
                });

                // -------------------------------------------
                // 4️⃣ LOGGING
                // -------------------------------------------
                System.Diagnostics.Debug.WriteLine(
                    $"[PUSH] Token {obj.Token} -> SubCategory {obj.SubCategoryId}, Counter {obj.CounterId}, Status {obj.StatusId}"
                );

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    success = true,
                    message = $"Status updated successfully for Token {obj.Token}.",
                    data = res
                });
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }



    }
}