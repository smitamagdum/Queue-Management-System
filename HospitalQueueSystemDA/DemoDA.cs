using HospitalQueueSystemLog;
using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace HospitalQueueSystemDA
{
    public class DemoDA : IDemoDA
    {
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);
        public int InsertDemo(Demo obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);
                string indIds= null;

                if (!String.IsNullOrWhiteSpace(string.Join(",", obj.Industryid)))
                {
                    indIds = string.Join(",", obj.Industryid);
                }

                List<string> stLst = new List<string>();
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[10];
                param[0] = new SqlParameter("@GuestName", obj.GuestName);
                param[1] = new SqlParameter("@Phoneno", obj.Phoneno);
                param[2] = new SqlParameter("@Emailid", obj.Emailid = !String.IsNullOrWhiteSpace(obj.Emailid) ? obj.Emailid : "");
                param[3] = new SqlParameter("@OrganizationName", obj.OrganizationName = !String.IsNullOrWhiteSpace(obj.OrganizationName) ? obj.OrganizationName : "");
                param[4] = new SqlParameter("@Industryid", indIds);
                param[5] = new SqlParameter("@OtherIndustryName", obj.OtherIndustryName = !String.IsNullOrWhiteSpace(obj.OtherIndustryName) ? obj.OtherIndustryName : "");
                param[6] = new SqlParameter("@GuestquestionDescription", obj.GuestquestionDescription = !String.IsNullOrWhiteSpace(obj.GuestquestionDescription) ? obj.GuestquestionDescription : "");
                param[7] = new SqlParameter("@Ip_Address", GetIp());
                param[8] = new SqlParameter("@ReferenceId", obj.ReferenceId);
                param[9] = new SqlParameter("@SrcUrl", obj.SrcUrl);
             
                //Inserting a record in the Demo Table

                //EmailDemoDetails(obj);
                //return (int)_objDa.ExecuteScalar("USP_InsertDemo", param);

                //Inserting Org Industries table 



                // int data = (int)_objDa.ExecuteScalar("USP_InsertDemo", param);
                DataSet ds = _objDa.GetDataSet("USP_InsertDemo", param);
                obj.id = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    stLst.Add(row["Name"].ToString());
                }
                int data = obj.id;
                string[] AllIndustryname = stLst.ToArray();
                obj.IndustryName = string.Join(",", AllIndustryname);
                //Inserting Org Industries table 
                //sendMail(obj.GuestquestionDescription, "info@smaketsolutions.com", "Message from user " + obj.GuestName );
                //sendMail("Thank you for demo request .We will get back to you soon.", obj.Emailid, "MarketMiles Automail");
              
                //Demo Mail
                //sendMailForDemo(obj, "info@smaketsolutions.com,info@smaket.org,listing@smaket.org", 1);

                sendMailForDemo(obj, "support@smaket.ai,enquiry@smaket.ai,info@smaketsolutions.com", 1);
                if (!String.IsNullOrWhiteSpace(obj.Emailid) && obj.Emailid != "NAN")
                {
                    sendMailForDemo(obj, obj.Emailid, 2);
                }
                return data;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private void EmailDemoDetails(Demo obj)
        {
            try
            {
                //Generate link id for each Organization
                //param = new SqlParameter[1];
                //param[0] = new SqlParameter("@userid", userid);
                //_objDa = new DataAccess(ApiConfig.Environment);
                //string linked = "";
                //Guid id = (Guid)_objDa.ExecuteScalar("USP_SelectUserLinkId", param);

                //Organization Subscription URL
                //linked = SmtpConfig.NewUserAddUrl + "?id=" + id;

                //param = new SqlParameter[0];
                //_objDa = new DataAccess(ApiConfig.Environment);

                //Get Mail Body text for Organization Subscription
                string subject = string.Empty;
                string body = "Demo Ready";
                var toAddress = new MailAddress(obj.Emailid, obj.GuestName);


                subject = obj.GuestName + " - Subscribed for demo";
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
                using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, obj.Emailid)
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

        public bool UpdateDemo(Demo obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@GuestName", obj.GuestName);
                param[1] = new SqlParameter("@Phoneno", obj.Phoneno);
                param[2] = new SqlParameter("@Emailid", obj.Emailid);
                param[3] = new SqlParameter("@OrganizationName", obj.OrganizationName);
                param[4] = new SqlParameter("@Industryid", obj.Industryid);
                param[5] = new SqlParameter("@OtherIndustryName", obj.OtherIndustryName);
                param[6] = new SqlParameter("@GuestquestionDescription", obj.GuestquestionDescription);
                param[7] = new SqlParameter("@id", obj.GuestquestionDescription);

                //Updating a record in the Demo Table
                return (bool)_objDa.ExecuteScalar("USP_UpdateDemo", param);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public bool DeleteDemo(int id)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@id", id);

                //Inserting a record in the Demo Table
                return (bool)_objDa.ExecuteScalar("USP_DeleteDemo", param);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public IEnumerable<Demo> GetDemodetailsbyname(string Name)
        {
            List<Demo> lst = new List<Demo>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Name", Name);


                //Fetching all records of the Metrics Table according to name
                DataSet ds = _objDa.GetDataSet("USP_GetDemobyName");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new Demo { id = Convert.ToInt32(dr[0]), GuestName = dr[1].ToString(), Phoneno = dr[2].ToString(), Emailid = dr[3].ToString(), OrganizationName = dr[4].ToString(), Industryid = dr[5].ToString().Split(',').Select(int.Parse).ToList(), OtherIndustryName = dr[6].ToString(), GuestquestionDescription = dr[7].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;

        }
        public IEnumerable<Demo> GetDemodetails()
        {
            List<Demo> lst = new List<Demo>();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);


                //Fetching all records of the Metrics Table according to name
                DataSet ds = _objDa.GetDataSet("USP_GetDemo");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new Demo { id = Convert.ToInt32(dr[0]), GuestName = dr[1].ToString(), Phoneno = dr[2].ToString(), Emailid = dr[3].ToString(), OrganizationName = dr[4].ToString(), Industryid = dr[5].ToString().Split(',').Select(int.Parse).ToList(), OtherIndustryName = dr[6].ToString(), GuestquestionDescription = dr[7].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, "AjaxDA - GetStates()");
                throw e;
            }
            return lst;

        }
        public Demo GetDemobyid(int Id)
        {
            Demo wh = new Demo();
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@id", Id);

                DataSet ds = _objDa.GetDataSet("USP_GetDemobyID", param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    wh.id = Id;
                    wh.GuestName = dr["GuestName"].ToString();
                    wh.Phoneno = dr["Phoneno"].ToString();
                    wh.Emailid = dr["Emailid"].ToString();
                    wh.OrganizationName = dr["OrganizationName"].ToString();
                    wh.Industryid = dr["Industryid"].ToString().Split(',').Select(int.Parse).ToList();
                    wh.OtherIndustryName = dr["OtherIndustryName"].ToString();
                    wh.GuestquestionDescription = dr["GuestquestionDescription"].ToString();


                }
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, "AjaxDA - GetWarehouseDetails()");
                throw ex;
            }
            return wh;
        }

        public int InsertContactMessage(ContactUs obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Name", obj.Name);
                param[1] = new SqlParameter("@Phoneno", obj.Phoneno);
                param[2] = new SqlParameter("@Emailid", obj.Emailid);
                param[3] = new SqlParameter("@Message", obj.Message);

                //Inserting a record in the Demo Table
                int a = (int)_objDa.ExecuteScalar("USP_InsertMessageDetails", param);
                // sendMail(obj.Message, "info@smaketsolutions.com", "Message from user " + obj.Name + "Reference Id " + a.ToString());
                sendMail(obj.Message, "enquiry@smaket.ai,support@smaket.ai ,info@smaketsolutions.com", "Message from user " + obj.Name + "Reference Id " + a.ToString());
                sendMail("Thank you for Contacting us.We will get back to you soon.", obj.Emailid, "MarketMiles Automail");
                return a;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        private void sendMail(string body, string tomail, string subject)
        {
            var smtp = new SmtpClient
            {
                Host = SmtpConfig.Smtp,
                Port = Convert.ToInt32(SmtpConfig.Port),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
            };
            using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, tomail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            })
                smtp.Send(message);

        }

        private void sendMailForDemo(Demo demo, string emailId, int flag)
        {
            string subject = string.Empty;
            string body = string.Empty;
          /*  if (flag == 1)
            {
                subject = "Message from guest user " + demo.GuestName;
                body = "<html><head></head>";
                body += "<body>" +
                        "<p>Guest name :" + demo.GuestName + "</p>" +
                        "<p>Phone no :" + demo.Phoneno + "</p>" +
                        "<p>Email id :" + demo.Emailid + "</p>" +
                        "<p>Organization Name :" + demo.OrganizationName + "</p>" +
                        "<p>Description :" + demo.GuestquestionDescription + "</p>"+
                         "<p>Regards,<br/>" +
                            demo.GuestName+"</p>" +
                    "</body>";
                body += "</html>";

            }*/
          if (flag == 1)
            {
                subject = "MarketMiles Automail";
                body = "<html><head></head>";
                body += "<body class='body' style='padding: 0!important; margin: 0!important; display: block!important; min - width:100 % !important; width: 100 % !important; background:#f4f4f4; -webkit-text-size-adjust:none;'>" +
                        "<p>Demo Request From Customer</p>" +
                         "<p>Regards,<br/>" +
                            "Smaketsolutions</p>" +
                    "</body>";
                body += "</html>";
            }

            if (flag == 1)
            {
                subject = "MarketMiles Automail";
                body = "<html><head></head>";
                body += "<body class='body' style='padding: 0!important; margin: 0!important; display: block!important; min - width:100 % !important; width: 100 % !important; background:#f4f4f4; -webkit-text-size-adjust:none;'>" +
                            "<p>" + "Please contact to Guest Customer by mail or phone ." + "</p>" +
                             "<h1 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'>" + "Guest Customer Data" + "</h1>" +
                                                      "<table width='100%'>" +
                                                         "<tbody><tr>" +
                                                            "<td><img src='img/logo.png'></td>" +
                                                         //"<td style='color:#999999; font-family:'Noto Sans', Arial,sans-serif; font-size:12px; line-height:16px; text-align:right; text-transform:uppercase;font-weight: 600;'>20 - 02 - 2021, Saturday</td>"+
                                                         "</tr>" +
                                                      "</tbody></table>" +
                                    "<table>" +
                                        "<tr>" +
                                             "<td>" + "GuestID :" + "</td>"

                                              + "<td>" + demo.id + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "Name :" + "</td>"

                                              + "<td>" + demo.GuestName + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "Phoneno :" + "</td>"

                                              + "<td>" + demo.Phoneno + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "Emailid :" + "</td>"

                                              + "<td>" + demo.Emailid + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "OrganizationName :" + "</td>"

                                              + "<td>" + demo.OrganizationName + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "OtherIndustryName :" + "</td>"

                                              + "<td>" + demo.IndustryName + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "GuestquestionDescription :" + "</td>"

                                              + "<td>" + demo.GuestquestionDescription + "</td>" +


                                        "</tr>"

                                          + "</table>" +

                                         "<table>" +

                                             "<tr>" +
                                                                         "<td>" +
                                                                            "<p style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:20px; text-align:left; padding-bottom:10px;'>" +
                                                                                    "If you have any further questions, you can send an E-mail to <b>support@smaket.ai.</b><br>" + "</p>" +


                                                                          "</td>" +
                                            "</tr>" +




                                            "<tr>" +

                                  "<td>" +

                                                    "<h2 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'> Review our Terms &amp; Conditions for more information.</h2>" +
                                                     "</td>" +
                                             "</tr>" +
                                             "<tr>" +
                                                "<td>" +
                                                   "<p style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:20px; text-align:left; padding-bottom:10px;'>" +
                                                           "Please Contact to Guest Customer for demo <br>" + "</p>" +


                                                 "</td>" +
                                             "</tr>" +


                                          "<tr>" +
                                           "<td>" +
                                              "<h2 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'>" +
                                               "<div style='display: block; padding: 8px 0px 8px 0px;'> Sincerely,</div>" +
                                                    "<div style='display: block; padding: 8px 0px 8px 0px;'>"+demo.GuestName+"</div>" +
                                             "</td>" +
                                          "</tr>" +


                "</table>" +




                    "</body>";
                body += "</html>";
            }
            if (flag == 2)
            {
                subject = "MarketMiles Automail";
                body = "<html><head></head>";
                body += "<body class='body' style='padding: 0!important; margin: 0!important; display: block!important; min - width:100 % !important; width: 100 % !important; background:#f4f4f4; -webkit-text-size-adjust:none;'>" +
                        "<p>Thank you for demo request .We will get back to you soon.</p>" +
                         "<p>Regards,<br/>" +
                            "Smaketsolutions</p>" +
                    "</body>";
                body += "</html>";
            }
            //            if (flag == 2)
            //            {
            //               subject = "MarketMiles Automail";
            //                body = "<html><head></head>";
            //                body += "<body class='body' style='padding: 0!important; margin: 0!important; display: block!important; min - width:100 % !important; width: 100 % !important; background:#f4f4f4; -webkit-text-size-adjust:none;'>" +
            //                    "<table width='100%' border='0' cellspacing='0' cellpadding='0' bgcolor='#f4f4f4'>"+

            //                  "<tbody>"+

            //                    "<tr>"+

            //                        "<td align='center' valign='top'>"+

            //                              "<table width='620' border='0' cellspacing='0' cellpadding='0' class='mobile-shell' style='min-width:650px; font-size:0pt; line-height:0pt; margin:0; font-weight:normal; padding:30px 0px;'>"+
            //                     "<tbody><tr>"+
            //                        "<td style='padding: 25px 30px 20px 30px;' bgcolor='#ffffff'>"+
            //                           "<table width='100%'>"+
            //                              "<tbody><tr>"+
            //                                 "<td><img src='img/logo.png'></td>"+
            //                                 "<td style='color:#999999; font-family:'Noto Sans', Arial,sans-serif; font-size:12px; line-height:16px; text-align:right; text-transform:uppercase;font-weight: 600;'>20 - 02 - 2021, Saturday</td>"+
            //                              "</tr>"+
            //                           "</tbody></table>"+
            //                        "</td>"+
            //                     "</tr>"+
            //                     "<tr>"+
            //                        "<td>"+
            //                           "<img src='img/banner.jpg' bgcolor='#114490' valign='top' height='267' style='width:100% !important;'>"+
            //                        "</td>"+
            //                     "</tr>"+
            //                     "<tr>"+
            //                        "<td valign='top' style='padding: 25px 30px 0px 30px;' bgcolor='#ffffff'>"+
            //                           "<table width='100%' border='0' cellspacing='0' cellpadding='0'>"+
            //                              "<tbody><tr>"+
            //                                 "<td>"+
            //                                    "<h2 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'> Dear Mr/Ms.Rajesh Kumar,</h2>"+
            //                                 "</td>"+
            //                              "</tr>"+
            //                              "<tr>"+
            //                                 "<td>"+
            //                                    "<p style='color:#777777;font-family:'Noto Sans', Arial,sans-serif;font-size:14px;line-height:20px;text-align:left;padding-bottom: 0px;'>"+
            //                                       "To access your product, login to your smart market Control Panel using your login"+
            //                                       "Details.There you can set up and manage your product .The offer applies to 1&amp;1 Hosting"+
            //                                      "packages with a minimum contract term of 12 months.However, the offer does not apply to"+
            //                                       "1&amp;1 Domains."+
            //                                    "</p>"+
            //                                "</td>"+
            //                              "</tr>"+
            //                           "</tbody></table>"+
            //                        "</td>"+
            //                     "</tr>"+
            //					  "<tr>"+
            //                        "<td valign='top' style='padding: 5px 30px 25px 30px;' bgcolor='#ffffff'>"+
            //                           "<table width='100%' cellspacing='0' cellpadding='0' style='border-collapse: collapse;'>"+
            //                              "<tbody><tr style='background-color: #eeeeee;'>"+
            //                                 "<td colspan='2' style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:26px; text-align:left; padding-bottom:20px; text-align: center; font-weight: bold; padding: 10px;'>Order Summary</td>"+
            // 							"</tr>"+
            //							   "<tr style='border-collapse: collapse; border-bottom: 1px solid #9e9d9d;'>"+
            //                                "<td style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:26px; text-align:left; padding-bottom:20px; text-align: left; font-weight: bold; padding: 10px;'>"+
            //                                   "Customer ID: "+
            //                               "</td>"+
            //							     "<td style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:26px; text-align:left; padding-bottom:20px; text-align: right; font-weight: bold; padding: 10px;'>"+
            //                                   "Ase45678"+
            //                                "</td>"+
            //"</tr>"+
            //"<tr style='border-collapse: collapse; border-bottom: 1px solid #9e9d9d;'>"+

            //                                 "<td style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:26px; text-align:left; padding-bottom:20px; text-align: left; font-weight: bold; padding: 10px;'> Contract No: </td>"+
            //							      "<td style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:26px; text-align:left; padding-bottom:20px; text-align: right; font-weight: bold; padding: 10px;'>"+
            //                                    "91 - 9458720321"+
            //                                 "</td>"+
            // "</tr>"+
            // "</tbody></table>"+

            //                         "</td>"+

            //                      "</tr>"+
            // "<tr>"+

            //                        "<td>"+

            //                          "<img src='img/banner-2.jpg' height= '193' usemap= '#Map' style='width:100% !important' bgcolor='#114490' valign='top'>"+

            //                         "</td>"+

            //                      "</tr>"+
            // "<tr>"+

            //                         "<td valign='top' style='padding: 25px 30px 0px 30px;' bgcolor='#ffffff'>"+

            //                            "<table width='100%' border='0' cellspacing='0' cellpadding='0'>"+

            //                               "<tbody><tr>"+

            //                                "<td>"+

            //                                   "<h2 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'> Review our Terms &amp; Conditions for more information.</h2>"+
            //                                    "</td>"+
            //                            "</tr>"+
            //                            "<tr>"+
            //                               "<td>"+
            //                                  "<p style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:20px; text-align:left; padding-bottom:10px;'>"+
            //                                          "If you have any further questions, you can send an E-mail to <b>support @mh-technolgies.com.</b>"+

            //                                           "I hope you enjoy your Smart Market Solutions product."+
            //                                       "</p>"+
            //                                "</td>"+
            //                              "</tr>"+

            //							    "<tr>"+
            //                                "<td>"+
            //                                   "<h2 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'>"+
            //                                   "<div style='display: block; padding: 8px 0px 8px 0px;'> Sincerely,</div>"+
            //										"<div style='display: block; padding: 8px 0px 8px 0px;'> Bikash Mohanty</div>"+
            //   "<div style='display: block;padding: 8px 0px 8px 0px;'> SMS Head of Customer Service</div></h2>"+
            //                                "</td>"+
            //                              "</tr>"+

            //                        "</tbody></table>"+
            //                      "</td>"+
            //                    "</tr>"+
            //					  "<tr>"+
            //                      "<td valign='top' style='padding: 0px 30px 25px 30px;' bgcolor='#ffffff'>"+

            //                              "<table width='100%' cellspacing='0' cellpadding='0' style='border-collapse: collapse;'>"+
            //    "<tbody><tr style='border-collapse: collapse; border-top: 1px solid #9e9d9d;'>"+

            //                                     "<td colspan='2' style='color:#c7cac7; font-family:'Noto Sans', Arial,sans-serif; font-size:12px; line-height:26px;  padding-bottom:20px; text-align: left; font-weight: bold; padding: 10px; text-align: center;'>© Copyright 2021 Smaket solutions, All rights reserved.</td>"+
            //							    "</tr>"+
            //							 "</tbody></table>"+
            //                       "</td>"+
            //                    "</tr>"+
            //					 "</tbody></table>"+
            //        "</td></tr></tbody>"+
            //  "</table>"+

            //                   "</body>";
            //                body += "</html>";
            //            }


            if (flag == 2)
            {
                subject = "MarketMiles Automail";
                body = "<html><head></head>";
                body += "<body class='body' style='padding: 0!important; margin: 0!important; display: block!important; min - width:100 % !important; width: 100 % !important; background:#f4f4f4; -webkit-text-size-adjust:none;'>" +
                            "<p>" + "Thank you for demo request .We will get back to you soon." + "</p>" +
                             "<h1 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:5px; text-align:left;'>" + "Your Register Data" + "</h1>" +
                                                      "<table width='100%'>" +
                                                         "<tbody><tr>" +
                                                            "<td><img src='img/logo.png'></td>" +
                                                         //"<td style='color:#999999; font-family:'Noto Sans', Arial,sans-serif; font-size:12px; line-height:16px; text-align:right; text-transform:uppercase;font-weight: 600;'>20 - 02 - 2021, Saturday</td>"+
                                                         "</tr>" +
                                                      "</tbody></table>" +
                                    "<table>" +
                                        "<tr>" +
                                             "<td>" + "GuestID :" + "</td>"

                                              + "<td>" + demo.id + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "Name :" + "</td>"

                                              + "<td>" + demo.GuestName + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "Phoneno :" + "</td>"

                                              + "<td>" + demo.Phoneno + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "Emailid :" + "</td>"

                                              + "<td>" + demo.Emailid + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "OrganizationName :" + "</td>"

                                              + "<td>" + demo.OrganizationName + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "OtherIndustryName :" + "</td>"

                                              + "<td>" + demo.IndustryName + "</td>" +


                                        "</tr>" +
                                        "<tr>" +
                                             "<td>" + "GuestquestionDescription :" + "</td>"

                                              + "<td>" + demo.GuestquestionDescription + "</td>" +


                                        "</tr>"

                                          + "</table>" +

                                         "<table>" +

                                             "<tr>" +
                                                                         "<td>" +
                                                                            "<p style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:20px; text-align:left; padding-bottom:10px;'>" +
                                                                                    "If you have any further questions, you can send an E-mail to <b>support@smaket.ai.</b><br>" + "</p>" +


                                                                          "</td>" +
                                            "</tr>" +




                                            "<tr>" +

                                  "<td>" +

                                                    "<h5 style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:10px; line-height:5px; text-align:left;'> Review our Terms &amp; Conditions for more information.</h5>" +
                                                     "</td>" +
                                             "</tr>" +
                                             "<tr>" +
                                                "<td>" +
                                                   "<p style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:14px; line-height:20px; text-align:left; padding-bottom:10px;'>" +
                                                           "If you have any further questions, you can send an E-mail to <b>support@smaket.ai.</b><br>" + "</p>" +


                                                 "</td>" +
                                             "</tr>" +



                                             "<tr>" +
                                                 "<td>" +
                                                   "<p>" +
                                                           "I hope you enjoy your Smart Market Solutions product." + "</p>" +


                                            "</td>" +
                                         "</tr>" +


                                          "<tr>" +
                                           "<td>" +
                                              "<b><p style='color:#777777; font-family:'Noto Sans', Arial,sans-serif; font-size:20px; line-height:5px; text-align:left;'>" +
                                               "<div style='display: block; padding: 8px 0px 8px 0px;'> Sincerely,</div>" +
                                                    "<div style='display: block; padding: 8px 0px 8px 0px;'> Bikash Mohanty</div>" +
                 "<div style='display: block;padding: 8px 0px 8px 0px;'> Head of Customer Service </div>" +
                 "<div style='display: block;padding: 8px 0px 8px 0px;'>Smaket Solutions Pvt Ltd </div></p></b>" +
                                             "</td>" +
                                          "</tr>" +


                "</table>" +




                    "</body>";
                body += "</html>";
            }


            var smtp = new SmtpClient
            {
                Host = SmtpConfig.Smtp,
                Port = Convert.ToInt32(SmtpConfig.Port),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(SmtpConfig.fromAddress, SmtpConfig.fromPassword)
            };
            using (var message = new System.Net.Mail.MailMessage(SmtpConfig.fromAddress, emailId)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            })
                smtp.Send(message);

        }

        public string GetIp()
        {
            string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip;
        }
    }
}
