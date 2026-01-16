using System.Data;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using HospitalQueueSystemObjects;
using System;

namespace HospitalQueueSystemDA
{
    public class UserOTPRepository
    {
        string conStr = ConfigurationManager.ConnectionStrings["Production"].ConnectionString;

        public bool SaveOTP(int categoryId, int subCategoryId, string mobile, string otp)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SP_SaveOTP", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);
                cmd.Parameters.AddWithValue("@OTP", otp);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable VerifyOTP(int categoryId, int subCategoryId, string mobile, string otp)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SP_VerifyOTP", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);
                cmd.Parameters.AddWithValue("@OTP", otp);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public void MarkOTPVerified(int id)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateOTPVerified", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //------------------Generate Token
        public TokenResponse GenerateToken(int categoryId, int subCategoryId, string mobile, string delivery,string UserId)
        {
            TokenResponse res = new TokenResponse();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("USP_GenerateTokenUsingPrefixSeries", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);
                cmd.Parameters.AddWithValue("@DeliveryMethod", delivery);
                cmd.Parameters.AddWithValue("@UserId", UserId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    res.Token = dr["Token"].ToString();
                    res.CategoryId = Convert.ToInt32(dr["CategoryId"]);
                    res.CategoryName = dr["CategoryName"].ToString();
                    res.SubCategoryId = Convert.ToInt32(dr["SubCategoryId"]);
                    res.SubCategoryName = dr["SubCategoryName"].ToString();
                   // res.CounterId = Convert.ToInt32(dr["CounterId"]);
                   // res.CounterName = dr["CounterName"].ToString();
                    res.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                }
            }

            return res;
        }

    }

}
