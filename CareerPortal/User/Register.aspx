<%@ Page Title="" Language="C#" MasterPageFile="~/User/UserMaster.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="CareerPortal.User.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section>
        <div class="container pt-50 pb-40">
            <div class="row">
    <div class="col-12 pb-20">
        <asp:Label ID="lblMsg" runat="server" Visible="false"></asp:Label>
    </div>
    <div class="col-12">
        <h2 class="contact-title text-center">Sign Up</h2>
    </div>
    <div class="col-lg-6 mx-auto">
        
           <div class="form-contact contact_form" >
            <div class="row">
                <div class="col-12">
                    <h6>Login Information</h6>
                </div>
                <div class="col-12">
                    <div class="form-group">
                        <lable>Username</lable>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter Unique Username" required></asp:TextBox>
                    </div>
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <lable>Password</lable>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="Enter Password" 
                            textMode="Password" required></asp:TextBox>
                    </div>
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <lable>Confirm Password</lable>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" textMode="Password" placeholder="Enter Confirm Password" required></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Password & Confirm Password should be same."
                            ControlToCompare="txtPassword" ControlToValidate="txtConfirmPassword" ForeColor="Red" Display="Dynamic" SetFocusOnError="true"
                            Fontsize="Small"></asp:CompareValidator>
                    </div>
                </div>
                <div class="col-12">
                    <h6>Personal Information</h6>
                </div>
                <div class="col-12">
                    <div class="form-group">
                        <label>Full Name</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Enter Full Name" required></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Name must be in characters" ForeColor="Red" 
                            Display="Dynamic" SetFocusOnError="true" Fontsize="Small" ValidationExpression="^[a-zA-Z\s]+$" ControlToValidate="txtFullName">
                        </asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="col-12">
                    <div class="form-group">
                        <label>Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" placeholder="Enter Address" TextMode="MultiLine" required></asp:TextBox>
                    </div>
                </div>
                <div class="col-12">
                    <div class="form-group">
                        <label>Mobile Number</label>
                        <asp:TextBox
                            ID="txtMobile"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter Mobile No."
                            required
                            MaxLength="10"></asp:TextBox>

                        <asp:RegularExpressionValidator
                            ID="revMobile"
                            runat="server"
                            ErrorMessage="Please enter a valid 10-digit mobile number starting with 6-9."
                            ForeColor="Red"
                            Display="Dynamic"
                            SetFocusOnError="true"
                            Font-Size="Small"
                            ValidationExpression="^[6-9][0-9]{9}$"
                            ControlToValidate="txtMobile">
                        </asp:RegularExpressionValidator>
                    </div>
                </div>

                <div class="col-12">
                    <div class="form-group">
                        <label>Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter E-mail" required TextMode="Email" oninput="this.value = this.value.toLowerCase()"></asp:TextBox>
                        <asp:RegularExpressionValidator
                            ID="revEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            CssClass="text-danger"
                            ErrorMessage="Please enter a valid email address."
                            ValidationExpression="^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$"
                            Display="Dynamic" />
                    </div>
                </div>

                <div class="col-12">
                    <div class="form-group">
                        <label>Country</label>
                        <asp:DropDownList ID="ddlCountry" runat="server" DataSourceID="SqlDataSource1" CssClass="form-control w-100" 
                            AppendDataBoundItems="true" DataTextField="CountryName" DataValueField="CountryName">
                            <asp:ListItem Value="0">Select Country</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Country is required" 
                            ForeColor="Red" Display="Dynamic" SetFocusOnError="true" Font-Size="Small" InitialValue="0" 
                            ControlToValidate="ddlCountry"></asp:RequiredFieldValidator>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" OnSelecting="SqlDataSource1_Selecting" ConnectionString="<%$ ConnectionStrings:cs %>" SelectCommand="SELECT [CountryName] FROM [Country]"></asp:SqlDataSource>
                    </div>
                </div>
            </div>
            <div class="form-group mt-3">
                
                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="button button-contactForm boxed-btn mr-4" 
                    Onclick="btnRegister_Click"/>
                <span class="clickLink"><a href="../User/Login.aspx">Already Register? Click here..</a></span>
            </div>
        </div>
        
    </div>
                </div>
        </div>
    </section>

</asp:Content>
