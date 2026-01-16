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
using System.Configuration;

namespace HospitalQueueSystemDA
{
    public class CounterDA : ICounterDA
    {
        
        private const string TAG = "CounterDA";
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);
        // Counter Details

        string conStr = ConfigurationManager.ConnectionStrings["Production"].ConnectionString;

        public int InsertCounter(Counter obj, string tokenId)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Id", obj.Id);
                param[1] = new SqlParameter("@Name", obj.Name);
                param[2] = new SqlParameter("@CategoryId", obj.CategoryId);
                param[3] = new SqlParameter("@SubCategoryId", obj.SubCategoryId);
                param[4] = new SqlParameter("@TokenId", tokenId);

                //Inserting a record in the Counter Table
                int pid = (int)_objDa.ExecuteScalar("USP_InsertCounter", param);
                return pid;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public IEnumerable<CategoryItem> GetCounter(int orgId)
        {
            List<CategoryItem> result = new List<CategoryItem>();

            try
            {
                _objDa = new DataAccess(ApiConfig.Environment);
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@orgId", orgId);
                DataSet ds = _objDa.GetDataSet("USP_GetCounter",param);

                var table = ds.Tables[0];

                var categoryGroups = table.AsEnumerable()
                    .GroupBy(r => new
                    {
                        CategoryId = r.Field<int>("CategoryId"),
                        CategoryName = r.Field<string>("CategoryName")
                    });

                foreach (var cat in categoryGroups)
                {
                    var category = new CategoryItem
                    {
                        CategoryId = cat.Key.CategoryId,
                        CategoryName = cat.Key.CategoryName
                    };

                    var subcategoryGroups = cat.GroupBy(r => new
                    {
                        SubCategoryId = r.Field<int>("SubCategoryId"),
                        SubCategoryName = r.Field<string>("SubCategoryName")
                    });

                    foreach (var sub in subcategoryGroups)
                    {
                        var subcat = new SubCategoryItem
                        {
                            SubCategoryId = sub.Key.SubCategoryId,
                            SubCategoryName = sub.Key.SubCategoryName
                        };

                        foreach (var row in sub)
                        {
                            subcat.Counters.Add(new CounterItem
                            {
                                CounterId = row.Field<int>("Id"),
                                CounterName = row.Field<string>("Name")
                            });
                        }

                        category.SubCategories.Add(subcat);
                    }

                    result.Add(category);
                }
            }
            catch (Exception ex)
            {
                HQSLog.LogException(ex, TAG + "-> GetCounter()");
                throw;
            }

            return result;
        }

        GetCounter ICounterDA.GetCounterDetailsById(int id)
        {
            GetCounter obj = new GetCounter();
            HQSLog.LogInformation(TAG + "-> GetCounterDetails()->CounterDetails:-> " + obj);
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@id", id);

                // Fetching details record in Counter Table
                DataSet ds = _objDa.GetDataSet("USP_SelectCounterDetailsbyID", param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    obj.Id = id;
                    obj.Name = ds.Tables[0].Rows[0]["Name"].ToString();
                    obj.CategoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                    obj.CategoryName = ds.Tables[0].Rows[0]["CategoryName"].ToString();
                    obj.SubCategoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["SubCategoryId"]);
                    obj.SubCategoryName = ds.Tables[0].Rows[0]["SubCategoryName"].ToString();
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetCounterDetails()");
                throw e;
            }

