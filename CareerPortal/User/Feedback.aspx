<%@ Page Title="" Language="C#" MasterPageFile="~/User/UserMaster.Master" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="CareerPortal.User.Feedback" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    
   

    <div class="container mt-5">
    <h2 class="text-center mb-4">Feedback Form</h2>
        <div class="text-center mt-3">
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
        </div>
        <div class="feedback-intro">
            <h2>We Value Your Feedback</h2>
            <p>Your insights help us improve and provide better services. Please take a moment to share your experience with us. Whether it’s a suggestion, compliment, or concern, we’d love to hear from you!</p>
        </div>
    <div class="card shadow p-4">
        <div class="form-group">
            <label for="txtName">Name:</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" required="true"></asp:TextBox>
        </div>

        <div class="form-group">
            <label for="txtEmail">Email:</label>
            <asp:TextBox
                ID="txtEmail"
                runat="server"
                CssClass="form-control"
                TextMode="Email"
                required="true"
                placeholder="Enter your email..." />

            <!-- Email Format Validation -->
            <asp:RegularExpressionValidator
                ID="revEmail"
                runat="server"
                ControlToValidate="txtEmail"
                ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$"
                ErrorMessage="Invalid email format. Example: user@example.com"
                ForeColor="Red"
                Display="Dynamic" />

            <!-- Required Field Validation -->
            <asp:RequiredFieldValidator
                ID="rfvEmail"
                runat="server"
                ControlToValidate="txtEmail"
                ErrorMessage="Please enter your email address."
                ForeColor="Red"
                Display="Dynamic" />

            <!-- Validation Summary for improved visibility -->
            <asp:ValidationSummary
                ID="vsSummary"
                runat="server"
                ShowSummary="true"
                ShowMessageBox="true"
                DisplayMode="BulletList"
                ForeColor="Red" />
        </div>


        <!-- Better Rating Layout Using Radio Buttons -->
        <div class="form-group">
            <label>Rating:</label>
            <div class="rating-options d-flex">
                <asp:RadioButton ID="rb1" runat="server" GroupName="Rating" Text="1⭐ " CssClass="rating-star" />
                <asp:RadioButton ID="rb2" runat="server" GroupName="Rating" Text="2⭐⭐ " CssClass="rating-star" />
                <asp:RadioButton ID="rb3" runat="server" GroupName="Rating" Text="3⭐⭐⭐ " CssClass="rating-star" />
                <asp:RadioButton ID="rb4" runat="server" GroupName="Rating" Text="4⭐⭐⭐⭐ " CssClass="rating-star" />
                <asp:RadioButton ID="rb5" runat="server" GroupName="Rating" Text="5⭐⭐⭐⭐⭐ " CssClass="rating-star" />
            </div>
        </div>

        <div class="form-group">
            <label for="txtComments">Comments:</label>
            <asp:TextBox ID="txtComments" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
        </div>

        <div class="text-center mt-3">
            <asp:Button ID="btnSubmit" runat="server" Text="Submit Feedback" CssClass="btn btn-primary btn-lg" OnClick="btnSubmit_Click" />
        </div>

        <%--<div class="text-center mt-3">
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
        </div>--%>
    </div>
</div>



</asp:Content>
