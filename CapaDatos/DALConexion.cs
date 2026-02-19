using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
  
        public class DALConexion
        {

           
            private SqlConnection Conexion = new SqlConnection("Data Source= DESKTOP-HOQG9UU\\SQLEXPRESS;Initial Catalog=BD_TEST;Integrated Security=True;Encrypt=False;");

          
            public SqlConnection OpenConnection()
            {
                if (Conexion.State == System.Data.ConnectionState.Closed)
                    Conexion.Open();
                return Conexion;
            }

           
            public SqlConnection CloseConnection()
            {
                if (Conexion.State == System.Data.ConnectionState.Closed)
                    Conexion.Close();
                return Conexion;
            }
        }
    }


