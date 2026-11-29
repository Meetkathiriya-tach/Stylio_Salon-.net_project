<%@ Page Title="Stylio | Admin Reviews" Language="C#" AutoEventWireup="true" CodeBehind="AdminReviews.aspx.cs" Inherits="Stylio_Salon.AdminReviews" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Stylio - Reviews</title>
    <link rel="stylesheet" type="text/css" href="../Styles/Admin.css" />
</head>
<body>
    <form id="frmAdminReviews" runat="server">
        <asp:Panel ID="pnlDashboardWrapper" runat="server" CssClass="admin-dashboard-container">
            
            <%-- Left Sidebar --%>
            <asp:Panel ID="pnlSidebar" runat="server" CssClass="admin-sidebar">
                
                <asp:Panel ID="pnlSidebarLogoBox" runat="server" CssClass="admin-sidebar-logo-box">
                    <asp:Image ID="imgSidebarLogo" runat="server" ImageUrl="~/Images/admin_logo.png" AlternateText="Stylio Admin Panel" CssClass="admin-logo-img" />
                </asp:Panel>

                <asp:Panel ID="pnlSidebarNav" runat="server" CssClass="admin-sidebar-nav">
                    
                    <asp:HyperLink ID="lnkNavDashboard" runat="server" NavigateUrl="~/Admin/AdminDashboard.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavDashboard" runat="server" ImageUrl="~/Images/admin_icons/dashboard.svg" CssClass="admin-nav-svg-icon" AlternateText="Dashboard" />
                        <asp:Label ID="lblTextDashboard" runat="server" CssClass="admin-nav-text" Text="Dashboard" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavUsers" runat="server" NavigateUrl="~/Admin/AdminUsers.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavUsers" runat="server" ImageUrl="~/Images/admin_icons/users.svg" CssClass="admin-nav-svg-icon" AlternateText="Users" />
                        <asp:Label ID="lblTextUsers" runat="server" CssClass="admin-nav-text" Text="Users" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavSalons" runat="server" NavigateUrl="~/Admin/AdminSalons.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavSalons" runat="server" ImageUrl="~/Images/admin_icons/salons.svg" CssClass="admin-nav-svg-icon" AlternateText="Salons" />
                        <asp:Label ID="lblTextSalons" runat="server" CssClass="admin-nav-text" Text="Salons" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavBookings" runat="server" NavigateUrl="~/Admin/AdminBookings.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavBookings" runat="server" ImageUrl="~/Images/admin_icons/bookings.svg" CssClass="admin-nav-svg-icon" AlternateText="Bookings" />
                        <asp:Label ID="lblTextBookings" runat="server" CssClass="admin-nav-text" Text="Bookings" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavServices" runat="server" NavigateUrl="~/Admin/AdminServices.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavServices" runat="server" ImageUrl="~/Images/admin_icons/services.svg" CssClass="admin-nav-svg-icon" AlternateText="Services" />
                        <asp:Label ID="lblTextServices" runat="server" CssClass="admin-nav-text" Text="Services" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavReviews" runat="server" NavigateUrl="~/Admin/AdminReviews.aspx" CssClass="admin-nav-item admin-nav-item-active">
                        <asp:Image ID="imgNavReviews" runat="server" ImageUrl="~/Images/admin_icons/reviews.svg" CssClass="admin-nav-svg-icon" AlternateText="Reviews" />
                        <asp:Label ID="lblTextReviews" runat="server" CssClass="admin-nav-text" Text="Reviews" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavPayments" runat="server" NavigateUrl="~/Admin/AdminPayments.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavPayments" runat="server" ImageUrl="~/Images/admin_icons/payments.svg" CssClass="admin-nav-svg-icon" AlternateText="Payments" />
                        <asp:Label ID="lblTextPayments" runat="server" CssClass="admin-nav-text" Text="Payments" />
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkNavSettings" runat="server" NavigateUrl="~/Admin/AdminSettings.aspx" CssClass="admin-nav-item">
                        <asp:Image ID="imgNavSettings" runat="server" ImageUrl="~/Images/admin_icons/settings.svg" CssClass="admin-nav-svg-icon" AlternateText="Settings" />
                        <asp:Label ID="lblTextSettings" runat="server" CssClass="admin-nav-text" Text="Settings" />
                    </asp:HyperLink>

                </asp:Panel>

                <asp:Panel ID="pnlSidebarBottom" runat="server" CssClass="admin-sidebar-bottom">
                    <asp:LinkButton ID="btnNavLogout" runat="server" CssClass="admin-logout-btn" OnClick="btnNavLogout_Click">
                        <asp:Image ID="imgNavLogout" runat="server" ImageUrl="~/Images/admin_icons/logout.svg" CssClass="admin-nav-svg-icon" AlternateText="Logout" />
                        <asp:Label ID="lblTextLogout" runat="server" CssClass="admin-nav-text" Text="Logout" />
                    </asp:LinkButton>
                </asp:Panel>

            </asp:Panel>

            <%-- Main Area --%>
            <asp:Panel ID="pnlMainArea" runat="server" CssClass="admin-main-area">
                
                <%-- Top Bar --%>
                <asp:Panel ID="pnlTopBar" runat="server" CssClass="admin-topbar">
                    
                    <asp:Panel ID="pnlSearchWrapper" runat="server" CssClass="admin-search-wrapper">
                        <asp:Panel ID="pnlSearchIcon" runat="server" CssClass="admin-search-icon">
                            <asp:Image ID="imgSearchIcon" runat="server" ImageUrl="~/Images/admin_icons/search.svg" CssClass="admin-search-svg-icon" AlternateText="Search" />
                        </asp:Panel>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="admin-search-input" placeholder="Search Here..." />
                    </asp:Panel>

                    <asp:Panel ID="pnlProfileWidget" runat="server" CssClass="admin-profile-widget">
                        <asp:Panel ID="pnlAvatarCircle" runat="server" CssClass="admin-avatar-circle">
                            <asp:Image ID="imgAdminAvatar" runat="server" ImageUrl="~/Images/admin_icons/admin_avatar.svg" CssClass="admin-avatar-img" AlternateText="Admin Profile" />
                        </asp:Panel>
                        <asp:Panel ID="pnlProfileInfo" runat="server" CssClass="admin-profile-info">
                            <asp:Label ID="lblAdminRole" runat="server" CssClass="admin-profile-role" Text="Admin" />
                            <asp:Label ID="lblAdminName" runat="server" CssClass="admin-profile-name" Text="Viraj Vaja" />
                        </asp:Panel>
                    </asp:Panel>

                </asp:Panel>

                <%-- Content Area --%>
                <asp:Panel ID="pnlContentArea" runat="server" CssClass="admin-content-area">
                    
                    <asp:Label ID="lblPageTitle" runat="server" CssClass="admin-page-title" Text="Reviews" />

                    <%-- Search Reviews Box --%>
                    <asp:Panel ID="pnlReviewsSearchBox" runat="server" CssClass="admin-section-search-wrapper">
                        <asp:Image ID="imgSearchReviewsIcon" runat="server" ImageUrl="~/Images/admin_icons/search.svg" CssClass="admin-section-search-icon" AlternateText="Search" />
                        <asp:TextBox ID="txtSearchReviews" runat="server" CssClass="admin-section-search-input" placeholder="Search Reviews..." AutoPostBack="true" OnTextChanged="txtSearchReviews_TextChanged" />
                    </asp:Panel>

                    <%-- Reviews List Card --%>
                    <asp:Panel ID="pnlReviewsCard" runat="server" CssClass="admin-reviews-card">
                        
                        <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
                            <ItemTemplate>
                                <asp:Panel ID="pnlReviewRow" runat="server" CssClass="admin-review-row">
                                    <asp:Panel ID="pnlReviewUser" runat="server" CssClass="admin-review-user-box">
                                        <asp:Image ID="imgAvatar" runat="server" ImageUrl='<%# Eval("AvatarUrl") %>' CssClass="admin-review-avatar" AlternateText='<%# Eval("CustomerName") %>' />
                                        <asp:Panel ID="pnlUserInfo" runat="server" CssClass="admin-review-user-info">
                                            <asp:Label ID="lblUserName" runat="server" CssClass="admin-review-user-name" Text='<%# Eval("CustomerName") %>' />
                                            <asp:Label ID="lblSalonName" runat="server" CssClass="admin-review-salon-name" Text='<%# Eval("SalonName") %>' />
                                        </asp:Panel>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlReviewComment" runat="server" CssClass="admin-review-comment-box">
                                        <asp:Panel ID="pnlStars" runat="server" CssClass="admin-review-stars-row">
                                            <asp:Image ID="imgStar1" runat="server" ImageUrl="~/Images/admin_icons/star.svg" CssClass="admin-review-star-img" AlternateText="★" />
                                            <asp:Image ID="imgStar2" runat="server" ImageUrl="~/Images/admin_icons/star.svg" CssClass="admin-review-star-img" AlternateText="★" />
                                            <asp:Image ID="imgStar3" runat="server" ImageUrl="~/Images/admin_icons/star.svg" CssClass="admin-review-star-img" AlternateText="★" />
                                            <asp:Image ID="imgStar4" runat="server" ImageUrl="~/Images/admin_icons/star.svg" CssClass="admin-review-star-img" AlternateText="★" />
                                            <asp:Image ID="imgStar5" runat="server" ImageUrl="~/Images/admin_icons/star.svg" CssClass="admin-review-star-img" AlternateText="★" />
                                            <asp:Label ID="lblScore" runat="server" CssClass="admin-review-score" Text='<%# Eval("ScoreDisplay") %>' />
                                        </asp:Panel>
                                        <asp:Label ID="lblText" runat="server" CssClass="admin-review-text" Text='<%# Eval("Comment") %>' />
                                    </asp:Panel>
                                    <asp:Label ID="lblDate" runat="server" CssClass="admin-review-date" Text='<%# Eval("ReviewDateStr") %>' />
                                    <asp:Panel ID="pnlStatus" runat="server">
                                        <asp:Label ID="lblStatus" runat="server" CssClass='<%# Eval("StatusCssClass") %>' Text='<%# Eval("StatusDisplay") %>' />
                                    </asp:Panel>
                                    <asp:Panel ID="pnlReviewActions" runat="server" style="display: flex; gap: 6px; align-items: center;">
                                        <asp:LinkButton ID="btnApprove" runat="server" CommandName="Approve" CommandArgument='<%# Eval("ReviewId") %>' Visible='<%# !Eval("Status").ToString().Equals("Approved", StringComparison.OrdinalIgnoreCase) %>' Text="Approve" style="color: #2e7d32; background: #e8f5e9; border-radius: 4px; padding: 4px 8px; text-decoration: none; font-size: 12px; font-weight: bold; cursor: pointer;" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CommandArgument='<%# Eval("ReviewId") %>' OnClientClick='<%# "return confirm(\"Are you sure you want to delete this review by " + Eval("CustomerName") + "?\");" %>' Text="Delete" style="color: #d32f2f; background: #ffebee; border-radius: 4px; padding: 4px 8px; text-decoration: none; font-size: 12px; font-weight: bold; cursor: pointer;" />
                                    </asp:Panel>
                                </asp:Panel>
                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Panel ID="pnlNoReviews" runat="server" Visible="false" style="padding: 30px; text-align: center; color: #888;">
                            <asp:Label ID="lblNoReviews" runat="server" Text="No reviews found." style="font-size: 15px;" />
                        </asp:Panel>

                        <%-- Pagination Bar --%>
                        <asp:Panel ID="pnlPagination" runat="server" CssClass="admin-pagination-row">
                            <asp:Label ID="lblPaginationInfo" runat="server" CssClass="admin-pagination-info" Text="Showing 1 to 5 of 820 users" />
                            <asp:Panel ID="pnlPageControls" runat="server" CssClass="admin-pagination-controls">
                                <asp:LinkButton ID="btnPrevPage" runat="server" CssClass="admin-page-btn" Text="&lt;" ToolTip="Previous" />
                                <asp:LinkButton ID="btnPage1" runat="server" CssClass="admin-page-btn admin-page-btn-active" Text="1" />
                                <asp:LinkButton ID="btnPage2" runat="server" CssClass="admin-page-btn" Text="2" />
                                <asp:Label ID="lblEllipsis" runat="server" CssClass="admin-page-ellipsis" Text="..." />
                                <asp:LinkButton ID="btnPage160" runat="server" CssClass="admin-page-btn" Text="160" />
                                <asp:LinkButton ID="btnNextPage" runat="server" CssClass="admin-page-btn" Text="&gt;" ToolTip="Next" />
                            </asp:Panel>
                        </asp:Panel>

                    </asp:Panel>

                </asp:Panel>

            </asp:Panel>

        </asp:Panel>
    </form>
</body>
</html>
