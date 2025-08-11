using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioEnfermedad
    {
        DaoEnfermedad daoEnfermedad = new DaoEnfermedad();

        public List<ENT_enfermedad> ObtenerEnfermedades()
        {
            return daoEnfermedad.ObtenerTodasLasEnfermedades();
        }
    }
}
