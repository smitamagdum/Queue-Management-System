using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Security.Permissions;

namespace HospitalQueueSystemDA
{
    public enum ConnectionString
    {
        Production,
        Staging
    }
    public enum ApiConfig
    {
        Environment        
    }
    public class SmtpConfig
    {
        public static string WebUrl = ConfigurationManager.AppSettings["weburl"];
        public static string NewUserAddUrl = ConfigurationManager.AppSettings["NewUserAddUrl"];
        public static string Smtp = ConfigurationManager.AppSettings["smtpserver"];
        public static string Port = ConfigurationManager.AppSettings["port"];
        public static string fromAddress = ConfigurationManager.AppSettings["fromAddress"];
        public static string fromPassword = ConfigurationManager.AppSettings["fromPassword"];
        public static string weburlResetPassword = ConfigurationManager.AppSettings["weburlResetPassword"];
        public static string salesWebUrl = ConfigurationManager.AppSettings["https://localhost:4200/#/outer/saleOrder"];
        public static string CashFreereturnnotifyurl = ConfigurationManager.AppSettings["CashFreereturnnotifyurl"];
        public static string DuedateConfiguration = ConfigurationManager.AppSettings["Due_date"]; 
    }
    class DataAccess : IDisposable
    {
        String connectionString = String.Empty;
        SqlConnection connection = null;
        SqlTransaction transaction = null;
        Boolean isTransaction = false;
        protected static Configuration config = null;

        public DataAccess(ApiConfig envType)
        {

            string Environment = ConfigurationManager.AppSettings["Environment"];
           
            this.connection = new SqlConnection(this.GetConnectionString(Environment));
        }

        public String GetConnectionString(string connectionStringType)
        {
            string connectionString = String.Empty;

            if (ConfigurationManager.ConnectionStrings.Count > 0)
            {
                foreach (ConnectionStringSettings cs in ConfigurationManager.ConnectionStrings)
                {
                    if (cs.Name == connectionStringType)
                        connectionString = cs.ConnectionString;
                }
            }
            return connectionString;
        }

        public DataSet GetDataSet(String sqlStr)
        {
            try
            {
                DataSet ds = new DataSet();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = sqlStr;
                    cmd.CommandTimeout = 800;
                    cmd.Connection = this.connection;
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    da.Fill(ds);

                }
                return ds;
            }
            finally
            {
                // this.connection.Dispose();
            }
        }

        public DataSet GetDataSet(String storedProcedureName, SqlParameter[] param)
        {
            try
            {
                DataSet ds = new DataSet();
                using (SqlCommand cmd = new SqlCommand(storedProcedureName, this.connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 800;
                    if (param != null)
                    {
                        foreach (SqlParameter p in param)
                            cmd.Parameters.Add(p);
                        //Added for solving SqlParameterCollection collection issue
                        //cmd.Parameters.Clear();
                        //cmd.Dispose();
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(ds);
                    }
                }
                return ds;
            }
            finally
            {
                //this.connection.Dispose();
            }
        }

        public void Dispose()
        {
            //throw new NotImplementedException();
        }

        public void BeginTranscaction()
        {
            this.connection.Open();
            this.transaction = this.connection.BeginTransaction(IsolationLevel.ReadCommitted);
            this.isTransaction = true;
        }

        public void EndTransaction(bool commit)
        {
            if (this.transaction != null && this.isTransaction)
            {
                if (commit)
                    this.transaction.Commit();
                else
                    this.transaction.Rollback();
            }
            if (this.connection.State.Equals(ConnectionState.Open))
                this.connection.Close();
            this.isTransaction = false;
        }


        public Object ExecuteScalar(String sqlStr)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(sqlStr, this.connection))
                {
                    cmd.CommandType = CommandType.Text;
                    this.connection.Open();
                    return cmd.ExecuteScalar();
                }
            }
            finally
            {
                this.connection.Close();
                this.connection.Dispose();
            }
        }

        public Object ExecuteScalar(String storedProcedureName, SqlParameter[] param)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(storedProcedureName, this.connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    this.connection.Open();
                    if (param != null)
                    {
                        foreach (SqlParameter p in param)
                            cmd.Parameters.Add(p);
                    }
                    return cmd.ExecuteScalar();
                }
            }
            finally
            {
                this.connection.Close();
                this.connection.Dispose();
            }
        }

        public int ExecuteNonQuery(String storedProcedureName, SqlParameter[] param)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(storedProcedureName, this.connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter p in param)
                        cmd.Parameters.Add(p);
                    if (this.connection.State.Equals(ConnectionState.Closed))
                        this.connection.Open();
                    if (this.isTransaction)
                        cmd.Transaction = this.transaction;
                    cmd.CommandTimeout = 8000;
                    return cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (!this.isTransaction)
                    this.connection.Close();
            }
        }
        public int ExecuteNonQuery(String query)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, this.connection))
                {
                    cmd.Connection.Open();
                    cmd.CommandType = CommandType.Text;
                    return cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (!this.isTransaction)
                    this.connection.Close();
            }
        }

    }
}
