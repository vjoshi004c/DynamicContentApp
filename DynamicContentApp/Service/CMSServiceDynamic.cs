using DynamicContentApp.Controllers;
using DynamicContentApp.DataLayer;
using DynamicContentApp.DataLayer;
using DynamicContentApp.JSON;
using DynamicContentApp.Models;
using DynamicContentApp.Models;
using DynamicContentApp.Service;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Compilation;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Dynamic;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DynamicContentApp.Service
{
    public class CMSServiceDynamic : ICMSService
    {
        private readonly IControllerRenderService _controllerRenderService;
        private readonly ILogger<HomeController> _logger;
        private readonly IViewRenderService _viewRenderService;
        private readonly SystemConfigOptions _options;
        private readonly IConfiguration _configuration;
        private readonly string defaultVersionID = "1";
        private readonly string defaultLanguageID = "ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23";

        private readonly InMemoryFileProvider  _inMemoryProvider ;
        public CMSServiceDynamic(ILogger<HomeController> logger, IViewRenderService viewRenderService, IControllerRenderService controllerRenderService, SystemConfigOptions options, IConfiguration configuration, InMemoryFileProvider inMemoryProvider)
        {
            _logger = logger;
            _viewRenderService = viewRenderService;
            _controllerRenderService = controllerRenderService;
            _options = options;
            _configuration = configuration;
            _inMemoryProvider = inMemoryProvider;
        }
        public bool IsHtmlEncoded(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;


            if (input.Contains("&lt;") || input.Contains("&gt;") || input.Contains("&amp;") || input.Contains("&quot;") || input.Contains("&apos;"))
            {
                return true;
            }
            else
            {
                return false;
            }

           // string decoded = WebUtility.HtmlDecode(input);
           // string reencoded = WebUtility.HtmlEncode(decoded);

           // return input.Equals(reencoded, StringComparison.OrdinalIgnoreCase);
        }
        private void GetAssetData(string AssetItemPath, StringBuilder JsonDataSB, string Area, string CurrentLanguageID, string CurrentVersionID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            {

                List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
                if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
                {
                    // JsonDataSB.Append("\"" + Area + "\"" + ":" + "{");
                  
                    foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                    {
                        string result = AssetItemFieldDetail.AssetFieldValue.Replace("\"", "\\\"").Replace("/", "\\/").Replace("\r\n", "\\n").Replace("\n", "\\n");
                        string AssetLinkID = string.Empty;
                        string AssteLinkPath = string.Empty;
                        if ( AssetItemFieldDetail.AssetFieldName == "DynamicContent" || IsHtmlEncoded(AssetItemFieldDetail.AssetFieldValue))
                        {
                          string  decodeHtmlData=   WebUtility.HtmlDecode(AssetItemFieldDetail.AssetFieldValue);
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + JsonConvert.SerializeObject(decodeHtmlData) + "\",");
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":"  + JsonConvert.SerializeObject(decodeHtmlData) + ",");
                        }
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("/MEDIA/") == true)
                        {
                            // GetAssetDataMedia(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                            //AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                            //AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                            //GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);

                            if (AssetItemPath.Contains("?") == false)
                            {
                                AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                                AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                               // GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, CurrentVersionID);
                                GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, defaultLanguageID, defaultVersionID);

                            }
                            else
                            {
                                JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + AssetItemPath + "\",");
                            }
                        }
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("LINK::") == true)
                        {
                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("LINK::", "");
                            AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                            GetAssetDataLink(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, CurrentVersionID);
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                        }

                        // bool isValid = System.Text.RegularExpressions.Regex.IsMatch(AssetFieldValue, @"^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$");
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("DROPDOWN::") == true)
                        {
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                            // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName  + "\"" + ":" + "{");
                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("DROPDOWN::", "");
                            //GetAssetDataById(AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName);
                            GetAssetDataById(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                            // JsonDataSB.Append("\"field\":\"none\"},");
                        }
                        // AssetFieldValue = "MILTILIST::E380EB3D-B449-4D12-8F68-5D8911C09136,B7A46571-B683-49EE-8F94-845E7DECEB7B,15EC7D57-6474-4102-9D31-2A121B82E23D,6C72D1C1-2202-46BF-8FFA-A097F40827F6";
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("MULTILIST::") == true)
                        {

                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MULTILIST::", "");
                            string[] AssetFieldValueArray = AssetItemFieldDetail.AssetFieldValue.Split(',');
                            if (AssetFieldValueArray.Length > 0)
                            {
                                //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue  + "\",");
                                //  JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\",");
                                // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                                JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "[");

                                //JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + AssetItemPath + "\",");

                                for (int i = 0; i < AssetFieldValueArray.Length; i++)
                                {
                                    JsonDataSB.Append("{");
                                    //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                                    //if (AssetFieldValueArray[i].ToUpper().Contains("MILTILIST::") == true)
                                    //{
                                    //GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName + i.ToString());
                                    GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                                    if (i == AssetFieldValueArray.Length - 1)
                                    {
                                        JsonDataSB.Append("\"field\":\"none\"}");
                                    }
                                    else
                                    {
                                        JsonDataSB.Append("\"field\":\"none\"},");
                                    }

                                    //JsonDataSB.Append("\"field\":\"none\"},");
                                    // }
                                }
                                // JsonDataSB.Append("\"field\":\"none\"},");
                                JsonDataSB.Append("],");
                            }
                        }
                        else
                        {
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                        }
                    }
                    //JsonDataSB.Append("\"field\":\"none\"},");
                }

            }
            else
            {
               
                List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
                if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
                {
                    // JsonDataSB.Append("\"" + Area + "\"" + ":" + "{");
                    foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                    {
                        //if (AssetItemFieldDetail.AssetFieldName == "DynamicContent")
                        //{
                        //    string decodeHtmlData = WebUtility.HtmlDecode(AssetItemFieldDetail.AssetFieldValue);
                        //    //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + JsonConvert.SerializeObject(decodeHtmlData) + "\",");
                        //    JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + JsonConvert.SerializeObject(decodeHtmlData) + ",");
                        //}
                        //else
                        //{
                        //    JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                        //}
                        string result = AssetItemFieldDetail.AssetFieldValue.Replace("\"", "\\\"").Replace("/", "\\/").Replace("\r\n", "\\n").Replace("\n", "\\n");
                        string AssetLinkID = string.Empty;
                        string AssteLinkPath = string.Empty;
                        if (AssetItemFieldDetail.AssetFieldName == "DynamicContent" || IsHtmlEncoded(AssetItemFieldDetail.AssetFieldValue))
                        {
                            string decodeHtmlData = WebUtility.HtmlDecode(AssetItemFieldDetail.AssetFieldValue);
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + JsonConvert.SerializeObject(decodeHtmlData) + "\",");
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + JsonConvert.SerializeObject(decodeHtmlData) + ",");
                        }
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("/MEDIA/") == true)
                        {
                           
                            if (AssetItemPath.Contains("?") == false)
                            {
                                AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                                AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                                //GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, CurrentVersionID);
                                GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, defaultLanguageID, defaultVersionID);

                            }
                            else
                            {
                                JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + AssetItemPath + "\",");
                            }

                            //GetAssetDataMedia(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                        }
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("LINK::") == true)
                        {
                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("LINK::", "");
                            AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                            GetAssetDataLink(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, CurrentVersionID);
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                        }

                        // bool isValid = System.Text.RegularExpressions.Regex.IsMatch(AssetFieldValue, @"^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$");
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("DROPDOWN::") == true)
                        {
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                            // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName  + "\"" + ":" + "{");
                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("DROPDOWN::", "");
                            //GetAssetDataById(AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName);
                            GetAssetDataById(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                            // JsonDataSB.Append("\"field\":\"none\"},");
                        }
                        // AssetFieldValue = "MILTILIST::E380EB3D-B449-4D12-8F68-5D8911C09136,B7A46571-B683-49EE-8F94-845E7DECEB7B,15EC7D57-6474-4102-9D31-2A121B82E23D,6C72D1C1-2202-46BF-8FFA-A097F40827F6";
                        else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("MULTILIST::") == true)
                        {

                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MULTILIST::", "");
                            string[] AssetFieldValueArray = AssetItemFieldDetail.AssetFieldValue.Split(',');
                            if (AssetFieldValueArray.Length > 0)
                            {
                                //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue  + "\",");
                                //  JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\",");
                                // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                                JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "[");

                                //JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + AssetItemPath + "\",");

                                for (int i = 0; i < AssetFieldValueArray.Length; i++)
                                {
                                    JsonDataSB.Append("{");
                                    //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                                    //if (AssetFieldValueArray[i].ToUpper().Contains("MILTILIST::") == true)
                                    //{
                                    //GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName + i.ToString());
                                    GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                                    if (i == AssetFieldValueArray.Length - 1)
                                    {
                                        JsonDataSB.Append("\"field\":\"none\"}");
                                    }
                                    else
                                    {
                                        JsonDataSB.Append("\"field\":\"none\"},");
                                    }

                                    //JsonDataSB.Append("\"field\":\"none\"},");
                                    // }
                                }
                                // JsonDataSB.Append("\"field\":\"none\"},");
                                JsonDataSB.Append("],");
                            }
                        }
                        else
                        {
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                        }
                    }
                    //JsonDataSB.Append("\"field\":\"none\"},");
                }
                else 
                {


                    string result = AssetItemPath.Replace("\"", "\\\"").Replace("/", "\\/").Replace("\r\n", "\\n").Replace("\n", "\\n");
                    string AssetLinkID = string.Empty;
                    string AssteLinkPath = string.Empty;
                    if (AssetItemPath == "DynamicContent" || IsHtmlEncoded(AssetItemPath))
                    {
                        string decodeHtmlData = WebUtility.HtmlDecode(AssetItemPath);
                        JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + JsonConvert.SerializeObject(decodeHtmlData) + "\",");
                        //JsonDataSB.Append("\"" + AssetItemPath + "\"" + ":" + JsonConvert.SerializeObject(decodeHtmlData) + ",");
                    }
                    else if (AssetItemPath.ToUpper().Contains("/MEDIA/") == true)
                    {
                        if (AssetItemPath.Contains("?") == false)
                        {

                            AssetItemPath = AssetItemPath.Replace("MEDIA::", "");
                            AssteLinkPath = GetLinkAndPath(AssetItemPath, ref AssetLinkID);
                            GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, Area, result, CurrentLanguageID, CurrentVersionID);
                            GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, Area, result, defaultLanguageID, defaultVersionID);


                        }
                        else
                        {
                            JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + AssetItemPath + "\",");
                        }
                            

                    //GetAssetDataMedia(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                }
                    else if (AssetItemPath.ToUpper().Contains("LINK::") == true)
                    {
                        AssetItemPath = AssetItemPath.Replace("LINK::", "");
                        AssteLinkPath = GetLinkAndPath(AssetItemPath, ref AssetLinkID);
                        GetAssetDataLink(AssetLinkID, AssteLinkPath, JsonDataSB, Area, result, CurrentLanguageID, CurrentVersionID);
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    }

                    // bool isValid = System.Text.RegularExpressions.Regex.IsMatch(AssetFieldValue, @"^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$");
                    else if (AssetItemPath.ToUpper().Contains("DROPDOWN::") == true)
                    {
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                        // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName  + "\"" + ":" + "{");
                        AssetItemPath = AssetItemPath.Replace("DROPDOWN::", "");
                        //GetAssetDataById(AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName);
                        GetAssetDataById(AssetItemPath, JsonDataSB, Area, CurrentLanguageID, CurrentVersionID);
                        // JsonDataSB.Append("\"field\":\"none\"},");
                    }
                    // AssetFieldValue = "MILTILIST::E380EB3D-B449-4D12-8F68-5D8911C09136,B7A46571-B683-49EE-8F94-845E7DECEB7B,15EC7D57-6474-4102-9D31-2A121B82E23D,6C72D1C1-2202-46BF-8FFA-A097F40827F6";
                    else if (AssetItemPath.ToUpper().Contains("MULTILIST::") == true)
                    {

                        AssetItemPath = AssetItemPath.Replace("MULTILIST::", "");
                        string[] AssetFieldValueArray = AssetItemPath.Split(',');
                        if (AssetFieldValueArray.Length > 0)
                        {
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue  + "\",");
                            //  JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\",");
                            // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                            JsonDataSB.Append("\"" + Area+ "\"" + ":" + "[");

                            //JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + AssetItemPath + "\",");

                            for (int i = 0; i < AssetFieldValueArray.Length; i++)
                            {
                                JsonDataSB.Append("{");
                                //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                                //if (AssetFieldValueArray[i].ToUpper().Contains("MILTILIST::") == true)
                                //{
                                //GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName + i.ToString());
                                GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, Area, CurrentLanguageID, CurrentVersionID);
                                if (i == AssetFieldValueArray.Length - 1)
                                {
                                    JsonDataSB.Append("\"field\":\"none\"}");
                                }
                                else
                                {
                                    JsonDataSB.Append("\"field\":\"none\"},");
                                }

                                //JsonDataSB.Append("\"field\":\"none\"},");
                                // }
                            }
                            // JsonDataSB.Append("\"field\":\"none\"},");
                            JsonDataSB.Append("],");
                        }
                    }
                    else
                    {
                        JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + AssetItemPath + "\",");
                    }

                    // JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + AssetItemPath + "\",");

                } 
            }
        }
        //private void GetAssetDataMedia(string AssetItemPath, StringBuilder JsonDataSB, string Area, string result)
        //{
        //    DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
        //    List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath);
        //    //if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
        //    // {

        //    List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath);
        //    if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
        //    {
        //        JsonDataSB.Append("\"" + Area + "\"" + ":" + "{");
        //        JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + result + "\",");

        //        foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
        //        {
        //            GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, Area);
        //            // GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, Area);
        //            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
        //        }
        //        JsonDataSB.Append("\"field\":\"none\"},");
        //    }
        //    //else
        //    //{
        //    //    JsonDataSB.Append("\"" + AssetItemPath + "\"" + ":" + "\"" + Area + "\",");
        //    //    JsonDataSB.Append("\"field\":\"none\"},");
        //    //}


        //    // }
        //}
        private void GetAssetDataMedia(string AssetLinkID, string AssteLinkPath, StringBuilder JsonDataSB, string Area, string result, string CurrentLanguageID, string CurrentVersionID)
        {

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            //List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath);
            //if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            // {

            // List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath);
            List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetDataByIdFromMediaAndLink(AssetLinkID, CurrentLanguageID, CurrentVersionID);
            if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
            {
                JsonDataSB.Append("\"" + Area + "\"" + ":" + "{");
                

                foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                {
                    JsonDataSB.Append("\"" + "AssetID" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetItemID + "\",");
                    JsonDataSB.Append("\"" + "AssetPath" + "\"" + ":" + "\"" + AssteLinkPath + "\",");
                    GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                    // GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, Area);
                    //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                }
                //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                JsonDataSB.Append("\"field\":\"none\"},");
            }
            //else
            //{
            //    JsonDataSB.Append("\"" + AssetItemPath + "\"" + ":" + "\"" + Area + "\",");
            //    JsonDataSB.Append("\"field\":\"none\"},");
            //}


            // }
        }
        private void GetAssetDataLink(string AssetLinkID, string AssteLinkPath, StringBuilder JsonDataSB, string Area, string result, string CurrentLanguageID, string CurrentVersionID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            // List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath);
            //if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            // {

            // List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath);
            List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetDataByIdFromMediaAndLink(AssetLinkID, CurrentLanguageID, CurrentVersionID);
            if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
            {
                JsonDataSB.Append("\"" + Area + "\"" + ":" + "{");
                foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                {
                    //JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + result + "\",");
                    JsonDataSB.Append("\"" + "AssetID" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetItemID + "\",");
                    JsonDataSB.Append("\"" + "AssetPath" + "\"" + ":" + "\"" + AssteLinkPath + "\",");
                    //foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                    //{
                    //    GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, Area);
                    //    // GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, Area);
                    //    //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    //}
                }
                JsonDataSB.Append("\"field\":\"none\"},");
            }
            //else
            //{
            //    JsonDataSB.Append("\"" + AssetItemPath + "\"" + ":" + "\"" + Area + "\",");
            //    JsonDataSB.Append("\"field\":\"none\"},");
            //}


            // }
        }

        private void GetAssetDataById(string AssetItemPath, StringBuilder JsonDataSB, string Area, string CurrentLanguageID, string CurrentVersionID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            //List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath);
            //if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            // {

            List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetDataById(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
            {
                
                JsonDataSB.Append("\"" + Area + "\"" + ":" + "{");
               // JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + AssetItemPath + "\",");
              
                //JsonDataSB.Append("\"" + "AssetPath" + "\"" + ":" + "\"" + AssteLinkPath + "\",");
                foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                {
                    JsonDataSB.Append("\"" + "AssetID" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetItemID + "\",");
                    GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                  // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                }
                JsonDataSB.Append("\"field\":\"none\"},");
            }

            // }
        }
        private void GetAssetDataByList(string AssetItemPath, StringBuilder JsonDataSB, string Area, string CurrentLanguageID, string CurrentVersionID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            //List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath);
            //if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            // {

            List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetDataById(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
            {
                //JsonDataSB.Append("\"" + "Item" + "\"" + ":" + "{");
                JsonDataSB.Append("\"" + "AssetID" + "\"" + ":" + "\"" + AssetItemPath + "\",");
                foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                {

                    //}
                    string result = AssetItemFieldDetail.AssetFieldValue.Replace("\"", "\\\"").Replace("/", "\\/").Replace("\r\n", "\\n").Replace("\n", "\\n");
                    string AssetLinkID = string.Empty;
                    string AssteLinkPath = string.Empty;
                    if (AssetItemFieldDetail.AssetFieldName == "DynamicContent" || IsHtmlEncoded(AssetItemFieldDetail.AssetFieldValue))
                    {
                        string decodeHtmlData = WebUtility.HtmlDecode(AssetItemFieldDetail.AssetFieldValue);
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + JsonConvert.SerializeObject(decodeHtmlData) + "\",");
                        JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + JsonConvert.SerializeObject(decodeHtmlData) + ",");
                    }
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("/MEDIA/") == true)
                    {
                        //AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                        //AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                        //GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                        if (AssetItemPath.Contains("?") == false)
                        {
                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                            AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                           // GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, CurrentVersionID);
                            GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, defaultLanguageID, defaultVersionID);
                        }
                        else
                        {
                            JsonDataSB.Append("\"" + Area + "\"" + ":" + "\"" + AssetItemPath + "\",");
                        }
                        //GetAssetDataMedia(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                    }
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("LINK::") == true)
                    {
                        AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("LINK::", "");
                        AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                        GetAssetDataLink(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, CurrentVersionID);
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    }

                    // bool isValid = System.Text.RegularExpressions.Regex.IsMatch(AssetFieldValue, @"^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$");
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("DROPDOWN::") == true)
                    {
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                        // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName  + "\"" + ":" + "{");
                        AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("DROPDOWN::", "");
                        //GetAssetDataById(AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName);
                        GetAssetDataById(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                        // JsonDataSB.Append("\"field\":\"none\"},");
                    }
                    // AssetFieldValue = "MILTILIST::E380EB3D-B449-4D12-8F68-5D8911C09136,B7A46571-B683-49EE-8F94-845E7DECEB7B,15EC7D57-6474-4102-9D31-2A121B82E23D,6C72D1C1-2202-46BF-8FFA-A097F40827F6";
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("MULTILIST::") == true)
                    {

                        AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MULTILIST::", "");
                        string[] AssetFieldValueArray = AssetItemFieldDetail.AssetFieldValue.Split(',');
                        if (AssetFieldValueArray.Length > 0)
                        {
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue  + "\",");
                            //  JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\",");
                            // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "[");

                            //JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + AssetItemPath + "\",");

                            for (int i = 0; i < AssetFieldValueArray.Length; i++)
                            {
                                JsonDataSB.Append("{");
                                //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                                //if (AssetFieldValueArray[i].ToUpper().Contains("MILTILIST::") == true)
                                //{
                                //GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName + i.ToString());
                                GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, CurrentVersionID);
                                if (i == AssetFieldValueArray.Length - 1)
                                {
                                    JsonDataSB.Append("\"field\":\"none\"}");
                                }
                                else
                                {
                                    JsonDataSB.Append("\"field\":\"none\"},");
                                }

                                //JsonDataSB.Append("\"field\":\"none\"},");
                                // }
                            }
                            // JsonDataSB.Append("\"field\":\"none\"},");
                            JsonDataSB.Append("],");
                        }
                    }
                    else
                    {
                        JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    }

                    //GetAssetData(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName);
                    //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                }
               // JsonDataSB.Append("\"field\":\"none\"},");
            }

            // }
        }
        private  string GetLinkAndPath( string AssetFieldValue, ref string AssetLinkID)
        {
            string AssteLinkPath;

            string[] parts = AssetFieldValue.Split(";");
            if (parts.Length > 1)
            {
                AssetLinkID = parts[0];  // "apple"
                AssteLinkPath = parts[1];
            }
            else
            {
                AssteLinkPath = AssetFieldValue;
            }

            return AssteLinkPath;
        }

        public dynamic JsonToModel(string AssetItemPath, string CurrentLanguageID, string CurrentVersionID)
        {
            //string defaultVersionID = "1";
            //string defaultLanguageID = "ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23";
            //string AssetItemPath = "/UniversalCMS/Content/ArticleSite";
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            StringBuilder JsonDataSB = new StringBuilder();
            JsonDataSB.Append("{");


            List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0 && PageItemMasterDetails[0].IsPageItem==false)
            {
              
                JsonDataSB.Append("}");

                return JObject.Parse(JsonDataSB.ToString());
            }
            if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            {

                foreach (var PageItemMasterDetail in PageItemMasterDetails)
                {
                    JsonDataSB.Append("\"AssetID\"" + ":" + "\"" + PageItemMasterDetail.AssetItemID + "\",");
                    JsonDataSB.Append("\"IsPageItem\"" + ":" + "\"" + PageItemMasterDetail.IsPageItem + "\",");
                    JsonDataSB.Append("\"MasterPageLayoutPath\"" + ":" + "\"" + PageItemMasterDetail.MasterPageLayoutPath + "\",");
                    if (PageItemMasterDetail != null && PageItemMasterDetail.MasterPageLayoutPath != string.Empty)
                    {
                       // GetAssetData(PageItemMasterDetail.MasterPageLayoutPath, JsonDataSB, "MasterPageLayout", CurrentLanguageID, CurrentVersionID);
                        GetAssetData(PageItemMasterDetail.MasterPageLayoutPath, JsonDataSB, "MasterPageLayout", defaultLanguageID, defaultVersionID);
                    }

                    JsonDataSB.Append("\"AssetSchemaID\"" + ":" + "\"" + PageItemMasterDetail.SchemaID + "\",");
                    JsonDataSB.Append("\"AssetName\"" + ":" + "\"" + PageItemMasterDetail.ItemName + "\",");
                   // JsonDataSB.Append("\"ItemPath\"" + ":" + "\"" + PageItemMasterDetail.ItemPath + "\",");
                    JsonDataSB.Append("\"AssetPath\"" + ":" + "\"" + PageItemMasterDetail.ItemPath );
                }

            }

           
            List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (AssetItemFieldDetails.Count > 0)
            {
                JsonDataSB.Append("\",");
            }
            else
            
            {
                JsonDataSB.Append("\"}");
                return JObject.Parse(JsonDataSB.ToString());
            }

            if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count > 0)
            {
                JsonDataSB.Append("\"" + "AssetFields" + "\"" + ":" + "{");
                foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                {

                    string AssetFieldValue = AssetItemFieldDetail.AssetFieldValue;
                        string result = AssetItemFieldDetail.AssetFieldValue.Replace("\"", "\\\"").Replace("/", "\\/").Replace("\r\n", "\\n").Replace("\n", "\\n");
                    //AssetItemFieldDetail.AssetFieldValue = result;
                    // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + result + "\",");
                    string AssetLinkID = string.Empty;
                    string AssteLinkPath = string.Empty;
                    if (AssetItemFieldDetail.AssetFieldName == "DynamicContent" || IsHtmlEncoded(AssetItemFieldDetail.AssetFieldValue))
                    {
                        string decodeHtmlData = WebUtility.HtmlDecode(AssetItemFieldDetail.AssetFieldValue);
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + JsonConvert.SerializeObject(decodeHtmlData) + "\",");
                        JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + JsonConvert.SerializeObject(decodeHtmlData) + ",");
                    }
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("/MEDIA/") ==true)
                    {
                        //AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                        //AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                        //GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                        if (AssetItemPath.Contains("?") == false)
                        {
                            AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("MEDIA::", "");
                            AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                           // GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, defaultVersionID);
                            GetAssetDataMedia(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, defaultLanguageID, defaultVersionID);

                        }
                        else
                        {
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemPath + "\",");
                        }
                        //  GetAssetDataMedia(AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result);
                    }
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("LINK::") == true)
                    {
                        AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("LINK::", "");
                        AssteLinkPath = GetLinkAndPath(AssetItemFieldDetail.AssetFieldValue, ref AssetLinkID);
                        GetAssetDataLink(AssetLinkID, AssteLinkPath, JsonDataSB, AssetItemFieldDetail.AssetFieldName, result, CurrentLanguageID, defaultVersionID);
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    }


                    // bool isValid = System.Text.RegularExpressions.Regex.IsMatch(AssetFieldValue, @"^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$");
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("DROPDOWN::") == true)
                    {
                        //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                       // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName  + "\"" + ":" + "{");
                        AssetItemFieldDetail.AssetFieldValue = AssetItemFieldDetail.AssetFieldValue.Replace("DROPDOWN::", "");
                        //GetAssetDataById(AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName);
                        GetAssetDataById(AssetItemFieldDetail.AssetFieldValue, JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, defaultVersionID);
                       // JsonDataSB.Append("\"field\":\"none\"},");
                    }
                   // AssetFieldValue = "MILTILIST::E380EB3D-B449-4D12-8F68-5D8911C09136,B7A46571-B683-49EE-8F94-845E7DECEB7B,15EC7D57-6474-4102-9D31-2A121B82E23D,6C72D1C1-2202-46BF-8FFA-A097F40827F6";
                    else if (AssetItemFieldDetail.AssetFieldValue.ToUpper().Contains("MULTILIST::") == true)
                    {
                        
                        AssetFieldValue = AssetFieldValue.Replace("MULTILIST::", "");
                        string[] AssetFieldValueArray = AssetFieldValue.Split(',');
                        if (AssetFieldValueArray.Length > 0)
                        {
                            //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue  + "\",");
                          //  JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\",");
                           // JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "s" + "\"" + ":" + "{");
                            JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "[");
                           
                            //JsonDataSB.Append("\"" + "Value" + "\"" + ":" + "\"" + AssetItemPath + "\",");

                            for (int i = 0; i < AssetFieldValueArray.Length; i++)
                            {
                                JsonDataSB.Append("{");
                                //JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                                //if (AssetFieldValueArray[i].ToUpper().Contains("MILTILIST::") == true)
                                //{
                                //GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName + i.ToString());
                                GetAssetDataByList(AssetFieldValueArray[i], JsonDataSB, AssetItemFieldDetail.AssetFieldName, CurrentLanguageID, defaultVersionID);
                                if (i == AssetFieldValueArray.Length - 1)
                                {
                                    JsonDataSB.Append("\"field\":\"none\"}");
                                }
                                else
                                {
                                    JsonDataSB.Append("\"field\":\"none\"},");
                                }

                                //JsonDataSB.Append("\"field\":\"none\"},");
                                // }
                            }
                           // JsonDataSB.Append("\"field\":\"none\"},");
                            JsonDataSB.Append("],");
                        }
                    }
                    else
                    {
                       



                        JsonDataSB.Append("\"" + AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    }
                    


                }
                //JsonDataSB.Append("\"field\":\"none\"},");
            }

          


            List<AssetItemComponentDetailsModel> AssetItemComponentDetails = dynamicContentDAL.GetAssetItemComponentDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (AssetItemComponentDetails.Count > 0)
            {
                JsonDataSB.Append("\"field\":\"none\"},");
            }
            else
            {
                JsonDataSB.Append("\"field\":\"none\"}");
               // return;
            }
            if (AssetItemComponentDetails != null && AssetItemComponentDetails.Count > 0)
            {
               


                JsonDataSB.Append("\"" + "ComponentPresentations" + "\"" + ":" + "[");
                foreach (var AssetItemComponentDetail in AssetItemComponentDetails)
                {
                    JsonDataSB.Append("{");
                    JsonDataSB.Append("\"" + "ComponentPath" + "\"" + ":" + "\"" + AssetItemComponentDetail.ComponentPath + "\",");
                    if (AssetItemComponentDetail != null && AssetItemComponentDetail.ComponentPath != string.Empty)
                    {
                       // GetAssetData(AssetItemComponentDetail.ComponentPath, JsonDataSB, "ComponentFields", CurrentLanguageID, defaultVersionID);
                        GetAssetData(AssetItemComponentDetail.ComponentPath, JsonDataSB, "ComponentFields", defaultLanguageID, defaultVersionID);
                    }
                    JsonDataSB.Append("\"" + "LinkedAssetItem" + "\"" + ":" + "\"" + AssetItemComponentDetail.LinkedAssetItem + "\",");
                    if (AssetItemComponentDetail != null && AssetItemComponentDetail.LinkedAssetItem != string.Empty)
                    {

                         string previewVersionId = dynamicContentDAL.GetPreviewVersion(AssetItemComponentDetail.LinkedAssetItem, CurrentLanguageID, defaultVersionID, 0 );
                        GetAssetData(AssetItemComponentDetail.LinkedAssetItem, JsonDataSB, "LinkedItemFields", CurrentLanguageID, previewVersionId);
                    }
                    JsonDataSB.Append("\"" + "PlaceholderPath" + "\"" + ":" + "\"" + AssetItemComponentDetail.PlaceholderPath + "\",");
                    if (AssetItemComponentDetail != null && AssetItemComponentDetail.PlaceholderPath != string.Empty)
                    {
                        //GetAssetData(AssetItemComponentDetail.PlaceholderPath, JsonDataSB, "PlaceholderFields", CurrentLanguageID, defaultVersionID);
                        GetAssetData(AssetItemComponentDetail.PlaceholderPath, JsonDataSB, "PlaceholderFields", defaultLanguageID, defaultVersionID);
                        
                    }
                    JsonDataSB.Append("\"field\":\"none\"},");
                }
                JsonDataSB.Append("{}]");

            }
           

                JsonDataSB.Append("}");


            string JsonData = JsonDataSB.ToString();
            string JsonDataS = JsonConvert.SerializeObject(JsonData);
           // string JsonDataD = JsonConvert.DeserializeObject(JsonData);
            //string JsonDataD = JsonConvert.DeserializeObject<string>(JsonData);


            //JSON.stringify(JsonData);
            //dynamic dynamicObjectN = JsonData;
            //dynamic dynamicObjectN = JObject.Parse(JsonDataD);

            dynamic dynamicObjectN = JObject.Parse(JsonData);

           // dynamic dynamicObject = JsonSerializer.Deserialize<ExpandoObject>(JsonData);

           // dynamic dynamicObject1 = JsonSerializer.Deserialize<dynamic>(JsonData);

            // string json = "{ 'Name': 'John Doe', 'Age': 30, 'Address': { 'City': 'New York' } }";
            string SquidGame = @"
                                {
                                    ""Name"": ""Squid Game"",
                                    ""Genre"": ""Thriller"",
                                    ""Rating"": {
                                        ""Imdb"": 8.1,
                                        ""Rotten Tomatoes"": 0.94
                                    },
                                    ""Year"": 2021,
                                    ""Stars"": [""Lee Jung-jae"", ""Park Hae-soo""],
                                    ""Language"": ""Korean"",
                                    ""Budget"": ""$21.4 million""
                                }";

            // Deserialize into a dynamic object
            //var jsonString = MovieStats.SquidGame;
            //var dynamicObject = JsonSerializer.Deserialize<dynamic>(SquidGame);

            // dynamic dynamicObject = JsonSerializer.Deserialize<ExpandoObject>(SquidGame);
            // Directly access properties
            // string name = Convert.ToString(dynamicObject.Name);
            // string Genre = Convert.ToString(dynamicObject.Genre);
            //string Imdb = Convert.ToString(dynamicObject.Rating.Imdb);

            //Console.WriteLine($"{name} ({age}) lives in {city}.");
            return dynamicObjectN;

        }
        public async Task IfModeIsContentManagement(HomeViewModel HomeViewModel, bool isContentDeliveryError, int PageItemID, string CurrentLanguageID, string CurrentVersionID)
        {

            //ViewData["SelectedLayout"] = "_MasterLayout";

            PageItemModel PageItemModel = new PageItemModel();
            if (isContentDeliveryError)
            {
                PageItemModel = MockData.GeneratePageItemModel(3);
            }
            else
            {
                if (!String.IsNullOrEmpty(PageItemID.ToString()))
                {
                    string project = PageItemID.ToString();
                    if (project == "2") { PageItemModel = MockData.GeneratePageItemModel(2); }
                    else if (project == "1") { PageItemModel = MockData.GeneratePageItemModel(1); }
                    else if (project == "3") { PageItemModel = MockData.GeneratePageItemModel(3); }
                    else { PageItemModel = MockData.GeneratePageItemModel(Convert.ToInt32(1)); }
                }
                else
                {
                    PageItemModel = MockData.GeneratePageItemModel(Convert.ToInt32(1));
                }
            }

            //******************* For serialize or de-serialize json 
            //string jsonString = JsonConversion.SerializeJson(PageItemModel);
            //PageItemModel PageItemModel2  = JsonConversion.DeserializeHugeJson(jsonString);
            //*************

            // PageItemModel PageItemModel = MockData.GeneratePageItemModel(1);


           // dynamic dynamicObject = JsonToModel(HomeViewModel.BrowserUrl.Replace("http://localhost:5287", ""));
            //dynamic dynamicObject = JsonToModel(HomeViewModel.BrowserUrl.Replace("https://vjoshi-001-site1.dtempurl.com", ""));
            dynamic dynamicObject = JsonToModel(HomeViewModel.BrowserUrl.Replace(_options.CurrnetDomainUrl, ""), CurrentLanguageID, CurrentVersionID);


            dynamic AssetFieldsModel = null;
            string MasterPageLayout = string.Empty;
            string dynamicContent = string.Empty;

           string assetItemId = dynamicObject.AssetItemID;
            string isRenderDynamic = "false";
            // string AssetItemID = dynamicObject.GetProperty("AssetItemID").GetString();
            if (dynamicObject.AssetFields != null)
            {
                 AssetFieldsModel = dynamicObject.AssetFields;



                string Title = AssetFieldsModel.Title;
                
                string ArticleShortDescription = AssetFieldsModel.ArticleShortDescription;
                string assetID = dynamicObject.AssetItemID;
                // string Title = AssetFieldsElement.GetProperty("Title").GetString();
                isRenderDynamic = dynamicObject.IsRenderDynamic;
                string masterlayoutpath = dynamicObject.MasterPageLayoutPath;
                 MasterPageLayout = dynamicObject.MasterLayout;
                dynamicContent= dynamicObject.DynamicContent;

                string IsPageItem = dynamicObject.IsPageItem;
            }

            if (dynamicObject.ComponentPresentations != null)
            {

                foreach (var node in dynamicObject.ComponentPresentations)
                {
                    string ComponentPath = node.ComponentPath;
                }
            }

            StringBuilder htmlContentMaster = new StringBuilder();

            if (AssetFieldsModel != null)
            {
                if (isRenderDynamic =="true")
                {
                    //var inMemoryProvider = new InMemoryFileProvider();
                    //_inMemoryProvider.AddTemplate("/Views/Dynamic/CustomTemplate.cshtml", "<h1>Dynamically call view -- Hello @Model.Title</h1>");
                    var uniqueKey = $"MyMasterView_{Guid.NewGuid()}";
                    uniqueKey = "/" + uniqueKey + ".cshtml";
                    _inMemoryProvider.AddTemplate(uniqueKey, dynamicContent);
                    htmlContentMaster = new StringBuilder(await _viewRenderService.RenderToStringAsync(uniqueKey, AssetFieldsModel));
                  
                    _inMemoryProvider.RemoveTemplate(uniqueKey);
                    //_inMemoryProvider.AddTemplate("/Views/Dynamic/CustomTemplateMaster.cshtml", dynamicContent);
                    //htmlContentMaster = new StringBuilder(await _viewRenderService.RenderToStringAsync("/Views/Dynamic/CustomTemplateMaster.cshtml", AssetFieldsModel));
                    //_inMemoryProvider.RemoveTemplate("/Views/Dynamic/CustomTemplateMaster.cshtml");
                

                }
                else
                {
                    htmlContentMaster = new StringBuilder(await _viewRenderService.RenderToStringAsync(MasterPageLayout, AssetFieldsModel));
                }

                
                // 2. You can now pass this virtual path to your normal IRazorViewEngine renderer
               
               
               // htmlContentMaster = new StringBuilder(await _viewRenderService.RenderToStringAsync(MasterPageLayout, AssetFieldsModel));
            }
            else
            {
                 htmlContentMaster = new StringBuilder("<h1>The web server reached the correct site, but it cannot locate the specific page you requested.<h1> <h3>It might be due to  MASTER rendering has not been associated with it.Please check on page section of page under content management.<h3>");
            }


            //List<ComponenetDetailsModel> ComponenetDetailsModel = PageItemModel.ComponenetDetails;

            List<PageSectionContent> PageSectionContent = new List<PageSectionContent>();
            if (dynamicObject.ComponentPresentations != null)
            {
                foreach (var node in dynamicObject.ComponentPresentations)
                {
                    if (node.ViewPath != null && node.ViewPath != string.Empty)
                    {
                        if (node.IsRenderDynamic == "true")
                        {
                            //var inMemoryProvider = new InMemoryFileProvider();
                            //_inMemoryProvider.AddTemplate("/Views/Dynamic/CustomTemplate.cshtml", "<h1>Dynamically call view -- Hello @Model.Title</h1>");
                           string dynamicSubContent= node.DynamicContent;


                            var uniqueKey = $"MyView_{Guid.NewGuid()}";
                            uniqueKey = "/"+ uniqueKey + ".cshtml";
                            _inMemoryProvider.AddTemplate(uniqueKey, dynamicSubContent);
                            string htmlContent = await _viewRenderService.RenderToStringAsync(uniqueKey, node);
                            // _inMemoryProvider.RemoveTemplate("/Views/Dynamic/CustomViewTemplateDetails.cshtml");
                            //_inMemoryProvider.AddTemplate("/Dynamic" + node.ViewPath, dynamicSubContent);
                            // htmlContentMaster = new StringBuilder(await _viewRenderService.RenderToStringAsync("/Views/Dynamic/CustomViewTemplate.cshtml", node));
                            // string htmlContent = await _viewRenderService.RenderToStringAsync("/Dynamic" + node.ViewPath, node);
                            _inMemoryProvider.RemoveTemplate(uniqueKey);
                         
                            Utility.AddOnPlaceholderCollectionDynamic(PageSectionContent, node, htmlContent);
                        }
                        else
                        {
                            string viewpath = node.ViewPath;
                            string htmlContent = await _viewRenderService.RenderToStringAsync(viewpath, node);
                            // Utility.AddOnPlaceholderCollection(PageSectionContent, item, htmlContent);
                            Utility.AddOnPlaceholderCollectionDynamic(PageSectionContent, node, htmlContent);
                        }


                    }
                    if (node.ControllerName != null && node.ControllerName != string.Empty)
                    {

                        string controllername = node.ControllerName;
                        string controlleraction = node.ControllerAction;

                        object?[] parameters = new object?[] { (string)node.AreaName, (string)node.AreaEndpoint, (string)node.AreaEndpointDataType, (string)node.AreaHttpMethod, (string)node.AreaEndpointRequestData , (string)node.ControllerViewPath };

                        Task<String> htmlContent = _controllerRenderService.InvokeDynamicController(controllername, controlleraction, parameters);
                        string resulthtml = await htmlContent;
                        // Utility.AddOnPlaceholderCollection(PageSectionContent, item, resulthtml);
                        Utility.AddOnPlaceholderCollectionDynamic(PageSectionContent, node, resulthtml);

                    }
                }
                if (PageSectionContent != null && htmlContentMaster.ToString() != string.Empty)
                {
                    foreach (var itempsc in PageSectionContent)
                    {
                        htmlContentMaster.Replace(itempsc.PlaceholderName, itempsc.HtmlContent);
                    }
                }
            }
            
            HomeViewModel.ViewContent = htmlContentMaster.ToString();
            //if (!String.IsNullOrEmpty(HomeViewModel.WebsiteRootPath))
            //{
            //    HomeViewModel.ViewContent = GetPageContent(htmlContentMaster.ToString(), HomeViewModel.WebsiteRootPath);
            //}
            //else
            //{
            //    HomeViewModel.ViewContent = htmlContentMaster.ToString();
            //}

            if (!isContentDeliveryError)
            {
                if (!String.IsNullOrEmpty(HomeViewModel.WebsiteRootPath))
                {
                    HomeViewModel.ViewContent = GetPageContent(htmlContentMaster.ToString(), HomeViewModel.WebsiteRootPath);
                }
                SavePageEntireHtmlInDatabase(HomeViewModel);
            }

        }
        public string GetPageContent(string htmlContentMaster, string WebsiteRootPath)
        {
            string htmlfinalcontent = string.Empty;
            htmlfinalcontent = htmlContentMaster.Replace(WebsiteRootPath, string.Empty);
            return htmlfinalcontent;
        }
        public void IfModeIsContentDelivery(HomeViewModel HomeViewModel, string CurrentLanguageID, string CurrentVersionID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);

            List<DynamicContentModel> DynamicContentlist = dynamicContentDAL.GetPageContent(!String.IsNullOrEmpty(HomeViewModel.BrowserUrl) ? HomeViewModel.BrowserUrl : string.Empty, HomeViewModel.WebsiteLanguageID);
            if (DynamicContentlist != null && DynamicContentlist.Count > 0)
            {
                HomeViewModel.ViewContent = DynamicContentlist[0].PageContent;
            }
        }
        public void SavePageEntireHtmlInDatabase(HomeViewModel HomeViewModel)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<DynamicContentModel> DynamicContentlist = dynamicContentDAL.GetPageContent(HomeViewModel.BrowserInternalAssetPath, HomeViewModel.WebsiteLanguageID);
            if (DynamicContentlist != null && DynamicContentlist.Count == 0)
            {
                dynamicContentDAL.InsertPageContent(HomeViewModel.BrowserInternalAssetPath, HomeViewModel.ViewContent, HomeViewModel.WebsiteLanguageID);
            }
            else
            {
                dynamicContentDAL.UpdatePageContent(HomeViewModel.BrowserInternalAssetPath, HomeViewModel.ViewContent, HomeViewModel.WebsiteLanguageID);
            }
        }
    }
}
