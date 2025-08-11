using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dao
{
    public class DaoTurnos
    {
        AccesoDatos ds = new AccesoDatos();

        public int agregarTurnos(ENT_turnos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametroTurnosAgregar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarTurnos");
        }

        private void ArmarParametroTurnosAgregar(ref SqlCommand Comando, ENT_turnos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();


            SqlParametros = Comando.Parameters.Add("@especialidad", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getEspecialidad();

            SqlParametros = Comando.Parameters.Add("@medico_legajo", SqlDbType.NVarChar, 10);
            SqlParametros.Value = cat.getMedicoLegajo();

            SqlParametros = Comando.Parameters.Add("@dia", SqlDbType.Date);
            SqlParametros.Value = cat.getDia();

            SqlParametros = Comando.Parameters.Add("@horario", SqlDbType.Time);
            SqlParametros.Value = cat.getHorario();

            SqlParametros = Comando.Parameters.Add("@paciente_dni", SqlDbType.NVarChar, 15);
            SqlParametros.Value = cat.getPacienteDni();
        }

        public int pedirTurno(ENT_turnos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosPedirTurno(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spPedirTurno");
        }

        

        private void ArmarParametrosPedirTurno(ref SqlCommand Comando, ENT_turnos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@paciente_dni", SqlDbType.Char, 8);
            SqlParametros.Value = cat.getPacienteDni();

            SqlParametros = Comando.Parameters.Add("@dia", SqlDbType.Date);
            SqlParametros.Value = cat.getDia();

            SqlParametros = Comando.Parameters.Add("@Descripcion_especialidad", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getEspecialidad();

            SqlParametros = Comando.Parameters.Add("@legajo", SqlDbType.Char, 4);
            SqlParametros.Value = cat.getMedicoLegajo();

            SqlParametros = Comando.Parameters.Add("@horario", SqlDbType.Int);
            SqlParametros.Value = cat.getHorario();

            SqlParametros = Comando.Parameters.Add("@observacion", SqlDbType.VarChar, 500);
            SqlParametros.Value = cat.getObservacion();

            SqlParametros = Comando.Parameters.Add("@atendido", SqlDbType.Bit);
            SqlParametros.Value = cat.getAtendido();
        }

        public int AltaTurno(ENT_turnos turno)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosPedirTurno(ref comando, turno);
            int filas = ds.EjecutarProcedimientoAlmacenado(comando, "spPedirTurno");
            return filas;

        }
        public bool CambiarEstadoAtendido(int idTurno)
        {
            string query = @"
                UPDATE turnos
                SET Atendido = CASE WHEN Atendido = 1 THEN 0 ELSE 1 END
                WHERE idTurno = @idTurno";

            SqlConnection conexion = ds.ObtenerConexion();
            if (conexion == null) return false;

            try
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idTurno", idTurno);
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
            finally
            {
                conexion.Close(); 
            }
        }

        public bool GuardarObservacion(int idTurno, string observacion)
        {
            string query = @"
                UPDATE turnos
                SET observacion = @observacion
                WHERE idTurno = @idTurno";

            SqlConnection conexion = ds.ObtenerConexion();
            if (conexion == null) return false;

            try
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idTurno", idTurno);
                cmd.Parameters.AddWithValue("@observacion", observacion);
                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
            finally
            {
                conexion.Close(); // Cierra la conexión
            }
        }


    }
}
