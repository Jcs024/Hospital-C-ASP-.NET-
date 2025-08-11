using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioTurnos
    {
        private readonly DaoTurnos DaoTurnos = new DaoTurnos();
        public bool CambiarEstadoAtendido(int idTurno)
        {
            return DaoTurnos.CambiarEstadoAtendido(idTurno);
        }

        public bool GuardarObservacion(int idTurno, string observacion)
        {
            if (string.IsNullOrWhiteSpace(observacion))
                throw new ArgumentException("La observación no puede estar vacía.");

            return DaoTurnos.GuardarObservacion(idTurno, observacion);
        }
        public int AltaTurno(ENT_turnos turnos)
        {
            int filas = DaoTurnos.AltaTurno(turnos);
            return filas;
        }
    }
}
