using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.IO;
using System.Web;
using System.Net.Http.Headers;
using System.Net.Http;
using HospitalQueueSystemObjects;
using HospitalQueueSystemDA;
using System.Net;
using System.Web.Http.Cors;
using System.Web.Http;

namespace HospitalQueueSystemAPI.Controllers
{
    [RoutePrefix("api/ajax")]
    public class AjaxController : ApiController
    {
        IAjaxDA aj = new AjaxDA();
        public AjaxController()
        {

        }
        

        [Route("GetDeviceconfig")]
        [HttpGet]
        public object GetJsonData()
        {
            HttpResponseMessage response = new HttpResponseMessage();
            try
            {
                IAjaxDA aj = new AjaxDA();
                var json = HttpContext.Current.Server.MapPath("~/DeviceConfiguration/deviceconfig.json");
                string jsondata = File.ReadAllText(json);
                object jsonObject = JsonConvert.DeserializeObject(jsondata);
                return jsonObject;
            }
            catch (Exception ex)
            {
                response = Request.CreateResponse(HttpStatusCode.NotFound);
            }
            return response;
        }

        [Route("GetDeviceConfiguration")]
        [HttpGet]
        public HttpResponseMessage GetDeviceConfig()
        {
            try
            {
                IAjaxDA aj = new AjaxDA();
                IEnumerable<DeviceConfig> ConfigDetails = aj.GetDeviceConfigDetails();
                return Request.CreateResponse(HttpStatusCode.OK, ConfigDetails);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }


        [Route("addDeviceConfiguration")]
        [HttpPost]
        public HttpResponseMessage AddDeviceConfig(DeviceConfig dc)
        {
            try
            {
                IAjaxDA aj = new AjaxDA();
                int pid = aj.InsertDeviceConfig(dc, HelperDA.TryRetrieveToken(Request));
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [Route("InsertDeviceConfig")]
        [HttpPost]
        public HttpResponseMessage InsertDeviceConfig(DeviceConfiguration dc)
        {
            try
            {
                IAjaxDA aj = new AjaxDA();
                HelperDA.TryRetrieveToken(Request);
                string jsondata = new JavaScriptSerializer().Serialize(dc);
                string path = HttpContext.Current.Server.MapPath("~/DeviceConfiguration/");
                // Write that JSON,  
                File.WriteAllText(path + "deviceconfig.json", jsondata);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [Route("AddIndustryTypes")]
        [HttpPost]
        public HttpResponseMessage AddIndustry(IndustryTypes obj)
        {
            try
            {
                IAjaxDA aj = new AjaxDA();
                int pid = aj.InsertIndustry(obj);
                return Request.CreateResponse(HttpStatusCode.OK, pid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }

        }

        [Route("states")]
        [HttpGet]
        public HttpResponseMessage GetStates(int Id)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetStates(Id);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        [Route("Districts")]
        [HttpGet]
        public HttpResponseMessage GetDistricts(int Id)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetDistricts(Id);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        [Route("CitiesByDistricts")]
        [HttpGet]
        public HttpResponseMessage GetCitiesByDistricts(int id)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetCitiesByDistricts(id);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }


        }
        [Route("countries")]
        [HttpGet]
        public HttpResponseMessage GetCountries()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetCountries();
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        [Route("industrytypes")]
        [HttpGet]
        public HttpResponseMessage GetIndustryTypes(string sortOrder = "ASC", string sortColumn = "Name")
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetIndustryTypes(sortOrder, sortColumn);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }

        [Route("cities")]
        [HttpGet]
        public HttpResponseMessage GetCities(int id)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetCities(id);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }


        }
        [Route("countystatecities")]
        [HttpGet]
        public HttpResponseMessage GetCountryStateCities()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<Country> lst = new List<Country>();
                lst = aj.GetContStatesCities();
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }


        }
        
        [Route("usertypes")]
        [HttpGet]
        public HttpResponseMessage GetUserTypes()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetUserTypes();
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }
       
      
       
        [Route("isuserexist")]
        [HttpGet]
        public object IsUserExist(string username)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                AjaxDA aj = new AjaxDA();
                object lst = aj.IsUserExist(username);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }

        [Route("ismobileexist")]
        [HttpGet]
        public HttpResponseMessage IsMobileExist(string number)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                AjaxDA aj = new AjaxDA();
                object lst = aj.IsMobileExist(number);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }

        [Route("GetGstType")]
        [HttpGet]
        public HttpResponseMessage GetGSTType()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<IDName> lst = new List<IDName>();
                lst = aj.GetGSTType();
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }

    

        [Route("IsUpdateOrg")]
        [HttpPost]
        public HttpResponseMessage IsUpdateOrg()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                AjaxDA aj = new AjaxDA();
                APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                aj.IsUpdateOrg(api.UserId);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " --IsUpdateOrg()-- " + ex.StackTrace);
            }
        }
        [Route("ismailexist")]
        [HttpGet]
        public object IsMailExist(string email)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                AjaxDA aj = new AjaxDA();
                object lst = aj.IsMailExist(email);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        
        [Route("AddGSTRate")]
        [HttpPost]
        public HttpResponseMessage AddGSTRate(GSTRate gstRate)
        {
            try
            {
                IAjaxDA aj = new AjaxDA();
                int gstamid = aj.AddGSTRate(gstRate);
                return Request.CreateResponse(HttpStatusCode.OK, gstamid);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }
        [Route("GetGSTRate")]
        [HttpGet]
        public HttpResponseMessage getGSTRate()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<GSTRate> lst = new List<GSTRate>();
                lst = aj.GetGSTRate();
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }
       
       
        [Route("SubscriptionPayment")]
        [HttpPost]
        public HttpResponseMessage SubscriptionPayment(SubscriptionPayment subscriptionPayment)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IAjaxDA aj = new AjaxDA();
                int id = aj.SubscriptionPayment(subscriptionPayment);
                return Request.CreateResponse(HttpStatusCode.OK, id);
            }
            catch(Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }

        [Route("isOrganizationEmailExist")]
        [HttpGet]
        public object IsOrganizationEmailExist(string email)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                AjaxDA aj = new AjaxDA();
                object lst = aj.IsOrganizationEmailExist(email);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }


    }
}
