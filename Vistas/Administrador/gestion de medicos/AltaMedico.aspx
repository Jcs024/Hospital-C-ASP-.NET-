<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AltaMedico.aspx.cs" Inherits="Vistas.Administrador.gestion_de_medicos.AltaMedico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            height: 30px;
        }
        .auto-style3 {
            height: 23px;
        }
        .auto-style4 {
            height: 29px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
            <table class="auto-style1">
                <tr>
                    <td>Ingrese los datos</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>Legajo:<asp:TextBox ID="tbLegajo" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Nombre:<asp:TextBox ID="tbNombre1" runat="server"></asp:TextBox>
                    </td>
                </tr>
                    <tr>
                        <td>Apellido:<asp:TextBox ID="tbApellido" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                <tr>
                    <td>Dni:<asp:TextBox ID="tbDni" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Sexo:<asp:DropDownList ID="ddlSexo" runat="server">
                        <asp:ListItem Value="0">----Seleccionar----</asp:ListItem>
                        <asp:ListItem Value="F">F</asp:ListItem>
                        <asp:ListItem Value="M">M</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>Nacionalidad:<asp:TextBox ID="tbNacionalidad" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Fecha de nacimiento:<asp:TextBox ID="tbNacimiento" runat="server" TextMode="Date"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Direccion:<asp:TextBox ID="tbDireccion" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Localidad:<asp:DropDownList ID="ddlLocalidad" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">Provincia:<asp:DropDownList ID="ddlProvincia" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>Mail:<asp:TextBox ID="tbMail" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Telefono:<asp:TextBox ID="tbTel" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Especialidad:<asp:TextBox ID="tbEspecialidad" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Dias de Atencion:<asp:TextBox ID="tbDiasAtencion" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>Horario de Inicio de Atencion:<asp:TextBox ID="tbHorarioInicioAtencion" runat="server"></asp:TextBox></td>
                </tr>

                <tr>
                   <td>Horario de Fin de Atencion:<asp:TextBox ID="tbHorarioFinAtencion" runat="server"></asp:TextBox></td>
                </tr>
                
                <tr>
                    <td>Usuario:<asp:TextBox ID="tbUsuario" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style4">Contraseña:<asp:TextBox ID="tbContraseña" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style3"></td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Button ID="btnAgregar" runat="server" OnClick="btnAgregar_Click" Text="Agregar" />
                    </td>                  
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Button ID="btnAtras" runat="server" OnClick="btnAtras_Click" Text="Volver" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblError" runat="server" ForeColor="#FF3300"></asp:Label>
                        <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
                    </td>
                </tr>
                    
                
            </table>
        <div>
        </div>
    </form>
    <p>
&nbsp;</p>
</body>
</html>
