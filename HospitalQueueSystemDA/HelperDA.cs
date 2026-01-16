using HospitalQueueSystemLog;
using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace HospitalQueueSystemDA
{
    public class HelperDA
    {
        static Random random = new Random();
        public static string TryRetrieveToken(HttpRequestMessage request)
        {
           string token = null;
            IEnumerable<string> authzHeaders;
            if (!request.Headers.TryGetValues("Authorization", out authzHeaders) || authzHeaders.Count() > 1)
            {
                return null;
            }
            var bearerToken = authzHeaders.ElementAt(0);
            token = bearerToken.StartsWith("Bearer ") ? bearerToken.Substring(7) : bearerToken;
            return token;
        }
        public static string ProdcutRandomString()
        {
            int val = 0;
            string ss = "";
            try
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                ss = "PO" + new string(Enumerable.Repeat(chars, 6)
                  .Select(s => s[random.Next(s.Length)]).ToArray());
                string query = "select 1 from ProductCodeMapping where ProductCode='" + ss + "'";
                DataSet ds = new DataSet();
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);
                ds = _objDa.GetDataSet(query);
                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        val = 1;
                    }
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "ProdcutRandomString");
            }
            if (val > 0)
                return ss;
            else
                return ProdcutRandomString();
        }
        public static string purchaseorderRandomString()
        {
            int val = 0;
            string ss = "";
            try
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                ss = "PUR" + new string(Enumerable.Repeat(chars, 6)
                  .Select(s => s[random.Next(s.Length)]).ToArray());
                string query = "select 1 from PurchaseOrder where id='" + ss + "'";
                DataSet ds = new DataSet();
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);
                ds = _objDa.GetDataSet(query);
                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        val = 1;
                    }
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "PurchaseorderRandomString");
            }
            if (val > 0)
                return ss;
            else
                return ProdcutRandomString();
        }
        public static APISession GetAPISession(string token)
        {
            try
            {
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] param =
                {
            new SqlParameter("@token", token)
        };

                DataSet ds = _objDa.GetDataSet("USP_GetAPISession", param);

                // No rows = invalid or expired token
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return null;

                DataRow row = ds.Tables[0].Rows[0];

                // Check AccessToken expiry
                if (row["AccessToken"].ToString() == token)
                {
                    DateTime exp = Convert.ToDateTime(row["AccessToken_Expiredtime"]);
                    if (exp <= DateTime.UtcNow)
                        return null; // expired AccessToken
                }

               

                // Valid session
                return new APISession
                {
                    Token = token,
                    OrgId = Convert.ToInt32(row["OrgId"]),
                    UserId = row["UserId"].ToString(),
                    UserType = (UserTypes)Convert.ToInt32(row["UserType"])
                };
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "Getting Session - GetAPISession()");
                throw; // preserve stack trace
            }
        }

        public static void CreateOrderSession(string token, int OrgId)
        {
            try
            {
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);
                DateTime issuedAt = DateTime.UtcNow;
                DateTime exptime = DateTime.UtcNow.AddMinutes(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["OrderTokenExpireMinute"]));

                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@token", token);
                param[1] = new SqlParameter("@OrgId", OrgId);
                param[2] = new SqlParameter("@issuedAt", issuedAt);
                param[3] = new SqlParameter("@exptime", exptime);
                DataSet authData = _objDa.GetDataSet("USP_CreateOrderSession", param);

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "Error Occured While Getting Sales Order Session - GetOrderSession()");
                throw e;
            }

        }

       
        public static int GetUserCountryId(string userid)
        {

            try
            {
                //Create the DA object if it null
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@userid", userid);

                //Add Session to the Database
                //return (int)_objDa.ExecuteScalar("USP_GetUserCountryId", param);
                return (int)_objDa.ExecuteScalar("USP_GetNewUserCountryId ", param);

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "Getting Session - getAPISession()");
                throw e;
            }
        }
        public static string saveAPISession(string JwtAccessToken, string RefreshToken, string userId, int UserTypeId, DateTime AccessTokenIssuetime, DateTime AccessTokenExpiredtime, DateTime RefreshTokenExpiredtime,bool isNewRequest)
        {

            try
            {
                //Create the DA object if it null
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@UserId", userId);
                param[1] = new SqlParameter("@JwtAccessToken", JwtAccessToken);
                param[2] = new SqlParameter("@UserTypeId", UserTypeId);
                param[3] = new SqlParameter("@AccessTokenIssuetime", AccessTokenIssuetime);
                param[4] = new SqlParameter("@AccessTokenExpiredtime", AccessTokenExpiredtime);
                param[5] = new SqlParameter("@RefreshTokenExpiredtime", RefreshTokenExpiredtime);
                param[6] = new SqlParameter("@IsNewRequest", isNewRequest);
                param[7] = new SqlParameter("@RefreshToken", RefreshToken);
                //Add Session to the Database
                return (_objDa.GetDataSet("USP_CreateAPISession", param).Tables[0].Rows[0][0]).ToString();

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "Getting Session - getAPISession()");
                throw e;
            }
        }

        public static int InsertAddress(Address obj)
        {

            try
            {
                //Create the DA object if it null
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@Address1", obj.Address1);
                param[1] = new SqlParameter("@Address2", obj.Address2);
                param[2] = new SqlParameter("@City", obj.City);
                param[3] = new SqlParameter("@DistrictId", obj.DistrictId);
                param[4] = new SqlParameter("@StateId", obj.StateId);
                param[5] = new SqlParameter("@CountryId", obj.CountryId);
                param[6] = new SqlParameter("@Pin", obj.Pin);
                param[7] = new SqlParameter("@Id", obj.Id);
                //Create a new row in the Address table for the Organization
                return (int)_objDa.ExecuteScalar("USP_InsertAddress", param);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "Inserting Address to Database - InsertAddress()");
                throw e;
            }
        }
        public static Address GetAddress(int addressId)
        {
            DataAccess _objDa = new DataAccess(ApiConfig.Environment);
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Id", addressId);
            Address adress=new Address();
            DataSet ds = _objDa.GetDataSet("USP_GetAddressDetails", param);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                adress.Address1 = dr["Address1"].ToString();
                adress.Address2 = dr["Address2"].ToString();
                adress.City = Convert.ToInt32(dr["City"]);
                adress.CountryId = Convert.ToInt32(dr["CountryId"]);
                adress.Id = Convert.ToInt32(dr["Id"]);
                adress.Pin = Convert.ToInt32(dr["Pin"]);
                adress.StateId = Convert.ToInt32(dr["StateId"]);
                adress.DistrictId = Convert.ToInt32(dr["DistrictId"]);
                adress.DistrictName = dr["DistrictName"].ToString();
                adress.CityName = dr["CityName"].ToString();
                adress.CountryName = dr["CountryName"].ToString();
                adress.StateName = dr["StateName"].ToString();
            }
            return adress;
        }
        public static string ToXML(Object oObject)
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlSerializer xmlSerializer = new XmlSerializer(oObject.GetType());
            using (MemoryStream xmlStream = new MemoryStream())
            {
                xmlSerializer.Serialize(xmlStream, oObject);
                xmlStream.Position = 0;
                xmlDoc.Load(xmlStream);
                return xmlDoc.InnerXml;
            }
        }

        public static class NumberToWords
        {
            private static String[] units = { "Zero", "One", "Two", "Three",
    "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven",
    "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
    "Seventeen", "Eighteen", "Nineteen" };
            private static String[] tens = { "", "", "Twenty", "Thirty", "Forty",
    "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

            public static string ConvertAmount(double amount)
            {
                try
                {
                    Int64 amount_int = (Int64)amount;
                    Int64 amount_dec = (Int64)Math.Round((amount - (double)(amount_int)) * 100);
                    if (amount_dec == 0)
                    {
                        return Convert(amount_int) + " Only.";
                    }
                    else
                    {
                        return Convert(amount_int) + " and " + Convert(amount_dec) + " Only.";
                    }
                }
                catch (Exception e)
                {
                    // TODO: handle exception  
                }
                return "";
            }

            public static string Convert(Int64 i)
            {
                if (i < 20)
                {
                    return units[i];
                }
                if (i < 100)
                {
                    return tens[i / 10] + ((i % 10 > 0) ? " " + Convert(i % 10) : "");
                }
                if (i < 1000)
                {
                    return units[i / 100] + " Hundred"
                            + ((i % 100 > 0) ? " And " + Convert(i % 100) : "");
                }
                if (i < 100000)
                {
                    return Convert(i / 1000) + " Thousand "
                    + ((i % 1000 > 0) ? " " + Convert(i % 1000) : "");
                }
                if (i < 10000000)
                {
                    return Convert(i / 100000) + " Lakh "
                            + ((i % 100000 > 0) ? " " + Convert(i % 100000) : "");
                }
                if (i < 1000000000)
                {
                    return Convert(i / 10000000) + " Crore "
                            + ((i % 10000000 > 0) ? " " + Convert(i % 10000000) : "");
                }
                return Convert(i / 1000000000) + " Arab "
                        + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
            }
        }

        public static string saveScurityCode(string apitoken, string id, int userType, bool isNewRequest)
        {
            try
            {
                HQSLog.LogInformation(apitoken, "getting SecurityCode -> SaveSecurityCode()");
                //Create the DA object if it null
                DataAccess _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@UserId", id);
                param[1] = new SqlParameter("@UserTypeId", userType);
                param[2] = new SqlParameter("@SecurityCode", apitoken);
                param[3] = new SqlParameter("@IsNewRequest", isNewRequest);
                //Add Session to the Database
                return (_objDa.GetDataSet("USP_CreateSecurityCode ", param).Tables[0].Rows[0][0]).ToString();

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "Getting Session - getAPISession()");
                throw e;
            }
        }
    }
}
