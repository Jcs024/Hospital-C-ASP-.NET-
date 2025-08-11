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

namespace Vistas.Administrador.Turnos
{
    public partial class Cancelar_Turno : System.Web.UI.Page
    {
        public Validaciones objV = new Validaciones();
        public string dni;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
            dni = tbDNI.Text;
            if (!IsPostBack)
            {
                actualizarTabla();
                
            }
        }

        public void actualizarTabla()
        {
            DaoMedicos dao = new DaoMedicos();
            DataTable dt = dao.getTablaTurnosporDNI(dni, "1");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }


        protected void btnFiltros_Click(object sender, EventArgs e)
        {


            ENT_pacientes pac = new ENT_pacientes();

            pac.setDni(tbDNI.Text);

            Daopacientes dao = new Daopacientes();
            DataTable dt = dao.getTablaPorDNI(pac);
            GridView1.DataSource = dt;
            GridView1.DataBind();

            //actualizarTabla();
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            Daopacientes dao = new Daopacientes();
            ENT_turnos tur = new ENT_turnos();
            string idTurno = ((Label)GridView1.Rows[e.NewSelectedIndex].FindControl("lb_it_IdTurno")).Text;
            tur.setIdTurno(int.Parse(idTurno));
            int tam = dao.darBajaTurnos(tur);
            if (tam > 0)
            {
                actualizarTabla();
            }
        }

       
    }
}