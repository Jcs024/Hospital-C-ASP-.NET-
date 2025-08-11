using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dao
{
    public class DaoEnfermedad
    {
        AccesoDatos ds = new AccesoDatos();

        public List<ENT_enfermedad> ObtenerTodasLasEnfermedades()
        {
            List<ENT_enfermedad> lista = new List<ENT_enfermedad>();
            string consultaSql = "SELECT * FROM Enfermedades"; 

            DataTable tabla = ds.ObtenerTabla("Enfermedades", consultaSql);

            foreach (DataRow row in tabla.Rows)
            {
                ENT_enfermedad enfermedad = new ENT_enfermedad();
                enfermedad.setIdEnfermedad(Convert.ToInt32(row["idEnfermedad"]));
                enfermedad.setNombreEnfermedad(row["NombreEnfermedad"].ToString());

                lista.Add(enfermedad);
            }

            return lista;
        }
    }
}
