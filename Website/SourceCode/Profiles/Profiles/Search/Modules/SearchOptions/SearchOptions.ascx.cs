/*  
 
    Copyright (c) 2008-2012 by the President and Fellows of Harvard College. All rights reserved.  
    Profiles Research Networking Software was developed under the supervision of Griffin M Weber, MD, PhD.,
    and Harvard Catalyst: The Harvard Clinical and Translational Science Center, with support from the 
    National Center for Research Resources and Harvard University.


    Code licensed under a BSD License. 
    For details, see: LICENSE.txt 
  
*/
using System;
using System.Collections.Generic;
using System.Web;
using System.Xml;


using Profiles.Framework.Utilities;

namespace Profiles.Search.Modules.SearchOptions
{
    public partial class SearchOptions : BaseModule
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BuildLinks();
        }

        public SearchOptions() { }
        public SearchOptions(XmlDocument pagedata, List<ModuleParams> moduleparams, XmlNamespaceManager pagenamespaces)
            : base(pagedata, moduleparams, pagenamespaces)
        {
            this.SearchData = pagedata;
        }
        private void BuildLinks()
        {
            string tab = string.Empty;
            string searchfor = string.Empty;
            string searchrequest = string.Empty;

            tab = Request.QueryString["tab"];

            if (Request.QueryString["searchtype"] == "everything")
            {
                tab = "all";
            }

            string modifyHref = string.Format(
                "javascript:modify('{0}','{1}','{2}');",
                HttpUtility.JavaScriptStringEncode(Root.Domain ?? string.Empty),
                HttpUtility.JavaScriptStringEncode(tab ?? string.Empty),
                HttpUtility.JavaScriptStringEncode(base.MasterPage.SearchRequest ?? string.Empty));

            litModifySearch.Text = "<a href=\"" + HttpUtility.HtmlAttributeEncode(modifyHref) + "\">Modify Search</a>";

            if (Request.QueryString["searchfor"].IsNullOrEmpty())
                searchfor = Request.Form["txtSearchFor"];
            else
                searchfor = Request.QueryString["searchfor"];

            if (searchfor.IsNullOrEmpty())
            {
                Utilities.DataIO data = new Profiles.Search.Utilities.DataIO();

                XmlDocument xmlsearchrequest = new XmlDocument();
                searchrequest = data.DecryptRequest(base.MasterPage.SearchRequest);
                xmlsearchrequest.LoadXml(searchrequest);

                if (xmlsearchrequest.SelectSingleNode("SearchOptions/MatchOptions/SearchString") != null)
                    searchfor = xmlsearchrequest.SelectSingleNode("SearchOptions/MatchOptions/SearchString").InnerText;
            }

            string searchOtherInstitutionsUrl = Root.Domain + "/direct/default.aspx?keyword=" +
                HttpUtility.UrlEncode(searchfor ?? string.Empty) +
                "&searchrequest=" + HttpUtility.UrlEncode(base.MasterPage.SearchRequest ?? string.Empty) +
                "&searchtype=" + HttpUtility.UrlEncode(Request.QueryString["searchtype"] ?? string.Empty);

            litSearchOtherInstitutions.Text = "<a href=\"" + HttpUtility.HtmlAttributeEncode(searchOtherInstitutionsUrl) + "\">Search Other Institutions</a>";
        }

        private XmlDocument SearchData { get; set; }

    }
}