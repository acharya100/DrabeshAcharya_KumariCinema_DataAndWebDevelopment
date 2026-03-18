<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TicketAdd.aspx.cs" Inherits="KumariCinema.Pages.Tickets.TicketAdd" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Issue Ticket - KumariCinemas</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body{padding-top:100px;padding-bottom:60px;}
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
            <h2 class="form-title">Issue New Ticket</h2>
            <p class="form-sub">Book a seat for a scheduled showtime.</p>
            <asp:Label ID="lblMsg" runat="server" Visible="false" />
            <div class="field"><label>Showtime (Movie / Hall / Date)</label><asp:DropDownList ID="ddlShow" runat="server" /></div>
            <div class="field"><label>Seat</label><asp:DropDownList ID="ddlSeat" runat="server" /></div>
            <div class="field"><label>Final Price (NPR)</label><asp:TextBox ID="txtPrice" runat="server" TextMode="Number" placeholder="350" /></div>
            <div class="field"><label>Issue Date</label><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></div>
            <div class="fa">
                <asp:Button ID="btnSave" runat="server" Text="ISSUE TICKET" CssClass="btn-save" OnClick="btnSave_Click" />
                <a href="TicketList.aspx" class="btn-back">Cancel</a>
            </div>
        </div></div></div>
    </form>
</body>
</html>
