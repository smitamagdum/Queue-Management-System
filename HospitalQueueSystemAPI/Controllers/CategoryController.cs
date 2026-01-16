// -------------------------------------------------------------
// Project      : Hospital Queue Management System
// Controller   : CategoryController
// Description  : Handles CRUD operations for categories used in
//                token generation and display hierarchy.
// Developer    : Smita Karadage
// Last Updated : 25-Nov-2025
// -----------------------------------------------------------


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

namespace HospitalQueueSystemAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/Category")]
    public class CategoryController : ApiController
    {

        //--------Main Category
        [AllowAnonymous]
        [Route("addcategory")]
        [HttpPost]
        public HttpResponseMessage AddCategory(Category us)
        {
            try
            {
                ICategoryDA oda = new CategoryDA();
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
                int pid = oda.InsertCategory(us, HelperDA.TryRetrieveToken(Request));
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }

        [AllowAnonymous]
        [Route("GetCategory")]
        [HttpGet]
        public HttpResponseMessage GetCategory()
        {
            try
            {
                ICategoryDA oda = new CategoryDA();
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
                int orgId = session.OrgId;
                IEnumerable<GetCategory> pid = oda.GetCategory(orgId);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("getcategoryDetailsbyid")]
        [HttpGet]
        public HttpResponseMessage GetCategoryDetailsById(int categoryId)
        {
            try
            {
                ICategoryDA oda = new CategoryDA();
                GetCategory pid = oda.GetCategoryDetailsById(categoryId);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("deleteCategory")]
        [HttpPost]
        public HttpResponseMessage DeleteCategory(int Id)
        {
            try
            {
                ICategoryDA oda = new CategoryDA();
                bool pid = oda.DeleteCategory(Id);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }
        [AllowAnonymous]
        [Route("UpdateCategoryActive")]
        [HttpPost]
        public async Task<HttpResponseMessage> UpdateCategoryActive(string Id, bool IsActive)
        {
            try
            {
                CategoryDA oda = new CategoryDA();
                string result = oda.UpdateCategoryActive(Id, IsActive);
                return Request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }

        //---------------Sub Category
        [AllowAnonymous]
        [Route("getsubcategorydetailsbycategoryid")]
        [HttpGet]
        public HttpResponseMessage GetSubCategoryByCategoryID(int catid)
        {
            try
            {

                ICategoryDA oda = new CategoryDA();
                IEnumerable<GetSubCategoryByCatID> pid = oda.GetSubCategoryByCategoryID(catid);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("addSubcategory")]
        [HttpPost]
        public HttpResponseMessage AddSubCategory(SubCategory us)
        {
            try
            {
                ICategoryDA oda = new CategoryDA();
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
                int pid = oda.InsertSubCategory(us, HelperDA.TryRetrieveToken(Request));
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("getsubcategoryall")]
        [HttpGet]
        public HttpResponseMessage GetSubCategory()
        {
            try
            {

                ICategoryDA oda = new CategoryDA();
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
                int orgId = session.OrgId;
                IEnumerable<GetSubCategory> pid = oda.GetSubCategory(orgId);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("getSubcategorybyid")]
        [HttpGet]
        public HttpResponseMessage GetSubCategoryDetails(int id)
        {
            try
            {
                ICategoryDA oda = new CategoryDA();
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
                GetSubCategory pid = oda.GetSubCategoryDetails(id);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("deletesubCategory")]
        [HttpPost]
        public HttpResponseMessage DeleteSubCategory(int id)
        {
            try
            {

                ICategoryDA oda = new CategoryDA();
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
                bool pid = oda.DeleteSubCategory(id);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }
        [AllowAnonymous]
        [Route("UpdateSubCategoryActive")]
        [HttpPost]
        public async Task<HttpResponseMessage> UpdateSubCategoryActive(string Id, bool IsActive)
        {
            try
            {
                CategoryDA oda = new CategoryDA();
                string result = oda.UpdateSubCategoryActive(Id, IsActive);
                return Request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ------" + ex.StackTrace);
            }

        }
    }
}