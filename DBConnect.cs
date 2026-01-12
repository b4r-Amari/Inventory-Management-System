 using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System
{
    internal class DBConnect
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();

        // This class is responsible for providing the database connection string
        // Private variable to store the connection string
        private string con;

        // This method returns the connection string needed to connect to the database
        public string myConnectionString()
        {
            // The connection string specifies the server, database, and security settings
            con = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=POS_IMS;Integrated Security=True;";
            return con;
        }

        public DataTable getTable(string query)
        {
            cn.ConnectionString = myConnectionString();
            cm = new SqlCommand(query, cn);
            SqlDataAdapter adapter = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        
    }
}
