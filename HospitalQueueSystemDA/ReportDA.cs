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
    public class ReportDA : IReportDA
    {
        string duplicate;
        private const string TAG = "ReportDA";
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);

        public IEnumerable<GetCategorySubcategory> getCategoryAndSubCategoryByDate(DateTime From, DateTime To,int OrgId, int PageNumber,int PageSize)
        {
            List<GetCategorySubcategory> list = new List<GetCategorySubcategory>();
            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);


                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@FromDate", From);
                param[1] = new SqlParameter("@ToDate", To);
                param[2] = new SqlParameter("@OrgId", OrgId);
                param[3] = new SqlParameter("@PageNumber", PageNumber);
                param[4] = new SqlParameter("@PageSize", PageSize);

                DataSet ds = _objDa.GetDataSet("USP_GetDateWiseReport", param);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)

                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        GetCategorySubcategory obj = new GetCategorySubcategory();

                        obj.SrNo = Convert.ToInt32(dr["SrNo"]);
                        obj.DateAndTime = dr["DateAndTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["DateAndTime"]);
                        obj.Token = dr["Token"] == DBNull.Value ? "" : dr["Token"].ToString();
                        obj.MobileNumber = dr["MobileNumber"] == DBNull.Value ? "" : dr["MobileNumber"].ToString();
                        obj.Category = dr["Category"] == DBNull.Value ? "" : dr["Category"].ToString();
                        obj.SubCategory = dr["SubCategory"] == DBNull.Value ? "" : dr["SubCategory"].ToString();
                        obj.UserName = dr["UserName"] == DBNull.Value ? "" : dr["UserName"].ToString();
                        obj.CallTime = dr["CallTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["CallTime"]);
                        obj.ReceiveTime = dr["ReceiveTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["ReceiveTime"]);
                        obj.CompleteTime = dr["CompleteTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["CompleteTime"]);
                        obj.TAT1 = dr["T1"] == DBNull.Value ? "" : dr["T1"].ToString();
                        obj.TAT2 = dr["T2"] == DBNull.Value ? "" : dr["T2"].ToString();
                        obj.TAT3 = dr["T3"] == DBNull.Value ? "" : dr["T3"].ToString();
                        obj.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();
                        obj.UserTypeName = dr["UserTypeName"] == DBNull.Value ? "" : dr["UserTypeName"].ToString();
                        obj.UserTypeId = dr["UserTypeId"] == DBNull.Value ? "" : dr["UserTypeId"].ToString();
                        obj.UserId = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();
                        obj.SubCategoryId = Convert.ToInt32(dr["SubCategoryId"]);
                        obj.CategoryId = Convert.ToInt32(dr["CategoryId"]);
                        obj.Remarks = dr["Remarks"] == DBNull.Value ? "" : dr["Remarks"].ToString();


                        list.Add(obj);
                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> getCategoryAndSubCategoryDate()");
                throw e;
            }

            return list;
        }
        public IEnumerable<CategorySubcategoryReport> getCategoryAndSubCategory(int? CategoryId = null, int? SubCategoryId = null,int PageNumber=1,int PageSize=10)
        {
            List<CategorySubcategoryReport> obj = new List<CategorySubcategoryReport>();
            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@SubCategoryId", SubCategoryId);
                param[1] = new SqlParameter("@CategoryId", CategoryId);
                param[2] = new SqlParameter("@PageNumber", PageNumber);
                param[3] = new SqlParameter("@PageSize", PageSize);

                DataSet ds = _objDa.GetDataSet("USP_SelectSubCategoryCategoryReport", param);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        CategorySubcategoryReport list = new CategorySubcategoryReport();

                        list.From = dr["From"].ToString();
                        list.To = dr["To"].ToString();
                        list.Category = dr["Category"].ToString();
                        list.SubCategory = dr["SubCategory"].ToString();
                        list.CategoryId = Convert.ToInt32(dr["CategoryId"]);
                        list.SubCategoryId = Convert.ToInt32(dr["SubCategoryId"]);
                        list.NoOfToken = Convert.ToInt32(dr["NoOfToken"]);
                        list.Completed = Convert.ToInt32(dr["Completed"]);
                        list.Cancelled = Convert.ToInt32(dr["Cancelled"]);
                        list.AutoClosed = Convert.ToInt32(dr["AutoClosed"]);
                        obj.Add(list);
                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategoryDetails()");
                throw;
            }

            return obj;
        }
        public IEnumerable<CategorySubcategoryReportdetail> getCategoryAndSubCategoryDetail(int? CategoryId = null, int? SubCategoryId = null, int PageNumber = 1, int PageSize = 10)
        {
            List<CategorySubcategoryReportdetail> obj = new List<CategorySubcategoryReportdetail>();
            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@SubCategoryId", SubCategoryId);
                param[1] = new SqlParameter("@CategoryId", CategoryId);
                param[2] = new SqlParameter("@PageNumber", PageNumber);
                param[3] = new SqlParameter("@PageSize", PageSize);

                DataSet ds = _objDa.GetDataSet("USP_SelectSubCategoryCategoryByDetailReport", param);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        CategorySubcategoryReportdetail list = new CategorySubcategoryReportdetail();

                        
                        list.Category = dr["Category"].ToString();
                        list.SubCategory = dr["SubCategory"].ToString();
                        list.CategoryId = Convert.ToInt32(dr["CategoryId"]);
                        list.SubCategoryId = Convert.ToInt32(dr["SubCategoryId"]);
                        list.NoOfToken = Convert.ToInt32(dr["TokenSequence"]);
                        list.Date = Convert.ToDateTime(dr["CreatedDate"]);
                        list.Completed = Convert.ToInt32(dr["Completed"]);
                        list.Cancelled = Convert.ToInt32(dr["Cancelled"]);
                        list.AutoClosed = Convert.ToInt32(dr["AutoClosed"]);
                        obj.Add(list);
                    }
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategoryDetails()");
                throw;
            }

            return obj;
        }
        public List<UserWiseReport> getReportByUser(string UserId, string UserName, string Category, string SubCategory, int Numbers = 0)
        {
            List<UserWiseReport> obj = new List<UserWiseReport>();
            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);


                SqlParameter[] param = new SqlParameter[5];

                param[0] = new SqlParameter("@UserId", DBNull.Value);
                param[1] = new SqlParameter("@UserName", DBNull.Value);
                param[2] = new SqlParameter("@Category", DBNull.Value);
                param[3] = new SqlParameter("@SubCategory", DBNull.Value);
                param[4] = new SqlParameter("@Numbers", DBNull.Value);



                DataSet ds = _objDa.GetDataSet("USP_UserWiseReport", param);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        UserWiseReport pit = new UserWiseReport();

                        pit.UserId = dr["UserId"].ToString();
                        pit.UserName = dr["UserName"].ToString();
                        pit.Category = dr["Category"].ToString();
                        pit.SubCategory = dr["SubCategory"].ToString();
                        pit.NoOfToken = Convert.ToInt32(dr["Numbers"]);
                        pit.SubCategoryId = Convert.ToInt32(dr["SubCategoryId"]);
                        pit.CategoryId = Convert.ToInt32(dr["CategoryId"]);
                       

                        obj.Add(pit);
                    }
                }
            }

            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategoryDetails()");
                throw e;
            }

            return obj;
        }




        public List<ReportUserbyDetail> getReportUserbyDetail(string UserId, string UserName, string Category, string SubCategory, DateTime? StartDate, DateTime? EndDate, int? Number )
        {
            List<ReportUserbyDetail> obj = new List<ReportUserbyDetail>();
            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);

                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@UserId", DBNull.Value);
                param[1] = new SqlParameter("@UserName", DBNull.Value);
                param[2] = new SqlParameter("@Category", DBNull.Value );
                param[3] = new SqlParameter("@SubCategory", DBNull.Value );
                param[4] = new SqlParameter("@Numbers", DBNull.Value );
                param[5] = new SqlParameter("@StartDate", DBNull.Value);
                param[6] = new SqlParameter("@EndDate",  DBNull.Value);


                DataSet ds = _objDa.GetDataSet("USP_UserDetailReport", param);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ReportUserbyDetail pit = new ReportUserbyDetail();

                        pit.UserId = dr["UserId"].ToString();
                        pit.UserName = dr["UserName"].ToString();
                        pit.Category = dr["Category"].ToString();
                        pit.SubCategory = dr["SubCategory"].ToString();
                        pit.Date = dr["Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Date"]);
                        pit.SequenceNo = dr["SequenceNo"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SequenceNo"]);
                        pit.Numbers= dr["Numbers"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Numbers"]);
                        obj.Add(pit);
                    }
                }

            
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> getReportUserbyDetail()");
                throw;
            }

            return obj;
        }

    }
}