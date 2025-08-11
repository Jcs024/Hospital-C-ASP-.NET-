using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_turnos
    {
        private string especialidad;
        private string medico_legajo;
        private DateTime dia;
        private int horario;
        private string paciente_dni;
        private int idTurno;
        private string observacion;
        private bool atendido;

        public ENT_turnos()
        {
            especialidad = "";
            medico_legajo = "";
            dia = DateTime.Now;
            horario = -1;
            paciente_dni = "";
            observacion = "";
            atendido = false;
        }

        public string getEspecialidad() { return especialidad; }
        public void setEspecialidad(string especialidad) { this.especialidad = especialidad; }
        public string getMedicoLegajo() { return medico_legajo; }
        public void setMedicoLegajo(string medico_legajo) { this.medico_legajo = medico_legajo; }
        public DateTime getDia() { return dia; }
        public void setDia(DateTime dia) { this.dia = dia; }
        public int getHorario() { return horario; }
        public void setHorario(int horario) { this.horario = horario; }
        public string getPacienteDni() { return paciente_dni; }
        public void setPacienteDni(string paciente_dni) { this.paciente_dni = paciente_dni; }
        public int getIdTurno() { return idTurno; }
        public void setIdTurno(int idTurno) { this.idTurno = idTurno; }
        public string getObservacion() { return observacion; }
        public void setObservacion(string observacion) { this.observacion = observacion; } 
        public bool getAtendido() { return atendido; }
        public void setAtendido(bool atendido) { this.atendido = atendido; }
    }
}
