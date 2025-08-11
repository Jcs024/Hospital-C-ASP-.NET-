using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.Turnos
{
    public partial class Modificar_Turno : System.Web.UI.Page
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

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            actualizarTabla();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            actualizarTabla();
        }

        public void actualizarTabla()
        {
            DaoMedicos dao = new DaoMedicos();
            DataTable dt = dao.getTablaTurnosporDNI(dni, "1");
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            actualizarTabla();
        }
        /*
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string idTurno = ((Label)GridView1.Rows[e.RowIndex].FindControl("lb_it_ed_IdTurno")).Text;
            string dia = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_Dia")).Text;
            string horario = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_Horario")).Text;


            Daopacientes dao = new Daopacientes();  //Daomedicos no esta bien debo crearlo en ""DaoPacientes""
            ENT_turnos objT = new ENT_turnos();

            objT.setIdTurno(int.Parse(idTurno));
            objT.setDia(dia);
            objT.setHorario(horario);

            int tam = dao.modificarTurno(objT);
            if (tam > 0)
            {
                actualizarTabla();
            }


            GridView1.EditIndex = -1;
            actualizarTabla();
        }
        */

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}