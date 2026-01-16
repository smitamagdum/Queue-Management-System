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
    public class CategoryDA: ICategoryDA
    {
        string duplicate;
        private const string TAG = "CategoryDA";
        DataAccess _objDa = new DataAccess(ApiConfig.Environment);

        // Category Details
        public int InsertCategory(Category obj, string tokenId)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Id", obj.CategoryId);
                param[1] = new SqlParameter("@Name", obj.Categoryname);
                param[2] = new SqlParameter("@Description", obj.CategoryDescription);
                param[3] = new SqlParameter("@TokenId", tokenId);

                //Inserting a record in the Category Table
                int pid = (int)_objDa.ExecuteScalar("USP_InsertCategory", param);
                return pid;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public IEnumerable<GetCategory> GetCategory(int orgId)
        {
            List<GetCategory> lst = new List<GetCategory>();
            HQSLog.LogInformation(TAG + "-> GetCategory()-> Category:-> " + lst);
            
            try
            {
                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@orgId", orgId);

                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);
                DataSet ds = _objDa.GetDataSet("USP_GetCategory",param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GetCategory { CategoryId = Convert.ToInt32(dr[0]), Categoryname = dr[1].ToString(),SubCategoryCount = Convert.ToInt32(dr[2]) });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetCategory()");
                throw e;
            }
            return lst;
        }
        GetCategory ICategoryDA.GetCategoryDetailsById(int id)
        {
            GetCategory obj = new GetCategory();
            HQSLog.LogInformation(TAG + "-> GetCategoryDetails()->CategoryDetails:-> " + obj);
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@id", id);

                // Fetching details record in Product Category Table
                DataSet ds = _objDa.GetDataSet("USP_SelectCategoryDetailsbyID", param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    obj.CategoryId = id;
                    obj.Categoryname = ds.Tables[0].Rows[0]["Name"].ToString();
                    obj.SubCategoryCount = Convert.ToInt32(ds.Tables[0].Rows[0]["SubCategoryCount"]);

                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetCategoryDetails()");
                throw e;
            }

            return obj;
        }        
        public bool DeleteCategory(int obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", obj);

                //Deleting a record in the Category Table
                _objDa.ExecuteScalar("USP_DeleteCategory", param);
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public string UpdateCategoryActive(string Id, bool IsActive)
        {
            string message = string.Empty;
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Id", Id);
                param[1] = new SqlParameter("@IsActive", IsActive);
                message = _objDa.ExecuteScalar("USP_UpdateCategoryStatus", param)?.ToString();


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->UpdateCategoryActive()");
            }
            return message;
        }


        // Subcategory details
        public IEnumerable<GetSubCategoryByCatID> GetSubCategoryByCategoryID(int catid)
        {
            List<GetSubCategoryByCatID> lst = new List<GetSubCategoryByCatID>();
            HQSLog.LogInformation(TAG + "-> GetSubCategoryByCategoryID()-> SubCategoryDetailsBycatid:-> " + lst);
            
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Catid", catid);                
                DataSet ds = _objDa.GetDataSet("USP_SelectSubCategoryByCatID", param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GetSubCategoryByCatID { SubCategoryId = Convert.ToInt32(dr[0]), SubCategoryname = dr[1].ToString() });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategoryByCategoryID()");
                throw e;
            }
            return lst;
        }
        public int InsertSubCategory(SubCategory obj, string tokenId)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Id", obj.Id);
                param[1] = new SqlParameter("@Name", obj.Name);
                param[2] = new SqlParameter("@Description", obj.SubCategoryDescription);
                param[3] = new SqlParameter("@CategoryId", obj.CategoryId);
                param[4] = new SqlParameter("@TokenId", tokenId);
                //Inserting a record in the  SubCategory Table
                int pid = (int)_objDa.ExecuteScalar("USP_InsertSubCategory", param);
                return pid;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public IEnumerable<GetSubCategory> GetSubCategory(int orgId)
        {
            List<GetSubCategory> lst = new List<GetSubCategory>();
            HQSLog.LogInformation(TAG + "-> GetSubCategory()-> SubCategory" + lst);
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@orgId", orgId);

                //Select All category 
                DataSet ds = _objDa.GetDataSet("USP_GetSubCategory",param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lst.Add(new GetSubCategory { CategoryId = Convert.ToInt32(dr[0]), Categoryname = dr[1].ToString(), SubCategoryId = Convert.ToInt32(dr[2]), SubCategoryname = dr[3].ToString(), CounterCount = Convert.ToInt32(dr[4]) });
                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategory()");
                throw e;
            }
            return lst;
        }
        GetSubCategory ICategoryDA.GetSubCategoryDetails(int id)
        {
            GetSubCategory obj = new GetSubCategory();
            HQSLog.LogInformation(TAG + "-> GetSubCategoryDetails()-> SubCategoryDetails" + obj);
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@id", id);

                // Fetching details record in Category Table
                DataSet ds = _objDa.GetDataSet("USP_SelectSubCategoryDetailsbyID", param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    obj.CategoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                    obj.Categoryname = ds.Tables[0].Rows[0]["Name"].ToString();
                    obj.SubCategoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["SubCatId"]);
                    obj.SubCategoryname = ds.Tables[0].Rows[0]["SubCategory"].ToString();
                    obj.CounterCount = Convert.ToInt32(ds.Tables[0].Rows[0]["CounterCount"]);

                }
            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "-> GetSubCategoryDetails()");
                throw e;
            }

            return obj;
        }               
        public bool DeleteSubCategory(int obj)
        {
            try
            {
                //Create the DA object if it null
                _objDa = new DataAccess(ApiConfig.Environment);

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Id", obj);

                //Deleting a record in the sub Category Table
                _objDa.ExecuteScalar("USP_DeleteSubCategory", param);
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public string UpdateSubCategoryActive(string Id, bool IsActive)
        {
            string message = string.Empty;
            try
            {

                //Initilizing Parameters
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Id", Id);
                param[1] = new SqlParameter("@IsActive", IsActive);
                message = _objDa.ExecuteScalar("USP_UpdateSubCategoryStatus", param)?.ToString();


            }
            catch (Exception e)
            {
                HQSLog.LogException(e, TAG + "->UpdateSubCategoryActive()");
            }
            return message;
        }



    }
}
