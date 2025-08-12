using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration; 

namespace StoreManagementSystem_Thuận.DAL
{
    public class DBConnection
    {
        protected SqlConnection _conn;

        public DBConnection()
        {
            try
            {
                // **IMPORTANT:**
                // Reads the connection string from the App.config file using the specified name ("MyConnectionString").
                string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

                // Initializes the SqlConnection object with the retrieved connection string.
                _conn = new SqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                // If there's an error reading App.config or the connection string doesn't exist,
                // throw a more specific and informative exception.
                throw new Exception("Could not read the connection string from App.config. Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Opens the database connection if it is currently closed.
        /// </summary>
        public void Connect()
        {
            // Check if the connection object has been initialized (in case of a constructor error).
            if (_conn == null)
            {
                throw new Exception("The connection object has not been initialized.");
            }

            if (_conn.State == System.Data.ConnectionState.Closed)
            {
                try
                {
                    _conn.Open();
                }
                catch (SqlException ex)
                {
                    // Throw a more specific exception when the database connection fails.
                    throw new Exception("Could not connect to the database. Please check the connection string in App.config. Detailed error: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Closes the database connection if it is currently open.
        /// </summary>
        public void Disconnect()
        {
            if (_conn != null && _conn.State == System.Data.ConnectionState.Open)
            {
                _conn.Close();
            }
        }
    }
}
