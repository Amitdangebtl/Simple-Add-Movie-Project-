<%@ Page Title="Movies Information" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MoviePage.aspx.cs" Inherits="MovieWeb.MoviePage" %> 
 
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server"> 
    <div style="text-align: center; margin-top: 20px;"> 
        <asp:Label ID="lblMovieLabel" runat="server" Font-Bold="True" Font-Underline="True" ForeColor="#24013F"  
            Text="Movies Information Form" Font-Size="36px"></asp:Label> 
    </div> 
     
    <div style="width: 60%; margin: auto; margin-top: 20px; background-color: #f8f9fa; padding: 20px; border-radius: 10px; border: 2px solid #FFD700;"> 
        <asp:Panel ID="pnlMovie" runat="server"> 
            <table style="width: 100%; border-spacing: 10px;"> 
                <tr> 
                    <td><asp:Label ID="lblMovieTitle" runat="server" Font-Bold="True" Text="Movie Title:"></asp:Label></td> 
                    <td><asp:TextBox ID="txtMovie" runat="server" BackColor="#E6E6FA" Width="100%"></asp:TextBox></td> 
                </tr> 
                <tr> 
                    <td><asp:Label ID="lblDirector" runat="server" Font-Bold="True" Text="Director:"></asp:Label></td> 
                    <td><asp:TextBox ID="txtDirector" runat="server" BackColor="#E6E6FA" Width="100%"></asp:TextBox></td> 
                </tr> 
                <tr> 
                    <td><asp:Label ID="lblLeadActor" runat="server" Font-Bold="True" Text="Lead Actor:"></asp:Label></td> 
                    <td><asp:TextBox ID="txtLeadActor" runat="server" BackColor="#E6E6FA" Width="100%"></asp:TextBox></td> 
                </tr> 
                <tr> 
                    <td><asp:Label ID="lblLeadActress" runat="server" Font-Bold="True" Text="Lead Actress:"></asp:Label></td> 
                    <td><asp:TextBox ID="txtLeadActress" runat="server" BackColor="#E6E6FA" Width="100%"></asp:TextBox></td> 
                </tr> 
                <tr> 
                    <td><asp:Label ID="lblReleaseYear" runat="server" Font-Bold="True" Text="Release Year:"></asp:Label></td> 
                    <td><asp:TextBox ID="txtReleaseYear" runat="server" BackColor="#E6E6FA" Width="100%"></asp:TextBox></td> 
                </tr> 
                <tr> 
                    <td><asp:Label ID="lblCountry" runat="server" Font-Bold="True" Text="Country:"></asp:Label></td> 
                    <td><asp:TextBox ID="txtCountry" runat="server" BackColor="#E6E6FA" Width="100%"></asp:TextBox></td> 
                </tr>
                <tr> 
                    <td><asp:Label ID="lblLanguage" runat="server" Font-Bold="True" Text="Language:"></asp:Label></td> 
                    <td>
                        <asp:DropDownList ID="ddlLanguage" runat="server">
                            <asp:ListItem Text="Select" Text1="Select"></asp:ListItem> 
                            <asp:ListItem Text="Hindi" Text1="Hindi" ></asp:ListItem>
                            <asp:ListItem Text="English" Text1="English" ></asp:ListItem>
                            <asp:ListItem Text="Marathi" Text1="Marathi" ></asp:ListItem>
                             <asp:ListItem Text="Tamil" Text1="Tamil" ></asp:ListItem>
                             <asp:ListItem Text="Telugu" Text1="Telugu" ></asp:ListItem>
                             <asp:ListItem Text="Malayalam"  Text1="Malayalam" ></asp:ListItem>
                             <asp:ListItem Text="Bengali" Text1="Bengali" ></asp:ListItem>
                             <asp:ListItem Text="Bhojpuri" Text1="Bhojpuri" ></asp:ListItem>
                            <asp:ListItem Text="Chinese" Text1="Chinese" ></asp:ListItem>
                            <asp:ListItem Text="Korean" Text1="Korean" ></asp:ListItem>
                             <asp:ListItem Text="Punjabi" Text1="Punjabi" ></asp:ListItem>

                        </asp:DropDownList></td> 
                </tr> 

                <tr> 
                     <td><asp:Label ID="lblRatingCategory" runat="server" Font-Bold="True" Text="Rating Category:"></asp:Label></td> 
                     <td><asp:RadioButton ID="rdbGeneral" runat="server" Text="General" GroupName="Rating" /></td> 
                     <td><asp:RadioButton ID="rdbRestricted" runat="server" Text="Restricted" GroupName="Rating" /></td>
                </tr> 
               
                <tr> 
                    <td colspan="2"> 
                        <div style="text-align: center; margin-top: 20px;"> 
                            <asp:Button ID="btnSubmit" runat="server" Font-Bold="True" ForeColor="White" BackColor="#333300"  
                                Text="Submit" Width="121px" Height="41px" BorderStyle="Solid" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" Font-Bold="True" ForeColor="White" BackColor="#333300"  
                                 Width="121px" Height="41px" BorderStyle="Solid" />
                        </div> 
                    </td> 
                </tr> 
            </table> 
 
            <asp:HyperLink runat="server" ID="hlMovieList" NavigateUrl="~/MovieList.aspx">Back to Movie List</asp:HyperLink> 
 
        </asp:Panel> 
    </div> 
         <div> 
            <asp:Label runat="server" ID="lblMessage" Font-Bold="True" ForeColor="#33CC33"></asp:Label> 
        </div> 
</asp:Content>