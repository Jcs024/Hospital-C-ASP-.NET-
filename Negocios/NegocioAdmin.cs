using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioAdmin
    {
        Daoadministradores Daoadmin = new Daoadministradores();
        public Boolean LoginAdmin(string username, string password)
        {
            return Daoadmin.existeUsuarioyConstraseña(username, password);
        }

        public string ObtenerNombreCompleto(string usuario)
        {
            return Daoadmin.ObtenerNombreAdmin(usuario);
        }
    }
}
