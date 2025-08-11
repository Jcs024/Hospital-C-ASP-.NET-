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
    public class NegocioPaciente
    {
        Daopacientes DaoPaciente = new Daopacientes();
        public Boolean LoginPaciente(string username, string password)
        {
            return DaoPaciente.existeUsuarioyConstraseña(username, password);
        }

        public bool AgregarPaciente(ENT_pacientes paciente)
        {
            return DaoPaciente.agregarPaciente(paciente) > 0;
        }
        public bool EliminarPaciente(string dni)
        {
            return DaoPaciente.eliminarPaciente(dni) > 0;
        }
        public bool ModificarPaciente(ENT_pacientes paciente)
        {
            return DaoPaciente.modificarPaciente(paciente) > 0;
        }
        public DataTable obtenerPacientePorDni(string dni)
        {
            DataTable tabla = DaoPaciente.obtenerPacientePorDni(dni);

            return tabla;
        }

        public DataTable TablaCompleta()
        {            
            return DaoPaciente.getTablaPacientesCompleta();
        }

        public DataTable TablaPorDNI(ENT_pacientes paciente)
        {
            if (DaoPaciente.existeDNI(paciente))
            {
                return DaoPaciente.getTablaPorDNI(paciente);

            }
            return new DataTable();
        }
    }
}
