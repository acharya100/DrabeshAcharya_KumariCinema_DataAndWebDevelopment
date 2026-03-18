<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TheaterAdd.aspx.cs" Inherits="KumariCinema.Pages.Theaters.TheaterAdd" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Theater - KumariCinemas</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body{padding-top:100px;padding-bottom:60px;}
        .form-card{max-width:600px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar"><div class="nav-container">
            <a href="../../Default.aspx" class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</a>
            <div class="nav-links">
                <a href="TheaterList.aspx" style="color:#e50914;">Theaters</a>
                <a href="../../Default.aspx">Dashboard</a>
                <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                    <span id="theme-toggle-text">SWITCH MODE</span>
                </div>
            </div>
        </div></nav>
        <div class="page-body"><div class="container"><div class="form-card">
            <h2 class="form-title">Add Theater</h2>
            <p class="form-sub">Add a new branch to THEATRE_3 table.</p>
            <asp:Label ID="lblMsg" runat="server" Visible="false" />
            <div class="field"><label>Theater Name *</label><asp:TextBox ID="txtName" runat="server" placeholder="KumariCinemas" /></div>
            <div class="field"><label>City *</label><asp:TextBox ID="txtCity" runat="server" placeholder="Kathmandu" /></div>
            <div class="fa">
                <asp:Button ID="btnSave" runat="server" Text="SAVE THEATER" CssClass="btn-save" OnClick="btnSave_Click" />
                <a href="TheaterList.aspx" class="btn-back">Cancel</a>
            </div>
        </div></div></div>
    </form>
</body>
</html>
