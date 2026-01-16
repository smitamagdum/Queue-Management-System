// -------------------------------------------------------------
// Project      : Hospital Queue Management System
// Controller   : CounterController
// Description  : Handles CRUD for counters linked to categories
//                and subcategories, used in token assignment.
// Developer    : Smita Karadage
// Last Updated : 05-Dec-2025
// -------------------------------------------------------------



using System;
using System.Threading.Tasks;
using System.Web.Http;
using System.Configuration;
using HospitalQueueSystemObjects;
using HospitalQueueSystemDA;

namespace HospitalQueueSystemAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/Display")]
    public class DisplayController : ApiController
    {
        [AllowAnonymous]
        [HttpGet]
        [Route("Screen")]
        public IHttpActionResult GetDisplayScreen(int categoryId, int subCategoryId)
        {
            DisplayDA oda =new DisplayDA();
            APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
            var result = oda.GetDisplayScreen(categoryId, subCategoryId, api.OrgId);
            return Ok(result);
        }

    }
}