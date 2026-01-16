using HospitalQueueSystemObjects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemDA
{
    public class DisplayDA
    {
        private readonly DataAccess _da;
        private readonly string _connectionString;


        public DisplayDA()
        {
            _da = new DataAccess(ApiConfig.Environment);
            _connectionString = ConfigurationManager.ConnectionStrings["Production"].ConnectionString;

        }

        public DisplayScreenResponse GetDisplayScreen(int categoryId, int subCategoryId, int orgId)
        {
            // Call stored procedure (make sure SP returns CategoryName and SubCategoryName columns)
            DataTable dt = SqlHelper.ExecuteDataset(
                _connectionString,
                "USP_GetDisplayTokens_ByCategory",
                new SqlParameter("@CategoryId", categoryId),
                new SqlParameter("@SubCategoryId", subCategoryId),
                new SqlParameter("@OrgId", orgId)
            ).Tables[0];

            // Initialize screen object with names
            var screen = new DisplayScreen
            {
                CategoryId = categoryId,
                SubCategoryId = subCategoryId,
                CategoryName = dt.Rows.Count > 0 ? dt.Rows[0]["CategoryName"].ToString() : "",
                SubCategoryName = dt.Rows.Count > 0 ? dt.Rows[0]["SubCategoryName"].ToString() : "",
                DisplayList = new List<DisplayItem>()
            };

            // Fill the token list
            foreach (DataRow dr in dt.Rows)
            {
                screen.DisplayList.Add(new DisplayItem
                {
                    Token = dr["Token"].ToString(),
                    CounterId = dr["CounterId"] == DBNull.Value ? null : (int?)Convert.ToInt32(dr["CounterId"]),
                    CounterName = dr["CounterName"] == DBNull.Value ? null : dr["CounterName"].ToString(),
                    Status = dr["Status"].ToString(),
                    Message = dr["Message"].ToString(),
                    DateTimeValue = Convert.ToDateTime(dr["DateTimeValue"])
                });
            }

            // Return response
            return new DisplayScreenResponse
            {
                Screens = new List<DisplayScreen> { screen }
            };
        }


    }

}

