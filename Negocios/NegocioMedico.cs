using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioMedico
    {
        DaoMedicos DaoMedico = new DaoMedicos();
        private AccesoDatos ds = new AccesoDatos();
        public Boolean LoginMedico(string username, string password)
        {
            return DaoMedico.existeUsuarioyConstraseña(username, password);
        }
        public bool AgregarMedico(ENT_medicos medico)
        {
            return DaoMedico.agregaMedicos(medico) > 0;
        }
        public bool EliminarMedico(string dni)
        {
            return DaoMedico.eliminarMedico(dni) > 0;
        }
        public bool ModificarMedico( ENT_medicos medico)
        {
            return DaoMedico.modificarMedico(medico) > 0;
        }
        
        public DataTable TablaCompleta()
        {
            return DaoMedico.getTablaMedicosCompleta();
        }
        public DataTable TablaPorDNI(ENT_medicos medico)
        {
            if (DaoMedico.existeDNI(medico))
            {
                return DaoMedico.getTablaPorDNI(medico);
            }
            return new DataTable();
        }

        public DataTable obtenerHorarioInicioMedico(string legajo)
        {
            DataTable tabla = DaoMedico.obtenerHorarioInicioMedico(legajo);

            return tabla;
        }
        public DataTable obtenerMedicosPorEspecialidadFiltro(string esp)
        {
            DataTable tabla = ds.ObtenerTabla("Medicos", "SELECT * FROM Medicos Where Estado=1 AND idEspecialidad = " + esp);

            return tabla;
        }
        


        public string ObtenerNombreCompleto(string usuario)
        {
            return DaoMedico.ObtenerNombreMedico(usuario);
        }
    }
}
