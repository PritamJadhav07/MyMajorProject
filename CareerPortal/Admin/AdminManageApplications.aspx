<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AdminManageApplications.aspx.cs" Inherits="CareerPortal.Admin.AdminManageApplications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .status-dropdown {
            width: 120px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h2 class="text-center">Manage Job Applications</h2>

        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger" Visible="false"></asp:Label>

        <asp:GridView ID="gvApplications" runat="server" CssClass="table table-bordered table-hover"
            AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
            DataKeyNames="AppliedJobId"
            OnPageIndexChanging="gvApplications_PageIndexChanging"
            OnRowCommand="gvApplications_RowCommand"
            OnRowDeleting="gvApplications_RowDeleting"
            OnRowDataBound="gvApplications_RowDataBound">

            <Columns>
                <asp:BoundField DataField="SrNo" HeaderText="Sr. No." />
                <asp:BoundField DataField="UserName" HeaderText="Applicant Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Mobile" HeaderText="Mobile No." />
                <%--<asp:BoundField DataField="CompanyName" HeaderText="Company" />--%>
                <asp:BoundField DataField="Title" HeaderText="Job Title" />
                <asp:BoundField DataField="AppliedDate" HeaderText="Applied Date" DataFormatString="{0:dd/MM/yyyy}" />

                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="status-dropdown"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                            <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                            <asp:ListItem Text="Accepted" Value="Accepted"></asp:ListItem>
                            <asp:ListItem Text="Rejected" Value="Rejected"></asp:ListItem>
                            <asp:ListItem Text="Seen" Value="Seen"></asp:ListItem>
                        </asp:DropDownList>

                        <asp:HiddenField ID="hdnAppliedJobId" runat="server" Value='<%# Eval("AppliedJobId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <%--<asp:TemplateField HeaderText="Resume">
                    <ItemTemplate>
                        <asp:HyperLink ID="HyperLink1" runat="server"
                            NavigateUrl='<%# Eval("Resume") %>' Target="_blank">
                            <i class="fas fa-download"></i> Download
                        </asp:HyperLink>
                        
                        </ItemTemplate>
                </asp:TemplateField>--%>

                <asp:CommandField ShowDeleteButton="true" ButtonType="Button" DeleteText="Delete" />
            </Columns>

            <HeaderStyle BackColor="#7200cf" ForeColor="White" />
        </asp:GridView>
    </div>
</asp:Content>
