using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_enfermedad
    {
        private int idEnfermedad;
        private string Nombre_Enfermedad;

        public ENT_enfermedad()
        {
            idEnfermedad = -1;
            Nombre_Enfermedad = "";
        }

        // SETS
        public void setIdEnfermedad(int idEnfermedad) { this.idEnfermedad = idEnfermedad; }
        public void setNombreEnfermedad(string Nombre_Enfermedad) { this.Nombre_Enfermedad = Nombre_Enfermedad; }

        // GETS
        public int getIdEnfermedad() { return idEnfermedad; }
        public string getNombreEnfermedad() { return Nombre_Enfermedad; }

        public int IdEnfermedad
        {
            get { return getIdEnfermedad(); }
            set { setIdEnfermedad(value); }
        }

        public string NombreEnfermedad
        {
            get { return getNombreEnfermedad(); }
            set { setNombreEnfermedad(value); }
        }
    }
}
