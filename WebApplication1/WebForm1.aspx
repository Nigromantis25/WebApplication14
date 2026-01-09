<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Sistema de Registro de Citas</title>
    <style type="text/css">
        .container {
            width: 800px;
            margin: 20px auto;
            font-family: Arial, sans-serif;
        }
        .calendar-section {
            float: left;
            width: 300px;
            margin-right: 20px;
        }
        .details-section {
            float: left;
            width: 450px;
        }
        .clear {
            clear: both;
        }
        .validation-summary {
            background-color: #ffebee;
            border: 1px solid #f44336;
            color: #c62828;
            padding: 10px;
            margin-bottom: 20px;
            border-radius: 4px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Sistema de Registro de Citas</h1>
            
            <!-- ValidationSummary para mostrar errores -->
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" 
                DisplayMode="BulletList" 
                HeaderText="Por favor corrija los siguientes errores:" 
                CssClass="validation-summary"
                ShowSummary="true" />
            
            <div class="calendar-section">
                <h3>Seleccione la fecha de su cita:</h3>
                <asp:Calendar ID="Calendar1" runat="server" 
                    OnSelectionChanged="Calendar1_SelectionChanged"
                    BackColor="White" 
                    BorderColor="#999999" 
                    CellPadding="4" 
                    DayNameFormat="Shortest" 
                    Font-Names="Verdana" 
                    Font-Size="8pt" 
                    ForeColor="Black" 
                    Height="180px" 
                    Width="200px">
                    <DayHeaderStyle BackColor="#CCCCCC" Font-Bold="True" Font-Size="7pt" />
                    <NextPrevStyle VerticalAlign="Bottom" />
                    <OtherMonthDayStyle ForeColor="#808080" />
                    <SelectedDayStyle BackColor="#666666" Font-Bold="True" ForeColor="White" />
                    <SelectorStyle BackColor="#CCCCCC" />
                    <TitleStyle BackColor="#999999" BorderColor="Black" Font-Bold="True" />
                    <TodayDayStyle BackColor="#CCCCCC" ForeColor="Black" />
                    <WeekendDayStyle BackColor="#FFFFCC" />
                </asp:Calendar>
                
                <p><strong>Fecha seleccionada:</strong></p>
                <asp:Label ID="lblFechaSeleccionada" runat="server" 
                    Text="Ninguna fecha seleccionada" 
                    Font-Bold="true" 
                    ForeColor="Blue"></asp:Label>
            </div>
            
            <div class="details-section">
                <h3>Datos de la cita:</h3>
                
                <!-- DetailsView para capturar los datos -->
                <asp:DetailsView ID="DetailsView1" runat="server" 
                    Height="50px" 
                    Width="400px" 
                    AutoGenerateRows="False" 
                    DefaultMode="Insert"
                    OnItemInserting="DetailsView1_ItemInserting"
                    BackColor="White" 
                    BorderColor="#CCCCCC" 
                    BorderStyle="None" 
                    BorderWidth="1px" 
                    CellPadding="4" 
                    ForeColor="Black" 
                    GridLines="Horizontal">
                    
                    <Fields>
                        <asp:TemplateField HeaderText="Nombre completo:">
                            <InsertItemTemplate>
                                <asp:TextBox ID="txtNombre" runat="server" Width="250px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" 
                                    ControlToValidate="txtNombre"
                                    ErrorMessage="El nombre es obligatorio"
                                    Display="Dynamic"
                                    ForeColor="Red"
                                    Text="*">
                                </asp:RequiredFieldValidator>
                            </InsertItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Motivo de la cita:">
                            <InsertItemTemplate>
                                <asp:TextBox ID="txtMotivo" runat="server" 
                                    TextMode="MultiLine" 
                                    Rows="3" 
                                    Width="250px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvMotivo" runat="server" 
                                    ControlToValidate="txtMotivo"
                                    ErrorMessage="El motivo de la cita es obligatorio"
                                    Display="Dynamic"
                                    ForeColor="Red"
                                    Text="*">
                                </asp:RequiredFieldValidator>
                            </InsertItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Teléfono:">
                            <InsertItemTemplate>
                                <asp:TextBox ID="txtTelefono" runat="server" Width="250px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revTelefono" runat="server"
                                    ControlToValidate="txtTelefono"
                                    ValidationExpression="^\d{8,15}$"
                                    ErrorMessage="El teléfono debe contener entre 8 y 15 dígitos"
                                    Display="Dynamic"
                                    ForeColor="Red"
                                    Text="*">
                                </asp:RegularExpressionValidator>
                            </InsertItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Fecha de la cita:">
                            <InsertItemTemplate>
                                <asp:Label ID="lblFechaCita" runat="server" 
                                    Text="Seleccione una fecha en el calendario" 
                                    ForeColor="Gray"></asp:Label>
                            </InsertItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:CommandField ShowInsertButton="True" InsertText="Registrar Cita" />
                    </Fields>
                    
                    <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                    <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                    <RowStyle BackColor="#F7F7DE" />
                </asp:DetailsView>
            </div>
            
            <div class="clear"></div>
            
            <!-- Panel para mostrar citas registradas -->
            <div style="margin-top: 30px;">
                <h3>Citas Registradas:</h3>
                <asp:Label ID="lblCitasRegistradas" runat="server" 
                    Text="No hay citas registradas aún." 
                    ForeColor="Gray"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
