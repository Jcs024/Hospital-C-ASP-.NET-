<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Medicamentos.aspx.cs" Inherits="Vistas.Medico.Medicamentos.Medicamentos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:HyperLink ID="HyperLink10" runat="server" NavigateUrl="~/Medico/Menu Medico.aspx">Volver a <strong>Menu Medico</strong></asp:HyperLink>
            <br />
            <br />
            ◘ <asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="~/Medico/Medicamentos/TodosMisMedicamento.aspx">TodosMisMedicamento</asp:HyperLink>
            &nbsp;<br />
            ◘
            <asp:HyperLink ID="HyperLink11" runat="server" NavigateUrl="~/Medico/Medicamentos/Modificar_Medicamento.aspx">Modificar Medicamento</asp:HyperLink>
            <br />
            ◘
            <asp:HyperLink ID="HyperLink12" runat="server" NavigateUrl="~/Medico/Medicamentos/DarBajaLogica_Medicamento.aspx">Dar Baja Logica Medicamento</asp:HyperLink>
            <br />
            ◘
            <asp:HyperLink ID="HyperLink14" runat="server" NavigateUrl="~/Medico/Medicamentos/DarAltaLogica_Medicamento.aspx">Dar Alta Logica Medicamento</asp:HyperLink>
            <br />
            ◘
            <asp:HyperLink ID="HyperLink15" runat="server" NavigateUrl="~/Medico/Medicamentos/Registrar_Medicamento.aspx">Registrar Medicamento</asp:HyperLink>
            <br />
            ◘
            <asp:HyperLink ID="HyperLink18" runat="server" NavigateUrl="~/Medico/Medicamentos/DepositarMasMedicamentos.aspx">Depositar Mas Medicamentos</asp:HyperLink>
            <br />
            <br />
            <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            <br />
        </div>
    </form>
</body>
</html>
