using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class ExpiredPage : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            string _url = Request.QueryString["url"];
            //int start = url.LastIndexOf('=');
            //int length = url.Length - url.LastIndexOf('=');
            string _pageName = _url.Substring(42, _url.Length - 42);
            ////Response.Write(pageName);
            lblUrl.Value=_pageName;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.RemoveAll();
            Response.Redirect("Login.aspx?url=" + lblUrl.Value);
        }

        
    }
}