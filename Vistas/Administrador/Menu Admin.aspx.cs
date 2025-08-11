using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Collections.Specialized.BitVector32;
using Vistas.Administrador.gestion_de_medicos;

namespace Vistas.Administrador
{
    public partial class Menu_Admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
        }

        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            if (Request.Cookies != null)
            {
                HttpCookie ck = new HttpCookie("Usuario");

                ck.Expires = DateTime.Now.AddHours(-1);
                Response.Cookies.Add(ck);
            }

            Response.Redirect("~/Inicio.aspx");
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/Estadisticas/Estadisticas.aspx");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de Pacientes/MenuGestionPacientes.aspx");
        }
        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/Turnos/MenuTurno.aspx");
        }
       
        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de medicos/MenuGestionMedicos.aspx");
        }

    }
}
