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
using System.Globalization;

namespace Vistas.Paciente.Turnos
{
    public partial class Solicitar_Turno : System.Web.UI.Page
    {
        NegocioTurnos negTurnos = new NegocioTurnos();
        NegocioPaciente negPac = new NegocioPaciente();
        Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
            if (!IsPostBack)
            {
                cargarIdEspecialidad();
            }
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        public void cargarIdEspecialidad()
        {

            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
            DataTable dtespecialidad = negocioEspecialidad.ObtenerEspecialidades();

            ddlEspecialidad.DataSource = dtespecialidad;
            ddlEspecialidad.DataTextField = "Descripcion_especialidad";
            ddlEspecialidad.DataValueField = "idEspecialidad";
            ddlEspecialidad.DataBind();

            ddlEspecialidad.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
        }

        
        protected void cargar_medicos(DropDownList ddlMedicos, string id_espe)
        {
            NegocioMedico negmedico = new NegocioMedico();
            DataTable dtmedicos = negmedico.obtenerMedicosPorEspecialidadFiltro(id_espe);

            ddlMedicos.DataSource = dtmedicos;
            ddlMedicos.DataTextField = "nombre";
            ddlMedicos.DataValueField = "legajo";
            ddlMedicos.DataBind();

            ddlMedicos.Items.Insert(0, new ListItem("-- Seleccione Medico --", "0"));
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            NegocioMedico negmedico = new NegocioMedico();
            DataTable dtmedicos = negmedico.obtenerHorarioInicioMedico(ddlMedico.SelectedValue);

            DataRow fila = dtmedicos.Rows[0];

            int horarioInicio = Convert.ToInt32(fila["HORARIO_INICIO"].ToString());
            int horarioFin = Convert.ToInt32(fila["HORARIO_FIN"].ToString());

            int pos = 1;

            ddlHorario.Items.Clear();
            ddlHorario.Items.Insert(0, new ListItem("-- Seleccione Horario --", "0"));

            for (int i = horarioInicio; i <= horarioFin; i++)
            {

                ddlHorario.Items.Insert(pos, new ListItem(i.ToString(), i.ToString()));

                pos++;
            }
        }

        
        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlHorario.Items.Clear();
            ddlHorario.Items.Insert(0, new ListItem("-- Seleccione Horario --", "0"));
            string id = ddlEspecialidad.SelectedValue;
            cargar_medicos(ddlMedico, id);
        }


        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            
            int Hora = Convert.ToInt32(ddlHorario.SelectedValue);
            string dni = tbDNI.Text;
            DateTime fecha = DateTime.Parse(ddlFecha.Text);
            DataTable dtPac = negPac.obtenerPacientePorDni(dni);

            int ct = dtPac.Rows.Count;

            if (ct > 0)
            {
                ENT_turnos Turno = new ENT_turnos();   
                Turno.setPacienteDni( tbDNI.Text);
                Turno.setEspecialidad(ddlEspecialidad.SelectedValue);
                Turno.setMedicoLegajo(ddlMedico.SelectedValue);
                Turno.setDia(fecha);
                Turno.setHorario(Hora);
                Turno.setObservacion("");
                Turno.setAtendido(false);


                int filas = negTurnos.AltaTurno(Turno);

                if (filas > 0)
                {
                    lblTurnos.Text = "Turno agregado con exito";
                }
                else
                {
                    lblTurnos.Text = "Dia u horario invalido" ;
                }

            }
            
            else
            {
                tbDNI.Text = "No existe ese DNI de paciente";
            }


            LimpiarAsignacion();
        }
      

        protected void LimpiarAsignacion()
        {
            tbDNI.Text = "";
            ddlEspecialidad.SelectedIndex = 0;
            ddlHorario.SelectedIndex = 0;
            ddlMedico.SelectedIndex = 0;
            ddlFecha.Text = "";
            ddlHorario.Items.Clear();
            ddlHorario.Items.Insert(0, new ListItem("-- Seleccione Horario --", "0"));


        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            string dni = tbDNI.Text;
            string especialidad = ddlEspecialidad.Items[ddlEspecialidad.SelectedIndex].ToString();
            string legajo = ((Label)GridView1.Rows[e.NewSelectedIndex].FindControl("lb_it_legajo")).Text;


            DaoTurnos dao = new DaoTurnos();
            ENT_turnos objT = new ENT_turnos();
            objT.setPacienteDni(dni);
            objT.setEspecialidad(especialidad);
            objT.setMedicoLegajo(legajo);

            int tam = dao.pedirTurno(objT);
            if (tam > 0)
            {
                LabelError.Text = "Turno Agregado";
            }
            else
            {
                LabelError.Text = "Turno No Agregado";
            }

        }

        
    }
}