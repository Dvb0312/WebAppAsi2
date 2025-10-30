<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebAppAsi2.Views.WebForm1" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Gestión de Familia XML</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
    <style>
        .container { margin-top: 30px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1 class="text-center">Gestión de Familia</h1>

            <div class="form-group">
                <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control-file" Accept=".xml" />
            </div>
            <asp:Button ID="btnLeer" runat="server" Text="Leer XML" CssClass="btn btn-primary mb-3" OnClick="btnLeer_Click" />

            <div class="btn-group mb-3">
                <asp:Button ID="btnOrdenEdad" runat="server" Text="Ordenar por Edad" CssClass="btn btn-secondary" OnClick="btnOrdenEdad_Click" />
                <asp:Button ID="btnOrdenNombre" runat="server" Text="Ordenar por Nombre" CssClass="btn btn-secondary" OnClick="btnOrdenNombre_Click" />
            </div>

            <asp:GridView ID="gvFamilia" runat="server" CssClass="table table-bordered">
                <Columns>
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha de Nacimiento" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="Edad" HeaderText="Edad" />
                    <asp:BoundField DataField="Peso" HeaderText="Peso (kg)" />
                    <asp:BoundField DataField="Altura" HeaderText="Altura (cm)" />
                </Columns>
            </asp:GridView>
        </div>
    </form>

    <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.11.6/dist/umd/popper.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
</body>
</html>
