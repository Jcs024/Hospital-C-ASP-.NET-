using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Dao
{
    public class DaoEspecialidad
    {
        private AccesoDatos accesoDatos = new AccesoDatos();

        public DataTable ObtenerEspecialidades()
        {
            string consulta = "SELECT * FROM Especialidades";
            return accesoDatos.ObtenerTabla("Especialidades", consulta);
        }

    }
}