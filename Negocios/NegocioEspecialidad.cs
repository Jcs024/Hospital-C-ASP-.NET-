using System;
using System.Collections.Generic;
using System.Data;
using Dao;
using Entidades;
using System.Data.SqlClient;

namespace Negocio
{
    public class NegocioEspecialidad
    {
        private DaoEspecialidad daoEspecialidades = new DaoEspecialidad();

        public DataTable ObtenerEspecialidades()
        {
            return daoEspecialidades.ObtenerEspecialidades();
        }

        public List<ENT_especialidad> CargarEspecialidades()
        {
            DataTable dt = ObtenerEspecialidades();
            List<ENT_especialidad> especialidades = new List<ENT_especialidad>();

            foreach (DataRow row in dt.Rows)
            {
                ENT_especialidad especialidad = new ENT_especialidad
                {
                    Descripcion_especialidad = row["Descripcion_especialidad"].ToString()

                };
                especialidades.Add(especialidad);
            }

            return especialidades;
        }

    }
}
