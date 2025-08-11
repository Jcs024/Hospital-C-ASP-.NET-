<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DarAltaLogica_Medicamento.aspx.cs" Inherits="Vistas.Medico.Medicamentos.DarAltaLogica_Medicamento" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/Inicio.aspx">Volver a <strong>Inicio</strong></asp:HyperLink>
            <br />
            <asp:HyperLink ID="HyperLink10" runat="server" NavigateUrl="~/Medicos/medicos.aspx">Volver a <strong>Medicos</strong></asp:HyperLink>
            <br />
            <asp:HyperLink ID="HyperLink4" runat="server" NavigateUrl="~/Medicos/Medicamentos/Medicamentos.aspx">Volver a <strong>Medicamentos</strong></asp:HyperLink>
            <br />
            <br />
            ingrese nombre de medicamento:
            <asp:TextBox ID="tbNombreMedicamento" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnAceptar" runat="server" OnClick="btnAceptar_Click" Text="Aceptar" />
            <br />
            <br />
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" AutoGenerateSelectButton="True" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical" OnSelectedIndexChanging="GridView1_SelectedIndexChanging">
                <AlternatingRowStyle BackColor="#DCDCDC" />
                <Columns>
                    <asp:TemplateField HeaderText="idMedicamento">
                        <EditItemTemplate>
                            <asp:Label ID="lb_it_ed_IdMedicamento" runat="server" Text='<%# Bind("idMedicamento") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_IdMedicamento" runat="server" Text='<%# Bind("idMedicamento") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Nombre">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_Nombre" runat="server" Text='<%# Bind("nombre") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_Nombre" runat="server" Text='<%# Bind("nombre") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Precio">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_Precio" runat="server" Text='<%# Bind("precio") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_Precio" runat="server" Text='<%# Bind("precio") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Stock">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_Stock" runat="server" Text='<%# Bind("stock") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_Stock" runat="server" Text='<%# Bind("stock") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                <SortedAscendingHeaderStyle BackColor="#0000A9" />
                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                <SortedDescendingHeaderStyle BackColor="#000065" />
            </asp:GridView>
            <br />
            .<asp:Label ID="LabelError" runat="server" CssClass="auto-style3"></asp:Label>
            <br />
            <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            <br />
        </div>
    </form>
</body>
</html>
