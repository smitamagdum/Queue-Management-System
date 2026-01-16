using HospitalQueueSystemLog;
using HospitalQueueSystemObjects;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Net.Http;
using System.Net;
using System.IO;
using Amazon.S3;
using Amazon;
using Amazon.S3.Transfer;

namespace HospitalQueueSystemDA
{
    public interface IOrganizationDA
    {
        string getOrgName(int id);
        //Organization getOrganizationDetails(string token);
        Organization getOrganizationDetails(string token);

        string UpdateSignatureImage(int orgId);
        int createorganisationConfigKeys(createOrganisationConfigKeys coc);
        IEnumerable<createOrganisationConfigKeys> getCreateOrganisationConfigKeys();
        int createorganisationConfigKeysValues(createOrganisationConfigKeysValues cocv,int orgId);
        IEnumerable<createOrganisationConfigKeysValues> getCreateOrganisationConfigKeysValues(int OrgId);
        int UpdateOrganizationDetails(Organization og, int orgId);
        //int create_organisation_ConfigKeys(create_organisation_ConfigKeys coc);
        int UpdateOrgDetails(updateOrgModel org, int orgId, string userId);
        IEnumerable<GSTTypeDetails> GetGSTType();
    }
    public class OrganizationDA : IOrganizationDA
    {
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);
        public string getOrgName(int id)
        {
            string name = "";
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Create a record in Address
                string query = @"select Name from Organizations where id=" + id;
                name = (string)_objDa.ExecuteScalar(query);
                return name;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
        }
       
