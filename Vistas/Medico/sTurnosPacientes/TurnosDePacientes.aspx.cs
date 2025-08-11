using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.medicos
{
    public partial class TurnosDePacientes : System.Web.UI.Page
    {
        public Validaciones objV = new Validaciones();
        public AccesoDatos conex = new AccesoDatos();
        protected void Page_Load(object sender, EventArgs e)
        {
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
            Daomedicos dao = new Daomedicos();
            DataTable dt = dao.getTablaTurnos("1");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        public void cargarDDLLegajoMedico()
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            SqlConnection cn = new SqlConnection(accesoDatos.Getruta());
            cn.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM turnos", cn);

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

            SqlCommand cmd = new SqlCommand("SELECT * FROM turnos", cn);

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

            SqlCommand cmd = new SqlCommand("SELECT * FROM turnos", cn);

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

            SqlCommand cmd = new SqlCommand("SELECT * FROM turnos", cn);

            SqlDataReader dr = cmd.ExecuteReader();
            ddlIdTurno.DataSource = dr;
            ddlIdTurno.DataTextField = "idTurno";
            ddlIdTurno.DataValueField = "idTurno";
            ddlIdTurno.DataBind();
            dr.Close();

            ddlIdTurno.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            Daomedicos dao = new Daomedicos();
            ENT_turnos tur = new ENT_turnos();
            string idTurno = ((Label) GridView1.Rows[e.NewSelectedIndex].FindControl("lb_it_IdTurno")).Text;
            tur.setIdTurno(int.Parse(idTurno));
            int tam = dao.darBajaTurnos(tur);
            if (tam > 0)
            {
                cargarGridView();
            }
        }

        protected void btnFiltros_Click(object sender, EventArgs e)
        {
            string id = "-1",legajo = "-1",especialidad = "-1",DNIpaciente = "-1";

            if(ddlIdTurno.SelectedItem.Text != "--Seleccionar--")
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

            Daomedicos dao = new Daomedicos();
            DataTable dt = dao.getTablaPorIDyLegajoyEspecialidadyPaciente(id,legajo,especialidad,DNIpaciente,"1");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
}