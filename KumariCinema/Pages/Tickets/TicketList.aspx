<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TicketList.aspx.cs" Inherits="KumariCinema.Pages.Tickets.TicketList" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" /><title>KumariCinemas - Ticket Sales</title>
    <link rel="icon" type="image/png" href="../../favicon.ico" />
    <link href="../../Content/Site.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700&display=swap" rel="stylesheet" />
    <script src="../../Scripts/theme-switch.js"></script>
    <style>
        .page-body{padding-top:100px;padding-bottom:60px;}
        .page-header h2{font-size:2rem;color:var(--text-main);margin-bottom:4px;}
        .page-header p{color:var(--text-dim);}
        .hl{width:50px;height:4px;background:#e50914;margin:10px 0 1.5rem;}
        .action-bar{margin-bottom:1.5rem;}
        .btn-add{background:#e50914;color:#fff;padding:.75rem 1.75rem;border-radius:8px;font-weight:700;text-decoration:none;font-size:.9rem;}
        .dtw{background:var(--bg-card);border:1px solid var(--border);border-radius:14px;overflow-x:auto;}
        table.at{width:100%;border-collapse:collapse;}
        table.at th{background:var(--bg-surface);color:var(--text-dim);font-size:.8rem;text-transform:uppercase;padding:1rem 1.25rem;text-align:left;}
        table.at td{padding:.85rem 1.25rem;border-top:1px solid var(--border);color:var(--text-main);}
        table.at tr:hover td{background:var(--accent-glow);}
        .btn-edit{color:#60a5fa;background:rgba(59,130,246,.15);border:none;padding:.35rem .8rem;border-radius:6px;cursor:pointer;font-size:.8rem;font-weight:600;text-decoration:none;}
        .btn-del{color:#f87171;background:rgba(239,68,68,.15);border:none;padding:.35rem .8rem;border-radius:6px;cursor:pointer;font-size:.8rem;font-weight:600;margin-left:.4rem;}
        .msg-ok{color:#10b981;margin-top:.75rem;} .err-msg{color:#ef4444;margin-top:.75rem;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar"><div class="nav-container">
            <a href="../../Default.aspx" class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</a>
            <div class="nav-links">
                <a href="../Movies/MovieList.aspx">Movies</a>
                <a href="../Users/UserList.aspx">Users</a>
                <a href="../Shows/ShowList.aspx">Shows</a>
                <a href="TicketList.aspx" style="color:#e50914;">Tickets</a>
                <a href="../../Default.aspx">Dashboard</a>
                <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                    <span id="theme-toggle-text">SWITCH MODE</span>
                </div>
            </div>
        </div></nav>

        <div class="page-body"><div class="container">
            <div class="page-header">
                <h2>Ticket Transactions</h2>
                <p>Logs of every ticket issued to customers.</p>
                <div class="hl"></div>
            </div>
            <div class="action-bar">
                <a href="TicketAdd.aspx" class="btn-add">+ Issue New Ticket</a>
            </div>
            <div class="dtw">
                <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False"
                    CssClass="at" GridLines="None" DataKeyNames="TICKET_ID" OnRowCommand="gvTickets_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="TICKET_ID"   HeaderText="ID" />
                        <asp:BoundField DataField="MOVIE"       HeaderText="Movie" />
                        <asp:BoundField DataField="SEAT_NUMBER" HeaderText="Seat" />
                        <asp:BoundField DataField="SEAT_TYPE"   HeaderText="Type" />
                        <asp:BoundField DataField="PRICE_NPR"   HeaderText="Price (NPR)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ISSUE_DATE"  HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <a href='TicketEdit.aspx?id=<%# Eval("TICKET_ID") %>' class="btn-edit">Edit</a>
                                <asp:LinkButton runat="server" CommandName="DeleteTicket"
                                    CommandArgument='<%# Eval("TICKET_ID") %>' CssClass="btn-del"
                                    OnClientClick="return confirm('Cancel this ticket?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <asp:Label ID="lblMsg" runat="server" Visible="false" />
        </div></div>
    </form>
</body>
</html>
