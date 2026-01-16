using HospitalQueueSystemDA;
using HospitalQueueSystemLog;
using HospitalQueueSystemObjects;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using Twilio.Types;

namespace HospitalQueueSystemAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/Report")]
    public class ReportController : ApiController
    {
        [AllowAnonymous]
        [Route("getReportByDate")]
        [HttpGet]
        public HttpResponseMessage getCategoryAndSubCategoryByDate(DateTime From, DateTime To,int PageNumber=1, int PageSize=10)
        {
            try
            {
                IReportDA oda = new ReportDA();
                APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                int orgId = api.OrgId;
                IEnumerable<GetCategorySubcategory> pid = oda.getCategoryAndSubCategoryByDate(From, To, orgId, PageNumber, PageSize);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [AllowAnonymous]
        [Route("getReportbyCategoryAndSubCategory")]
        [HttpGet]
        public HttpResponseMessage getCategoryAndSubCategory(int? CategoryId = null, int? SubCategoryId = null, int PageNumber = 1, int PageSize = 10)
        {
            try
            {
                IReportDA oda = new ReportDA();
                IEnumerable<CategorySubcategoryReport> pid = oda.getCategoryAndSubCategory(CategoryId, SubCategoryId,  PageNumber, PageSize);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }
        [AllowAnonymous]
        [Route("getReportbyCategoryAndSubCategoryDetail")]
        [HttpGet]
        public HttpResponseMessage getCategoryAndSubCategoryDetail(int? CategoryId = null, int? SubCategoryId = null, int PageNumber = 1, int PageSize = 10)
        {
            try
            {
                IReportDA oda = new ReportDA();
                IEnumerable<CategorySubcategoryReportdetail> pid = oda.getCategoryAndSubCategoryDetail(CategoryId, SubCategoryId, PageNumber, PageSize);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }
        [AllowAnonymous]
        [Route("getReportByUser")]
        [HttpGet]
        public HttpResponseMessage getReportByUser(string UserId, string UserName, string Category, string SubCategory, int Numbers = 0)
        {
            try
            {
                IReportDA oda = new ReportDA();
                List<UserWiseReport> pid = oda.getReportByUser(UserId, UserName, Category, SubCategory, Numbers);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }
        [AllowAnonymous]
        [Route("getReportUserbyDetail")]
        [HttpGet]
        public HttpResponseMessage getReportUserbyDetail(string UserId=null, string UserName=null, string Category=null, string SubCategory=null, DateTime? StartDate=null, DateTime? EndDate=null, int Numbers = 0)
        {
            try
            {
                IReportDA oda = new ReportDA();
                List<ReportUserbyDetail> pid = oda.getReportUserbyDetail(UserId, UserName, Category, SubCategory, StartDate, EndDate, Numbers);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }


    }
    }