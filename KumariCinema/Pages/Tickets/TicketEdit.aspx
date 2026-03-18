<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TicketEdit.aspx.cs" Inherits="KumariCinema.Pages.Tickets.TicketEdit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Edit Ticket - KumariCinemas</title>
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
                <a href="TicketList.aspx" style="color:#e50914;">Tickets</a>
                <a href="../../Default.aspx">Dashboard</a>
                <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                    <span id="theme-toggle-text">SWITCH MODE</span>
                </div>
            </div>
        </div></nav>
        <div class="page-body"><div class="container"><div class="form-card">
            <h2 class="form-title">Edit Ticket</h2>
            <p class="form-sub">Update ticket details.</p>
            <asp:Label ID="lblMsg" runat="server" Visible="false" />
            <div class="field"><label>Showtime</label><asp:DropDownList ID="ddlShow" runat="server" /></div>
            <div class="field"><label>Seat</label><asp:DropDownList ID="ddlSeat" runat="server" /></div>
            <div class="field"><label>Final Price (NPR)</label><asp:TextBox ID="txtPrice" runat="server" TextMode="Number" /></div>
            <div class="field"><label>Issue Date</label><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></div>
            <div class="fa">
                <asp:Button ID="btnSave" runat="server" Text="SAVE CHANGES" CssClass="btn-save" OnClick="btnSave_Click" />
                <a href="TicketList.aspx" class="btn-back">Cancel</a>
            </div>
        </div></div></div>
    </form>
</body>
</html>
