<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieAdd.aspx.cs" Inherits="KumariCinema.Pages.Movies.MovieAdd" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Register Movie - KumariCinemas</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body  { padding-top: 100px; padding-bottom: 60px; }
        .form-grid  { display:grid; grid-template-columns:1fr 1fr; gap:1.25rem; }
        .full-col   { grid-column: 1 / -1; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar">
            <div class="nav-container">
                <a href="../../Default.aspx" class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</a>
                <div class="nav-links">
                    <a href="MovieList.aspx" style="color:#e50914;">Movies</a>
                    <a href="../Users/UserList.aspx">Users</a>
                    <a href="../../Default.aspx">Dashboard</a>
                    <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                        <span id="theme-toggle-text">SWITCH MODE</span>
                    </div>
                </div>
            </div>
        </nav>

        <div class="page-body">
            <div class="container">
                <div class="form-card">
                    <h2 class="form-title">Register New Movie</h2>
                    <p class="form-sub">Add a new movie title to the KumariCinemas library.</p>

                    <asp:Label ID="lblMsg" runat="server" Visible="false" />

                    <div class="form-grid">
                        <div class="field full-col">
                            <label>Movie Title *</label>
                            <asp:TextBox ID="txtTitle" runat="server" placeholder="e.g. The Dark Knight" />
                        </div>
                        <div class="field">
                            <label>Genre *</label>
                            <asp:DropDownList ID="ddlGenre" runat="server">
                                <asp:ListItem Text="-- Select Genre --" Value="" />
                                <asp:ListItem Text="Action" />
                                <asp:ListItem Text="Drama" />
                                <asp:ListItem Text="Comedy" />
                                <asp:ListItem Text="Thriller" />
                                <asp:ListItem Text="Horror" />
                                <asp:ListItem Text="Romance" />
                                <asp:ListItem Text="Sci-Fi" />
                                <asp:ListItem Text="War" />
                                <asp:ListItem Text="Animation" />
                                <asp:ListItem Text="Documentary" />
                            </asp:DropDownList>
                        </div>
                        <div class="field">
                            <label>Duration (minutes) *</label>
                            <asp:TextBox ID="txtDuration" runat="server" TextMode="Number" placeholder="e.g. 120" />
                        </div>
                        <div class="field">
                            <label>Language *</label>
                            <asp:DropDownList ID="ddlLanguage" runat="server">
                                <asp:ListItem Text="-- Select Language --" Value="" />
                                <asp:ListItem Text="Nepali" />
                                <asp:ListItem Text="Hindi" />
                                <asp:ListItem Text="English" />
                                <asp:ListItem Text="Other" />
                            </asp:DropDownList>
                        </div>
                        <div class="field">
                            <label>Release Date *</label>
                            <asp:TextBox ID="txtReleaseDate" runat="server" TextMode="Date" />
                        </div>
                    </div>

                    <div class="form-actions">
                        <asp:Button ID="btnSave" runat="server" Text="SAVE MOVIE" CssClass="btn-submit" OnClick="btnSave_Click" />
                        <a href="MovieList.aspx" class="btn-back">Cancel</a>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