        public Organization getOrganizationDetails(string token)
        {
            _objDa = new DataAccess(ApiConfig.Environment);
            //HQSLog.LogInformation(TAG + "-> getOrganizationDetails()-> Getting Organization Details:->" + ds);
            //List<Organization> lstOrg = new List<Organization>();
            Organization lstOrg = new Organization();
            //List<IndustryTypes> lstIndustryDetails = new List<IndustryTypes>();
            try
            {
                //Organization org = new Organization();
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Token", token);

                DataSet ds = _objDa.GetDataSet("USP_GetOrganization", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    //lstOrg.Add(new Organization
                    //{
                    lstOrg.EmailId = (dr["Email"] == System.DBNull.Value) ? null : dr["Email"].ToString();
                    lstOrg.Name = (dr["Name"] == System.DBNull.Value) ? null : dr["Name"].ToString();
                    lstOrg.ShortName = (dr["ShortName"] == System.DBNull.Value) ? null : dr["ShortName"].ToString();
                    lstOrg.Phone = (dr["Phone"] == System.DBNull.Value) ? null : dr["Phone"].ToString();
                    lstOrg.ContactPerson = (dr["ContactPerson"] == System.DBNull.Value) ? null : dr["ContactPerson"].ToString();
                    lstOrg.PanOrTan = (dr["PanOrTan"] == System.DBNull.Value) ? null : dr["PanOrTan"].ToString();
                    lstOrg.GSTNo = (dr["GSTNo"] == System.DBNull.Value) ? null : dr["GSTNo"].ToString();
                    lstOrg.GSTTypeID = Convert.ToInt32((dr["GSTTypeID"] == System.DBNull.Value) ? null : dr["GSTTypeID"]);
                    lstOrg.GSTType = (dr["GSTType"] == System.DBNull.Value) ? null : dr["GSTType"].ToString();
                    lstOrg.FirstName = (dr["Firstname"] == System.DBNull.Value) ? null : dr["Firstname"].ToString();
                    lstOrg.LastName = (dr["Lastname"] == System.DBNull.Value) ? null : dr["Lastname"].ToString();
                    lstOrg.ImagePath = (dr["ImagePath"] == System.DBNull.Value) ? null : dr["ImagePath"].ToString().Replace("\\", "/");
                    lstOrg.ImageLogoPath = (dr["ImageLogoPath"] == System.DBNull.Value) ? null : dr["ImageLogoPath"].ToString().Replace("\\", "/");
                    lstOrg.SignatureImage = (dr["ImageSignaturePath"] == System.DBNull.Value) ? null : dr["ImageSignaturePath"].ToString().Replace("\\", "/");
                    //Address = HelperDA.GetAddress(Convert.ToInt32(ds.Tables[0].Rows[0]["AddressId"].ToString()),
                    lstOrg.SubscriptionType = (dr["SubscriptionType"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["SubscriptionType"]);
                    lstOrg.CompletedataOrgStatus = (dr["CompletedataOrgStatus"] == System.DBNull.Value) ? false : Convert.ToBoolean(dr["CompletedataOrgStatus"]);
                    lstOrg.Address = HelperDA.GetAddress(Convert.ToInt32(dr["AddressId"]));
                    lstOrg.lstIndustryDetails = GetIndustryDetails(token);
                  
                    //});
                }
            }
            catch (Exception e)
            {

                HQSLog.LogException(e, "OrganizationDA - getOrganizationDetails()");
                throw e;

            }
            return lstOrg;
        }
        public List<IndustryTypes> GetIndustryDetails(string token)
        {
            List<IndustryTypes> lstIndustryDetails = new List<IndustryTypes>();
            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param1 = new SqlParameter[1];
                param1[0] = new SqlParameter("@Token", token);
                DataSet ds1 = _objDa.GetDataSet("USP_SelectOrganizationIndustry", param1);
                foreach (DataRow dr in ds1.Tables[0].Rows)
                {

                    lstIndustryDetails.Add(new IndustryTypes
                    {
                        Id = (dr["IndTypeId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["IndTypeId"]),
                        Name = (dr["IndustryTypeName"] == System.DBNull.Value) ? null : dr["IndustryTypeName"].ToString(),
                        Description = (dr["Description"] == System.DBNull.Value) ? null : dr["Description"].ToString()
                    });

                }
            }
            catch (Exception e)
            {
                //HQSLog.LogException(e, "AjaxDA - GetIndustryDetails()");
                throw e;
            }
            return lstIndustryDetails;
        }
        

        public string UpdateSignatureImage(int orgId)
        {
            var httpRequest = HttpContext.Current.Request;
            string message = string.Empty;
            try
            {
                foreach (string file in httpRequest.Files)
                {
                    var postedFile = httpRequest.Files[file];
                    if (postedFile != null && postedFile.ContentLength > 0)
                    {
                        int MaxContentLength = 1024 * 1024 * 1; //Size = 1 MB  
                        IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".gif", ".png", ".bmp", ".jpeg" };
                        var ext = postedFile.FileName.Substring(postedFile.FileName.LastIndexOf('.'));
                        var extension = ext.ToLower();
                        if (!AllowedFileExtensions.Contains(extension))
                        {
                            message = string.Format("Please Upload image of type .jpg,.gif,.png,.jpeg");
                        }
                        else if (postedFile.ContentLength > MaxContentLength)
                        {
                            message = string.Format("Please Upload a file less than 1 mb.");
                        }
                        else
                        {                           

                            string timeStamp = GetTimestamp(DateTime.Now);
                            var s3Key = $"Images/Org/OrgSignature/{orgId}/{orgId}{timeStamp}{extension}";

                            string AwsAccessKey = System.Configuration.ConfigurationManager.AppSettings["AWSAccessKey"];
                            string AwsSecretAccessKey = System.Configuration.ConfigurationManager.AppSettings["AWSSecretKey"];
                            string AWSRegion = System.Configuration.ConfigurationManager.AppSettings["AWSRegion"];
                            string BucketName = System.Configuration.ConfigurationManager.AppSettings["BucketName"];

                            using (var client = new AmazonS3Client(AwsAccessKey, AwsSecretAccessKey, RegionEndpoint.GetBySystemName(AWSRegion)))
                            {
                                // Upload the file to AWS S3 bucket, overwriting existing file with the same key
                                using (var transferUtility = new TransferUtility(client))
                                {
                                    transferUtility.Upload(postedFile.InputStream, BucketName, s3Key);
                                }
                            }


                            var path = Path.Combine("Images", "Org", "OrgSignature", orgId.ToString(), orgId + timeStamp + extension);
                            AccountDA ac = new AccountDA();
                            int i = SaveOrgSignImagePath(orgId, path);
                            if (i > 0)
                            {
                                message = "Signature image added successfully";
                            }

                        }
                    }

                }


            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "Update Signature Image");
                throw ex;
            }
            return message;
        }

