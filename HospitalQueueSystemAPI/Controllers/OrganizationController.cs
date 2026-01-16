// -------------------------------------------------------------
// Project      : Hospital Queue Management System
// Controller   : OrganizationController
// Description  : Manages organization registration, update,
//                listing and status operations.
// Developer    : Smita Karadage
// Last Updated : 10-Nov-2025
// -------------------------------------------------------------


using System;
using System.Net.Http;
using System.Web.Http;
using HospitalQueueSystemDA;
using System.Net;
using System.Web.Http.Cors;
using HospitalQueueSystemObjects;
using System.Collections.Generic;
using System.Web;
using System.Threading.Tasks;
using System.Web.Caching;

namespace HospitalQueueSystemAPI.Controllers
{

    [RoutePrefix("api/org")]
    public class OrganizationController : ApiController
    {
        IOrganizationDA orgDA = new OrganizationDA();
        public OrganizationController()
        {

        }
        [Route("name")]
        [HttpGet]
        public HttpResponseMessage Getname(int Id)
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                string name = orgDA.getOrgName(Id);
                return Request.CreateResponse(HttpStatusCode.OK, name);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        [Route("GetDetails")]
        [HttpGet]
        public HttpResponseMessage GetDetails()
        {
            try
            {
                //IOrganizationDA orgDA = new OrganizationDA();
                // List<Organization> lstOrg = new List<Organization>();
                Organization lstOrg = new Organization();
                //Organization org = new Organization();
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                lstOrg = orgDA.getOrganizationDetails(HelperDA.TryRetrieveToken(Request));
                return Request.CreateResponse(HttpStatusCode.OK, lstOrg);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }

        [Route("UpdateSignatureImage")]
        [HttpPost]
        public HttpResponseMessage UpdateSignatureImage()
        {
            try
            {
                IOrganizationDA oda = new OrganizationDA();
                APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                //string userId = api.UserId;
                int orgId = api.OrgId;
                string message = oda.UpdateSignatureImage(orgId);
                if(message== "Signature image added successfully")
                {
                    return Request.CreateResponse(HttpStatusCode.Created, message);
                }

                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Failed");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        [Route("CreateOrganisationConfigKeys")]
        [HttpPost]
        public HttpResponseMessage createorganisationConfigKeys(createOrganisationConfigKeys coc)
        {
            try
            {
                IOrganizationDA oda = new OrganizationDA();
                int ocid = oda.createorganisationConfigKeys(coc);
                return Request.CreateResponse(HttpStatusCode.OK,ocid);
            }
            catch(Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }
        [Route("GetCreateOrganisationConfigKeys")]
        [HttpGet]
        public HttpResponseMessage getCreateOrganisationConfigKeys()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<createOrganisationConfigKeys> lst = new List<createOrganisationConfigKeys>();
                lst = orgDA.getCreateOrganisationConfigKeys();
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }
        [Route("CreateOrganisationConfigKeysValues")]
        [HttpPost]
        public HttpResponseMessage createorganisationConfigKeysValues(createOrganisationConfigKeysValues cocv)
        {
            try
            {
                IOrganizationDA oda = new OrganizationDA();
                APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                int orgId = api.OrgId;
                int ocvid = oda.createorganisationConfigKeysValues(cocv, orgId);
                return Request.CreateResponse(HttpStatusCode.OK, ocvid);
            }
            catch(Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }
        [Route("GetCreateOrganisationConfigKeysValues")]
        [HttpGet]
        public HttpResponseMessage getCreateOrganisationConfigKeysValues()
        {
            try
            {
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);
                IEnumerable<createOrganisationConfigKeysValues> lst = new List<createOrganisationConfigKeysValues>();
                int OrgId = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request)).OrgId;
                lst = orgDA.getCreateOrganisationConfigKeysValues(OrgId);
                return Request.CreateResponse(HttpStatusCode.OK, lst);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }

        }

        [Route("GetGSTType")]
        [HttpGet]
        public HttpResponseMessage GetGSTType()
        {
            try
            {
                IEnumerable<GSTTypeDetails> mt = orgDA.GetGSTType();
                return Request.CreateResponse(HttpStatusCode.OK, mt);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }
        [Route("UpdateOrganizationDetails")]
        [HttpPost]
        public HttpResponseMessage UpdateOrganizationDetails(Organization og)
        {
            try
            {
                Organization or = new Organization();
                APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                int Orgid = orgDA.UpdateOrganizationDetails(og,api.OrgId);
                return Request.CreateResponse(HttpStatusCode.OK, Orgid);


            }
            catch(Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }

        [Route("UpdateOrgDetails")]
        [HttpPost]
        public HttpResponseMessage UpdateOrgDetails(updateOrgModel org)
        {
            try
            {
                updateOrgModel or = new updateOrgModel();
                APISession api = HelperDA.GetAPISession(HelperDA.TryRetrieveToken(Request));
                int Orgid = orgDA.UpdateOrgDetails(org, api.OrgId, api.UserId);
                return Request.CreateResponse(HttpStatusCode.OK, Orgid);


            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.Message + " ---- " + ex.StackTrace);
            }
        }

    }
}
