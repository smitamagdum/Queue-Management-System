using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace HospitalQueueSystemDA
{
    public static class SqlHelper
    {
        public static DataSet ExecuteDataset(string connectionString, string spName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // OPEN BEFORE DERIVE
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                SqlCommandBuilder.DeriveParameters(cmd);

                // Set parameters
                foreach (var p in parameters)
                {
                    cmd.Parameters[p.ParameterName].Value = p.Value ?? DBNull.Value;
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                return ds;
            }
        }


        public static int ExecuteNonQuery(string connectionString, string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string connectionString, string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        /// <summary>
        /// FIXED AddParameters() – CORRECT PARAMETER BINDING
        /// </summary>
        private static void AddParameters(SqlCommand cmd, object[] parameters)
        {
            if (parameters == null || parameters.Length == 0)
                return;

            // fetch parameter definitions from stored procedure
            SqlCommandBuilder.DeriveParameters(cmd);

            // remove return value param
            if (cmd.Parameters.Count > 0 &&
                cmd.Parameters[0].Direction == ParameterDirection.ReturnValue)
            {
                cmd.Parameters.RemoveAt(0);
            }

            int sqlIndex = 0;

            foreach (object value in parameters)
            {
                if (sqlIndex >= cmd.Parameters.Count)
                    break;

                var sqlParam = cmd.Parameters[sqlIndex];

                if (sqlParam.Direction == ParameterDirection.Input ||
                    sqlParam.Direction == ParameterDirection.InputOutput)
                {
                    sqlParam.Value = value ?? DBNull.Value;
                }

                sqlIndex++;
            }
        }
    }
}

