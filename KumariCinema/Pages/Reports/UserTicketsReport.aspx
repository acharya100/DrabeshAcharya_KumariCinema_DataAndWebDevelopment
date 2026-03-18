<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserTicketsReport.aspx.cs" Inherits="KumariCinema.Pages.Reports.UserTicketsReport" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>KumariCinemas - User Tickets Report</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body { padding-top: 100px; padding-bottom: 60px; }
        .hl { width:50px; height:4px; background:#e50914; margin-top:10px; margin-bottom:1.5rem; }
        .filter-card { background:var(--bg-card); border:1px solid var(--border); border-radius:14px;
                       padding:1.5rem; margin-bottom:1.5rem; display:flex; gap:1rem; align-items:flex-end; flex-wrap:wrap; }
        .filter-field { display:flex; flex-direction:column; gap:6px; }
        .filter-field label { font-size:.8rem; font-weight:600; text-transform:uppercase;
                               letter-spacing:.05em; color:var(--text-dim); }
        .filter-field select { background:var(--bg-surface); border:1px solid var(--border);
                                border-radius:10px; padding:.75rem 1rem; color:var(--text-main); 
                                font-family:inherit; min-width:240px; appearance: none;
                                background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='%239ca3af' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3E%3Cpolyline points='6 9 12 15 18 9'%3E%3C/polyline%3E%3C/svg%3E");
                                background-repeat: no-repeat; background-position: right 0.75rem center; background-size: 1.2rem; }
        .btn-filter { background:var(--accent); color:#fff; padding:.75rem 1.75rem; border:none;
                       border-radius:10px; font-weight:700; cursor:pointer; transition: transform 0.2s; }
        .btn-filter:hover { transform: scale(1.05); background: #ff0b17; }
        .dtw { background:var(--bg-card); border:1px solid var(--border); border-radius:14px; overflow-x:auto; }
        table.at { width:100%; border-collapse:collapse; }
        table.at th { background:var(--bg-surface); color:var(--text-dim); font-size:.8rem; text-transform:uppercase;
                       padding:1rem 1.25rem; text-align:left; }
        table.at td { padding:.9rem 1.25rem; border-top:1px solid var(--border); color:var(--text-main); }
        table.at tr:hover td { background:var(--accent-glow); }
        .tag { display:inline-block; background:rgba(229,9,20,0.15); color:#ff6b6b;
               padding:.2rem .7rem; border-radius:20px; font-size:.75rem; font-weight:700; }
        .info-msg { color:#9ca3af; margin-top:1rem; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar">
            <div class="nav-container">
                <a href="../../Default.aspx" class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</a>
                <div class="nav-links">
                    <a href="../Movies/MovieList.aspx">Movies</a>
                    <a href="../Users/UserList.aspx">Users</a>
                    <a href="../Shows/ShowList.aspx">Shows</a>
                    <a href="../Tickets/TicketList.aspx">Tickets</a>
                    <a href="../../Default.aspx">Dashboard</a>
                    <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                        <span id="theme-toggle-text">SWITCH MODE</span>
                    </div>
                </div>
            </div>
        </nav>

        <div class="page-body">
            <div class="container">
                <span class="tag">ANALYTICS</span>
                <h2 style="font-size:2rem;color:var(--text-main);margin:.5rem 0 .3rem;">User Tickets Report</h2>
                <p style="color:var(--text-dim);">Select a customer to view their recent booking history.</p>
                <div class="hl"></div>

                <div class="filter-card">
                    <div class="filter-field">
                        <label>Select Customer</label>
                        <asp:DropDownList ID="ddlUser" runat="server" />
                    </div>
                    <asp:Button ID="btnFilter" runat="server" Text="Generate Report" CssClass="btn-filter" OnClick="btnFilter_Click" />
                </div>

                <div class="dtw">
                    <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="False"
                        CssClass="at" GridLines="None" EnableViewState="false">
                        <Columns>
                            <asp:BoundField DataField="USER_ID"      HeaderText="User ID" />
                            <asp:BoundField DataField="USER_NAME"    HeaderText="Customer" />
                            <asp:BoundField DataField="EMAIL"        HeaderText="Email" />
                            <asp:BoundField DataField="PHONE"        HeaderText="Phone" />
                            <asp:BoundField DataField="ADDRESS"      HeaderText="Address" />
                            <asp:BoundField DataField="TICKET_ID"    HeaderText="Ticket" />
                            <asp:BoundField DataField="Movie_Title"  HeaderText="Movie" />
                            <asp:BoundField DataField="SHOW_DATE"    HeaderText="Show Date" DataFormatString="{0:dd-MMM-yyyy}" />
                            <asp:BoundField DataField="SHOW_TIME"    HeaderText="Time" />
                            <asp:BoundField DataField="Theatre_Name" HeaderText="Theater" />
                            <asp:BoundField DataField="City"         HeaderText="City" />
                            <asp:BoundField DataField="Hall_Number"  HeaderText="Hall" />
                            <asp:BoundField DataField="SEAT_NUMBER"  HeaderText="Seat" />
                            <asp:BoundField DataField="SEAT_TYPE"    HeaderText="Type" />
                            <asp:BoundField DataField="FINAL_PRICE"  HeaderText="Price" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ISSUE_DATE"   HeaderText="Issued" DataFormatString="{0:dd-MMM-yyyy}" />
                        </Columns>
                    </asp:GridView>
                </div>
                <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="info-msg" />
            </div>
        </div>
    </form>
</body>
</html>
