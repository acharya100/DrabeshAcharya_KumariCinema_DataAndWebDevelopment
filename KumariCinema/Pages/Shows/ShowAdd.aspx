<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShowAdd.aspx.cs" Inherits="KumariCinema.Pages.Shows.ShowAdd" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Showtime - KumariCinemas</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body{padding-top:100px;padding-bottom:60px;}
        .fg{display:grid;grid-template-columns:1fr 1fr;gap:1.25rem;}
        .fc{grid-column:1/-1;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar"><div class="nav-container">
            <a href="../../Default.aspx" class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</a>
            <div class="nav-links">
                <a href="ShowList.aspx" style="color:#e50914;">Shows</a>
                <a href="../../Default.aspx">Dashboard</a>
                <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                    <span id="theme-toggle-text">SWITCH MODE</span>
                </div>
            </div>
        </div></nav>
        <div class="page-body"><div class="container"><div class="form-card">
            <h2 class="form-title">Schedule New Showtime</h2>
            <p class="form-sub">Add a new movie screening to the schedule.</p>
            <asp:Label ID="lblMsg" runat="server" Visible="false" />
            <div class="fg">
                <div class="field fc">
                    <label>Movie</label>
                    <asp:DropDownList ID="ddlMovie" runat="server" />
                </div>
                <div class="field">
                    <label>Hall</label>
                    <asp:DropDownList ID="ddlHall" runat="server" />
                </div>
                <div class="field">
                    <label>Pricing Policy</label>
                    <asp:DropDownList ID="ddlPolicy" runat="server" />
                </div>
                <div class="field">
                    <label>Show Date</label>
                    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
                </div>
                <div class="field">
                    <label>Show Time</label>
                    <asp:DropDownList ID="ddlTime" runat="server">
                        <asp:ListItem Text="Morning" /><asp:ListItem Text="Day" />
                        <asp:ListItem Text="Evening" /><asp:ListItem Text="Night" />
                    </asp:DropDownList>
                </div>
                <div class="field fc">
                    <label>Base Price (NPR)</label>
                    <asp:TextBox ID="txtPrice" runat="server" TextMode="Number" placeholder="e.g. 350" />
                </div>
            </div>
            <div class="fa">
                <asp:Button ID="btnSave" runat="server" Text="SAVE SHOWTIME" CssClass="btn-save" OnClick="btnSave_Click" />
                <a href="ShowList.aspx" class="btn-back">Cancel</a>
            </div>
        </div></div></div>
    </form>
</body>
</html>
