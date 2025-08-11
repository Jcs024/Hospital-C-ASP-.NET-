using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_medicos
{
    public partial class MenuGestionMedicos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
        }

        protected void btnAtras_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/Menu Admin.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de medicos/ModificacionMedico.aspx");
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de medicos/ListadoMedicos.aspx");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de medicos/AltaMedico.aspx");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de medicos/BajaMedico.aspx");
        }
    }
}