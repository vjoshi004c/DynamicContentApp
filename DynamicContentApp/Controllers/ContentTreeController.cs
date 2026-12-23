using DynamicContentApp.DataLayer;
using  DynamicContentApp.Filters;
using DynamicContentApp.JSON;
using DynamicContentApp.Models;
using DynamicContentApp.Service;
using DynamicContentApp.Session;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace DynamicContentApp.Controllers
{
    public class ContentTreeController : BaseController
    {
        private readonly ILogger<BaseController> _logger;
        private readonly IViewRenderService _viewRenderService;
        private readonly IControllerRenderService _controllerRenderService;
        private readonly SystemConfigOptions _options;
        private readonly ICMSService _cmsService;

        //private string _connectionString = "Data Source=SQL1026;Initial Catalog=TestDCA;TrustServerCertificate=True;User ID=sa;Password=Wstinol1";
        private string _connectionString = "";//"Data Source=manyapc;Initial Catalog=TestDCA_V1;TrustServerCertificate=True;User ID=sa;Password=vpm031207";
        private readonly IConfiguration _configuration;
        private readonly InMemoryFileProvider _inMemoryProvider;
        public ContentTreeController(ILogger<BaseController> logger, IViewRenderService viewRenderService, IControllerRenderService controllerRenderService, IOptions<SystemConfigOptions> options, ICMSService cmsService, IConfiguration configuration, InMemoryFileProvider inMemoryProvider) : base(logger, viewRenderService, controllerRenderService)
        {
            _logger = logger;
            _viewRenderService = viewRenderService;
            _controllerRenderService = controllerRenderService;
            _options = options.Value;
            _cmsService = cmsService;
            _configuration = configuration;
            _connectionString = _configuration["ConnectionStrings:DefaultConnection"];
            _inMemoryProvider = inMemoryProvider;
        }
        [HttpPost]
        public async Task<IActionResult> UploadAndSave(IFormFile uploadedFile, string assetFieldID , string assetSchemaID, string assetItemID, string schemaPath)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
            {
                return Json(new { message = "No file data received." });
            }

            try
            {
                // 1. Read file info and convert content to a byte array 
                string fileName = Path.GetFileName(uploadedFile.FileName);
                string contentType = uploadedFile.ContentType;
                byte[] fileData;

                using (var targetMemoryStream = new MemoryStream())
                {
                    await uploadedFile.CopyToAsync(targetMemoryStream);
                    fileData = targetMemoryStream.ToArray();
                }

                // 2. Perform parameterized SQL command execution to save records safely
                //string query = "INSERT INTO AssetMediaUploadedFiles (FileName, ContentType, FileData, AssetItemID, AssetItemFieldID, SchemaFieldID) VALUES (@FileName, @ContentType, @FileData,@AssetItemID, @AssetItemFieldID, @SchemaFieldID)";
                string fileurl  = schemaPath + "/" + fileName + "?assetItemID=" + assetItemID + "&assetItemFieldID=" + assetFieldID + "&schemaFieldID=" + assetSchemaID;

                DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
                string isInsertSuccess = dynamicContentDAL.UploadAndSave(fileurl, contentType, fileData, assetItemID, assetFieldID, assetSchemaID);
                
                if (isInsertSuccess!= string.Empty)
                {
                    return Json(new { message = "File successfully uploaded!", fileurl = fileurl, assetFieldID = isInsertSuccess });
                }
                else
                {
                    return Json(new { message = $"Server error processing file" });
                }
                //using (SqlConnection connection = new SqlConnection(_connectionString));
                //{
                //    using (SqlCommand command = new SqlCommand(query, connection))
                //    {
                //        //command.Parameters.AddWithValue("@FileName", schemaPath +"/" + fileName+ "? assetItemID= " + assetItemID + "&assetItemFieldID= "+assetFieldID + "&schemaFieldID= " + assetSchemaID);
                //        command.Parameters.AddWithValue("@FileName", fileurl);

                //        command.Parameters.AddWithValue("@ContentType", contentType);
                //        command.Parameters.AddWithValue("@FileData", fileData); // Maps directly to VARBINARY(MAX)
                //        command.Parameters.AddWithValue("@AssetItemID", assetItemID);
                //        command.Parameters.AddWithValue("@AssetItemFieldID", assetFieldID);
                //        command.Parameters.AddWithValue("@SchemaFieldID", assetSchemaID);

                //        await connection.OpenAsync();
                //        await command.ExecuteNonQueryAsync();
                //    }
                //}

               // return Json(new { message = "File successfully uploaded!", fileurl = fileurl });
            }
            catch (Exception ex)
            {
                throw ex;
                //return Json(new { message = $"Server error processing file: {ex.Message}" });
            }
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
                        JsonDataSB.Append("\""+ AssetItemFieldDetail.AssetFieldName + "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                    }
                    //JsonDataSB.Append("\"field\":\"none\"},");
                }

            }
        }

        //[HttpGet]
        //public IActionResult JsonToModelByID(string AssetItemID)
        //{



        //    string AssetItemPathNew = string.Empty;
        //    string jsonOutput = string.Empty;
        //    DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
        //    List<SchemaModel> SchemaModellist = dynamicContentDAL.GetSchema(AssetItemID);
        //    string AssetItemPath = string.Empty;

        //    if (SchemaModellist != null && SchemaModellist.Count > 0)
        //    {
        //        foreach (SchemaModel item in SchemaModellist)
        //        {
        //            AssetItemPath = item.SchemaPath;

        //        }

        //    }


        //    if (AssetItemIDNew != string.Empty && AssetItemPath != string.Empty )
        //    {
        //        // await _cmsService.IfModeIsContentManagement(HomeViewModel, false, PageItemID );
        //        CMSServiceDynamic CMSServiceDynamic = new CMSServiceDynamic(null, _viewRenderService, _controllerRenderService, _options, _configuration, _inMemoryProvider);

        //        dynamic dynamicObject = CMSServiceDynamic.JsonToModel(AssetItemPath);

        //        // jsonOutput = JsonConvert.SerializeObject(dynamicObject);
        //        jsonOutput = dynamicObject.ToString(Formatting.Indented);
        //        // return Json(dynamicObject);
        //        return Ok(jsonOutput);
        //    }
        //    else
        //    {
        //        return Ok("AssetItmeID is not available in current URL");
        //    }
        //}
        // sample urls to test 
        //http://localhost:5287/CONTENTTREE/GetPageAssetAsJson?AssetItemID=DF43F6E1-53D1-4104-9BD0-877C9EFAB057
        //http://localhost:5287/CONTENTTREE/GetPageAssetAsJson?AssetItemPath=/UniversalCMS/Content/ArticleSite
        [HttpGet]
        public IActionResult GetPageAssetAsJson(string AssetItemPath, string AssetItemID, string CurrentLanguageID, string CurrentVersionID) 
        {
            string jsonOutput = string.Empty;
            string AssetItemIDNew = string.Empty;
            string AssetItemPathNew = string.Empty;
            string AssetItemSchemaMapped= string.Empty;
            if (!String.IsNullOrEmpty(HttpContext.Request.Query["AssetItemID"]))
            {
                AssetItemIDNew = HttpContext.Request.Query["AssetItemID"].ToString();

                DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);

                List<AssetItemModel> AssetItemModelList = dynamicContentDAL.GetSchemaByAssetID(AssetItemIDNew);
                if (AssetItemModelList != null && AssetItemModelList.Count > 0)
                {
                    foreach (AssetItemModel item in AssetItemModelList)
                    {
                        AssetItemSchemaMapped = item.AssetItemSchemaMapped;

                    }

                }

                if (AssetItemSchemaMapped != string.Empty)
                {
                    List<SchemaModel> SchemaModellist = dynamicContentDAL.GetSchema(AssetItemSchemaMapped, CurrentLanguageID, CurrentVersionID);
                   // List<SchemaModel> SchemaModellist = dynamicContentDAL.GetSchema(AssetItemSchemaMapped, null, null);
                    if (SchemaModellist != null && SchemaModellist.Count > 0)
                    {
                        foreach (SchemaModel item in SchemaModellist)
                        {
                            AssetItemPathNew = item.SchemaPath;
                        }
                    }
                }
                if (AssetItemPathNew == string.Empty)
                {
                    return Ok("Passing AssetItemID parameter is either invalid or not existed.");
                }


               
            }

            if (!String.IsNullOrEmpty(HttpContext.Request.Query["AssetItemPath"]))
            {
                AssetItemPathNew = HttpContext.Request.Query["AssetItemPath"].ToString();
                if (AssetItemPathNew == string.Empty)
                {
                    return Ok("Passing AssetItemPath parameter is either invalid or not existed.");
                }
            }

            if (AssetItemPathNew != string.Empty)
            {
                // await _cmsService.IfModeIsContentManagement(HomeViewModel, false, PageItemID );
                CMSServiceDynamic CMSServiceDynamic = new CMSServiceDynamic(null, _viewRenderService, _controllerRenderService, _options, _configuration, _inMemoryProvider);

                dynamic dynamicObject = CMSServiceDynamic.JsonToModel(AssetItemPathNew, CurrentLanguageID, CurrentVersionID);

                // jsonOutput = JsonConvert.SerializeObject(dynamicObject);
                jsonOutput = dynamicObject.ToString(Formatting.Indented);
                // return Json(dynamicObject);
                return Ok(jsonOutput);
            }
            else
            {
                return Ok("AssetItemID or AssetItmePath  is not available in current URL");
            }

            //  return Json(dynamicObject.ToString());

            //const obj = JSON.parse(jsonString);
            //string minifiedJson = jsonObject.ToString(Formatting.None);

        }
            [HttpGet]
        public IActionResult JsonToModel_old(string CurrentLanguageID, string CurrentVersionID)
        {

            string AssetItemPath = "/UniversalCMS/Content/ArticleSite";
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            StringBuilder JsonDataSB = new StringBuilder();
            JsonDataSB.Append("{");


            List<PageItemMasterDetailsModel> PageItemMasterDetails = dynamicContentDAL.GetPageItemMasterDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (PageItemMasterDetails != null && PageItemMasterDetails.Count > 0)
            {
                
                foreach (var PageItemMasterDetail in PageItemMasterDetails)
                {
                    JsonDataSB.Append("\"AssetItemID\"" +":"+ "\""+ PageItemMasterDetail.AssetItemID +"\",");
                    JsonDataSB.Append("\"IsPageItem\"" + ":" + "\"" + PageItemMasterDetail.IsPageItem + "\",");
                    JsonDataSB.Append("\"MasterPageLayoutPath\"" + ":" + "\"" + PageItemMasterDetail.MasterPageLayoutPath + "\",");
                    JsonDataSB.Append("\"SchemaID\"" + ":" + "\"" + PageItemMasterDetail.SchemaID + "\",");
                    JsonDataSB.Append("\"ItemName\"" + ":" + "\"" + PageItemMasterDetail.ItemName + "\",");
                    JsonDataSB.Append("\"ItemPath\"" + ":" + "\"" + PageItemMasterDetail.ItemPath + "\",");
                }
               
            }
            List<AssetItemFieldDetailsModel> AssetItemFieldDetails = dynamicContentDAL.GetAssetItemFieldDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (AssetItemFieldDetails != null && AssetItemFieldDetails.Count >0)
            {
                JsonDataSB.Append("\"" + "AssetFields" + "\"" + ":" + "{");
                foreach (var AssetItemFieldDetail in AssetItemFieldDetails)
                {
                    JsonDataSB.Append("\""+ AssetItemFieldDetail .AssetFieldName+ "\"" + ":" + "\"" + AssetItemFieldDetail.AssetFieldValue + "\",");
                }
                JsonDataSB.Append("\"field\":\"none\"},");
            }
           
            List<AssetItemComponentDetailsModel> AssetItemComponentDetails = dynamicContentDAL.GetAssetItemComponentDetails(AssetItemPath, CurrentLanguageID, CurrentVersionID);
            if (AssetItemComponentDetails != null && AssetItemComponentDetails.Count >0)
            {
                JsonDataSB.Append("\"" + "ComponentPresentations" + "\"" + ":" + "[");
                foreach (var AssetItemComponentDetail in AssetItemComponentDetails)
                {
                    JsonDataSB.Append( "{");
                    JsonDataSB.Append("\"" + "ComponentPath" + "\"" + ":" + "\"" + AssetItemComponentDetail.ComponentPath + "\",");
                    if (AssetItemComponentDetail != null && AssetItemComponentDetail.ComponentPath != string.Empty)
                    {
                        GetAssetData(AssetItemComponentDetail.ComponentPath, JsonDataSB, "ComponentFields", CurrentLanguageID, CurrentVersionID);
                    }
                    JsonDataSB.Append("\"" + "LinkedAssetItem" + "\"" + ":" + "\"" + AssetItemComponentDetail.LinkedAssetItem + "\",");
                    if (AssetItemComponentDetail != null && AssetItemComponentDetail.LinkedAssetItem != string.Empty)
                    {
                        GetAssetData(AssetItemComponentDetail.LinkedAssetItem, JsonDataSB, "LinkedItemFields", CurrentLanguageID, CurrentVersionID);
                    }
                    JsonDataSB.Append("\"" + "PlaceholderPath" + "\"" + ":" + "\"" + AssetItemComponentDetail.PlaceholderPath + "\",");
                    if (AssetItemComponentDetail != null && AssetItemComponentDetail.PlaceholderPath != string.Empty)
                    {
                        GetAssetData(AssetItemComponentDetail.PlaceholderPath, JsonDataSB, "PlaceholderFields", CurrentLanguageID, CurrentVersionID );
                    }
                    JsonDataSB.Append("\"field\":\"none\"},");
                }
                JsonDataSB.Append("{}]");


            }
            JsonDataSB.Append("}");

            string JsonData = JsonDataSB.ToString();

            dynamic dynamicObjectN= JObject.Parse(JsonData);

           // dynamic dynamicObject = JsonSerializer.Deserialize<ExpandoObject>(JsonData);

            //dynamic dynamicObject1 = JsonSerializer.Deserialize<dynamic>(JsonData);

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
            return View(dynamicObjectN);
            
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult SchemaManagerIndex()
        {
            return View();
        }
        [HttpGet]
        public IActionResult MediaManagerIndex()
        {
            return View();
        }
        [HttpGet]
        public IActionResult LayoutMangerIndex()
        {
            return View();
        }
        

        [HttpGet]
        public IActionResult GetAssetComponentDetails(string AssetItemComponentID, string AssetItemID)
        {

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<AssetComponentModel> ContentTreeModellist = dynamicContentDAL.GetAssetComponentDetails( AssetItemComponentID,  AssetItemID);
            if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            {

            }
            return Ok(ContentTreeModellist);
        }
        public IActionResult SaveAssetComponentDetails(string AssetItemComponentID,string AssetItemID, string ComponentPath, string LinkedAssetItem, string PlaceholderPath)
        {
            ;
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //AssetItemComponentID = string.Empty;
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.SaveAssetComponentDetails(AssetItemComponentID,  AssetItemID,  ComponentPath,  LinkedAssetItem,  PlaceholderPath);
            if (isInsertSuccess) { return Ok(true);  }
            else { return Ok(false); }
        }
        public IActionResult SaveComponentSortOrder(string AssetItemComponentID, string AssetItemID, string ComponentPath, string LinkedAssetItem, string PlaceholderPath, string MoveOrder)
        {
            ;
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //AssetItemComponentID = string.Empty;
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.SaveComponentSortOrder(AssetItemComponentID, AssetItemID, ComponentPath, LinkedAssetItem, PlaceholderPath, MoveOrder);
            if (isInsertSuccess) { return Ok(true); }
            else { return Ok(false); }
        }
        [HttpGet]
        public IActionResult DeleteAssetComponentDetails(string AssetItemComponentID )
        {
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            SchemaDeleteModel SchemaDeleteModel = dynamicContentDAL.DeleteAssetComponentDetails(AssetItemComponentID);
            return Ok(SchemaDeleteModel);
          
        }

        [HttpGet]
        public IActionResult GetAssetMasterLayoutDetails( string AssetItemID)
        {

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<AssetMasterLayoutModel> ContentTreeModellist = dynamicContentDAL.GetAssetMasterLayoutDetails( AssetItemID);
            if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            {

            }
            return Ok(ContentTreeModellist);
        }
        public IActionResult SaveAssetMasterLayoutDetails(string AssetItemID, bool IsItemPageType, string MasterpagePath)
        {
            ;
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.SaveAssetMasterLayoutDetails( AssetItemID,  IsItemPageType,  MasterpagePath);

            if (isInsertSuccess) { return Ok(true); }
            else  { return Ok(false);  }
        }
        [HttpPost]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult SaveAssetFieldsData([FromBody] List<AssetFieldsDataModel> AssetFieldsData)
        {
            SchemaInsertModel SchemaInsertModel = new SchemaInsertModel();
            string isInsertSuccess = string.Empty;
            try
            {
                if (AssetFieldsData == null || AssetFieldsData.Count == 0)
                {
                    return Ok(false);
                }
                foreach (var AssetFieldsItem in AssetFieldsData)
                {
                    string AssetItemID = AssetFieldsItem.AssetItemID;
                    string AssetItemSchemaID = AssetFieldsItem.AssetItemSchemaID;
                    string SchemaFieldID = AssetFieldsItem.SchemaFieldID;
                    string AssetFieldID = AssetFieldsItem.AssetFieldID;
                    string AssetFieldValue = AssetFieldsItem.AssetFieldValue;
                    DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
                     isInsertSuccess = dynamicContentDAL.SaveAssetFields(AssetItemID, AssetItemSchemaID, "", SchemaFieldID, AssetFieldID, AssetFieldValue);
                }
                return Ok(true);
                //if (isInsertSuccess != string.Empty)
                //{
                //    SchemaInsertModel.NewSchemaId = isInsertSuccess;
                //    SchemaInsertModel.Status = true;

                //    return Ok(SchemaInsertModel);
                //}
                //else
                //{
                //    SchemaInsertModel.NewSchemaId = string.Empty;
                //    SchemaInsertModel.Status = true;
                //    return Ok(SchemaInsertModel);
                //}
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }


        }
        //[HttpGet("Index/{SchemaID}")]
        public  IActionResult GetChildSchema(string SchemaID)
        {
            if (String.IsNullOrEmpty(SchemaID))
            {
                SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            }
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<ContentTreeModel> ContentTreeModellist = dynamicContentDAL.GetContentTreeItems(SchemaID);
            if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            {
               
            }
            return Ok(ContentTreeModellist);
        }
        public IActionResult GetSearchResults(string SearchType, string SearchValue, string AssetItemTreeID)
        {
           
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<SearchResultsModel> SearchResultsllist = dynamicContentDAL.GetSearchResults(SearchType, SearchValue, AssetItemTreeID);
            if (SearchResultsllist != null && SearchResultsllist.Count == 0)
            {

            }
            return Ok(SearchResultsllist);
        }
        
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetAssetItemDetails(string AssetItemID, string AssetItemSchemaID, string AssetItemTreeeID, string SchemaFieldID, string AssetFieldID, string AssetFieldValue)
        {
            
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<AssertFieldsModel> ContentTreeModellist = dynamicContentDAL.GetAssetItemDetails(AssetItemID,  AssetItemSchemaID,  AssetItemTreeeID,  SchemaFieldID,  AssetFieldID,  AssetFieldValue);
            if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            {

            }
            return Ok(ContentTreeModellist);
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult SaveSchema( string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string FieldDataSourcePath)
        {
            SchemaInsertModel SchemaInsertModel = new SchemaInsertModel();
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //if (String.IsNullOrEmpty(SchemaID))
            //{
            //    SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
           string  isInsertSuccess = dynamicContentDAL.InsertSchema( SchemaName,  SchemaPath,  SchemaParent, AssetTypeID, FieldDataSourcePath);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            if (isInsertSuccess!= string.Empty)
            {
                SchemaInsertModel.NewSchemaId = isInsertSuccess;
                SchemaInsertModel.Status = true;
              
                return Ok(SchemaInsertModel);
            }
            else
            {
                SchemaInsertModel.NewSchemaId = string.Empty;
                SchemaInsertModel.Status = true;
                return Ok(SchemaInsertModel);
            }
        }

       
        public IActionResult SaveSchemaField(string SchemaID, string SchemaName, string SchemaFieldType)
        {
            ;
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //if (String.IsNullOrEmpty(SchemaID))
            //{
            //    SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.InsertSchemaField(SchemaID, SchemaName, SchemaFieldType);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            if (isInsertSuccess)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }


        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult UpdateSchema(string SchemaID,  string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string FieldDataSourcePath)
        {
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //if (String.IsNullOrEmpty(SchemaID))
            //{
            //    SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.UpdateSchema(SchemaID ,SchemaName, SchemaPath, SchemaParent,  AssetTypeID, FieldDataSourcePath);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            if (isInsertSuccess)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult UpdateAssetItemSchema(string SchemaID, string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string AssetItemSchema, string AssetItemSchemaMapped)
        {
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //if (String.IsNullOrEmpty(SchemaID))
            //{
            //    SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.UpdateAssetItemSchema(SchemaID, SchemaName, SchemaPath, SchemaParent, AssetTypeID, AssetItemSchema, AssetItemSchemaMapped);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            if (isInsertSuccess)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }
        
            public IActionResult SetPreviewVersion(string CurrentSelectAssetItem, string CurrentLanguageID, string DefaultLanguageID, int PreviewVersion)
        {
            NewVersionInsertModel newVersionInsertModel = new NewVersionInsertModel();
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            // string DefaultLanguageID = _configuration["DefaultLanguageID"];
            string isPreviewVersion = dynamicContentDAL.SetPreviewVersion(CurrentSelectAssetItem, CurrentLanguageID, DefaultLanguageID, PreviewVersion);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            //if (isInsertSuccess)
            //{
            //    return Ok(true);
            //}
            //else
            //{
            //    return Ok(false);
            //}
            if (isPreviewVersion != string.Empty)
            {
                newVersionInsertModel.PreviewVersionId = isPreviewVersion;
                newVersionInsertModel.Status = true;

                return Ok(newVersionInsertModel);
            }
            else
            {
                newVersionInsertModel.PreviewVersionId = string.Empty;
                newVersionInsertModel.Status = true;
                return Ok(newVersionInsertModel);
            }
        }
        public NewVersionInsertModel GetPreviewVersion(string AssetItemPath, string CurrentLanguageID, string DefaultLanguageID, int PreviewVersion)
        {
            NewVersionInsertModel newVersionInsertModel = new NewVersionInsertModel();
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            // string DefaultLanguageID = _configuration["DefaultLanguageID"];
            string isPreviewVersion = dynamicContentDAL.GetPreviewVersion(AssetItemPath, CurrentLanguageID, DefaultLanguageID, PreviewVersion);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            //if (isInsertSuccess)
            //{
            //    return Ok(true);
            //}
            //else
            //{
            //    return Ok(false);
            //}
            if (isPreviewVersion != string.Empty)
            {
                newVersionInsertModel.PreviewVersionId = isPreviewVersion;
                newVersionInsertModel.Status = true;

                return newVersionInsertModel;
            }
            else
            {
                newVersionInsertModel.PreviewVersionId = string.Empty;
                newVersionInsertModel.Status = true;
                return newVersionInsertModel;
            }
        }
        public IActionResult CreateNewVersion(string CurrentSelectAssetItem, string CurrentLanguageID, string DefaultLanguageID)
        {
            NewVersionInsertModel newVersionInsertModel = new NewVersionInsertModel();
            List <ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            // string DefaultLanguageID = _configuration["DefaultLanguageID"];
            string isInsertSuccess = dynamicContentDAL.CreateNewVersion(CurrentSelectAssetItem, CurrentLanguageID, DefaultLanguageID);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            //if (isInsertSuccess)
            //{
            //    return Ok(true);
            //}
            //else
            //{
            //    return Ok(false);
            //}
            if (isInsertSuccess != string.Empty)
            {
                newVersionInsertModel.NewVersionId = isInsertSuccess;
                newVersionInsertModel.Status = true;

                return Ok(newVersionInsertModel);
            }
            else
            {
                newVersionInsertModel.NewVersionId = string.Empty;
                newVersionInsertModel.Status = true;
                return Ok(newVersionInsertModel);
            }
        }
        public IActionResult DeleteVersion(string CurrentSelectAssetItem, string CurrentLanguageID, string DefaultLanguageID, string CurrentVersionID)
        {
            NewVersionInsertModel newVersionInsertModel = new NewVersionInsertModel();
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            // string DefaultLanguageID = _configuration["DefaultLanguageID"];
            string lastversionId = dynamicContentDAL.DeleteVersion(CurrentSelectAssetItem, CurrentLanguageID, DefaultLanguageID, CurrentVersionID);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            //if (isInsertSuccess)
            //{
            //    return Ok(true);
            //}
            //else
            //{
            //    return Ok(false);
            //}
            if (lastversionId != string.Empty)
            {
                newVersionInsertModel.LastVersionId = lastversionId;
                newVersionInsertModel.Status = true;

                return Ok(newVersionInsertModel);
            }
            else
            {
                newVersionInsertModel.LastVersionId = string.Empty;
                newVersionInsertModel.Status = true;
                return Ok(newVersionInsertModel);
            }
        }
        public IActionResult InsertAssetItemSchema(string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string AssetItemSchema, string AssetItemSchemaMapped, string CurrentLanguageID, string CurrentVersionID)
        {
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //if (String.IsNullOrEmpty(SchemaID))
            //{
            //    SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            bool isInsertSuccess = dynamicContentDAL.InsertAssetItemSchema(SchemaName, SchemaPath, SchemaParent, AssetTypeID, AssetItemSchema, AssetItemSchemaMapped, CurrentLanguageID, CurrentVersionID);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            if (isInsertSuccess)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }

        [HttpGet]
        //[AuthenticationCheckFilter]
        [TypeFilter(typeof(AuthenticationCheckFilter))] //Because the filter requires dependency injection, apply it using [TypeFilter].
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult DeleteSchema(string SchemaID)
        {
            List<ContentTreeModel> ContentTreeModellist = new List<ContentTreeModel>();
            //if (String.IsNullOrEmpty(SchemaID))
            //{
            //    SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            //bool isInsertSuccess = dynamicContentDAL.DeleteSchema(SchemaID);

            SchemaDeleteModel SchemaDeleteModel  = dynamicContentDAL.DeleteSchema(SchemaID);
            //if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            //{

            //}
            return Ok(SchemaDeleteModel);
            //if (isInsertSuccess)
            //{
            //    return Ok(true);
            //}
            //else
            //{
            //    return Ok(false);
            //}
        }


        
            [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetMediaImageUrl(string MediaAssetID, string CurrentLanguageID, int CurrentVersionID)
        {

            MediaModel mediaModel = new MediaModel();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<MediaModel> SchemaModellist = dynamicContentDAL.GetMediaImageUrl(MediaAssetID, CurrentLanguageID, CurrentVersionID);

            if (SchemaModellist != null && SchemaModellist.Count > 0)
            {
                foreach (MediaModel item in SchemaModellist)
                {
                    mediaModel.ID = item.ID;
                    mediaModel.MediaUrl = item.MediaUrl;
                }
            }
           // mediaModel.ID = MediaAssetID;
           // mediaModel.MediaUrl = "/UniversalCMS/Media/Icon/FolderIcon/Icon_Folder.png?assetItemID=0AD4EC76-B261-4E68-BF29-F2AF09D95ADC&assetItemFieldID=5676200E-321A-40E0-A36C-6DC4F5DF7E53&schemaFieldID=BB07F1FC-8F63-47BA-83FE-C60E60D115E4";
            return Ok(mediaModel);
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetSchema(string SchemaID, string CurrentLanguageID, string CurrentVersionID)
        {

           // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<SchemaModel> SchemaModellist = dynamicContentDAL.GetSchema(SchemaID,  CurrentLanguageID,  CurrentVersionID);
            string AssetItemPath = string.Empty;
            string AssetItemID = string.Empty;
            if (SchemaModellist != null && SchemaModellist.Count > 0)
            {
                foreach (SchemaModel item in SchemaModellist)
                {
                    AssetItemPath = item.SchemaPath;
                    AssetItemID = item.ID;
                }

            }
           string AssetItemTreeID = SchemaID;
            if (AssetItemPath != string.Empty && AssetItemID != string.Empty)
            {
                bool updateStatus = dynamicContentDAL.UpdateAssetItemPath(AssetItemID, AssetItemPath, AssetItemTreeID);
            }

            return Ok(SchemaModellist);
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetSchemaDynamic(string SchemaID, string ControllerViewPath)
        {

            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            SchemaModel schemaModel = new SchemaModel();
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            //List<SchemaModel> SchemaModellist = dynamicContentDAL.GetSchema(AssetItemSchemaMapped, $('#hdn_CurrentLanguage_ID').val(), $('#hdn_CurrentVersion_ID').val());
            List<SchemaModel> SchemaModellist = dynamicContentDAL.GetSchema(SchemaID, null, null);
            string AssetItemPath = string.Empty;
            string AssetItemID = string.Empty;
            if (SchemaModellist != null && SchemaModellist.Count > 0)
            {
                foreach (SchemaModel item in SchemaModellist)
                {
                    schemaModel.ID = item.ID;
                    schemaModel.AssetItemSchemaPath = item.AssetItemSchemaPath;
                    schemaModel.SchemaName = item.SchemaName;
                    schemaModel.AssetTypeID = item.AssetTypeID;
                    schemaModel.AssetItemTreeeID = item.AssetItemTreeeID;
                    schemaModel.ParentID = item.ParentID;
                    schemaModel.SchemaPath = item.SchemaName;
                }

            }
            string AssetItemTreeID = SchemaID;  
            if (AssetItemPath != string.Empty && AssetItemID != string.Empty)
            {
                bool updateStatus = dynamicContentDAL.UpdateAssetItemPath(AssetItemID, AssetItemPath, AssetItemTreeID);
            }

            string htmlContent =  _viewRenderService.RenderToStringAsync(ControllerViewPath, schemaModel).Result;

            DynamicControllerViewModel DynamicControllerViewModel = new DynamicControllerViewModel();
            DynamicControllerViewModel.ResultHtmlContent = htmlContent;
            return Ok(DynamicControllerViewModel);
        }
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetFieldType()
        {

            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<SchemaFieldType> SchemaFieldTypeList = dynamicContentDAL.GetFieldType();
            if (SchemaFieldTypeList != null && SchemaFieldTypeList.Count == 0)
            {

            }
            return Ok(SchemaFieldTypeList);
        }
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetLanguages()
        {
           
            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<LanguageModel> LanguageList = dynamicContentDAL.GetLanguages();
            if (LanguageList != null && LanguageList.Count == 0)
            {

            }
            return Ok(LanguageList); 
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetVersions(string CurrentSelectAssetItem, string CurrentLanguage_ID)
        {

            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            if (String.IsNullOrEmpty(CurrentSelectAssetItem))   
            {
                CurrentSelectAssetItem = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            }
            if (CurrentSelectAssetItem == "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE" )
            {
                CurrentLanguage_ID = "ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23";
            }

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<VersionModel> VersionList = dynamicContentDAL.GetVersions( CurrentSelectAssetItem,  CurrentLanguage_ID);
            if (VersionList != null && VersionList.Count == 0)
            {

            }
            return Ok(VersionList);
        }
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetLastVersion(string CurrentSelectAssetItem, string CurrentLanguage_ID)
        {

            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //if (String.IsNullOrEmpty(CurrentSelectAssetItem))
            //{
            //    CurrentSelectAssetItem = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            //}
            //if (CurrentSelectAssetItem == "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE")
            //{
            //    CurrentLanguage_ID = "ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23";
            //}

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<VersionModel> VersionList = dynamicContentDAL.GetLastVersion(CurrentSelectAssetItem, CurrentLanguage_ID);
            if (VersionList != null && VersionList.Count == 0)
            {

            }
            return Ok(VersionList);
        }
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult setLanguages(string SelectedLanguageID, string SelectedLanguageText, string CurrentSelectAssetItem)
        {
            try
            {
                LanguageModel languageModel = new LanguageModel();
                if(SelectedLanguageID =="0")
                {
                    SelectedLanguageID = "ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23";
                    SelectedLanguageText = "English_UnitedStates_en-US";
                }
                languageModel.ID = SelectedLanguageID;
                languageModel.Language = SelectedLanguageText;
                languageModel.AssetItemId = CurrentSelectAssetItem;

                HttpContext.Session.SetObject("CurrentLanguage", languageModel);
                var language = HttpContext.Session.GetObject<LanguageModel>("CurrentLanguage");

                return Ok(true);
               
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
        }
        
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult setVersion(string SelectedVersionID, string SelectedVersionText, string CurrentSelectAssetItem)
        {
            try
            {
                VersionModel versionModel = new VersionModel();
                if(SelectedVersionID =="0")
                {
                    SelectedVersionID = "1";
                    SelectedVersionText = "Version 1";
                }
                versionModel.ID = SelectedVersionID;
                versionModel.Number = SelectedVersionID;
                versionModel.Text = SelectedVersionText;
                versionModel.AssetItemId = CurrentSelectAssetItem;

                HttpContext.Session.SetObject("CurrentVersion", versionModel);
                var version = HttpContext.Session.GetObject<VersionModel>("CurrentVersion");

                return Ok(true);
               
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
        }
        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetFieldTypeBasedOnPath(string SchemaPath)
        {

            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<SchemaFieldType> SchemaFieldTypeList = dynamicContentDAL.GetFieldTypeBasedOnPath(SchemaPath);
            if (SchemaFieldTypeList != null && SchemaFieldTypeList.Count == 0)
            {

            }
            return Ok(SchemaFieldTypeList);
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetDropdownData(string SchemaFieldID, string CurrentLanguageID, string CurrentVersionID)
        {

            // string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<SchemaFieldType> SchemaFieldTypeList = dynamicContentDAL.GetDropdownData(SchemaFieldID, CurrentLanguageID, CurrentVersionID);
            if (SchemaFieldTypeList != null && SchemaFieldTypeList.Count == 0)
            {

            }
            return Ok(SchemaFieldTypeList);
        }

        //[HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public List<WebsiteModel> GetAllWebsites(string AssetItemID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<WebsiteModel> WebsiteModelList = dynamicContentDAL.GetAllWebsites(AssetItemID);
            
            
            if (WebsiteModelList != null && WebsiteModelList.Count == 0)
            {

            }
            return WebsiteModelList;
        }

        //[HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public List<WebSiteFieldModel> GetWebsiteFieldData(string AssetItemID)
        {
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<WebSiteFieldModel> WebSiteFieldModelList = dynamicContentDAL.GetWebsiteFieldData(AssetItemID);


            if (WebSiteFieldModelList != null && WebSiteFieldModelList.Count == 0)
            {

            }
            return WebSiteFieldModelList;
        }

        [HttpGet]
        //[HttpGet("Index/{SchemaID}")]
        public IActionResult GetRootNode()
        {

            string SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";

            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<ContentTreeModel> ContentTreeModellist = dynamicContentDAL.GetContentTreeItems(SchemaID);
            if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            {

            }
            return Ok(ContentTreeModellist);
        }

        [HttpGet]
        //[HttpGet("GetJson/{SchemaID}")]
        public JsonResult GetJson(string SchemaID)
        {
            if (String.IsNullOrEmpty(SchemaID))
            {
                SchemaID = "4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE";
            }
            DynamicContentDAL dynamicContentDAL = new DynamicContentDAL(_logger, _configuration);
            List<ContentTreeModel> ContentTreeModellist = dynamicContentDAL.GetContentTreeItems(SchemaID);
            if (ContentTreeModellist != null && ContentTreeModellist.Count == 0)
            {

            }
           
            return Json(ContentTreeModellist);
        }

    }
}
