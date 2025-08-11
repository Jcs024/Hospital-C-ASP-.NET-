using Dao;
using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_medicos
{
    public partial class ModificacionMedico : System.Web.UI.Page
    {

        public Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
            if (!IsPostBack)
            {
                ActualizarTabla();
            }
        }

        public void ActualizarTabla()
        {
            NegocioMedico NegMed = new NegocioMedico();
            
            DataTable dt = NegMed.TablaCompleta();
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            ActualizarTabla();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            ActualizarTabla();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int idMedicos = Convert.ToInt32(((TextBox)GridView1.Rows[e.RowIndex].FindControl("lb_it_ed_idMedicos")).Text);
            string legajo = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_legajo")).Text;
            string dni = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_dni")).Text;
            string nombre = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_nombre")).Text;
            string apellido = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_apellido")).Text;
            string sexo = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_sexo")).Text;
            string nacionalidad = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_nacionalidad")).Text;
            string fecha_nacimiento = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_fecha_nacimiento")).Text;
            string direccion = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_direccion")).Text;
            int idLocalidad = Convert.ToInt32(((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_idLocalidad")).Text);
            int idProvincia = Convert.ToInt32(((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_idProvincia")).Text);
            string correo_electronico = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_correo_electronico")).Text;
            string telefono = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_telefono")).Text;
            int idEspecialidad = Convert.ToInt32(((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_idEspecialidad")).Text);
            string dias_atencion = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_dias_atencion")).Text;
            int horario_inicio = Convert.ToInt32(((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_horario_inicio")).Text);
            int horario_fin = Convert.ToInt32(((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_horario_fin")).Text);
            string usuario = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_usuario")).Text;
            string contrasena = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_contrasena")).Text;
            bool estado = ((CheckBox)GridView1.Rows[e.RowIndex].FindControl("cbEstado")).Checked;

            ENT_medicos objM = new ENT_medicos();
            objM.setIdMedicos(idMedicos);
            objM.setLegajo(legajo);
            objM.setDni(dni);
            objM.setNombre(nombre);
            objM.setApellido(apellido);
            objM.setSexo(sexo);
            objM.setNacionalidad(nacionalidad);
            objM.setFecha_nacimiento(fecha_nacimiento);
            objM.setDireccion(direccion);
            objM.setIdLocalidad(idLocalidad);
            objM.setIdProvincia(idProvincia);
            objM.setCorreo_electronico(correo_electronico);
            objM.setTelefono(telefono);
            objM.setIdEspecialidad(idEspecialidad);
            objM.setDias_atencion(dias_atencion);
            objM.setHorario_inicio(horario_inicio);
            objM.setHorario_fin(horario_fin);
            objM.setUsuario(usuario);
            objM.setContrasena(contrasena);
            objM.setEstado(estado);

            NegocioMedico negMed = new NegocioMedico();
            bool tam = negMed.ModificarMedico(objM);
            if (tam)
            {
                GridView1.EditIndex = -1;
                ActualizarTabla();
            }
        }
    }
}