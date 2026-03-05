<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieDetail.aspx.cs" Inherits="MovieWeb.MovieDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlMovieDetail" runat="server">
    <asp:Label ID="lblMovieDetail" runat="server" Text="Movie Details :-" Font-Bold="True" Font-Italic="True" Font-Overline="False" Font-Underline="False" ForeColor="#003300"></asp:Label>
        <asp:DetailsView ID="dvMovieDetail" runat="server" Height="50px" Width="40%" Font-Size="Small" BackColor="#C6FFFF" ></asp:DetailsView>
       
    </asp:Panel>

    <asp:Panel ID="pnlMovieEdit" runat="server" BackColor="#BFB9E8" BorderStyle="Solid" Width="50%" Font-Size="Smaller">
 <br /> 
         <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Italic="False" Text="Edit Movie Details :-" ForeColor="Black"></asp:Label>
   <br /> <br />
        <asp:Label ID="lblMovieTitle" runat="server" Font-Bold="True" Text="Movie Title:"></asp:Label>
    <asp:TextBox ID="txtMovie" runat="server" BackColor="#E6E6FA" Width="50%"></asp:TextBox>
        <br /> <br />
 
    <asp:Label ID="lblDirector" runat="server" Font-Bold="True" Text="Director:"></asp:Label>
    <asp:TextBox ID="txtDirector" runat="server" BackColor="#E6E6FA" Width="50%"></asp:TextBox>
  <br /> <br />
    <asp:Label ID="lblLeadActor" runat="server" Font-Bold="True" Text="Lead Actor:"></asp:Label>
    <asp:TextBox ID="txtLeadActor" runat="server" BackColor="#E6E6FA" Width="50%"></asp:TextBox>
 <br /> <br />
 
    <asp:Label ID="lblLeadActress" runat="server" Font-Bold="True" Text="Lead Actress:"></asp:Label>
    <asp:TextBox ID="txtLeadActress" runat="server" BackColor="#E6E6FA" Width="50%"></asp:TextBox>
  <br /> <br />

    <asp:Label ID="lblReleaseYear" runat="server" Font-Bold="True" Text="Release Year:"></asp:Label>
    <asp:TextBox ID="txtReleaseYear" runat="server" BackColor="#E6E6FA" Width="50%"></asp:TextBox>
 <br /> <br />

        <asp:Label ID="lblCountry" runat="server" Font-Bold="True" Text="Country:"></asp:Label>
        <asp:TextBox ID="txtCountry" runat="server" BackColor="#E6E6FA" Width="50%"></asp:TextBox>

        <br /> <br />
 
    <asp:Label ID="lblLanguage" runat="server" Font-Bold="True" Text="Language:"></asp:Label> 
    <asp:DropDownList ID="ddlLanguage" runat="server">
    <asp:ListItem Text="Select" Value="0"></asp:ListItem> 
    <asp:ListItem Text="Hindi" Value="1" ></asp:ListItem>
    <asp:ListItem Text="English" Value="2" ></asp:ListItem>
    <asp:ListItem Text="Marathi" Value="3" ></asp:ListItem>
     <asp:ListItem Text="Tamil" Value="4" ></asp:ListItem>
     <asp:ListItem Text="Telugu" Value="5" ></asp:ListItem>
     <asp:ListItem Text="Malayalam" Value="6" ></asp:ListItem>
     <asp:ListItem Text="Bengali" Value="7" ></asp:ListItem>
     <asp:ListItem Text="Bhojpuri" Value="8" ></asp:ListItem>
    <asp:ListItem Text="Chinese" Value="9" ></asp:ListItem>
    <asp:ListItem Text="Korean" Value="10" ></asp:ListItem>
     <asp:ListItem Text="Punjabi" Value="11" ></asp:ListItem>

</asp:DropDownList>
 <br /> <br />


        <br /> <br />
        <asp:Label ID="lblRatingCategory" runat="server" Font-Bold="True" Text="Rating Category:"></asp:Label>
        <asp:RadioButton ID="rdbGeneral" runat="server" Text="General" GroupName="Rating" />
        <asp:RadioButton ID="rdbRestricted" runat="server" Text="Restricted" GroupName="Rating" />
 
     <br /> <br />
    
     
    </asp:Panel>
    <asp:Button ID="btnSave" runat="server" BackColor="#003500" Font-Italic="True" ForeColor="#FFC0B0" Text="Save" OnClick="btnSave_Click" />
    <asp:Button ID="btnReset" runat="server" BackColor="#003500" Font-Italic="True" ForeColor="#FFC0B0" Text="Reset" OnClick="btnReset_Click" />
    <asp:Button ID="btnCancel" runat="server" BackColor="#003500" Font-Italic="True" ForeColor="#FFC0B0" OnClick="btnCancel_Click" Style="margin-right: inherit; margin-top: inherit; margin-bottom: inherit;" Text="Cancel" />
  
</asp:Content>

