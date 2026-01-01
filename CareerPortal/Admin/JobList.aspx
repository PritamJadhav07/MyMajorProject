<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="JobList.aspx.cs" Inherits="CareerPortal.Admin.JobList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div style="background-image: url('../Image/bg.jpg'); width: 100%; height: 720px; background-repeat: no-repeat; background-size: cover; background-attachment: fixed;">
        <div class="container- pt-4 pb-4">
            <%--<div>
                <asp:Label Id="lblMsg" runat="server"></asp:Label>
            </div>--%>

            <div class="btn-toolbar justify-content-between mb-3">
                <div class="btn-group">
                    <asp:Label Id="lblMsg" runat="server"></asp:Label>
                </div>
                <div class="input-group h-25">
                    <asp:HyperLink ID="linkBack" runat="server" NavigateUrl="~/Admin/ViewResume.aspx" CssClass="btn btn-secondary" 
                    Visible="false"> < Back</asp:HyperLink>
                </div>

            </div>

            <h3 class="text-center">Job List/Details</h3>

            <div class="row mb-3 pt-sm-3">
                <div class= "col-md-12">
                    <asp:GridView ID="GridView1" runat="server" CssClass="table table-hover table-bordered"
                        EmptyDataText="No Record to display..!" AutoGenerateColumns="false" AllowPaging="true" PageSize="5"
                        OnPageIndexChanging="GridView1_PageIndexChanging" DataKeyNames="JobId" OnRowDeleting="GridView1_RowDeleting"
                        OnRowCommand="GridView1_RowCommand" OnRowDataBound="GridView1_RowDataBound">
                        <Columns>

                            <asp:BoundField DataField="Sr.No" HeaderText="Sr.No">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="Title" HeaderText="Job Title">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="NoOfPost" HeaderText="No. Of Post">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="Qualification" HeaderText="Qualification">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="Experience" HeaderText="Experience">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="LastDateToApply" HeaderText="Valid Till" DataFormatString="{0:dd MMMM yyyy}">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="CompanyName" HeaderText="Company">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="Country" HeaderText="Country">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="State" HeaderText="State">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:BoundField DataField="CreateDate" HeaderText="Posted Date" DataFormatString="{0:dd MMMM yyyy}">
                                <itemstyle horizontalalign="Center"></itemstyle>
                            </asp:BoundField>

                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEditJob" runat="server" CommandName="EditJob" CommandArgument='<%# Eval("JobId") %>'>
                                        <asp:Image ID="Img" runat="server" ImageUrl="~/assets/img/icon/editPencil.png" Height="25px" />
                                    </asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="50px" />
                            </asp:TemplateField>



                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfJobId" runat="server" Value='<%# Eval("JobId") %>' />
                                    <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="~/assets/img/icon/trashIcon.png"
                                    CommandName="Delete" OnClientClick="return confirm('Are you sure?');"
                                    Width="25px" Height="25px" />
                                </ItemTemplate>
                            </asp:TemplateField>


                                

                        </Columns>
                        <HeaderStyle BackColor="#7200cf" ForeColor="White" />
                    </asp:GridView>
                </div>
            </div>

         </div>
     </div>
</asp:Content>
