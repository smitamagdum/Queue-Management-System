using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalQueueSystemObjects;
using HospitalQueueSystemLog;
using System.Data;
using System.Data.SqlClient;

namespace HospitalQueueSystemDA
{
    public class AjaxDA : IAjaxDA
    {
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);
        HQSLog4Net HQSLog4net = new HQSLog4Net();

        public int InsertDeviceConfig(DeviceConfig obj, string tokenId)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[13];
                param[0] = new SqlParameter("@content", obj.Content);
                param[1] = new SqlParameter("@recVersionTimer", obj.recVersionTimer);
                param[2] = new SqlParameter("@IOSminVersion", obj.IOSminVersion);
                param[3] = new SqlParameter("@IOSrecVersion", obj.IOSrecVersion);
                param[4] = new SqlParameter("@IOSAppStore", obj.IOSAppStore);
                param[5] = new SqlParameter("@AndroidminVersion", obj.AndroidminVersion);
                param[6] = new SqlParameter("@AndroidrecVersion", obj.AndroidrecVersion);
                param[7] = new SqlParameter("@AndroidPlayStore", obj.AndroidPlayStore);
                param[8] = new SqlParameter("@Aboutus", obj.Aboutus);
                param[9] = new SqlParameter("@Faq", obj.Faq);
                param[10] = new SqlParameter("@ContactUs", obj.ContactUs);
                param[11] = new SqlParameter("@globalretry", obj.globalretry);
                param[12] = new SqlParameter("@TokenId", tokenId);

