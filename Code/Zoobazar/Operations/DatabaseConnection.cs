using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.Operations
{
    public class DatabaseConnection
    {
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi479958_zoobazaar2;User Id=dbi479958;Password=Manul;Encrypt=False;");
        }
    }
}
