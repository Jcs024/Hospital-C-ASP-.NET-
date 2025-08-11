using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;

namespace Vistas.Medico.Turnos_Pacientes
{
    public partial class TurnosDePacientes : System.Web.UI.Page
    {
        public Validaciones objV = new Validaciones();
        public AccesoDatos conex = new AccesoDatos();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Medico en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();

            if (IsPostBack == false)
            {
                cargarGridView();
                cargarDDLLegajoMedico();
                cargarDDLEspecialidad();
                cargarDDLDni_Paciente();
                cargarDDLIdTurno();
            }
        }

        public void cargarGridView()
        {
            DaoMedicos dao = new DaoMedicos();
            DataTable dt = dao.getTablaTurnos("1");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        public void cargarDDLLegajoMedico()
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            SqlConnection cn = new SqlConnection(accesoDatos.Getruta());
            cn.Open();

            SqlCommand cmd = new SqlCommand("SELECT DISTINCT medico_legajo, idTurno FROM turnos WHERE atendido = 1", cn);

            SqlDataReader dr = cmd.ExecuteReader();
            ddlLegajoMedico.DataSource = dr;
            ddlLegajoMedico.DataTextField = "medico_legajo";
            ddlLegajoMedico.DataValueField = "idTurno";
            ddlLegajoMedico.DataBind();
            dr.Close();

            ddlLegajoMedico.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
        }

        public void cargarDDLEspecialidad()
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            SqlConnection cn = new SqlConnection(accesoDatos.Getruta());
            cn.Open();

            SqlCommand cmd = new SqlCommand("SELECT DISTINCT especialidad, idTurno FROM turnos WHERE atendido = 1", cn);

            SqlDataReader dr = cmd.ExecuteReader();
            ddlEspecialidad.DataSource = dr;
            ddlEspecialidad.DataTextField = "especialidad";
            ddlEspecialidad.DataValueField = "idTurno";
            ddlEspecialidad.DataBind();
            dr.Close();

            ddlEspecialidad.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
        }

        public void cargarDDLDni_Paciente()
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            SqlConnection cn = new SqlConnection(accesoDatos.Getruta());
            cn.Open();

            SqlCommand cmd = new SqlCommand("SELECT DISTINCT paciente_dni, idTurno FROM turnos WHERE atendido = 1", cn);

            SqlDataReader dr = cmd.ExecuteReader();
            ddlPaciente.DataSource = dr;
            ddlPaciente.DataTextField = "paciente_dni";
            ddlPaciente.DataValueField = "idTurno";
            ddlPaciente.DataBind();
            dr.Close();

            ddlPaciente.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
        }

        public void cargarDDLIdTurno()
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            SqlConnection cn = new SqlConnection(accesoDatos.Getruta());
            cn.Open();

            SqlCommand cmd = new SqlCommand("SELECT idTurno FROM turnos WHERE atendido = 1", cn);

            SqlDataReader dr = cmd.ExecuteReader();
            ddlIdTurno.DataSource = dr;
            ddlIdTurno.DataTextField = "idTurno";
            ddlIdTurno.DataValueField = "idTurno";
            ddlIdTurno.DataBind();
            dr.Close();

            ddlIdTurno.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
        }


        protected void btnFiltros_Click(object sender, EventArgs e)
        {
            string id = "-1", legajo = "-1", especialidad = "-1", DNIpaciente = "-1",fechaInicio = string.Empty, fechaFin = string.Empty;

            if (ddlIdTurno.SelectedItem.Text != "--Seleccionar--")
            {
                id = ddlIdTurno.SelectedItem.Text;
            }
            if (ddlLegajoMedico.SelectedItem.Text != "--Seleccionar--")
            {
                legajo = ddlLegajoMedico.SelectedItem.Text;
            }
            if (ddlEspecialidad.SelectedItem.Text != "--Seleccionar--")
            {
                especialidad = ddlEspecialidad.SelectedItem.Text;
            }
            if (ddlPaciente.SelectedItem.Text != "--Seleccionar--")
            {
                DNIpaciente = ddlPaciente.SelectedItem.Text;
            }
            if (!string.IsNullOrEmpty(tbFecha1.Text))
            {
                DateTime fechaInicioParsed;
                if (DateTime.TryParse(tbFecha1.Text, out fechaInicioParsed))
                {
                    fechaInicio = fechaInicioParsed.ToString("yyyy-MM-dd");
                }
            }

            if (!string.IsNullOrEmpty(tbFecha2.Text))
            {
                DateTime fechaFinParsed;
                if (DateTime.TryParse(tbFecha2.Text, out fechaFinParsed))
                {
                    fechaFin = fechaFinParsed.ToString("yyyy-MM-dd");
                }
            }


            DaoMedicos dao = new DaoMedicos();
            DataTable dt = dao.getTablaPorIDyLegajoyEspecialidadyPaciente(id, legajo, especialidad, DNIpaciente, fechaInicio,
        fechaFin, "1");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {   

            
            if (e.CommandName == "AgregarObservacion")
            {
                int idTurno = Convert.ToInt32(e.CommandArgument);
                ViewState["IdTurnoSeleccionado"] = idTurno;
                MostrarModalObservacion(); 
            }
            else if (e.CommandName == "CambiarAtendido")
            {   NegocioTurnos nt = new NegocioTurnos();
                int idTurno = Convert.ToInt32(e.CommandArgument);
                bool resultado = nt.CambiarEstadoAtendido(idTurno);

                lblError.Text = resultado
                    ? "Estado de 'Atendido' cambiado con éxito."
                    : "Error al cambiar el estado.";
                cargarGridView();
                cargarDDLLegajoMedico();
                cargarDDLEspecialidad();
                cargarDDLDni_Paciente();
                cargarDDLIdTurno();
            }
        }
        protected void btnGuardarObservacion_Click(object sender, EventArgs e)
        {
            string observacion = txtObservacion.Text.Trim();
            int idTurno = Convert.ToInt32(ViewState["IdTurnoSeleccionado"]);

            try
            {
                NegocioTurnos nt = new NegocioTurnos();
                bool resultado = nt.GuardarObservacion(idTurno, observacion);

                lblError.Text = resultado
                    ? "Observación guardada con éxito."
                    : "Error al guardar la observación.";
                cargarGridView(); 
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error: {ex.Message}";
            }

            OcultarModalObservacion();
        }

        private void MostrarModalObservacion()
        {
            pnlObservacion.Visible = true;
        }

        private void OcultarModalObservacion()
        {
            pnlObservacion.Visible = false;
        }

        protected void OcultarModalObservacion(object sender, EventArgs e)
        {
            pnlObservacion.Visible = false;
        }
    }
}