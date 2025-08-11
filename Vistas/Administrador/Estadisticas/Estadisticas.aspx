<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Estadisticas.aspx.cs" Inherits="Vistas.Administrador.Estadisticas.Estadisticas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Inicio.aspx">Volver a <strong>Inicio</strong></asp:HyperLink>
            <br />
            <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/Administrador/Menu Admin.aspx">Volver a <strong>Administradores</strong></asp:HyperLink>
            <br />
            <br />
            Pacientes<br />
            ◘mostrar los Pacientes Nacidos Entre
            <asp:TextBox ID="tbPacienteEdadEntre" runat="server" TextMode="Date"></asp:TextBox>
            &nbsp;hasta
            <asp:TextBox ID="tbPacienteEdadHasta" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <asp:Button ID="btnAceptar1" runat="server" OnClick="btnAceptar1_Click" Text="Aceptar" />
            <br />
            <br />
            ◘ el porcentaje de pacientes Atendidos sus turnos : <strong>
            <asp:Label ID="Label1" runat="server" Text="X"></asp:Label>
            </strong>
            <br />
            <asp:Button ID="btnAceptar3" runat="server" OnClick="btnAceptar3_Click" Text="Aceptar" />
            <br />
            ◘ el porcentaje de pacientes NO Atendidos sus turnos : <strong>
            <asp:Label ID="Label2" runat="server" Text="X"></asp:Label>
            </strong>
            <br />
            <asp:Button ID="btnAceptar4" runat="server" OnClick="btnAceptar4_Click" Text="Aceptar" />
            <br />
            <br />
            Medicos<br />
            ◘mostrar los Medicos Nacidos Entre
            <asp:TextBox ID="tbMedicosEdadEntre" runat="server" TextMode="Date"></asp:TextBox>
            &nbsp;hasta
            <asp:TextBox ID="tbMedicosEdadHasta" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <asp:Button ID="btnAceptar5" runat="server" OnClick="btnAceptar5_Click" style="height: 29px" Text="Aceptar" />
            <br />
            ◘mostrar porcentaje TOTAL trabajado Desde esta Fecha
            <asp:TextBox ID="tbFechaTrabajadaEntre" runat="server" TextMode="Date"></asp:TextBox>
            &nbsp;Hasta esta Fecha
            <asp:TextBox ID="tbFechaTrabajadaHasta" runat="server" TextMode="Date"></asp:TextBox>
            &nbsp;: <strong>
            <asp:Label ID="Label3" runat="server" Text="X"></asp:Label>
            </strong>
            <br />
            <asp:Button ID="btnAceptar6" runat="server" OnClick="btnAceptar6_Click" Text="Aceptar" />
            <br />
            ◘mostrar porcentaje TOTAL trabajado Desde este año
            <asp:TextBox ID="tbAñoTrabajadaEntre" runat="server" TextMode="Number"></asp:TextBox>
            &nbsp;Hasta este año
            <asp:TextBox ID="tbAñoTrabajadaHasta" runat="server" TextMode="Number"></asp:TextBox>
            &nbsp;: <strong>
            <asp:Label ID="Label4" runat="server" Text="X"></asp:Label>
            &nbsp;</strong><br />
            <asp:Button ID="btnAceptar8" runat="server" OnClick="btnAceptar8_Click" Text="Aceptar" />
            <br />
            <br />
            <br />
            <br />
            Limpiar Registros<br />
            <asp:Button ID="btnAceptar7" runat="server" OnClick="btnAceptar7_Click" Text="Aceptar" />
            <br />
            <br />
            <asp:GridView ID="GridView1" runat="server">
            </asp:GridView>
            <br />
            <br />
            <br />
            <br />
            <asp:Label ID="LabelError" runat="server" CssClass="auto-style3" style="color: #FF0000"></asp:Label>
            <br />
            <br />
            <br />
            <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            <br />
            <br />
            <br />
            <br />
        </div>
    </form>
</body>
</html>
