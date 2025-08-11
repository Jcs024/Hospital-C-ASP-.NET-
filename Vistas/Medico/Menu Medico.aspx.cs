using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Medico
{
    public partial class Menu_Medico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Medico en linea: " + Session["NombreCompleto"].ToString();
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
    }
}