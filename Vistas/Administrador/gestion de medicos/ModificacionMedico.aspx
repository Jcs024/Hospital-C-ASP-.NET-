<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ModificacionMedico.aspx.cs" Inherits="Vistas.Administrador.gestion_de_medicos.ModificacionMedico" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

        .auto-style1 {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
        <div>
            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Administrador/gestion de medicos/MenuGestionMedicos.aspx">Volver a <strong>Gestion Medicos</strong></asp:HyperLink>
            <br />
            <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/Administrador/Menu Admin.aspx">Volver a <strong>Administradores</strong></asp:HyperLink>
            <br />
            <br />
            <div class="auto-style1">
            <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical" AutoGenerateColumns="False" AutoGenerateEditButton="True" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
                <AlternatingRowStyle BackColor="#DCDCDC" />
                <Columns>
                    <%-----%>
                    <%-----%>
                    <%-----%>
                    <%-----%>
                    <%-----%>
                    <%-----%>
                    <%-----%>
                    <%-----%>
                    <%-----%>

                    <asp:TemplateField HeaderText="DNI">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_DNI" runat="server" Text='<%# Bind("dni") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_dni" runat="server" Text='<%# Bind("dni") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="idMedicos">
                        <EditItemTemplate>
                            <asp:TextBox ID="lb_it_ed_idMedicos" runat="server" Text='<%# Bind("idMedicos") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_idMedicos" runat="server" Text='<%# Bind("idMedicos") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="legajo">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_legajo" runat="server" Text='<%# Bind("legajo") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_legajo" runat="server" Text='<%# Bind("legajo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Nombre">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_nombre" runat="server" Text='<%# Bind("nombre") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_nombre" runat="server" Text='<%# Bind("nombre") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Apellido">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_apellido" runat="server" Text='<%# Bind("apellido") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_apellido" runat="server" Text='<%# Bind("apellido") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sexo">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_sexo" runat="server" Text='<%# Bind("sexo") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_sexo" runat="server" Text='<%# Bind("sexo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Nacionalidad">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_nacionalidad" runat="server" Text='<%# Bind("nacionalidad") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_nacionalidad" runat="server" Text='<%# Bind("nacionalidad") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Fecha Nacimiento">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_fecha_nacimiento" runat="server" Text='<%# Bind("fecha_nacimiento") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_fecha_nacimiento" runat="server" Text='<%# Bind("fecha_nacimiento") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Direccion">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_direccion" runat="server" Text='<%# Bind("direccion") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_direccion" runat="server" Text='<%# Bind("direccion") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="idLocalidad">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_idLocalidad" runat="server" Text='<%# Bind("idLocalidad") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_idLocalidad" runat="server" Text='<%# Bind("idLocalidad") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="idProvincia">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_idProvincia" runat="server" Text='<%# Bind("idProvincia") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_idProvincia" runat="server" Text='<%# Bind("idProvincia") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="correo_electronico">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_correo_electronico" runat="server" Text='<%# Bind("correo_electronico") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_correo_electronico" runat="server" Text='<%# Bind("correo_electronico") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="telefono">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_telefono" runat="server" Text='<%# Bind("telefono") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_telefono" runat="server" Text='<%# Bind("telefono") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="usuario">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_usuario" runat="server" Text='<%# Bind("usuario") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_usuario" runat="server" Text='<%# Bind("usuario") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="contrasena">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_contrasena" runat="server" Text='<%# Bind("contrasena") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_contrasena" runat="server" Text='<%# Bind("contrasena") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="idEspecialidad">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_idEspecialidad" runat="server" Text='<%# Bind("idEspecialidad") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_idEspecialidad" runat="server" Text='<%# Bind("idEspecialidad") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="dias_atencion">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_dias_atencion" runat="server" Text='<%# Bind("dias_atencion") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_dias_atencion" runat="server" Text='<%# Bind("dias_atencion") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Horario_Inicio">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_horario_inicio" runat="server" Text='<%# Bind("horario_inicio") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_Horario_Inicio" runat="server" Text='<%# Bind("horario_inicio") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Horario_Fin">
                        <EditItemTemplate>
                            <asp:TextBox ID="tb_it_ed_horario_fin" runat="server" Text='<%# Bind("horario_fin") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_Horario_fin" runat="server" Text='<%# Bind("horario_fin") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Estado">
                        <EditItemTemplate>
                            <asp:CheckBox ID="cbEstado" runat="server" Checked='<%# Bind("Estado") %>' />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lb_it_Estado" runat="server" Text='<%# Bind("Estado") %>'></asp:Label>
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
            </div>
            <br />
            <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            <br />
        </div>
    </form>
</body>
</html>