            return obj;
        }

        public IEnumerable<GetCounterBySubCatID> GetCounterdetailsbycategoryid(int SubcatId)
        {
            List<GetCounterBySubCatID> lst = new List<GetCounterBySubCatID>();
            HQSLog.LogInformation(TAG + "-> GetSubCategoryByCategoryID()-> SubCategoryDetailsBycatid:-> " + lst);

            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@SubcatId", SubcatId);
                DataSet ds = _objDa.GetDataSet("USP_SelectCounterBySubCatID", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GetCounterBySubCatID { CounterId = Convert.ToInt32(dr[0]), CounterName = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategoryByCategoryID()");
                throw e;
            }
            return lst;
        }
        public bool DeleteCounter(int obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", obj);

                //Deleting a record in the Counter Table
                _objDa.ExecuteScalar("USP_DeleteCounter", param);
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public string UpdateCounterActive(string Id, bool IsActive)
        {
            string message = string.Empty;
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Id", Id);
                param[1] = new SqlParameter("@IsActive", IsActive);
                message = _objDa.ExecuteScalar("USP_UpdateCounterStatus", param)?.ToString();


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->USP_UpdateCounterStatus()");
            }
            return message;
        }


        //public List<GetObject> GetTokenBySubCatagoryId(int CategoryId, int SubCategoryId, int CounterId)

        //{

        //    List<GetObject> list = new List<GetObject>();

        //    SqlParameter[] param = new SqlParameter[3];

        //    param[0] = new SqlParameter("@CategoryId", CategoryId);

        //    param[1] = new SqlParameter("@SubCategoryId", SubCategoryId);

        //    param[2] = new SqlParameter("@CounterId", CounterId);

        //    DataSet ds = _objDa.GetDataSet("USP_GetTokenBySubCategoryId", param);

        //    foreach (DataRow dr in ds.Tables[0].Rows)

        //    {

        //        GetObject obj = new GetObject();

        //        obj.SlNo = dr["SlNo"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SlNo"]);

        //        obj.Category = dr["TokenType"] == DBNull.Value ? "" : dr["TokenType"].ToString();

        //        obj.SubCategory = dr["SubCategory"] == DBNull.Value ? "" : dr["SubCategory"].ToString();

        //        obj.Counter = dr["Counter"] == DBNull.Value ? "" : dr["Counter"].ToString();

        //        obj.StatusId = dr["StatusId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StatusId"]);

        //        obj.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();

        //        obj.Token = dr["Token"] == DBNull.Value ? "" : dr["Token"].ToString();

        //        obj.SubCategoryId = dr["SubCategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SubCategoryId"]);

        //        obj.Action = dr["Action"] == DBNull.Value ? "" : dr["Action"].ToString();

        //        obj.AttendedOn = dr["AttendedOn"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["AttendedOn"]);

        //        obj.CategoryId = dr["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CategoryId"]);

        //        obj.CounterId = dr["CounterId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CounterId"]);

        //        obj.Status = dr["Status"] == DBNull.Value ? "" : dr["Status"].ToString();

        //        obj.AttendedBy = dr["UserId"] == DBNull.Value ? "" : dr["UserId"].ToString();


        //        list.Add(obj);

        //    }

        //    return list;

        //}

        public DataSet GetPagedTokens(int Orgid,int? categoryId, int? subCategoryId, int? CounterId,int pageIndex, int pageSize)
        {
            var ds = new DataSet();

            using (var conn = new SqlConnection(conStr))
            using (var cmd = new SqlCommand("USP_GetTokensPaged", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Orgid", SqlDbType.Int) { Value = (object)Orgid ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CategoryId", SqlDbType.Int) { Value = (object)categoryId ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@SubCategoryId", SqlDbType.Int) { Value = (object)subCategoryId ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CounterId", SqlDbType.Int) { Value = (object)CounterId ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = pageIndex });
                cmd.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });

                // optional: increase timeout
                //cmd.CommandTimeout = 60;

                try
                {
                    var adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(ds);
                    return ds;
                }
                catch (SqlException sqlEx)
                {
                    // Log helpful details: message, proc name, params
                    // Example: (replace with your logging)
                    System.Diagnostics.Trace.TraceError($"USP_GetTokensPaged SQL Error: {sqlEx.Message}; Proc: {cmd.CommandText}; Params: CategoryId={categoryId}, SubCategoryId={subCategoryId}, PageIndex={pageIndex}, PageSize={pageSize}");
                    throw; // rethrow or wrap in custom exception
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"USP_GetTokensPaged Error: {ex.Message}");
                    throw;
                }
            }
        }



        public TokenStatusResponse AddTokenVisitDetails(TokenStatusRequest obj,string UserId)
        {
            TokenStatusResponse response = new TokenStatusResponse();

            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@CategoryId", obj.CategoryId),
            new SqlParameter("@SubCategoryId", obj.SubCategoryId),
            new SqlParameter("@CounterId", obj.CounterId),
            new SqlParameter("@Token", obj.Token),
            new SqlParameter("@StatusId", obj.StatusId),
            new SqlParameter("@Remarks", obj.Remarks),
            new SqlParameter("@UserId", UserId)
                };

                DataSet ds = _objDa.GetDataSet("USP_AddTokenVisitDetailsNew", param);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                      // Echo back request data
                    response.CategoryId = obj.CategoryId;
                    response.SubCategoryId = obj.SubCategoryId;
                    response.CounterId = obj.CounterId;
                    response.Token = obj.Token;
                    response.StatusId = obj.StatusId;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating token status: " + ex.Message);
            }

            return response;
        }



    }
}
