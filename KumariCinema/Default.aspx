<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KumariCinema.Default"
    EnableViewState="false" %>

    <!DOCTYPE html>
    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>KumariCinemas - Command Center</title>
        <link rel="icon" type="image/png" href="favicon.ico" />
        <link href="Content/Site.css?v=1.1" rel="stylesheet" />
        <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600;700;800&display=swap"
            rel="stylesheet" />
        <script src="Scripts/theme-switch.js?v=1.1"></script>
        <style>
            .card-footer-complex {
                display: flex;
                flex-direction: column;
                gap: 12px;
                padding-top: 1.5rem;
                margin-top: 1rem;
                border-top: 1px solid var(--border);
            }

            .rpt-link {
                color: var(--accent) !important;
                text-decoration: none !important;
                font-size: 0.85rem;
                font-weight: 700;
                text-transform: uppercase;
                letter-spacing: 1px;
                display: flex;
                justify-content: space-between;
                align-items: center;
                transition: all 0.2s;
                padding: 4px 0;
            }

            .rpt-link:hover {
                color: var(--text-main) !important;
                transform: translateX(5px);
            }

            .rpt-card .stat-value {
                color: var(--accent);
            }

            .db-badge {
                display: inline-flex;
                align-items: center;
                gap: 10px;
                background: rgba(0, 0, 0, 0.4);
                border: 1px solid rgba(255, 255, 255, 0.1);
                padding: .6rem 1.4rem;
                border-radius: 50px;
                margin-top: 1.5rem;
            }

            .dot {
                width: 10px;
                height: 10px;
                border-radius: 50%;
                display: inline-block;
            }

            .dot.ok {
                background: #10b981;
                box-shadow: 0 0 8px #10b981;
            }

            .dot.err {
                background: #ef4444;
                box-shadow: 0 0 8px #ef4444;
            }

            .status-ok {
                color: #10b981;
                font-weight: 700;
                font-size: .85rem;
                text-transform: uppercase;
                letter-spacing: 1px;
            }

            .status-err {
                color: #ef4444;
                font-weight: 700;
                font-size: .85rem;
            }

            .card-icon {
                width: 48px;
                height: 48px;
                border-radius: 12px;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 1.1rem;
                font-weight: 800;
                color: #fff;
                margin-right: 1rem;
            }

            .ci-red {
                background: rgba(229, 9, 20, 0.25);
                color: #ff3e3e;
            }

            .ci-blue {
                background: rgba(59, 130, 246, 0.25);
                color: #60a5fa;
            }

            .ci-gold {
                background: rgba(245, 158, 11, 0.25);
                color: #fbbf24;
            }

            .ci-purple {
                background: rgba(139, 92, 246, 0.25);
                color: #a78bfa;
            }

            .ci-green {
                background: rgba(16, 185, 129, 0.25);
                color: #34d399;
            }

            .ci-gray {
                background: rgba(107, 114, 128, 0.25);
                color: #d1d5db;
            }
        </style>
    </head>

    <body>
        <form id="form1" runat="server">
            <nav class="navbar">
                <div class="nav-container">
                    <div class="nav-brand"><span class="brand-accent">KUMARI</span>CINEMAS</div>
                    <div class="nav-links">
                        <a href="Pages/Movies/MovieList.aspx">Movies</a>
                        <a href="Pages/Users/UserList.aspx">Users</a>
                        <a href="Pages/Theaters/TheaterList.aspx">Theaters</a>
                        <a href="Pages/Shows/ShowList.aspx">Shows</a>
                        <a href="Pages/Tickets/TicketList.aspx">Tickets</a>
                        <div class="theme-toggle" onclick="toggleTheme()" title="Switch Theme">
                            <span id="theme-toggle-text">DARK MODE</span>
                        </div>
                    </div>
                </div>
            </nav>

            <div class="hero">
                <div class="hero-content">
                    <span class="hero-tag">Enterprise Portal</span>
                    <h1>KumariCinemas</h1>
                    <p>Centralized management system for Nepal's premier cinema chain.</p>
                </div>
            </div>

            <div class="dashboard-wrap">
                <div class="container">
                    <div class="section-header">
                        <h2>Operational Overview</h2>
                        <div class="header-line"></div>
                    </div>
                    <div class="grid-layout">

                        <a href="Pages/Movies/MovieList.aspx" class="stat-card">
                            <div class="card-inner">
                                <div class="card-head">
                                    <div class="card-icon ci-red">MOV</div>
                                    <span class="card-title">Movies</span>
                                </div>
                                <div class="card-body">
                                    <asp:Label ID="lblMovieCount" runat="server" CssClass="stat-value" Text="0" />
                                    <span class="stat-label">Active Titles</span>
                                </div>
                                <div class="card-footer"><span>VIEW LIBRARY</span><i class="arrow">&#8594;</i></div>
                            </div>
                        </a>

                        <a href="Pages/Users/UserList.aspx" class="stat-card">
                            <div class="card-inner">
                                <div class="card-head">
                                    <div class="card-icon ci-blue">USR</div>
                                    <span class="card-title">Users</span>
                                </div>
                                <div class="card-body">
                                    <asp:Label ID="lblUserCount" runat="server" CssClass="stat-value" Text="0" />
                                    <span class="stat-label">Registered Members</span>
                                </div>
                                <div class="card-footer"><span>MANAGE USERS</span><i class="arrow">&#8594;</i></div>
                            </div>
                        </a>

                        <a href="Pages/Theaters/TheaterList.aspx" class="stat-card">
                            <div class="card-inner">
                                <div class="card-head">
                                    <div class="card-icon ci-gold">THR</div>
                                    <span class="card-title">Theaters</span>
                                </div>
                                <div class="card-body">
                                    <asp:Label ID="lblTheaterCount" runat="server" CssClass="stat-value" Text="0" />
                                    <span class="stat-label">Branch Locations</span>
                                </div>
                                <div class="card-footer"><span>MANAGE BRANCHES</span><i class="arrow">&#8594;</i></div>
                            </div>
                        </a>

                        <a href="Pages/Shows/ShowList.aspx" class="stat-card">
                            <div class="card-inner">
                                <div class="card-head">
                                    <div class="card-icon ci-purple">SHW</div>
                                    <span class="card-title">Schedules</span>
                                </div>
                                <div class="card-body">
                                    <asp:Label ID="lblShowCount" runat="server" CssClass="stat-value" Text="0" />
                                    <span class="stat-label">Daily Showtime Slots</span>
                                </div>
                                <div class="card-footer"><span>MANAGE SCHEDULE</span><i class="arrow">&#8594;</i></div>
                            </div>
                        </a>

                        <a href="Pages/Tickets/TicketList.aspx" class="stat-card">
                            <div class="card-inner">
                                <div class="card-head">
                                    <div class="card-icon ci-green">TKT</div>
                                    <span class="card-title">Tickets</span>
                                </div>
                                <div class="card-body">
                                    <asp:Label ID="lblTicketCount" runat="server" CssClass="stat-value" Text="0" />
                                    <span class="stat-label">Total Transactions</span>
                                </div>
                                <div class="card-footer"><span>TRANSACTION LOGS</span><i class="arrow">&#8594;</i></div>
                            </div>
                        </a>

                        <div class="stat-card rpt-card">
                            <div class="card-inner">
                                <div class="card-head">
                                    <div class="card-icon ci-gray">RPT</div>
                                    <span class="card-title">Analytics Center</span>
                                </div>
                                <div class="card-body">
                                    <span class="stat-value">3</span>
                                    <span class="stat-label">Complex Business Reports</span>
                                </div>
                                <div class="card-footer-complex">
                                    <a href="Pages/Reports/UserTicketsReport.aspx" class="rpt-link"><span>1. User
                                            Tickets Report</span> <i class="arrow">&rarr;</i></a>
                                    <a href="Pages/Reports/TheaterMoviesReport.aspx" class="rpt-link"><span>2. Theater
                                            Schedule</span> <i class="arrow">&rarr;</i></a>
                                    <a href="Pages/Reports/MovieOccupancyReport.aspx" class="rpt-link"><span>3. Top 3
                                            Occupancy</span> <i class="arrow">&rarr;</i></a>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <footer class="main-footer">
                <div class="container">
                    <p>&copy; 2026 KumariCinemas Enterprise Portal. All rights reserved.</p>
                </div>
            </footer>
        </form>
    </body>

    </html>