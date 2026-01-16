using HospitalQueueSystemLog;
using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web.Mail;

namespace HospitalQueueSystemDA
{

    public class AccountDA : IAccountDA
    {
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);
        //private const TAG = "AccountDA";
        DataSet ds;
        private const string TAG = "AccountDA";
        string query = "";
        HQSLog4Net HQSLog4Net = new HQSLog4Net();



        public UserSub ValidateOrganization(string id)
        {
            HQSLog.LogInformation(TAG + "-> ValidateOrganization()-> Validate Organiation:->");
            try
            {
                UserSub us = null;
                //int orgId = 0;
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@linkid", id);

                //Updating Link Id in the Organization
                DataSet ds = _objDa.GetDataSet("USP_NewUpdateOrgLinkID", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        us = new UserSub();
                        var sss = ds.Tables[0].Rows[0];
                        us.OrgId = (sss["Orgid"] == System.DBNull.Value) ? 0 : Convert.ToInt32(sss["Orgid"]);
                        us.UserId = (sss["UserId"] == System.DBNull.Value) ? null : sss["UserId"].ToString();
                        us.CompletionState = (sss["CompState"] == System.DBNull.Value) ? 0 : Convert.ToInt32(sss["CompState"]);

                    }
                }

                return us;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> ValidateOrganization()");
                //HQSLog.LogException(e, "Account DA - ValidateOrganization()");
                throw e;
            }
        }
        private void SendOrgValidationEmail(Organization org)
        {
            try
            {
                //Get Mail Body text for Organization Subscription
                string body = "Org Details verified";
                var toAddress = new MailAddress(org.EmailId, org.Name);
                //var toAddress = new MailAddress("roy.yogesh1@gmail.com",name);
                string subject = org.Name + " - Subscrition verifed";
                //string subject = name + " - Subscribtion Added";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, org.EmailId)
                //using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, "roy.yogesh1@gmail.com")
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public UserSub ValidateNewUser(string id)
        {
            HQSLog.LogInformation(TAG + "-> ValidateNewUser()-> New User:->_objDa.GetDataSet()" + ds);
            try
            {
                UserSub us = null;
                //string orgId = "";
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Create a record in Address
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@linkid", id);
                DataSet ds = _objDa.GetDataSet("USP_ValidateUserLinkd", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        us = new UserSub();
                        var sss = ds.Tables[0].Rows[0];
                        us.UserId = sss["UserId"].ToString();
                        us.OrgId = Convert.ToInt32(sss["OrgId"]);
                        us.CompletionState = Convert.ToInt32(sss["CompletionState"]);

                    }
                }

                return us;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> ValidateNewUser()");
                //HQSLog.LogException(e, "Account DA - ValidateNewUser()");
                throw e;
            }
        }
        private void SendUserValidationEmail(UserInfo usInfo)
        {
            try
            {
                //Get Mail Body text for Organization Subscription
                string body = "User Details verified";
                var toAddress = new MailAddress(usInfo.EmailId, usInfo.Name);
                //var toAddress = new MailAddress("roy.yogesh1@gmail.com",name);
                string subject = usInfo.Name + " - User verifed";
                //string subject = name + " - Subscribtion Added";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, usInfo.EmailId)
                //using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, "roy.yogesh1@gmail.com")
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public int RegisterOrganization(Organization obj)
        {
            HQSLog.LogInformation(TAG + "-> RegisterOrganization()-> Organization Register:->" + obj);
            try
            {
                //Create obj of DemoDA to access GetIp() function.
                DemoDA ipObj = new DemoDA();
                //Create a new row in the Address table for the Organization
                //int addId = HelperDA.InsertAddress(obj.Address);


                int addId = 0;
                string Orgname = obj.Name.Trim();
                if (obj.Address != null)
                {
                    addId = HelperDA.InsertAddress(obj.Address);
                }

                /*  Here Organization ShortName Auto generated Section */

                if (obj.ShortName == null)
                {

                    foreach (String part in Orgname.Split(' '))
                    {
                        obj.ShortName += part.Substring(0, 1).ToString();
                    }

                    obj.ShortName += random.Next(1000, 9000);
                }


                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[19];
                param[0] = new SqlParameter("@Name", obj.Name);
                param[1] = new SqlParameter("@AddressId", addId);
                param[2] = new SqlParameter("@ShortName", obj.ShortName);
                param[3] = new SqlParameter("@PanOrTan", obj.PanOrTan);
                param[4] = new SqlParameter("@Email", obj.EmailId);
                param[5] = new SqlParameter("@Phone", obj.Phone);
                param[6] = new SqlParameter("@SubscriptionType", obj.SubscriptionType);
                param[7] = new SqlParameter("@GSTNo", obj.GSTNo);
                param[8] = new SqlParameter("@ContactPerson", obj.ContactPerson);
                param[9] = new SqlParameter("@OtherIndustryName", obj.OtherIndustryName);
                param[10] = new SqlParameter("@CINNumber", obj.CINNumber);
                param[11] = new SqlParameter("@GSTTypeID", obj.GSTTypeID);
                param[12] = new SqlParameter("@subscription_paymentId", obj.subscription_paymentId);
                param[13] = new SqlParameter("@StatusId", obj.StatusId);
                param[14] = new SqlParameter("@Ip_Address", ipObj.GetIp());
                param[15] = new SqlParameter("@ReferenceId", obj.ReferenceId);
                param[16] = new SqlParameter("@SrcUrl", obj.SrcUrl);
                param[17] = new SqlParameter("@FirstName", obj.FirstName);
                param[18] = new SqlParameter("@LastName", obj.LastName);
                //Inserting to the Organization table
                _objDa = new DataAccess(ApiConfig.Environment);
                int orgId = (int)_objDa.ExecuteScalar("USP_OrganizationNewRegistrationProcess", param);
                HQSLog.LogInformation("RegisterOrganization()", param);
                sendSubscribeMail(orgId, obj.Name, obj.EmailId, obj.Phone);
                //return "Successfully Created";
                return orgId;


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> RegisterOrganization()");
                throw e;
            }
        }
        public string SendEmailLinkId(string userid, int OrgId)
        {
            try
            {

                string result = string.Empty;
                if (GetLastSentEmailDurationByUserId(userid) < 1 || GetLastSentEmailDurationByUserId(userid) > 600)
                {
                    //Generate link id for User Email Verification
                    SqlParameter[] param = new SqlParameter[2];
                    //param[0] = new SqlParameter("@EmailId", emailid);
                    param[0] = new SqlParameter("@UserId", userid);
                    param[1] = new SqlParameter("@OrgId", OrgId);
                    _objDa = new DataAccess(ApiConfig.Environment);
                    DataSet ds = _objDa.GetDataSet("USP_SelectEmailId", param);
                    UserInfo us = new UserInfo();
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //UserInfo us = new UserInfo();
                        us.FirstName = ds.Tables[0].Rows[0]["FirstName"].ToString();
                        us.LastName = ds.Tables[0].Rows[0]["LastName"].ToString();
                        us.EmailId = ds.Tables[0].Rows[0]["EmailId"].ToString();
                    }
                    sendUserVerificationMail(userid, OrgId, us.FirstName + " " + us.LastName, us.EmailId);
                    result = "Success";

                }
                else
                {
                    result = "Wait for few minutes or check with your email";
                }
                return result;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private int GetLastSentEmailDurationByUserId(string userid)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@UserId", userid);
                _objDa = new DataAccess(ApiConfig.Environment);
                return (int)_objDa.ExecuteScalar("USP_GetLastSentEmailDurationByUserId", param);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public List<SubscriptionPayment> Get_SubscriptionPaymentDetails(int orgId)
        {

            List<SubscriptionPayment> lstr = new List<SubscriptionPayment>();
            try
            {
                HQSLog.LogInformation("Get_SubscriptionPaymentDetails");
                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrgId", orgId);
                DataSet ds = _objDa.GetDataSet("USP_GetSubscriptionPaymentDetails", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lstr.Add(new SubscriptionPayment
                    {
                        Id = (dr["Id"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["Id"]),
                        OrderId = (dr["OrderId"] == System.DBNull.Value) ? null : dr["OrderId"].ToString(),
                        OrderStatus = (dr["OrderStatus"] == System.DBNull.Value) ? null : dr["OrderStatus"].ToString(),
                        PaymentMethod = (dr["PaymentMethod"] == System.DBNull.Value) ? null : dr["PaymentMethod"].ToString(),
                        TransactionId = (dr["TransactionId"] == System.DBNull.Value) ? 0 : Convert.ToInt64(dr["TransactionId"]),
                        TransactionAmount = (dr["TransactionAmount"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["TransactionAmount"]),
                        TransactionStatus = (dr["TransactionStatus"] == System.DBNull.Value) ? null : dr["TransactionStatus"].ToString(),
                        Transaction_Message = (dr["Transaction_Message"] == System.DBNull.Value) ? null : dr["Transaction_Message"].ToString(),
                        Organization_Name = (dr["Organization_Name"] == System.DBNull.Value) ? null : dr["Organization_Name"].ToString(),
                        ExpirySubscription = (dr["ExpiryTime"] == System.DBNull.Value) ? DateTime.Now : Convert.ToDateTime(dr["ExpiryTime"]),
                        PaymentDate = (dr["PaymentDate"] == System.DBNull.Value) ? DateTime.Now : Convert.ToDateTime(dr["PaymentDate"]),
                        activationdays = (dr["ActivationTime"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["ActivationTime"]),
                        CustomerName = (dr["CustomerName"] == System.DBNull.Value) ? null : dr["CustomerName"].ToString(),
                        CustomerMobileNo = (dr["CustomerMobileNo"] == System.DBNull.Value) ? null : dr["CustomerMobileNo"].ToString(),
                        CustomerEmail = (dr["CustomerEmail"] == System.DBNull.Value) ? null : dr["CustomerEmail"].ToString(),
                        Subscription_Type = (dr["Subscription_Type"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["Subscription_Type"]),
                        FreeTrial = (dr["FreeTrial"] == System.DBNull.Value) ? false : Convert.ToBoolean(dr["FreeTrial"]),
                        OrgId = (dr["OrgId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["OrgId"]),
                        SubscriptionAmountLeft = (dr["SubscriptionAmountLeft"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["SubscriptionAmountLeft"]),
                        PlanDetails = (dr["PlaneTypeDetails"] == System.DBNull.Value) ? null : dr["PlaneTypeDetails"].ToString()

                    });
                }
                HQSLog.LogVerbose("Get_SubscriptionPaymentDetails()", lstr);
                HQSLog4Net.Debug(lstr, "SubscriptionPayment()");

            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "AccountDA - Get_SubscriptionPaymentDetails()");
                throw ex;
            }
            return lstr;
        }

        public AuthUser getAccountUsersDetails(int orgId, string userId)
        {
            HQSLog.LogInformation(TAG + "-> getAccountUsersDetails()-> User Login:-> _objDa.GetDataSet()->");
            try
            {
                AuthUser authUser = new AuthUser();
                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@OrgId", orgId);
                param[1] = new SqlParameter("@UserId", userId);
                ds = _objDa.GetDataSet("USP_GetAccountUserDetails", param);
                if (ds.Tables.Count > 0)
                {

                    authUser.Id = (ds.Tables[0].Rows[0]["Id"] == System.DBNull.Value) ? null : ds.Tables[0].Rows[0]["Id"].ToString();
                    authUser.UserType = (ds.Tables[0].Rows[0]["UserTypeId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(ds.Tables[0].Rows[0]["UserTypeId"]);
                    authUser.ExpiryTime = (ds.Tables[0].Rows[0]["ExpiryTime"] == System.DBNull.Value) ? DateTime.Now : Convert.ToDateTime(ds.Tables[0].Rows[0]["ExpiryTime"]);


                }
                return authUser;

            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "AccountDA - Get_SubscriptionPaymentDetails()");
                throw ex;
            }
        }

        private void sendSubscribeMail(int orgId, string name, string email, string contact)
        {
            try
            {
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrgId", orgId);

                //Generate link id for each Organization
                _objDa = new DataAccess(ApiConfig.Environment);
                string linked = "";
                Guid id = (Guid)_objDa.ExecuteScalar("USP_SelectLinkIdOrg", param);

                //Organization Subscription URL
                linked = SmtpConfig.WebUrl + "?id=" + id;

                param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);

                //Get Mail Body text for Organization Subscription
                string body = (string)_objDa.ExecuteScalar("USP_SelectMailtxt", param);
                body = body.Replace("$name$", name).Replace("$cust$", orgId.ToString()).Replace("$contact$", contact).Replace("$linkid$", linked);
                var toAddress = new MailAddress(email, name);
                //string subject = name + " - Subscribtion Added";
                string subject = "Activate Your Account";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                AlternateView av1 = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, email)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }
        private void sendUserVerificationMail(string userid, int orgId, string name, string email)
        {
            try
            {
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrgId", orgId);

                //Generate link id for each Organization
                _objDa = new DataAccess(ApiConfig.Environment);
                string orgname = (string)_objDa.ExecuteScalar("USP_GetOrgizationName", param);


                //Generate link id for each Organization
                param = new SqlParameter[1];
                param[0] = new SqlParameter("@userid", userid);
                _objDa = new DataAccess(ApiConfig.Environment);
                string linked = "";
                Guid id = (Guid)_objDa.ExecuteScalar("USP_SelectUserLinkId", param);

                //Organization Subscription URL
                linked = SmtpConfig.NewUserAddUrl + "?id=" + id;

                param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);

                //Get Mail Body text for Organization Subscription
                string body = (string)_objDa.ExecuteScalar("USP_SelectVerifyMailtxt", param);
                body = body.Replace("$name$", name).Replace("$orgname$", orgname).Replace("$linkid$", linked);
                var toAddress = new MailAddress(email, name);
                //var toAddress = new MailAddress("roy.yogesh1@gmail.com",name);
                //string subject = name + " - Email Verification";
                string subject = " Please verify your Mail / Email verification";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, email)
                //using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, "roy.yogesh1@gmail.com")
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                    UpdateUserEmailVerificationTime(userid);
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }

        private void UpdateUserEmailVerificationTime(string userid)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@UserId", userid);
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery("USP_UpdateEmailVerificationTime", param);

            }
            catch (Exception e)
            {
                throw e;
            }

        }

        private void sendUserAddedMail(string userid, int orgId, string name, string email, string Mobile, int flag)
        {
            try
            {
                string subject = string.Empty;
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrgId", orgId);

                //Generate link id for each Organization
                _objDa = new DataAccess(ApiConfig.Environment);
                string orgname = (string)_objDa.ExecuteScalar("USP_GetOrgizationName", param);


                //Generate link id for each Organization
                param = new SqlParameter[1];
                param[0] = new SqlParameter("@userid", userid);
                _objDa = new DataAccess(ApiConfig.Environment);
                string linked = "";
                Guid id = (Guid)_objDa.ExecuteScalar("USP_SelectUserLinkId", param);

                //Organization Subscription URL
                linked = SmtpConfig.NewUserAddUrl + "?id=" + id;

                param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);

                //Get Mail Body text for Organization Subscription
                string body = (string)_objDa.ExecuteScalar("USP_SelectMailtxt", param);
                body = body.Replace("$name$", name).Replace("$cust$", orgId.ToString()).Replace("$linkid$", linked).Replace("$orgname$", orgname).Replace("$contact$", Mobile);
                var toAddress = new MailAddress(email, name);
                if (flag == 3)
                    subject = name + " - Subscribtion Updated";
                if (flag == 4)
                    subject = name + " -Updated User Details";
                if (flag == 4)
                    subject = name + " -Added Register Address";

                subject = name + "-Subscription added";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, email)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }

        private void sendSuperUserAddedMail(string userid, int orgId, string name, string email, int flag, string Mobile, string Address)
        {
            try
            {
                string subject = string.Empty;
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OrgId", orgId);

                //Generate link id for each Organization
                _objDa = new DataAccess(ApiConfig.Environment);
                string orgname = (string)_objDa.ExecuteScalar("USP_GetOrgizationName", param);


                //Generate link id for each Organization
                param = new SqlParameter[1];
                param[0] = new SqlParameter("@userid", userid);
                _objDa = new DataAccess(ApiConfig.Environment);
                string linked = "";
                Guid id = (Guid)_objDa.ExecuteScalar("USP_SelectUserLinkId", param);

                //Organization Subscription URL
                linked = SmtpConfig.NewUserAddUrl + "?id=" + id;

                param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);

                //Get Mail Body text for Organization Subscription
                string body = (string)_objDa.ExecuteScalar("USP_SelectuseraddedMailtxt", param);
                body = body.Replace("$name$", name).Replace("$cust$", orgId.ToString()).Replace("$contact$", Mobile).Replace("$Address$", Address).Replace("$linkid$", linked).Replace("$orgname$", orgname);
                var toAddress = new MailAddress(email, name);
                if (flag == 3)
                    subject = name + " - Subscribtion Updated";
                if (flag == 4)
                    subject = name + " -Updated User Details";
                if (flag == 4)
                    subject = name + " -Added Register Address";

                subject = "Validate Your Account";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, email)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public NewUser AdminCreateUser(UserData obj)
        {
            HQSLog.LogInformation(TAG + "-> AdminCreateUser()-> Admin User:->" + obj);
            try
            {
                PasswordHash h = PasswordHash.CreatePasswordHash(obj.Password);
                NewUser nu = new NewUser();
                nu.ExistUsers = new List<UserInfo>();

                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@firstname", obj.FirstName);
                param[1] = new SqlParameter("@lastname", obj.LastName);
                param[2] = new SqlParameter("@emailId", obj.EmailId);
                param[3] = new SqlParameter("@mobile", obj.Mobile);
                param[4] = new SqlParameter("@UserId", obj.UserId);
                param[5] = new SqlParameter("@OrgId", obj.OrgId);

                //Create a new row in the Address table for the Organization
                DataSet ds = new DataSet();
                ds = _objDa.GetDataSet("USP_UsersExistance", param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ds.Tables[0].AsEnumerable().ToList().ForEach(x =>
                    {
                        UserInfo us = new UserInfo();
                        us.Name = x["firstname"].ToString();
                        us.UserId = x["id"].ToString();
                        nu.ExistUsers.Add(us);
                    });
                }
                else
                {

                    //Initilizing Parameters
                    param = new SqlParameter[11];
                    param[0] = new SqlParameter("@OrgId", obj.OrgId);
                    param[1] = new SqlParameter("@firstname", obj.FirstName);
                    param[2] = new SqlParameter("@lastname", obj.LastName);
                    param[3] = new SqlParameter("@EmailId", obj.EmailId);
                    param[4] = new SqlParameter("@Mobile", obj.Mobile);
                    param[5] = new SqlParameter("@UserTypeId", obj.UserType);
                    param[6] = new SqlParameter("@id", obj.UserId);
                    param[7] = new SqlParameter("@Username", obj.Username);
                    param[8] = new SqlParameter("@PwdHash", h.PasswordKey);
                    param[9] = new SqlParameter("@PwdSalt", h.Salt);
                    param[10] = new SqlParameter("@EmployeeID", obj.EmployeeID);

                    _objDa = new DataAccess(ApiConfig.Environment);
                    nu.NewUserId = _objDa.ExecuteScalar("USP_InsertUsers", param).ToString();

                    nu.CompState = 1;

                }

                return nu;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> AdminCreateUser()");
                //HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }

        }

        public string UpdateUserProfileDetails(UserDetails obj, APISession api)
        {
            HQSLog.LogInformation(TAG + "-> UpdateUserDetails()-> Update User:->");
            try
            {
                //NewUser nu = new NewUser();
                //Creating Password Hash
                //PasswordHash h = PasswordHash.CreatePasswordHash(obj.Password);

                //Initilizing Parameters
                int addressId = HelperDA.InsertAddress(obj.Address);
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@Firstname", obj.Firstname);
                param[1] = new SqlParameter("@Middlename", obj.Middlename);
                param[2] = new SqlParameter("@Lastname", obj.Lastname);
                param[3] = new SqlParameter("@EmailId", obj.EmailId);
                param[4] = new SqlParameter("@Mobile", obj.Mobile);
                param[5] = new SqlParameter("@UserTypeId", obj.UserTypeId);
                param[6] = new SqlParameter("@AddressId", addressId);
                param[7] = new SqlParameter("@UserId", api.UserId);
                //Updating User Details with respect to user id
                _objDa = new DataAccess(ApiConfig.Environment);
                //int Id=_objDa.ExecuteNonQuery("USP_UpdateUserProfile", param);
                string Id = _objDa.ExecuteScalar("USP_UpdateUserProfile", param).ToString();

                //_objDa.ExecuteNonQuery("USP_UpdateUsers", param);
                //nu.CompState = 2;
                //nu.NewUserId = UserId;
                //send a mail to user to that user updated to the system
                sendUserAddedMail(api.UserId, api.OrgId, obj.Firstname + " " + obj.Lastname, obj.EmailId, obj.Mobile, 3);

                return Id.ToString();
                //return nu.NewUserId;


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> UpdateUserDetails()");
                //HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
        }

        public NewUser UpdateUserDetails(UserDetail obj)
        {
            HQSLog.LogInformation(TAG + "-> UpdateUserDetails()-> Update User:->");
            try
            {
                NewUser nu = new NewUser();
                //Creating Password Hash
                PasswordHash h = PasswordHash.CreatePasswordHash(obj.Password);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@Username", obj.UserName);
                param[1] = new SqlParameter("@SecurityId", obj.SecurtyQuestionId);
                param[2] = new SqlParameter("@SecurityAnswer", obj.SecurtyAnswer);
                param[3] = new SqlParameter("@GovtIdType", obj.GovtIdTypeId);
                param[4] = new SqlParameter("@GovtIdDetails", obj.GovtId);
                param[5] = new SqlParameter("@PwdHash", h.PasswordKey);
                param[6] = new SqlParameter("@PwdSalt", h.Salt);
                param[7] = new SqlParameter("@Id", obj.UserId);
                //Updating User Details with respect to user id
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery("USP_UpdateUsers", param);
                nu.CompState = 2;
                nu.NewUserId = obj.UserId;
                //string EmailId = GetEmailByUserId(obj.UserId);
                //send a mail to user to that user updated to the system
                //sendUserAddedMail(obj.UserId, api.OrgId, obj.UserName, EmailId, 4);

                return nu;

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> UpdateUserDetails()");
                //HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
        }
        public string CreateUser(Register obj)
        {
            HQSLog.LogInformation(TAG + "-> CreateUser()-> Create User:->" + query);
            //HQSLog.LogInformation("Ajax Call for Create User");
            string userId = RandomString();
            try
            {
                PasswordHash h = PasswordHash.CreatePasswordHash(obj.Password);
                string query = @"INSERT INTO [dbo].[Users] (Id,[Username],firstname, middlename, lastname,[EmailId],[Mobile],UserTypeId,PwdSalt,PwdHash,CompletionState)
     VALUES ('" + userId + "','" + obj.Username + "','" + obj.FirstName + "','" + obj.MiddleName + "','" + obj.LastName + "','"
     + obj.EmailId + "','" + obj.Mobile + "'," + obj.UserType + ",'" + h.Salt + "','" + h.PasswordKey + "',1)";
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery(query);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> CreateUser()");
                //HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return userId;
        }
        public int RegisterAddres(RegisterAddress obj, APISession api)
        {

            HQSLog.LogInformation(TAG + "-> RegisterAddres()-> RegisteredAdd:->");
            //HQSLog.LogInformation("Ajax Call for Create User");
            int id = 0;
            try
            {
                if (obj.Address == null)
                    return id;

                //Create a record in Address
                string query = @"INSERT INTO [dbo].[Addresses] ([Address1],[Address2],[City],[StateId],[CountryId],[Pin])
      Output Inserted.Id VALUES ('" + obj.Address.Address1 + "','" + obj.Address.Address2 + "'," + obj.Address.City + "," + obj.Address.StateId + "," +
                    obj.Address.CountryId + "," + obj.Address.Pin + ");";
                _objDa = new DataAccess(ApiConfig.Environment);
                int addId = (int)_objDa.ExecuteScalar(query);

                query = @"UPDATE [dbo].[Users]
                           SET [AddressId] = " + addId +
                              ",[SecurityId] =" + obj.SecurtyQuestionId +
                              ",[SecurityAnswer] = '" + obj.SecurtyAnswer + "'" +
                              ",[GovtIdType] = " + obj.GovtIdTypeId +
                              ",[GovtIdDetails] ='" + obj.GovtId + "' " +
                           ", completionstate =2 WHERE id='" + obj.UserId + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                int i = _objDa.ExecuteNonQuery(query);
                if (i > 0)
                {
                    id = 2;
                    SqlParameter[] param = new SqlParameter[2];
                    //param[0] = new SqlParameter("@EmailId", emailid);
                    param[0] = new SqlParameter("@UserId", obj.UserId);
                    param[1] = new SqlParameter("@OrgId", api.OrgId);
                    _objDa = new DataAccess(ApiConfig.Environment);
                    DataSet ds = _objDa.GetDataSet("USP_SelectEmailId", param);
                    UserInfo us = new UserInfo();
                    string result = string.Empty;
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //UserInfo us = new UserInfo();
                        us.FirstName = ds.Tables[0].Rows[0]["FirstName"].ToString();
                        us.LastName = ds.Tables[0].Rows[0]["LastName"].ToString();
                        us.EmailId = ds.Tables[0].Rows[0]["EmailId"].ToString();
                    }
                    sendUserAddedMail(obj.UserId, api.OrgId, us.FirstName + " " + us.LastName, us.EmailId, us.Mobile, 5);
                }
                else
                {
                    new Exception("Please check all the fields");
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> RegisterAddres()");
                //HQSLog.LogException(e, "AccpuntDA - Register Address()");
                throw e;
            }
            return id;
        }
        public AuthUser ValidateLogin(User obj)
        {
            HQSLog.LogInformation(TAG + "-> ValidateLogin()-> User Login:-> _objDa.GetDataSet()->" + ds);
            string i = "0";
            AuthUser us = null;
            try
            {
                SqlParameter[] param = new SqlParameter[1];

                DataSet ds = new DataSet();
                //Initilizing Parameters  
                param[0] = new SqlParameter("@username", obj.UserId);
                //Select Password Hash by username
                _objDa = new DataAccess(ApiConfig.Environment);
                ds = _objDa.GetDataSet("USP_SelectPasswordsHashByUserName", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        obj.PwdSalt = ds.Tables[0].Rows[0]["PwdSalt"].ToString();
                        obj.PwdHash = ds.Tables[0].Rows[0]["PwdHash"].ToString();
                        PasswordHash h = new PasswordHash(obj.PwdSalt, obj.PwdHash);
                        if (h.IsPasswordValid(obj.Password) == true)
                            i = ds.Tables[0].Rows[0]["id"].ToString();
                    }
                    else
                    {
                        //Initilizing Parameters
                        param = new SqlParameter[1];
                        param[0] = new SqlParameter("@email", obj.UserId);
                        //Get Password Hash Information by using Email Id
                        _objDa = new DataAccess(ApiConfig.Environment);
                        ds = _objDa.GetDataSet("USP_SelectPasswordsHashByEmail", param);

                        if (ds.Tables[0].Rows.Count == 1)
                        {
                            obj.PwdSalt = ds.Tables[0].Rows[0]["PwdSalt"].ToString();
                            obj.PwdHash = ds.Tables[0].Rows[0]["PwdHash"].ToString();
                            PasswordHash h = new PasswordHash(obj.PwdSalt, obj.PwdHash);
                            if (h.IsPasswordValid(obj.Password) == true)
                                i = ds.Tables[0].Rows[0]["id"].ToString();
                        }
                        else
                        {
                            //Initilizing Parameters
                            param = new SqlParameter[1];
                            param[0] = new SqlParameter("@mobile", obj.UserId);
                            //Get Password Hash Information by using Mobile
                            _objDa = new DataAccess(ApiConfig.Environment);
                            ds = _objDa.GetDataSet("USP_SelectPasswordsHashByMobile", param);

                            if (ds.Tables[0].Rows.Count == 1)
                            {
                                obj.PwdSalt = ds.Tables[0].Rows[0]["PwdSalt"].ToString();
                                obj.PwdHash = ds.Tables[0].Rows[0]["PwdHash"].ToString();
                                PasswordHash h = new PasswordHash(obj.PwdSalt, obj.PwdHash);
                                if (h.IsPasswordValid(obj.Password) == true)
                                    i = ds.Tables[0].Rows[0]["id"].ToString();
                            }
                        }
                    }
                }
                if (i != "0")
                {

                    //Initilizing Parameters
                    param = new SqlParameter[1];
                    param[0] = new SqlParameter("@id", i);
                    //Get User small information
                    _objDa = new DataAccess(ApiConfig.Environment);
                    ds = _objDa.GetDataSet("USP_GetUserLoginInfo", param);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count == 1)
                        {
                            us = new AuthUser();
                            var sss = ds.Tables[0].Rows[0];
                            us.Name = sss["Firstname"].ToString() + (sss["Middlename"] != DBNull.Value ? (" " + sss["Middlename"].ToString() + " ") : " ") + sss["Lastname"].ToString();
                            us.Id = i;
                            string orgId = sss["OrgId"].ToString();
                            us.CompState = (int)sss["completionstate"];
                            us.IsUpdateOrg = (int)sss["IsUpdateOrg"];
                            us.UserType = (int)sss["UserTypeId"];
                            us.IsTermCondition = (int)sss["IsTermCondition"];
                            us.ExpiryTime = (sss["ExpiryTime"] == System.DBNull.Value ? DateTime.Now : Convert.ToDateTime(sss["ExpiryTime"]));
                            us.StatusId = (sss["OrganizationStatus"] == System.DBNull.Value ? null : Convert.ToString(sss["OrganizationStatus"]));
                            //us.RefreshtokenExpire = (sss["RefreshExpire"]== System.DBNull.Value ? null : sss["RefreshExpire"].ToString());
                            //us.AccessTokenExpire = (sss["AccessExpire"] == System.DBNull.Value ? null : sss["AccessExpire"].ToString());

                        }
                    }
                }

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> ValidateLogin()");
                //HQSLog.LogException(e);
                throw e;
            }

            return us;

        }

        public IEnumerable<GetUserData> GetUserDetails(string UserId, int orgId, int pageNo, int rowCount, string sortOrder, string sortColumn)
        {
            HQSLog.LogInformation(TAG + "-> GetUserDetails()-> Getting User Details:->" + ds);
            List<GetUserData> lst = new List<GetUserData>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@UserId", UserId);
                param[1] = new SqlParameter("@OrgId", orgId);
                param[2] = new SqlParameter("@PageNo", pageNo);
                param[3] = new SqlParameter("@RowCount", rowCount);
                param[4] = new SqlParameter("@sortOrder", sortOrder);
                param[5] = new SqlParameter("@sortColumn", sortColumn);
                //Select All Cities according to StateID
                DataSet ds = _objDa.GetDataSet("USP_GetUserDetails", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GetUserData
                    {
                        UserId = (dr["Id"] == System.DBNull.Value) ? null : dr["Id"].ToString(),
                        UserName = (dr["Username"] == System.DBNull.Value) ? null : dr["Username"].ToString(),
                        FirstName = (dr["Firstname"] == System.DBNull.Value) ? null : dr["Firstname"].ToString(),
                        MiddleName = (dr["Middlename"] == System.DBNull.Value) ? null : dr["Middlename"].ToString(),
                        LastName = (dr["Lastname"] == System.DBNull.Value) ? null : dr["Lastname"].ToString(),
                        ImagePath = (dr["ImagePath"] == System.DBNull.Value) ? null : dr["ImagePath"].ToString().Replace("\\", "/"),
                        Mobile = (dr["Mobile"] == System.DBNull.Value) ? null : dr["Mobile"].ToString(),
                        OrgId = Convert.ToInt32(dr["OrgId"]),
                        IsMobileVerified = (dr["IsMobileVerified"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["IsMobileVerified"]),
                        IsEmailVerified = (dr["IsEmailVerified"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["IsEmailVerified"]),
                        IsGovtIdVerified = (dr["IsGovtIdVerified"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["IsGovtIdVerified"]),
                        IsActive = (dr["IsActive"] == System.DBNull.Value) ? false : Convert.ToBoolean(dr["IsActive"]),
                        //GovtIdTypeId = (dr["GovtIdTypeId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["GovtIdTypeId"]),
                        GovtIdType = (dr["GovtIdType"] == System.DBNull.Value) ? null : dr["GovtIdType"].ToString(),
                        GovtIdDetails = (dr["GovtIdDetails"] == System.DBNull.Value) ? null : dr["GovtIdDetails"].ToString(),
                        Type = (dr["Type"] == System.DBNull.Value) ? null : dr["Type"].ToString(),
                        GSTNo = (dr["GSTNo"] == System.DBNull.Value) ? null : dr["GSTNo"].ToString(),
                        GSTTypeID = Convert.ToInt32((dr["GSTTypeID"] == System.DBNull.Value) ? null : dr["GSTTypeID"]),
                        GSTType = (dr["GSTType"] == System.DBNull.Value) ? null : dr["GSTType"].ToString(),
                        CompanyName = (dr["CompanyName"] == System.DBNull.Value) ? null : dr["CompanyName"].ToString(),
                        OpeningBalance = (dr["OpeningBalance"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["OpeningBalance"]),
                        UserStatus = Convert.ToInt32(dr["Status"]),
                        UserType = (dr["UserTypeId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["UserTypeId"]),
                        EmailId = (dr["EmailId"] == System.DBNull.Value) ? null : dr["EmailId"].ToString(),
                        totalRowCount = Convert.ToInt32(dr["TotalCount"]),
                        Additional_CreditLimit = (dr["Additional_CreditLimit"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["Additional_CreditLimit"]),
                        Balance_Available = (dr["Balance_Available"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["Balance_Available"]),
                        Balance_Used = (dr["Balance_Used"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["Balance_Used"]),
                        CreditLimit = (dr["CreditLimit"] == System.DBNull.Value) ? 0 : Convert.ToDecimal(dr["CreditLimit"]),
                        Address = new Address
                        {
                            Address1 = (dr["Address1"] == System.DBNull.Value) ? null : dr["Address1"].ToString(),
                            Address2 = (dr["Address2"] == System.DBNull.Value) ? null : dr["Address2"].ToString(),
                            City = (dr["City"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["City"]),
                            CountryId = (dr["CountryId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["CountryId"]),
                            Id = (dr["Id1"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["Id1"]),
                            Pin = (dr["Pin"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["Pin"]),
                            StateId = (dr["StateId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["StateId"]),
                            DistrictId = (dr["DistrictId"] == System.DBNull.Value) ? 0 : Convert.ToInt32(dr["DistrictId"]),
                            DistrictName = (dr["DistrictName"] == System.DBNull.Value) ? null : dr["DistrictName"].ToString(),
                            CityName = (dr["CityName"] == System.DBNull.Value) ? null : dr["CityName"].ToString(),
                            CountryName = (dr["CountryName"] == System.DBNull.Value) ? null : dr["CountryName"].ToString(),
                            StateName = (dr["StateName"] == System.DBNull.Value) ? null : dr["StateName"].ToString()
                        }
                    });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetUserDetails()");
                //HQSLog.LogException(e, "AjaxDA - GetUserDetails()");
                throw e;
            }
            return lst;
        }
        public AuthUser ValidateRefreshToken(string refreshToken, DateTime CurrentTime)
        {
            HQSLog.LogInformation(TAG + "-> ValidateRefreshToken()-> Refresh Token:->" + ds);

            AuthUser us = null;
            _objDa = new DataAccess(ApiConfig.Environment);
            //DataSet ds = new DataSet();
            ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                //param[0] = new SqlParameter("@Accesstoken", Accesstoken);
                param[0] = new SqlParameter("@RefreshToken", refreshToken);
                //param[2] = new SqlParameter("@Username", username);
                param[1] = new SqlParameter("@CurrentTime", CurrentTime);
                DataSet ds = _objDa.GetDataSet("USP_ValidateRefreshToken", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        us = new AuthUser();
                        var sss = ds.Tables[0].Rows[0];
                        us.Name = sss["Firstname"].ToString() + (sss["Middlename"] != DBNull.Value ? (" " + sss["Middlename"].ToString() + " ") : " ") + sss["Lastname"].ToString();
                        us.Id = sss["id"].ToString();
                        us.CompState = (int)sss["completionstate"];
                        us.UserType = (int)sss["UserTypeId"];
                        us.IsTermCondition = (int)sss["IsTermCondition"];
                        us.IsUpdateOrg = (int)sss["IsUpdateOrg"];
                        //us.RefreshtokenExpire = (sss["RefreshExpire"] == System.DBNull.Value ? null : sss["RefreshExpire"].ToString()); ;

                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> ValidateRefreshToken()");
                //HQSLog.LogException(e);
                throw e;
            }
            return us;
        }
        private Random random = new Random();
        public string RandomString()
        {
            HQSLog.LogInformation(TAG + "-> RandomString()-> Getting Random String:" + ds);
            int val = 0;
            string ss = "";
            try
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                ss = new string(Enumerable.Repeat(chars, 6)
                  .Select(s => s[random.Next(s.Length)]).ToArray());
                string query = "select 1 from Users where id='" + ss + "'";
                DataSet ds = new DataSet();
                _objDa = new DataAccess(ApiConfig.Environment);
                ds = _objDa.GetDataSet(query);
                if (ds.Tables.Count > 0)
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        val = 1;
                    }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> RandomString()");
                //HQSLog.LogException(ex, "RandomString");
            }
            if (val > 0)
                return ss;
            else
                return RandomString();
        }
        public void SaveUserImageExt(string id, string ext)
        {
            HQSLog.LogInformation(TAG + "-> SaveUserImageExt()-> User ImageExtension:" + query);
            //HQSLog.LogInformation("Saving Image Extenstion");
            try
            {
                string query = @"UPDATE [dbo].[Users]
                           SET [ImgExtension] = '" + ext + "', completionstate = 3  WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery(query);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> SaveUserImageExt()");
                //HQSLog.LogException(e, "AjaxDA - SaveUserImageExt()");
                throw e;
            }
        }
        public string GetImageUserExtension(string id)
        {
            HQSLog.LogInformation(TAG + "-> GetImageUserExtension()-> User ImageExtension:" + query);
            //HQSLog.LogInformation("Getting Image Extenstion");
            try
            {
                string query = @"select ImgExtension from Users WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                string ext = (string)_objDa.ExecuteScalar(query);
                return ext;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetImageUserExtension()");
                //HQSLog.LogException(e, "AjaxDA - GetImageUserExtension()");
                throw e;

            }
        }
        public string GetImageOrgExtension(string id)
        {
            HQSLog.LogInformation(TAG + "-> GetImageOrgExtension()-> Org ImageExtension:" + query);
            //HQSLog.LogInformation("Getting Image Extenstion");
            try
            {
                string query = @"select ImgFileExt from Organizations WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                string ext = (string)_objDa.ExecuteScalar(query);
                return ext;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetImageOrgExtension()");
                //HQSLog.LogException(e, "AjaxDA - GetImageOrgExtension()");
                throw e;

            }
        }
        public void GetProductImagePath(string id, string path)
        {
            HQSLog.LogInformation(TAG + "-> GetProductImagePath()-> Product ImagePath:" + query);
            //HQSLog.LogInformation("Getting Image Path");
            try
            {
                string query = @"SELECT [dbo].[Product]
                           [ImagePath]= '" + path + "' WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery(query);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetProductImagePath()");
                //HQSLog.LogException(e, "AjaxDA - GetProductImagePath()");
                throw e;
            }
        }
        public void SaveOrganisationImagePath(string id, string filepath)
        {
            HQSLog.LogInformation(TAG + "-> SaveOrganisationImagePath()-> Organization ImagePath:" + query);
            //HQSLog.LogInformation("Saving Image Path");
            try
            {
                string query = @"UPDATE [dbo].[Organizations]
                           SET [ImagePath] = '" + filepath + "' WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery(query);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> SaveOrganisationImagePath()");
                //HQSLog.LogException(e, "AjaxDA - SaveOrganisationImagePath()");
                throw e;
            }
        }
        public void SaveOrganisationImageLogoPath(string id, string filepath)
        {
            HQSLog.LogInformation(TAG + "-> SaveOrganisationImageLogoPath()-> Organization ImagePath:" + query);
            //HQSLog.LogInformation("Saving Image Logo Path");
            try
            {
                string query = @"UPDATE [dbo].[Organizations]
                           SET [ImageLogoPath] = '" + filepath + "' WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery(query);
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> SaveOrganisationImageLogoPath()");
                //HQSLog.LogException(e, "AjaxDA - SaveOrganisationImageLogoPath()");
                throw e;
            }
        }


        public int SaveUserImagePath(string id, string userid, string filepath)
        {
            HQSLog.LogInformation(TAG + "-> SaveUserImagePath()-> User ImagePath:" + query);
            //HQSLog.LogInformation("Saving Image Path");
            int i;
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@UserId", userid);
                param[1] = new SqlParameter("@ImagePath", filepath);
                param[2] = new SqlParameter("@Id", id);
                _objDa = new DataAccess(ApiConfig.Environment);
                i = _objDa.ExecuteNonQuery("USP_SaveUserImagePath", param);
                return i;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> SaveUserImagePath()");
                //HQSLog.LogException(e, "AjaxDA - SaveUserImagePath()");
                throw e;
            }
        }

        public string GetImageExtension(string id)
        {
            HQSLog.LogInformation(TAG + "-> GetImageExtension()-> ImageExtension:" + query);
            try
            {
                string query = @"select ImgExtension from Users WHERE id='" + id + "'";
                _objDa = new DataAccess(ApiConfig.Environment);
                string ext = (string)_objDa.ExecuteScalar(query);
                return ext;
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - SaveUserImageExt()");
                throw e;

            }
        }


        public void Logout(string Accesstoken, string RefreshToken)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Accesstoken", Accesstoken);
                param[1] = new SqlParameter("@RefreshToken", RefreshToken);
                //Delete the session object from the Database
                _objDa.ExecuteScalar("USP_DeleteAPISession", param);

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> Logout()");
                HQSLog.LogException(e, "Deleting Session - Logout()");
                throw e;
            }
        }

        public ForgetPassword GetSecurityQuestionByUser(string emailOrPhoneOrUserName)
        {
            HQSLog.LogInformation(TAG + "-> GetSecurityQuestionByUser()-> Refresh Token:->" + ds);

            ForgetPassword forgetPassword = new ForgetPassword();
            string pattern = @"(?<=[\w]{1})[\w-\._\+%]*(?=[\w]{0}@)";

            _objDa = new DataAccess(ApiConfig.Environment);
            //DataSet ds = new DataSet();
            ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@EmailOrPhoneOrUserName", emailOrPhoneOrUserName);
                DataSet ds = _objDa.GetDataSet("USP_GetSecurityQuestionByUser", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string email = Regex.Replace(ds.Tables[0].Rows[0]["EmailId"].ToString(), pattern, m => new string('*', m.Length));
                        forgetPassword.Id = ds.Tables[0].Rows[0]["Id"].ToString();
                        forgetPassword.Question = ds.Tables[0].Rows[0]["Question"].ToString();
                        forgetPassword.EmailId = email;

                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSecurityQuestionByUser()");
                //HQSLog.LogException(e);
                throw e;
            }
            return forgetPassword;
        }

        public string GenerateForgotPasswordLink(string id, string email = default(string), string securityAnswer = default(string))
        {
            HQSLog.LogInformation(TAG + "-> GenerateForgotPasswordLink()-> Refresh Token:->" + ds);

            string message = string.Empty;
            _objDa = new DataAccess(ApiConfig.Environment);
            ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@Id", id);
                if (email == null)
                    email = string.Empty;
                param[1] = new SqlParameter("@Email", email);
                if (securityAnswer == null)
                    securityAnswer = string.Empty;
                param[2] = new SqlParameter("@SecurityAnswer", securityAnswer);
                DataSet ds = _objDa.GetDataSet("USP_GenerateForgotPasswordLink", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Contains("Token"))
                            message = SendPasswordLinkToMail(ds.Tables[0].Rows[0]["Token"].ToString(), ds.Tables[0].Rows[0]["EMailId"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString());

                        if (ds.Tables[0].Columns.Contains("OTP"))
                            message = SendOTPToMail(ds.Tables[0].Rows[0]["OTP"].ToString(), ds.Tables[0].Rows[0]["EMailId"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString());

                        //invalid Answer 
                        if (ds.Tables[0].Columns.Contains("Invalid Answer"))
                            message = SendUnauthorisedPasswordResetDetailsToEmail(ds.Tables[0].Rows[0]["EMailId"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString(), ds.Tables[0].Rows[0]["Invalid Answer"].ToString(), 1);

                        //invalid Email
                        if (ds.Tables[0].Columns.Contains("Invalid Email"))
                            message = SendUnauthorisedPasswordResetDetailsToEmail(ds.Tables[0].Rows[0]["EMailId"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString(), ds.Tables[0].Rows[0]["Invalid Email"].ToString(), 2);

                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GenerateForgotPasswordLink()");
                //HQSLog.LogException(e);
                throw e;
            }
            return message;
        }

        private string SendPasswordLinkToMail(string token, string emailId, string firstName)
        {
            try
            {

                string linked = "";
                string result = string.Empty;
                //Organization Subscription URL
                linked = SmtpConfig.weburlResetPassword;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Reset your password";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + firstName + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>We've received a request to reset your password." +
                            "If you did not make the request, just ignore this email. Otherwise, you can reset your password using the link below.</p>" +
                            "<a style='border-radius: 25px; display: flex; ustify-content:center; margin-left:30%; margin-right:30%; background-color: #f44336;color: white;padding: 14px 25px;text-align: center;text-decoration: none;display: inline-block;' href=" + linked + "?Token=" + token + " 'target='_blank'>Reset My Password</a>" +
                            "<p>Regards,<br/>" +
                            "Smaketsolutions</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };
                //string path = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/Logo.png"); // my logo is placed in images folder
                //LinkedResource logo = new LinkedResource(path);
                //logo.ContentId = "companylogo";

                //string path1 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-facebook.png"); // my logo is placed in images folder
                //LinkedResource logo1 = new LinkedResource(path1);
                //logo1.ContentId = "facebook";

                //string path2 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-twitter.png"); // my logo is placed in images folder
                //LinkedResource logo2 = new LinkedResource(path2);
                //logo2.ContentId = "twitter";
                //string path3 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-linkedin.png"); // my logo is placed in images folder
                //LinkedResource logo3 = new LinkedResource(path3);
                //logo3.ContentId = "linkedin";
                //string path4 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-googleplus.png"); // my logo is placed in images folder
                //LinkedResource logo4 = new LinkedResource(path4);
                //logo4.ContentId = "googleplus";

                //string path5 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/growth_quotes.jpg"); // my logo is placed in images folder
                //LinkedResource logo5 = new LinkedResource(path5);
                //logo5.ContentId = "growth_quotes";

                //string path6 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-arrow.png"); // my logo is placed in images folder
                //LinkedResource logo6 = new LinkedResource(path6);
                //logo6.ContentId = "icon-arrow";

                //string path7 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/_icon-arrow.png"); // my logo is placed in images folder
                //LinkedResource logo7 = new LinkedResource(path7);
                //logo7.ContentId = "icon-arrow_1";
                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");

                //now add the AlternateView
                //av1.LinkedResources.Add(logo);
                //av1.LinkedResources.Add(logo1);
                //av1.LinkedResources.Add(logo2);
                //av1.LinkedResources.Add(logo3);
                //av1.LinkedResources.Add(logo4);
                //av1.LinkedResources.Add(logo5);
                //av1.LinkedResources.Add(logo6);
                //av1.LinkedResources.Add(logo7);

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "Success";
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }


        }

        private string SendOTPToMail(string OTP, string emailId, string firstName)
        {
            try
            {

                string result = string.Empty;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Subject: Reset your Smaket password";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + firstName + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>We have received a request to reset your Smaket password.</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>If this was not you, please contact your Admin immediately. If this was you, please enter the following one-time password to proceed:</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>" + OTP + "</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>NOTE: This OTP will expire in 10 minutes.</p>" +
                            "<p>Thank you for using Smaket.</p>" +
                            "<p>Regards, Smaket Solutions</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };
                //string path = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/Logo.png"); // my logo is placed in images folder
                //LinkedResource logo = new LinkedResource(path);
                //logo.ContentId = "companylogo";

                //string path1 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-facebook.png"); // my logo is placed in images folder
                //LinkedResource logo1 = new LinkedResource(path1);
                //logo1.ContentId = "facebook";

                //string path2 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-twitter.png"); // my logo is placed in images folder
                //LinkedResource logo2 = new LinkedResource(path2);
                //logo2.ContentId = "twitter";
                //string path3 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-linkedin.png"); // my logo is placed in images folder
                //LinkedResource logo3 = new LinkedResource(path3);
                //logo3.ContentId = "linkedin";
                //string path4 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-googleplus.png"); // my logo is placed in images folder
                //LinkedResource logo4 = new LinkedResource(path4);
                //logo4.ContentId = "googleplus";

                //string path5 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/growth_quotes.jpg"); // my logo is placed in images folder
                //LinkedResource logo5 = new LinkedResource(path5);
                //logo5.ContentId = "growth_quotes";

                //string path6 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-arrow.png"); // my logo is placed in images folder
                //LinkedResource logo6 = new LinkedResource(path6);
                //logo6.ContentId = "icon-arrow";

                //string path7 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/_icon-arrow.png"); // my logo is placed in images folder
                //LinkedResource logo7 = new LinkedResource(path7);
                //logo7.ContentId = "icon-arrow_1";
                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");

                //now add the AlternateView
                //av1.LinkedResources.Add(logo);
                //av1.LinkedResources.Add(logo1);
                //av1.LinkedResources.Add(logo2);
                //av1.LinkedResources.Add(logo3);
                //av1.LinkedResources.Add(logo4);
                //av1.LinkedResources.Add(logo5);
                //av1.LinkedResources.Add(logo6);
                //av1.LinkedResources.Add(logo7);

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "OTP Generated";
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }
        public string ValidatePassword(string UserId, string password)
        {
            HQSLog.LogInformation(TAG + "-> ValidatePassword()-> ValidatePassword:->");
            try
            {
                string returnResult = string.Empty;

                int result = UpdatePassword(password, UserId);
                if (result == 1 || result == 4)
                {
                    returnResult = "Password updated";
                }
                else
                {
                    returnResult = "Error occured";
                }

                return returnResult;

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> ValidatePassword()");
                //HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
        }

        public int UpdatePassword(string password, string UserId)
        {
            int result = 0;
            PasswordHash h = PasswordHash.CreatePasswordHash(password);
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@UserId", UserId);
                param[1] = new SqlParameter("@PwdHash", h.PasswordKey);
                param[2] = new SqlParameter("@PwdSalt", h.Salt);
                _objDa = new DataAccess(ApiConfig.Environment);
                result = Convert.ToInt32(_objDa.ExecuteScalar("USP_updatepassword", param));
                //SqlParameter[] sqlParameter = new SqlParameter[1];
                //sqlParameter[0] = new SqlParameter("@Token", UserId);
                //DataSet dsUserDetails = _objDa.GetDataSet("USP_GetUserNameAndEmailByToken", sqlParameter);
                //UserInfo us = new UserInfo();
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    us.EmailId = ds.Tables[0].Rows[0]["emailid"].ToString();
                //    us.UserId = ds.Tables[0].Rows[0]["UserId"].ToString();
                //    us.Name = ds.Tables[0].Rows[0]["Name"].ToString();
                //}

                //SendUpdatePasswordEmail(us);

            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->UpdatePassword()");
            }
            return result;
        }
        public string UpdateNormalUserPassword(string UserId, string oldpassword, string newpassword)
        {
            string returnResult = string.Empty;
           
            try
            {

                SqlParameter[] param = new SqlParameter[1];
               
                DataSet ds = new DataSet();
                //Initilizing Parameters  
                param[0] = new SqlParameter("@UserId", UserId);
                //Select Password Hash by username
                _objDa = new DataAccess(ApiConfig.Environment);
                ds = _objDa.GetDataSet("USP_SelectPasswordsHashByUserId", param);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    User obj  = new User();
                    obj.PwdSalt = ds.Tables[0].Rows[0]["PwdSalt"].ToString();
                    obj.PwdHash = ds.Tables[0].Rows[0]["PwdHash"].ToString();
                    PasswordHash h = new PasswordHash(obj.PwdSalt, obj.PwdHash);
                    if (h.IsPasswordValid(oldpassword) == true)
                    {

                        int result = 0;
                        PasswordHash h1 = PasswordHash.CreatePasswordHash(newpassword);
                        try
                        {

                            //Initilizing Parameters
                            SqlParameter[] param1 = new SqlParameter[3];
                            param1[0] = new SqlParameter("@UserId", UserId);
                            param1[1] = new SqlParameter("@PwdHash", h1.PasswordKey);
                            param1[2] = new SqlParameter("@PwdSalt", h1.Salt);
                            _objDa = new DataAccess(ApiConfig.Environment);
                            result = Convert.ToInt32(_objDa.ExecuteScalar("USP_updatepassword", param1));

                            if (result == 1)
                            {
                                returnResult = "Password updated";
                            }
                            else
                            {
                                returnResult = "Error occured";
                            }

                            return returnResult;
                        }
                        catch (Exception e)
                        {
                            HQSLog.LogException(e, TAG + "->UpdateNormalUserPassword()");
                        }
                    }
                    else
                    {
                        returnResult = "Incorrect Old Password";
                    }

                }
                else
                {
                    returnResult = "User Not Found";
                }


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->UpdateNormalUserPassword()");
            }
            return returnResult;
        }

        public string UpdateUserStatus(string UserId, bool IsActive)
        {
            string message = string.Empty;
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@UserId", UserId);
                param[1] = new SqlParameter("@IsActive", IsActive);
                message = _objDa.ExecuteScalar("USP_UpdateUserStatus", param)?.ToString();


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->UpdateUserStatus()");
            }
            return message;
        }

        private void SendUpdatePasswordEmail(UserInfo us)
        {
            try
            {
                string body = "Password updated";
                var toAddress = new MailAddress(us.EmailId, us.Name);
                //var toAddress = new MailAddress("roy.yogesh1@gmail.com",name);
                string subject = us.Name + " - Password updated";
                //string subject = name + " - Subscribtion Added";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, us.EmailId)
                //using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, "roy.yogesh1@gmail.com")
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public string ValidatePasswordResetOtp(string otp)
        {
            string message = string.Empty;
            try
            {
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OTP", otp);
                _objDa = new DataAccess(ApiConfig.Environment);
                DataSet ds = _objDa.GetDataSet("USP_ValidatePasswordResetOtp", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Contains("Token"))
                        {
                            message = SendPasswordLinkToMail(ds.Tables[0].Rows[0]["Token"].ToString(), ds.Tables[0].Rows[0]["EMailId"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString());
                        }
                        else
                        {
                            message = "Otp expired";
                        }
                    }
                }
                else
                {
                    message = "invalid otp";
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->ValidatePasswordResetOtp()");
            }
            return message;
        }


        private string SendUnauthorisedPasswordResetDetailsToEmail(string emailId, string firstName, string emailOrAnswer, int flag)
        {
            try
            {

                string linked = "";
                string result = string.Empty;
                string invalidParameter = string.Empty;
                if (flag == 1)
                {
                    invalidParameter = "security answer";
                }
                else
                {
                    invalidParameter = "email";
                }
                //Organization Subscription URL
                linked = SmtpConfig.weburlResetPassword;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Unauthorized password reset";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + firstName + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>We've received a request to reset your password." +
                            "But we did not get the authorized " + invalidParameter + "</p>" +
                            "<p>If you have not requested to reset your password please contact to our support team</p>" +
                            "<p>Regards,<br/>" +
                            "Smaketsolutions</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };
                //string path = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/Logo.png"); // my logo is placed in images folder
                //LinkedResource logo = new LinkedResource(path);
                //logo.ContentId = "companylogo";

                //string path1 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-facebook.png"); // my logo is placed in images folder
                //LinkedResource logo1 = new LinkedResource(path1);
                //logo1.ContentId = "facebook";

                //string path2 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-twitter.png"); // my logo is placed in images folder
                //LinkedResource logo2 = new LinkedResource(path2);
                //logo2.ContentId = "twitter";
                //string path3 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-linkedin.png"); // my logo is placed in images folder
                //LinkedResource logo3 = new LinkedResource(path3);
                //logo3.ContentId = "linkedin";
                //string path4 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-googleplus.png"); // my logo is placed in images folder
                //LinkedResource logo4 = new LinkedResource(path4);
                //logo4.ContentId = "googleplus";

                //string path5 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/growth_quotes.jpg"); // my logo is placed in images folder
                //LinkedResource logo5 = new LinkedResource(path5);
                //logo5.ContentId = "growth_quotes";

                //string path6 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/icon-arrow.png"); // my logo is placed in images folder
                //LinkedResource logo6 = new LinkedResource(path6);
                //logo6.ContentId = "icon-arrow";

                //string path7 = System.Web.Hosting.HostingEnvironment.MapPath(@"~/images/_icon-arrow.png"); // my logo is placed in images folder
                //LinkedResource logo7 = new LinkedResource(path7);
                //logo7.ContentId = "icon-arrow_1";
                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");

                //now add the AlternateView
                //av1.LinkedResources.Add(logo);
                //av1.LinkedResources.Add(logo1);
                //av1.LinkedResources.Add(logo2);
                //av1.LinkedResources.Add(logo3);
                //av1.LinkedResources.Add(logo4);
                //av1.LinkedResources.Add(logo5);
                //av1.LinkedResources.Add(logo6);
                //av1.LinkedResources.Add(logo7);

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "invalid " + invalidParameter;
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }


        }


        //public string GetEmailByUserId(string userId)
        //{
        //    string EmailId = string.Empty;
        //    SqlParameter[] paramUid = new SqlParameter[1];
        //    paramUid[0] = new SqlParameter("@UserId", userId);
        //    _objDa = new DataAccess(ApiConfig.Environment);
        //    DataSet ds = _objDa.GetDataSet("USP_SelectEmailIdByUserId", paramUid);
        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        EmailId = ds.Tables[0].Rows[0]["FirstName"].ToString();
        //    }

        //    return EmailId;
        //}


        public string[] DeleteOrganisation(string OrgId, string email)
        {
            HQSLog.LogInformation(TAG + "-> GenerateForgotPasswordLink()-> Refresh Token:->" + ds);

            string message = string.Empty;
            string tokenId = string.Empty;
            _objDa = new DataAccess(ApiConfig.Environment);
            ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@OrgId", OrgId);
                param[1] = new SqlParameter("@EmailId", email);
                DataSet ds = _objDa.GetDataSet("USP_DeleteOrg", param);
                tokenId = ds.Tables[0].Rows[0][0].ToString();
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Contains("OTP") && ds.Tables[0].Columns.Contains("Token"))
                            message = SendOTPToEMail(ds.Tables[0].Rows[0]["OTP"].ToString(), ds.Tables[0].Rows[0]["EmailId"].ToString(), ds.Tables[0].Rows[0]["ShortName"].ToString());
                        if (ds.Tables[0].Columns.Contains("Invalid Credential"))
                        {
                            message = "No";
                        }
                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GenerateForgotPasswordLink()");
                throw e;
            }
            return new string[] { message, tokenId };
        }


        private string SendOTPToEMail(string OTP, string emailId, string ShortName)
        {
            try
            {

                string result = string.Empty;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Subject: Delete your Smaket organization";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + ShortName + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>We have received a request to delete your Smaket organization.</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000> If this was not you, please contact your Admin immediately. If this was you, please enter the following one-time password to proceed: </p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>" + OTP + "</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>NOTE: This OTP will expire in 10 minutes.</p>" +
                            "<p>Thank you for using Smaket.</p>" +
                            "<p>Regards, Smaket Solutions </p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "OTP Generated";
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }


        public string ValidateDeleteOrgOtp(string otp, string Token)
        {
            string message = string.Empty;
            try
            {
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@OTP", otp);
                param[1] = new SqlParameter("@Token", Token);
                _objDa = new DataAccess(ApiConfig.Environment);
                DataSet ds = _objDa.GetDataSet("USP_ValidateDeleteOrgOtp", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Contains("Deleted"))
                        {
                            message = SendDeleteConfirmationToMail(ds.Tables[0].Rows[0]["OrgId"].ToString(), ds.Tables[0].Rows[0]["EmailId"].ToString(), ds.Tables[0].Rows[0]["Name"].ToString());

                        }
                        else
                        {
                            message = "Otp expired";
                        }
                    }
                }
                else
                {
                    message = "invalid otp";
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->ValidatePasswordResetOtp()");
            }
            return message;
        }


        private string SendDeleteConfirmationToMail(string OrgId, string emailId, string Name)
        {
            try
            {

                string linked = "";
                string result = string.Empty;
                //Organization Subscription URL
                linked = SmtpConfig.weburlResetPassword;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Account Deleted Successfully";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + Name + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>Your account has been  successfully deleted. Organization ID :" + OrgId +
                            "If you wish to reactivate your account, please contact Smaket solutions support team.</p>" +
                            "<p>Regards, Smaket Solutions</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };


                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");


                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "Success";
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }


        }

        public string GenerateOTPToCustmerEmail(string id, string email = default(string))
        {
            HQSLog.LogInformation(TAG + "-> GenerateOTPToCustmerEmail()-> Refresh Token:->" + ds);

            string message = string.Empty;
            _objDa = new DataAccess(ApiConfig.Environment);
            ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Id", id);
                if (email == null)
                    email = string.Empty;
                param[1] = new SqlParameter("@Email", email);

                DataSet ds = _objDa.GetDataSet("USP_GenerateOTPToEmail", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        if (ds.Tables[0].Columns.Contains("OTP"))
                            message = SendEmailVerificationOTPToMail(ds.Tables[0].Rows[0]["OTP"].ToString(), ds.Tables[0].Rows[0]["EMail"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString());

                        //invalid Answer 
                        if (ds.Tables[0].Columns.Contains("Invalid Answer"))
                            message = SendUnauthorisedOTPDetailsToEmail(ds.Tables[0].Rows[0]["EMail"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString(), ds.Tables[0].Rows[0]["Invalid Answer"].ToString(), 1);

                        //invalid Email
                        if (ds.Tables[0].Columns.Contains("Invalid Email"))
                            message = SendUnauthorisedOTPDetailsToEmail(ds.Tables[0].Rows[0]["EMail"].ToString(), ds.Tables[0].Rows[0]["Firstname"].ToString(), ds.Tables[0].Rows[0]["Invalid Email"].ToString(), 2);

                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GenerateOTPToCustmerEmail()");
                //HQSLog.LogException(e);
                throw e;
            }
            return message;
        }

        private string SendEmailVerificationOTPToMail(string OTP, string emailId, string firstName)
        {
            try
            {

                string result = string.Empty;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Subject: No counter customer email verification";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + firstName + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>We have received a request to verify email of customer.</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>If this was not you, please contact your Admin immediately. If this was you, please enter the following one-time otp to proceed:</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>" + OTP + "</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>NOTE: This OTP will expire in 10 minutes.</p>" +
                            "<p>Thank you for using Smaket.</p>" +
                            "<p>Regards, No Counter</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };

                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");


                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "OTP Generated";
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }

        }

        private string SendUnauthorisedOTPDetailsToEmail(string emailId, string firstName, string emailOrAnswer, int flag)
        {
            try
            {

                string linked = "";
                string result = string.Empty;
                string invalidParameter = string.Empty;
                if (flag == 1)
                {
                    invalidParameter = "security answer";
                }
                else
                {
                    invalidParameter = "email";
                }
                //Organization Subscription URL
                linked = SmtpConfig.weburlResetPassword;

                // param = new SqlParameter[0];
                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;
                //var toAddress = new MailAddress("Bidyacodefor.net@hotmail.com");
                string subject = "Unauthorized OTP";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + firstName + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>We've received a request to OTP for Email verification." +
                            "But we did not get the authorized " + invalidParameter + "</p>" +
                            "<p>If you have not requested to email verication please contact to our support team</p>" +
                            "<p>Regards,<br/>" +
                            "No Counter</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };
                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");

                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "invalid " + invalidParameter;
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }


        }

        public string ValidateCustomerEmailOtp(string otp, int OrgId)
        {
            string message = string.Empty;
            try
            {
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@OTP", otp);

                _objDa = new DataAccess(ApiConfig.Environment);
                DataSet ds = _objDa.GetDataSet("USP_ValidateVerificationOtp", param);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Contains("Verified"))
                        {
                            message = SendOtpConfirmationToMail(OrgId, ds.Tables[0].Rows[0]["Email"].ToString(), ds.Tables[0].Rows[0]["Name"].ToString());

                        }
                        else
                        {
                            message = "Otp expired";
                        }
                    }
                }
                else
                {
                    message = "invalid otp";
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->ValidateCustomerEmailOtp()");
            }
            return message;
        }

        private string SendOtpConfirmationToMail(int OrgId, string emailId, string Name)
        {
            try
            {

                string result = string.Empty;

                _objDa = new DataAccess(ApiConfig.Environment);
                string emailBody = string.Empty;

                string subject = "Email Verified Successfully";
                emailBody = "<html><head></head>";
                emailBody += "<body>" +
                            "<p style=font-size:15x;font-family:Arial;color:#000000>Dear " + Name + ",</p>" +
                            "<p style=font-size:15px;font-family:Arial;color:#000000>Your account has been verified successfully. Organization ID :" + OrgId +
                            "In case of any queries, please contact No Counter support team.</p>" +
                            "<p>Regards, No Counter</p>" +
                    "</body>";
                emailBody += "</html>";
                var smtp = new SmtpClient
                {
                    Host = SmtpConfig.Smtp,
                    Port = Convert.ToInt32(SmtpConfig.Port),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true,
                    Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
                };


                AlternateView av1 = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");


                //Sending mail to the Organization Owner
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
                {
                    Subject = subject,
                    Body = emailBody,
                    IsBodyHtml = true,
                })

                {
                    message.AlternateViews.Add(av1);
                    smtp.Send(message);
                    result = "Success";
                    return result;
                }

            }
            catch (Exception e)
            {
                throw e;
            }


        }
        public string UpdateNormalUserDetails(UserData obj)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];

                param[0] = new SqlParameter("@EmployeeID", obj.EmployeeID);
                param[1] = new SqlParameter("@Name", obj.FirstName);
                param[2] = new SqlParameter("@UserType", obj.UserType);
                param[3] = new SqlParameter("@UserId", obj.UserId);

                param[4] = new SqlParameter("@OutUserId", SqlDbType.NVarChar, 10);
                param[4].Direction = ParameterDirection.Output;

                _objDa = new DataAccess(ApiConfig.Environment);
                _objDa.ExecuteNonQuery("USP_UpdateCommonUsers", param);

                return param[4].Value != DBNull.Value
                    ? param[4].Value.ToString()
                    : null;
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, TAG + "-> UpdateNormalUserDetails()");
                throw;
            }
        }



        //---------------User Previlege

        public class UserCategoryRepository
        {
            private readonly string _con;

            public UserCategoryRepository(string connectionString)
            {
                _con = connectionString;
            }



            // CREATE / INSERT
            public int CreateUserCategory(UserCategory uc)
            {
                using (var con = new SqlConnection(_con))
                {
                    string q = @"INSERT INTO UserCategory(UserId, CategoryId)
                         OUTPUT INSERTED.Id
                         VALUES(@UserId, @CategoryId)";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@UserId", uc.UserId);
                    cmd.Parameters.AddWithValue("@CategoryId", uc.CategoryId);

                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            public int CreateUserSubCategory(int userCategoryId, int subCategoryId)
            {
                using (var con = new SqlConnection(_con))
                {
                    string q = @"INSERT INTO UserSubCategory(UserCategoryId, SubCategoryId)
                         OUTPUT INSERTED.Id
                         VALUES(@UCID, @SCID)";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@UCID", userCategoryId);
                    cmd.Parameters.AddWithValue("@SCID", subCategoryId);

                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            public void CreateCounter(int userSubCatId, int counterId)
            {
                using (var con = new SqlConnection(_con))
                {
                    string q = @"INSERT INTO UserSubCategoryCounters(UserSubCategoryId, CounterId)
                         VALUES(@USCID, @CID)";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@USCID", userSubCatId);
                    cmd.Parameters.AddWithValue("@CID", counterId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // GET ALL
            public List<UserCategoryResponse> GetAllUsersData(int OrgId)
            {
                DataSet ds = GetAll(OrgId);

                if (ds == null || ds.Tables.Count == 0)
                    return new List<UserCategoryResponse>();

                return ConvertAllUsers(ds);
            }

            private List<UserCategoryResponse> ConvertAllUsers(DataSet ds)
            {
                var finalList = new List<UserCategoryResponse>();

                // Validate dataset safety
                if (ds == null || ds.Tables.Count < 4)
                    return finalList;

                var userDetails = ds.Tables[0];
                var categoryTable = ds.Tables[1];
                var subTable = ds.Tables[2];
                var counterTable = ds.Tables[3];

                if (userDetails.Rows.Count == 0)
                    return finalList;

                var userIds = userDetails.AsEnumerable()
                    .Where(x => x["UserId"] != DBNull.Value)
                    .Select(x => x["UserId"].ToString())
                    .Distinct()
                    .ToList();

                foreach (var userId in userIds)
                {
                    // fetch basic user row from userDetails safely
                    var firstRow = userDetails.AsEnumerable()
                        .FirstOrDefault(r => r["UserId"] != DBNull.Value &&
                                             r["UserId"].ToString() == userId);

                    var response = new UserCategoryResponse
                    {
                        UserId = userId,
                        Name = firstRow != null && firstRow["Firstname"] != DBNull.Value
                                ? firstRow["Firstname"].ToString()
                                : string.Empty,

                        UserType = firstRow != null && firstRow["Type"] != DBNull.Value
                                ? firstRow["Type"].ToString()
                                : string.Empty,

                        EmployeeID = firstRow != null && firstRow["EmployeeID"] != DBNull.Value
                                ? firstRow["EmployeeID"].ToString()
                                : string.Empty,
                        // ✅ Add UId (INT)
                        UId = firstRow != null && firstRow["UID"] != DBNull.Value
                                ? Convert.ToInt32(firstRow["UID"])
                                : 0,

                        // ✅ Add IsActive (BIT → BOOL)
                        IsActive = firstRow != null && firstRow["IsActive"] != DBNull.Value
                            ? Convert.ToBoolean(firstRow["IsActive"])
                            : false,

                        Categories = new List<UserCategoryModel>()
                    };

                    // Fetch categories for user safely
                    var userCategories = categoryTable.AsEnumerable()
                        .Where(c =>
                            c["UserId"] != DBNull.Value &&
                            c["UserId"].ToString() == userId
                        );

                    foreach (var catRow in userCategories)
                    {
                        int catId = 0;
                        int.TryParse(catRow["Id"]?.ToString(), out catId);

                        var category = new UserCategoryModel
                        {
                            Id = catId,
                            CategoryId = catRow["CategoryId"] != DBNull.Value
                                            ? catRow["CategoryId"].ToString()
                                            : string.Empty,

                            CategoryName = catRow["CategoryName"] != DBNull.Value
                                            ? catRow["CategoryName"].ToString()
                                            : string.Empty,

                            SubCategories = new List<UserSubCategoryModel>()
                        };

                        // Fetch subcategories
                        var subRows = subTable.AsEnumerable().Where(s =>
                        {
                            int userCatId;
                            return s["UserCategoryId"] != DBNull.Value &&
                                   int.TryParse(s["UserCategoryId"].ToString(), out userCatId) &&
                                   userCatId == category.Id;
                        });

                        foreach (var subRow in subRows)
                        {
                            int subId = 0;
                            int.TryParse(subRow["Id"]?.ToString(), out subId);

                            var sub = new UserSubCategoryModel
                            {
                                Id = subId,
                                SubCategoryId = subRow["SubCategoryId"] != DBNull.Value
                                                ? subRow["SubCategoryId"].ToString()
                                                : string.Empty,

                                SubCategoryName = subRow["SubCategoryName"] != DBNull.Value
                                                  ? subRow["SubCategoryName"].ToString()
                                                  : string.Empty,

                                Counters = new List<UserCounterModel>()
                            };

                            // Fetch counters
                            var counterRows = counterTable.AsEnumerable().Where(c =>
                            {
                                int subCatId;
                                return c["UserSubCategoryId"] != DBNull.Value &&
                                       int.TryParse(c["UserSubCategoryId"].ToString(), out subCatId) &&
                                       subCatId == sub.Id;
                            });

                            foreach (var counterRow in counterRows)
                            {
                                int counterId = 0;
                                int.TryParse(counterRow["Id"]?.ToString(), out counterId);

                                sub.Counters.Add(new UserCounterModel
                                {
                                    Id = counterId,
                                    CounterId = counterRow["CounterId"] != DBNull.Value
                                                ? counterRow["CounterId"].ToString()
                                                : string.Empty,

                                    CounterName = counterRow["CounterName"] != DBNull.Value
                                                  ? counterRow["CounterName"].ToString()
                                                  : string.Empty
                                });
                            }

                            category.SubCategories.Add(sub);
                        }

                        response.Categories.Add(category);
                    }

                    finalList.Add(response);
                }

                return finalList;
            }
            public DataSet GetAll(int OrgId)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string q = @"
        SELECT U.Id,U.Id UserId, UC.CategoryId,C.Name as CategoryName, UT.Type,U.Firstname,U.EmployeeID,U.IsActive, U.UID
        FROM Users U 
        LEFT JOIN UserCategory UC ON U.Id = UC.UserId
        left JOIN Category C ON C.Id = UC.CategoryId		
        INNER JOIN OrgUsers OU ON OU.UserId = U.Id
        INNER JOIN UserTypes UT ON UT.Id = OU.UserTypeId
        WHERE OU.OrgId = @OrgId; 

        SELECT UC.Id,UC.UserId, UC.CategoryId,C.Name as CategoryName, UT.Type,U.Firstname,U.EmployeeID
        FROM Users U 
        LEFT JOIN UserCategory UC ON U.Id = UC.UserId
        INNER JOIN Category C ON C.Id = UC.CategoryId		
        INNER JOIN OrgUsers OU ON OU.UserId = U.Id
        INNER JOIN UserTypes UT ON UT.Id = OU.UserTypeId
        WHERE C.IsDelete = 0 AND OU.OrgId = @OrgId; 
       
        SELECT USC.Id, USC.SubCategoryId, USC.UserCategoryId, SC.Name as SubCategoryName 
        FROM UserSubCategory USC
        INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
        INNER JOIN SubCategory SC ON SC.Id = USC.SubCategoryId
        WHERE SC.IsDelete = 0;

        SELECT C.Id, C.CounterId, CO.Name CounterName, C.UserSubCategoryId
        FROM UserSubCategoryCounters C
        INNER JOIN UserSubCategory USC ON USC.Id = C.UserSubCategoryId
        INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
        INNER JOIN Counter CO ON CO.Id = C.CounterId
        WHERE CO.IsDelete = 0;
        ";

                    // Explicitly create adapter and command
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = new SqlCommand(q, con);

                    // Add parameter HERE
                    da.SelectCommand.Parameters.AddWithValue("@OrgId", OrgId);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    return ds;
                }
            }


            // GET BY USERID
            public UserCategoryResponse GetUserCategoryData(string userId)
            {
                DataSet ds = GetByUser(userId);

                if (ds == null || ds.Tables.Count == 0)
                    return null;

                return ConvertToStructuredResponse(ds, userId);
            }
            private UserCategoryResponse ConvertToStructuredResponse(DataSet ds, string userId)
            {
                if (ds == null || ds.Tables.Count < 4)
                    return new UserCategoryResponse(); // Return empty safely

                var userDetails = ds.Tables[0];
                var categoryTable = ds.Tables[1];
                var subTable = ds.Tables[2];
                var counterTable = ds.Tables[3];

                // Safe find user row
                var firstRow = userDetails.AsEnumerable()
                    .FirstOrDefault(r => r["UserId"] != DBNull.Value &&
                                         r["UserId"].ToString() == userId);

                var response = new UserCategoryResponse
                {
                    UserId = userId,
                    Name = firstRow != null && firstRow["Firstname"] != DBNull.Value
                            ? firstRow["Firstname"].ToString()
                            : string.Empty,

                    UserType = firstRow != null && firstRow["Type"] != DBNull.Value
                            ? firstRow["Type"].ToString()
                            : string.Empty,

                    EmployeeID = firstRow != null && firstRow["EmployeeID"] != DBNull.Value
                            ? firstRow["EmployeeID"].ToString()
                            : string.Empty,
                    // ✅ Add UId (INT)
                    UId = firstRow != null && firstRow["UID"] != DBNull.Value
                                ? Convert.ToInt32(firstRow["UID"])
                                : 0,

                    // ✅ Add IsActive (BIT → BOOL)
                    IsActive = firstRow != null && firstRow["IsActive"] != DBNull.Value
                            ? Convert.ToBoolean(firstRow["IsActive"])
                            : false,


                    Categories = new List<UserCategoryModel>()
                };

                // If category table empty, return basic response
                if (categoryTable.Rows.Count == 0)
                    return response;

                foreach (DataRow catRow in categoryTable.Rows)
                {
                    // Safe conversions
                    int categoryId = catRow["Id"] != DBNull.Value ? Convert.ToInt32(catRow["Id"]) : 0;

                    var category = new UserCategoryModel
                    {
                        Id = categoryId,
                        CategoryId = catRow["CategoryId"] != DBNull.Value
                                     ? catRow["CategoryId"].ToString()
                                     : string.Empty,

                        CategoryName = catRow["CategoryName"] != DBNull.Value
                                       ? catRow["CategoryName"].ToString()
                                       : string.Empty,

                        SubCategories = new List<UserSubCategoryModel>()
                    };

                    var subRows = subTable.AsEnumerable()
                        .Where(s =>
                        {
                            int uid;
                            return s["UserCategoryId"] != DBNull.Value &&
                                   int.TryParse(s["UserCategoryId"].ToString(), out uid) &&
                                   uid == category.Id;
                        });

                    foreach (var subRow in subRows)
                    {
                        int subId = subRow["Id"] != DBNull.Value ? Convert.ToInt32(subRow["Id"]) : 0;

                        var sub = new UserSubCategoryModel
                        {
                            Id = subId,
                            SubCategoryId = subRow["SubCategoryId"] != DBNull.Value
                                            ? subRow["SubCategoryId"].ToString()
                                            : string.Empty,

                            SubCategoryName = subRow["SubCategoryName"] != DBNull.Value
                                              ? subRow["SubCategoryName"].ToString()
                                              : string.Empty,

                            Counters = new List<UserCounterModel>()
                        };

                        var counterRows = counterTable.AsEnumerable()
                            .Where(c =>
                            {
                                int sid;
                                return c["UserSubCategoryId"] != DBNull.Value &&
                                       int.TryParse(c["UserSubCategoryId"].ToString(), out sid) &&
                                       sid == sub.Id;
                            });

                        foreach (var counterRow in counterRows)
                        {
                            sub.Counters.Add(new UserCounterModel
                            {
                                Id = counterRow["Id"] != DBNull.Value
                                     ? Convert.ToInt32(counterRow["Id"]) : 0,

                                CounterId = counterRow["CounterId"] != DBNull.Value
                                            ? counterRow["CounterId"].ToString()
                                            : string.Empty,

                                CounterName = counterRow["CounterName"] != DBNull.Value
                                              ? counterRow["CounterName"].ToString()
                                              : string.Empty
                            });
                        }

                        category.SubCategories.Add(sub);
                    }

                    response.Categories.Add(category);
                }

                return response;
            }

            public DataSet GetByUser(string userId)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string q = @"
         SELECT U.Id,
               U.Id AS UserId, 
               UC.CategoryId AS CategoryId,
               C.Name AS CategoryName, 
               UT.Type,
               U.Firstname,
               U.EmployeeID,
                U.IsActive,
                U.UID
        FROM Users U       
        INNER JOIN OrgUsers OU ON OU.UserId = U.Id
        INNER JOIN UserTypes UT ON UT.Id = OU.UserTypeId
		left JOIN UserCategory UC ON U.Id = UC.UserId
        left JOIN Category C ON C.Id = UC.CategoryId		
        WHERE U.Id = @UserId; 
		

        SELECT UC.Id,
               UC.UserId AS UserId, 
               UC.CategoryId AS CategoryId,
               C.Name AS CategoryName, 
               UT.Type,
               U.Firstname,
               U.EmployeeID
        FROM Users U  
        left JOIN UserCategory UC ON U.Id = UC.UserId
        INNER JOIN Category C ON C.Id = UC.CategoryId		
        INNER JOIN OrgUsers OU ON OU.UserId = U.Id
        INNER JOIN UserTypes UT ON UT.Id = OU.UserTypeId
        WHERE U.Id = @UserId and C.IsDelete=0;   -- ✔ added here

        SELECT USC.Id, 
               USC.SubCategoryId,
               USC.UserCategoryId,
               SC.Name AS SubCategoryName 
        FROM UserSubCategory USC
        INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
        INNER JOIN SubCategory SC ON SC.Id = USC.SubCategoryId
        where SC.IsDelete=0;

        SELECT C.Id,
               C.CounterId,
               CO.Name AS CounterName,
               C.UserSubCategoryId
        FROM UserSubCategoryCounters C
        INNER JOIN UserSubCategory USC ON USC.Id = C.UserSubCategoryId
        INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
        INNER JOIN Counter CO ON CO.Id = C.CounterId
        where CO.IsDelete=0;
        ";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    return ds;
                }
            }


            // DELETE FULL USER DATA
            public void DeleteUser(string userId)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string q = @"
                DELETE C FROM UserSubCategoryCounters C 
                    INNER JOIN UserSubCategory USC ON USC.Id = C.UserSubCategoryId
                    INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
                    WHERE UC.UserId = @UserId;

                DELETE USC FROM UserSubCategory USC
                    INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
                    WHERE UC.UserId = @UserId;

                DELETE FROM UserCategory WHERE UserId = @UserId;
                
                DELETE FROM Users WHERE Id = @UserId;

                DELETE FROM OrgUsers WHERE UserId = @UserId;
            ";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public void DeleteUserPrevilege(string userId)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string q = @"
                DELETE C FROM UserSubCategoryCounters C 
                    INNER JOIN UserSubCategory USC ON USC.Id = C.UserSubCategoryId
                    INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
                    WHERE UC.UserId = @UserId;

                DELETE USC FROM UserSubCategory USC
                    INNER JOIN UserCategory UC ON UC.Id = USC.UserCategoryId
                    WHERE UC.UserId = @UserId;

                DELETE FROM UserCategory WHERE UserId = @UserId;
                
              
            ";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // UPDATE → SIMPLE WAY = Delete old + Insert new
            public void Update(UserCategoryRequest request)
            {
                DeleteUserPrevilege(request.UserId);
            }

            //-------------Access Token and Refresh Token Expiry time configurable Implementation
            public void UpdateUserExpiry(string userId, DateTime AccessExpiry, DateTime RefreshExpiry)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveUserTokenExpiries", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@AccessExpiry", AccessExpiry);
                        cmd.Parameters.AddWithValue("@RefreshExpiry", RefreshExpiry);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public class TokenHelper
            {
                // Expiry calculator
                public DateTime CalculateExpiry(DateTime baseDate, int days, int hours, int minutes)
                {
                    return baseDate
                        .AddDays(days)
                        .AddHours(hours)
                        .AddMinutes(minutes);
                }

            }

            //-------------------------Token Prefix configuration

            public DataTable GetTokenPrefixAll()
            {
                return SqlHelper.ExecuteDataset(_con,
                "SP_TokenPrefixSeries_GetAll").Tables[0];
            }

            // ✔ GET BY ID
            public NumberSeriesModel GetById(int id)
            {
                var ds = SqlHelper.ExecuteDataset(_con,
                    "SP_TokenPrefixSeries_GetById",
                    new SqlParameter("@Id", id));

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return null;

                DataRow r = ds.Tables[0].Rows[0];

                return new NumberSeriesModel
                {
                    Id = Convert.ToInt32(r["Id"]),
                    CategoryId = r["CategoryId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["CategoryId"]),
                    SubCategoryId = r["SubCategoryId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["SubCategoryId"]),
                    Prefix = r["Prefix"]?.ToString(),

                    // FIXED → No conversion to int
                    InitializeNo = r["InitializeNo"]?.ToString(),
                    CurrentNo = r["CurrentNo"]?.ToString(),

                    ResetTypeId = Convert.ToInt32(r["ResetTypeId"]),
                    LastResetDate = r["LastResetDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["LastResetDate"]),
                    CreatedBy = r["CreatedBy"]?.ToString(),
                    CreatedOn = Convert.ToDateTime(r["CreatedOn"]),
                    UpdatedBy = r["UpdatedBy"]?.ToString(),
                    UpdatedOn = r["UpdatedOn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["UpdatedOn"])
                };
            }



            // ✔ INSERT (CategoryId & SubCategoryId optional)
            public int Insert(NumberSeriesModel m, string createdBy = null)
            {
                var result = SqlHelper.ExecuteScalar(_con,
                    "SP_TokenPrefixSeries_InsertnEW",
                    new SqlParameter("@Id",
                        (object)m.Id ?? DBNull.Value),

                    new SqlParameter("@CategoryId",
                        (object)m.CategoryId ?? DBNull.Value),

                    new SqlParameter("@SubCategoryId",
                        (object)m.SubCategoryId ?? DBNull.Value),

                    new SqlParameter("@Prefix", m.Prefix),

                    new SqlParameter("@InitializeNo", m.InitializeNo),  // string padded

                    new SqlParameter("@ResetTypeId", m.ResetTypeId),

                    new SqlParameter("@CreatedBy",
                        string.IsNullOrEmpty(createdBy) ? (object)DBNull.Value : createdBy)
                );

                return Convert.ToInt32(result);
            }

            public List<TokenPrefixSeriesDto> GetTokenPrefixSeries(int? categoryId, int? subCategoryId)
            {
                List<TokenPrefixSeriesDto> list = new List<TokenPrefixSeriesDto>();

                using (SqlConnection conn = new SqlConnection(_con))
                using (SqlCommand cmd = new SqlCommand("USP_GetTokenPrefixSeries", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CategoryId", (object)categoryId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SubCategoryId", (object)subCategoryId ?? DBNull.Value);

                    conn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TokenPrefixSeriesDto
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                CategoryId = Convert.ToInt32(dr["CategoryId"]),
                                CategoryName = dr["CategoryName"].ToString(),
                                SubCategoryId = Convert.ToInt32(dr["SubCategoryId"]),
                                SubCategoryName = dr["SubCategoryName"].ToString(),
                                Prefix = dr["Prefix"].ToString(),
                                InitializeNo = dr["InitializeNo"].ToString(),
                                CurrentNo = dr["CurrentNo"].ToString(),
                                ResetTypeId = Convert.ToInt32(dr["ResetTypeId"]),
                                LastResetDate = Convert.ToDateTime(dr["LastResetDate"]),
                                CreatedBy = dr["CreatedBy"].ToString(),
                                CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                                UpdatedBy = dr["UpdatedBy"].ToString(),
                                UpdatedOn = dr["UpdatedOn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["UpdatedOn"])
                            });
                        }
                    }
                }

                return list;
            }

            // ✔ UPDATE (optional fields handled)
            public void Update(NumberSeriesModel m, string updatedBy = null)
            {
                SqlHelper.ExecuteNonQuery(_con,
     "SP_TokenPrefixSeries_Update",

     new SqlParameter("@Id", m.Id),

     new SqlParameter("@Prefix", m.Prefix),

     new SqlParameter("@InitializeNo", m.InitializeNo),

     // 🔥 UPDATED: ResetTypeId INT INSTEAD OF STRING ResetType
     new SqlParameter("@ResetTypeId",
         m.ResetTypeId == 0 ? (object)DBNull.Value : m.ResetTypeId),

     new SqlParameter("@UpdatedBy",
         string.IsNullOrEmpty(updatedBy) ? (object)DBNull.Value : updatedBy)
 );

            }

            // ✔ DELETE
            public void Delete(int id)
            {
                SqlHelper.ExecuteNonQuery(_con,
                    "SP_TokenPrefixSeries_Delete",
                    new SqlParameter("@Id", id));
            }

            // ✔ GENERATE NUMBER (CategoryId & SubCategoryId optional)
            public (string GeneratedNumber, int RunningNo) GenerateNumber(int categoryId, int subCategoryId)
            {
                DataSet ds;

                try
                {
                    ds = SqlHelper.ExecuteDataset(
                        _con,
                        "SP_TokenPrefixSeries_Generate",
                        new SqlParameter("@CategoryId", categoryId == 0 ? (object)DBNull.Value : categoryId),
                        new SqlParameter("@SubCategoryId", subCategoryId == 0 ? (object)DBNull.Value : subCategoryId)
                    );
                }
                catch (Exception ex)
                {
                    throw new Exception("Error executing SP_TokenPrefixSeries_Generate: " + ex.Message, ex);
                }

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return (null, 0);

                DataRow r = ds.Tables[0].Rows[0];

                return
                (
                    r["GeneratedNumber"]?.ToString(),
                    r["RunningNo"] == DBNull.Value ? 0 : Convert.ToInt32(r["RunningNo"])
                );
            }


        }
    }

}