        public static String GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmssffff");
        }

        private int SaveOrgSignImagePath(int orgId, string path)
        {
            int i = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@SignatureImagePath", path);
                param[1] = new SqlParameter("@Id", orgId);
                _objDa = new DataAccess(ApiConfig.Environment);
                i = _objDa.ExecuteNonQuery("USP_AddSignatureImageToOrganization", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }

        public int createorganisationConfigKeys(createOrganisationConfigKeys coc)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Keys", coc.Keys);
                param[1] = new SqlParameter("@Description", coc.Description);
                int incoc = (int)_objDa.ExecuteScalar("USP_InsertCreateOrganisationConfigKeys", param);
                return incoc;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<createOrganisationConfigKeys> getCreateOrganisationConfigKeys()
        {
            //throw new NotImplementedException();
            List<createOrganisationConfigKeys> lst = new List<createOrganisationConfigKeys>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Select All GovtIDType
                DataSet ds = _objDa.GetDataSet("USP_getCreateOrganisationConfigKeys", null);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new createOrganisationConfigKeys
                    {

                        ID = Convert.ToInt32(dr[0]),
                        Keys = dr[1].ToString(),
                        Description = dr[2].ToString(),
                    }
                   );
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetAmount()");
                throw e;
            }
            return lst;

        }

        public int createorganisationConfigKeysValues(createOrganisationConfigKeysValues cocv, int orgId)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ConfigKey_Id", cocv.ConfigKey_Id);
                param[1] = new SqlParameter("@OrgId", orgId);
                param[2] = new SqlParameter("@Values", cocv.Values);
                param[3] = new SqlParameter("@Defaults", cocv.Defaults);
                int incoc = (int)_objDa.ExecuteScalar("USP_InsertcreateorganisationConfigKeysValues", param);
                return incoc;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<createOrganisationConfigKeysValues> getCreateOrganisationConfigKeysValues(int OrgId)
        {
            //throw new NotImplementedException();
            List<createOrganisationConfigKeysValues> lst = new List<createOrganisationConfigKeysValues>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrgId", OrgId);

                //Select All GovtIDType
                DataSet ds = _objDa.GetDataSet("USP_getcreateorganisationConfigKeysValues", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new createOrganisationConfigKeysValues
                    {

                        //ID = Convert.ToInt32(dr[0]),
                        ConfigKey_Id = (dr["ConfigKey_Id"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["ConfigKey_Id"]),
                        Key = (dr["Keys"] == System.DBNull.Value) ? null : dr["Keys"].ToString(),
                        OrgId = (dr["OrgId"] == System.DBNull.Value) ? 0 :Convert.ToInt32 (dr["OrgId"]),
                        Values = (dr["Values"] == System.DBNull.Value) ? null : dr["Values"].ToString(),
                        //Defaults=dr[5].ToString()
                        Defaults =(dr["Defaults"] == System.DBNull.Value) ? null : dr["Defaults"].ToString(),
                    }
                   );
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetAmount()");
                throw e;
            }
            return lst;
        }

        public int UpdateOrganizationDetails(Organization og,int orgId)
        {
            //throw new NotImplementedException();
            
            int Id;
            try
            {
                int addId = HelperDA.InsertAddress(og.Address);

                _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@OrgId", og.Id);
                param[1] = new SqlParameter("@AddressId", addId);
                param[2] = new SqlParameter("@ShortName", og.ShortName);
                param[3] = new SqlParameter("@PanOrTan", og.PanOrTan);
                param[4] = new SqlParameter("@GSTNo", og.GSTNo);
                param[5] = new SqlParameter("@ContactPerson", og.ContactPerson);
                param[6] = new SqlParameter("@CIN_Number", og.CINNumber);
                    Id   = (int)_objDa.ExecuteScalar("USP_UpdateOrganizationData", param);
                HQSLog.LogInformation("UpdateOrganizationDetails()", param);

            }
            catch(Exception ex)
            {
                HQSLog.LogException(ex, "UpdateOrganizationDetails()");
                throw ex;
            }
            return Id;
        }

        public int UpdateOrgDetails(updateOrgModel org, int orgId, string Userid)
        {
            //throw new NotImplementedException();

            int Id;
            try
            {
                //int addId = HelperDA.InsertAddress(org.Address);

                _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@Address1", org.Address1);
                parameters[1] = new SqlParameter("@Address2", org.Address2);
                parameters[2] = new SqlParameter("@City", org.City);
                parameters[3] = new SqlParameter("@DistrictId", org.DistrictId);
                parameters[4] = new SqlParameter("@StateId", org.StateId);
                parameters[5] = new SqlParameter("@CountryId", org.CountryId);
                parameters[6] = new SqlParameter("@Pin", org.Pin);
                parameters[7] = new SqlParameter("@ID", org.ID);
                //Create a new row in the Address table for the Organization
                int AddressId =  (int)_objDa.ExecuteScalar("USP_InsertAddress", parameters);

                _objDa = new DataAccess(ApiConfig.Environment);

                parameters = new SqlParameter[18];
                parameters[0] = new SqlParameter("@OrgId", orgId);
                parameters[1] = new SqlParameter("@Name", org.Name);
                parameters[2] = new SqlParameter("@AddressId", AddressId);
                parameters[3] = new SqlParameter("@ShortName", org.ShortName);
                parameters[4] = new SqlParameter("@PanOrTan", org.PanOrTan);
                parameters[5] = new SqlParameter("@Email", org.EmailId);
                parameters[6] = new SqlParameter("@Phone", org.Phone);
                parameters[7] = new SqlParameter("@SubscriptionType", org.SubscriptionType);
                parameters[8] = new SqlParameter("@ImagePath", org.ImagePath);
                parameters[9] = new SqlParameter("@ImageLogoPath", org.ImageLogoPath);
                parameters[10] = new SqlParameter("@GSTNo", org.GSTNo);
                parameters[11] = new SqlParameter("@ContactPerson", org.ContactPerson);
                parameters[12] = new SqlParameter("@CIN_Number", org.CINNumber);
                parameters[13] = new SqlParameter("@CompletedataOrgStatus", org.CompletedataOrgStatus);
                parameters[14] = new SqlParameter("@GSTTypeID", org.GSTTypeID);
                parameters[15] = new SqlParameter("@FirstName", org.FirstName);
                parameters[16] = new SqlParameter("@LastName", org.LastName);
                parameters[17] = new SqlParameter("@UserId", org.UserId != null ? org.UserId : Userid);

                Id = (int)_objDa.ExecuteScalar("USP_UpdateOrgDetails", parameters);
                HQSLog.LogInformation("UpdateOrgDetails()", parameters);

                if (orgId > 0)
                {
                    string OtherIndustryName = org.OtherIndustryName;
                    //Inserting Org Industries table 
                    //foreach (int ind in obj.IndTypes)
                    if (org.IndTypeId != null)
                    {
                        int deleteFlag = 1;
                        foreach (int ind in org.IndTypeId)
                        {
                            //Initilizing Parameters
                            parameters = new SqlParameter[4];
                            parameters[0] = new SqlParameter("@OrgId", orgId);
                            parameters[1] = new SqlParameter("@IndTypeId", ind);
                            parameters[2] = new SqlParameter("@OtherIndustryName", OtherIndustryName);
                            parameters[3] = new SqlParameter("@deleteFlag", deleteFlag);

                            _objDa = new DataAccess(ApiConfig.Environment);
                            _objDa.ExecuteScalar("USP_InsertOrgIndustries", parameters);

                            deleteFlag = 0;
                        }
                    }

                    HQSLog.LogInformation("UpdateOrgInd()", parameters);
                }
                else
                {
                    //return "Email Id Already Exists.";
                    return 0;
                }
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "UpdateOrgDetails()");
                throw ex;
            }
            return Id;
        }

        public IEnumerable<GSTTypeDetails> GetGSTType()
        {
            List<GSTTypeDetails> lst = new List<GSTTypeDetails>();
            try
            {

                _objDa = new DataAccess(ApiConfig.Environment);

                DataSet ds = _objDa.GetDataSet("USP_SelectGSTType");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GSTTypeDetails
                    {
                        GSTType_ID = Convert.ToInt32(dr[0]),
                        GSTType = dr[1].ToString(),
                    });
                }
                HQSLog.LogVerbose("GetGSTType()-> Get GST type", ds);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetGSTType()");
                throw e;
            }
            return lst;
        }
    }

}