                //Inserting a record in the Product Category Table
                int pid = (int)_objDa.ExecuteNonQuery("USP_InsertDeviceConfig", param);
                return pid;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public int InsertIndustry(IndustryTypes obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Name", obj.Name);
                param[1] = new SqlParameter("@Description", obj.Description);
                //param[2] = new SqlParameter("@description", obj.Description);


                //Inserting a record in the Metrics Table
                return (int)_objDa.ExecuteNonQuery("USP_InsertIndustryTypes", param);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public IEnumerable<DeviceConfig> GetDeviceConfigDetails()
        {

            List<DeviceConfig> lst = new List<DeviceConfig>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Select All Cities according to StateID
                DataSet ds = _objDa.GetDataSet("USP_GetDeviceConfigDetails");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new DeviceConfig
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Content = dr["content"].ToString(),
                        recVersionTimer = dr["recVersionTimer"].ToString(),
                        IOSminVersion = dr["IOSminVersion"].ToString(),
                        IOSrecVersion = dr["IOSrecVersion"].ToString(),
                        IOSAppStore = dr["IOSAppStore"].ToString(),
                        AndroidminVersion = dr["AndroidminVersion"].ToString(),
                        AndroidrecVersion = dr["AndroidrecVersion"].ToString(),
                        AndroidPlayStore = dr["AndroidPlayStore"].ToString(),
                        Aboutus = dr["Aboutus"].ToString(),
                        Faq = dr["Faq"].ToString(),
                        ContactUs = dr["ContactUs"].ToString(),
                        globalretry = dr["globalretry"].ToString(),
                    });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetSupplierdetails()");
                throw e;
            }
            return lst;
        }


        public IEnumerable<IDName> GetCities(int id)
        {
            HQSLog.LogInformation("Ajax Call for All Cities");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@stateid", id);

                //Select All Cities according to StateID
                DataSet ds = _objDa.GetDataSet("USP_SelectCity", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName { Id = Convert.ToInt32(dr[0]), Name = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;
        }


        public IEnumerable<IDName> GetCitiesByDistricts(int id)
        {
            HQSLog.LogInformation("Ajax Call for All Cities By district");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@DistrictId", id);

                //Select All Cities according to StateID
                DataSet ds = _objDa.GetDataSet("USP_SelectCityByDistrict", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName { Id = Convert.ToInt32(dr[0]), Name = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;
        }
        public IEnumerable<IDName> GetDistricts(int id)
        {
            HQSLog.LogInformation("Ajax Call for All Districts");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@stateid", id);

                //Select All Cities according to StateID
                DataSet ds = _objDa.GetDataSet("USP_SelectDistricts", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName { Id = Convert.ToInt32(dr[0]), Name = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;
        }
        public IEnumerable<IDName> GetIndustryTypes(string sortOrder, string sortColumn)
        {
            HQSLog.LogInformation("Ajax Call for All Cities");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@sortOrder", sortOrder);
                param[1] = new SqlParameter("@sortColumn", sortColumn);
                //Select all Active Industry Type
                DataSet ds = _objDa.GetDataSet("USP_SelectIndustryTypes", param);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName { Id = Convert.ToInt32(dr[0]), Name = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;
        }

        public IEnumerable<Country> GetContStatesCities()
        {
            HQSLog.LogInformation("Ajax Call for All States");
            List<Country> lst = new List<Country>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Select All Active Country
                DataSet dsCont = _objDa.GetDataSet("USP_SelectCountry", null);


                //Select All active State
                DataSet dsState = _objDa.GetDataSet("USP_SelectStateIsactive1", null);

                //Select All active Distict
                DataSet dsDistrict = _objDa.GetDataSet("USP_SelectDistictIsactive1", null);


                //Select All active City
                DataSet dsCity = _objDa.GetDataSet("USP_SelectCityIsactive1", null);
                dsCont.Tables[0].AsEnumerable().ToList().ForEach(
                    x =>
                    {
                        Country c = new Country { Id = Convert.ToInt32(x.Field<int>("Id")), Name = x.Field<string>("Name"), States = new List<State>() };

                        dsState.Tables[0].AsEnumerable().Where(y => y.Field<int>("CountryId") == x.Field<int>("Id")).ToList().ForEach(
                            z =>
                            {
                                State s = new State { Id = Convert.ToInt32(z.Field<int>("Id")), Name = z.Field<string>("Name"), Districts = new List<District>() };
                                dsDistrict.Tables[0].AsEnumerable().Where(p => p.Field<int>("StateId") == z.Field<int>("Id")).ToList().ForEach(
                                  d =>
                                  {
                                      District dt = new District { Id = Convert.ToInt32(d.Field<int>("Id")), Name = d.Field<string>("Name"), Cities = new List<IDName>() };
                                      dsCity.Tables[0].AsEnumerable().Where(p => p.Field<int>("DistrictId") == d.Field<int>("Id")).ToList().ForEach(
                                      r =>
                                      {
                                          IDName ct = new IDName { Id = Convert.ToInt32(r.Field<int>("Id")), Name = r.Field<string>("Name") };
                                          dt.Cities.Add(ct);
                                      });
                                      s.Districts.Add(dt);


                                  });

                                c.States.Add(s);
                            });
                        lst.Add(c);
                    });
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;
        }

        public IEnumerable<IDName> GetCountries()
        {
            HQSLog.LogInformation("Ajax Call for All Countries");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Select All Active Country
                DataSet ds = _objDa.GetDataSet("USP_SelectCountry", null);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName { Id = Convert.ToInt32(dr[0]), Name = dr[2].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - Countries()");
                throw e;
            }
            return lst;
        }


        public IEnumerable<IDName> GetStates(int Cid)
        {
            HQSLog.LogInformation("Ajax Call for All States");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@countryId", Cid);

                //Select all States according to country ID
                DataSet ds = _objDa.GetDataSet("USP_SelectStateCountryId", param);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Name = (dr["StateName"] == System.DBNull.Value) ? null : dr["StateName"].ToString(),
                        //Name = dr[StateName].ToString()
                        StateCode = (dr["StateCode"] == System.DBNull.Value) ? null : dr["StateCode"].ToString(),
                    });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;
        }

        public IEnumerable<IDName> GetUserTypes()
        {
            HQSLog.LogInformation("Ajax Call for All User Types");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);


                //Select All User Type
                DataSet ds = _objDa.GetDataSet("USP_SelectUsertype", null);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName { Id = Convert.ToInt32(dr[0]), Name = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetUserTypes()");
                throw e;
            }
            return lst;
        }
       
        public object IsMailExist(string emailId)
        {
            HQSLog.LogInformation("Ajax Call for All States");
            bool isExist = false;
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@emailid", emailId);

                //
                DataSet ds = _objDa.GetDataSet("USP_SelectUsers", param);

                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count >= 1)
                        isExist = true;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return isExist;
        }

        public object IsUserExist(string username)
        {
            HQSLog.LogInformation("Ajax Call for All States");
            bool isExist = false;
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@username", username);

                //
                DataSet ds = _objDa.GetDataSet("USP_SelectUsername", param);
                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count >= 1)
                        isExist = true;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return isExist;
        }

        public object IsMobileExist(string number)
        {
            HQSLog.LogInformation("Ajax Call for All States");
            bool isExist = false;
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Mobile", number);

                //
                DataSet ds = _objDa.GetDataSet("USP_SelectUsersMobileno", param);

                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count >= 1)
                        isExist = true;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return isExist;
        }

        public object IsOrganizationEmailExist(string email)
        {
            HQSLog.LogInformation("Ajax Call for All Organization Mail Id Verification");
            bool isExist = false;
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Email", email);

                //
                DataSet ds = _objDa.GetDataSet("USP_IsOrganizationEmailExist", param);

                HQSLog.LogVerbose("Ajax call Verification Of Organization", param);

                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count >= 1)
                        isExist = true;

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return isExist;
        }


        public void IsUpdateOrg(string UserId)
        {
            HQSLog.LogInformation("Update IsOrgUpdate");
            try
            {
                string query = @"UPDATE [dbo].[Users]
                           SET [IsUpdateOrg] = '" + 1 + "' WHERE Id='" + UserId + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery(query);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - IsUpdateOrg()");
                throw e;
            }
        }

        public IEnumerable<IDName> GetGSTType()
        {
            HQSLog.LogInformation("Ajax Call for All GetGSTType");
            List<IDName> lst = new List<IDName>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Select All GovtIDType
                DataSet ds = _objDa.GetDataSet("USP_GetGSTType", null);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new IDName
                    {

                        Id = Convert.ToInt32(dr[0]),
                        Name = dr[1].ToString()
                    }
                   );
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetGSTType()");
                throw e;
            }
            return lst;
            //throw new NotImplementedException();
        }


        public int AddGSTRate(GSTRate gstRate)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Name", gstRate.Name);
                param[1] = new SqlParameter("@Percent_Rate", gstRate.Percent_Rate);

                //param[2] = new SqlParameter("@description", obj.Description);



                int lst = (int)_objDa.ExecuteScalar("USP_insertGstAmount", param);
                return lst;
            }
            catch (Exception e)
            {
                throw e;
            }
            //throw new NotImplementedException();

        }

        public IEnumerable<GSTRate> GetGSTRate()
        {
            List<GSTRate> lst = new List<GSTRate>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Select All GovtIDType
                DataSet ds = _objDa.GetDataSet("USP_getGstAmount", null);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GSTRate
                    {

                        Id = Convert.ToInt32(dr[0]),
                        Name = dr[1].ToString(),
                        Percent_Rate = Convert.ToDecimal(dr[2])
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

      
        public int SubscriptionPayment(SubscriptionPayment subscriptionPayment)
        {
            HQSLog.LogInformation("-> SubscriptionPayment -> Payment->");
            int id;
            //HQSLog4net.Debug("This is test Message!");
            try
            {
                HQSLog.LogInformation("-> SubscriptionPayment ->Switch Statement Start ->");

                SubscriptionType subscriptionType = (SubscriptionType)subscriptionPayment.Subscription_Type;
                PlanType planType = (PlanType)subscriptionPayment.planType;

                /* Here We are Using Nested Switch case Statement */

                switch (subscriptionType)
                {

                    case SubscriptionType.Basic:



                        switch (planType)
                        {
                            case PlanType.yearly:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.Basic);
                                break;
                            case PlanType.monthly:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.BasicOneMonth);
                                subscriptionPayment.SubscriptionBasePrice = Convert.ToDecimal(SubscriptionPlanBaseAmount.BasicOneMonth);

                                break;
                            case PlanType.Quaternar:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.BasicQuaternary);
                                subscriptionPayment.SubscriptionBasePrice = Convert.ToDecimal(SubscriptionPlanBaseAmount.BasicQuaternary);
                                break;
                        }

                        //subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.Basic);
                        break;
                    case SubscriptionType.Premium:

                        switch (planType)
                        {
                            case PlanType.yearly:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.Premium);
                                break;
                            case PlanType.monthly:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.PremiumOneMonth);
                                subscriptionPayment.SubscriptionBasePrice = Convert.ToDecimal(SubscriptionPlanBaseAmount.PremiumOneMonth);
                                break;
                            case PlanType.Quaternar:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.PremiumQuaternary);
                                subscriptionPayment.SubscriptionBasePrice = Convert.ToDecimal(SubscriptionPlanBaseAmount.PremiumQuaternary);
                                break;
                        }
                        //subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.Premium);
                        break;
                    case SubscriptionType.Gold:

                        switch (planType)
                        {
                            case PlanType.yearly:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.Gold);
                                break;
                            case PlanType.monthly:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.GoldOneMonth);
                                subscriptionPayment.SubscriptionBasePrice = Convert.ToDecimal(SubscriptionPlanBaseAmount.GoldOneMonth);

                                break;
                            case PlanType.Quaternar:
                                subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.GoldQuaternary);
                                subscriptionPayment.SubscriptionBasePrice = Convert.ToDecimal(SubscriptionPlanBaseAmount.GoldOneMonth);
                                break;
                        }
                        //subscriptionPayment.Subscription_BasePlane = Convert.ToDecimal(SubscriptionPlanBaseAmount.Gold);
                        break;
                }

                HQSLog.LogVerbose("-> SubscriptionPayment ->Switch statement End ->", subscriptionType);

                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param = new SqlParameter[22];
                param[0] = new SqlParameter("@Id", subscriptionPayment.Id);
                param[1] = new SqlParameter("@OrderId", subscriptionPayment.OrderId);
                param[2] = new SqlParameter("@OrderStatus", subscriptionPayment.OrderStatus);
                param[3] = new SqlParameter("@Organization_Name", subscriptionPayment.Organization_Name);
                param[4] = new SqlParameter("@TransactionId", subscriptionPayment.TransactionId);
                param[5] = new SqlParameter("@TransactionStatus", subscriptionPayment.TransactionStatus);
                param[6] = new SqlParameter("@Transaction_Message", subscriptionPayment.Transaction_Message);
                param[7] = new SqlParameter("@ExpiryTime", subscriptionPayment.ExpiryTime);
                param[8] = new SqlParameter("@PaymentDate", subscriptionPayment.PaymentDate);
                param[9] = new SqlParameter("@ActivationTime", subscriptionPayment.ActivationTime);
                param[10] = new SqlParameter("@PaymentMethod", subscriptionPayment.PaymentMethod);
                param[11] = new SqlParameter("@Subscription_Type", subscriptionPayment.Subscription_Type);
                param[12] = new SqlParameter("@CustomerName", subscriptionPayment.CustomerName);
                param[13] = new SqlParameter("@CustomerMobileNo", subscriptionPayment.CustomerMobileNo);
                param[14] = new SqlParameter("@CustomerEmail", subscriptionPayment.CustomerEmail);
                param[15] = new SqlParameter("@TransactionAmount", subscriptionPayment.TransactionAmount);
                param[16] = new SqlParameter("@OrgId", subscriptionPayment.OrgId);
                param[17] = new SqlParameter("@Subscription_BasePlane", subscriptionPayment.Subscription_BasePlane);
                param[18] = new SqlParameter("@SubscriptionBasePrice", subscriptionPayment.SubscriptionBasePrice);
                param[19] = new SqlParameter("@FreeTrial", subscriptionPayment.FreeTrial);
                param[20] = new SqlParameter("@PlaneType", subscriptionPayment.planType);
                param[21] = new SqlParameter("@PromocodeId", subscriptionPayment.PromocodeId);
                id = (int)_objDa.ExecuteScalar("USP_SubscriptionPayments", param);

                HQSLog.LogVerbose("subscriptionPayment()", subscriptionPayment);

                HQSLog4net.Debug(subscriptionPayment, "SubscriptionPayment()");

            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "AjaxDA - SubscriptionPayment");
                throw ex;
            }
            return id;
        }

        //}
    }
}
