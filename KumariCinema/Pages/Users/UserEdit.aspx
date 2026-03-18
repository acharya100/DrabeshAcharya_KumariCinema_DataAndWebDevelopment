<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserEdit.aspx.cs" Inherits="KumariCinema.Pages.Users.UserEdit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Edit User - KumariCinemas</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body{padding-top:100px;padding-bottom:60px;}
        .form-card{max-width:700px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar"><div class="nav-container">
            <a href="../../Default.aspx" class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</a>
            <div class="nav-links">
                <a href="UserList.aspx" style="color:#e50914;">Users</a>
                <a href="../../Default.aspx">Dashboard</a>
                <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                    <span id="theme-toggle-text">SWITCH MODE</span>
                </div>
            </div>
        </div></nav>
        <div class="page-body"><div class="container"><div class="form-card">
            <h2 class="form-title">Edit User</h2>
            <p class="form-sub">Update member details in USER_3 table.</p>
            <asp:Label ID="lblMsg" runat="server" Visible="false" />
            <div class="field"><label>Full Name *</label><asp:TextBox ID="txtName" runat="server" /></div>
            <div class="field"><label>Email *</label><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" /></div>
            <div class="field"><label>Phone *</label><asp:TextBox ID="txtPhone" runat="server" /></div>
            <div class="field"><label>Address *</label><asp:TextBox ID="txtAddress" runat="server" /></div>
            <div class="fa">
                <asp:Button ID="btnSave" runat="server" Text="SAVE CHANGES" CssClass="btn-save" OnClick="btnSave_Click" />
                <a href="UserList.aspx" class="btn-back">Cancel</a>
            </div>
        </div></div></div>
    </form>
</body>
</html>
