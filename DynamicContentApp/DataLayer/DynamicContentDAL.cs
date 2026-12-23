using DynamicContentApp.Controllers;
using DynamicContentApp.Models;
using DynamicContentApp.Service;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicContentApp.DataLayer
{
 
     public class DynamicContentDAL
    {
        private readonly ILogger<BaseController> _logger;
        private readonly IConfiguration _configuration;
        //private string ConnenctionString;
        private  string ConnenctionString= string.Empty ;
        
        public DynamicContentDAL(ILogger<BaseController> logger,  IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            ConnenctionString =  _configuration["ConnectionStrings:DefaultConnection"];

        }

        //public DynamicContentDAL(ILogger<BaseController> logger, IOptions<SystemConfigOptions> options) 
        //{
        //    _logger = logger;
        //    _options = options.Value;
        //    ConnenctionString= _options.

        //}
        //public DynamicContentDAL(string connectionString)
        //{
        //    if (string.IsNullOrWhiteSpace(connectionString))
        //        throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

        //    ConnenctionString = connectionString;

        //}

        //private string ConnenctionString = "Data Source=SQL1026;Initial Catalog=TestDCA;TrustServerCertificate=True;User ID=sa;Password=Wstinol1";

       // private string ConnenctionString = "Data Source=manyapc;Initial Catalog=TestDCA_V1;TrustServerCertificate=True;User ID=sa;Password=vpm031207";
        //private string ConnenctionString = "Data Source=manyapc;Initial Catalog=DynamicContentThird;TrustServerCertificate=True;User ID=sa;Password=vpm031207";

       // private string ConnenctionString = "Data Source=sql1001.site4now.net;Initial Catalog=db_acd562_vpmuniversal;User Id=db_acd562_vpmuniversal_admin;Password=Vpm@031207;Encrypt=True;TrustServerCertificate=True;";
        public List<PageItemMasterDetailsModel> GetPageItemMasterDetails(string AssetItemPath, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<PageItemMasterDetailsModel> custlist = null;
            try
            {
                custlist = new List<PageItemMasterDetailsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_page_render", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PageItemMasterDetailsModel cobj = new PageItemMasterDetailsModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.ItemName = ds.Tables[0].Rows[i]["ItemName"].ToString();
                    cobj.ItemPath = ds.Tables[0].Rows[i]["ItemPath"].ToString();
                    cobj.SchemaID = ds.Tables[0].Rows[i]["SchemaID"].ToString();
                    cobj.IsPageItem = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsPageItem"].ToString());
                    cobj.MasterPageLayoutPath = ds.Tables[0].Rows[i]["MasterPageLayoutPath"].ToString();
                    
                        
                        

                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public List<AssetItemFieldDetailsModel> GetAssetItemFieldDetails(string AssetItemPath, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetItemFieldDetailsModel> custlist = null;
            try
            {
                custlist = new List<AssetItemFieldDetailsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_page_render", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);

                cmd.Parameters.AddWithValue("@Query", 2);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetItemFieldDetailsModel cobj = new AssetItemFieldDetailsModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetFieldName = ds.Tables[0].Rows[i]["AssetFieldName"].ToString();
                    cobj.AssetFieldID = ds.Tables[0].Rows[i]["AssetFieldID"].ToString();
                    cobj.AssetFieldValue = ds.Tables[0].Rows[i]["AssetFieldValue"].ToString();
                  




                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        
            public List<AssetItemFieldDetailsModel> GetAssetDataByIdFromMediaAndLink(string AssetItemPath,string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetItemFieldDetailsModel> custlist = null;
            try
            {
                custlist = new List<AssetItemFieldDetailsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_page_render", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@AssetID", AssetItemPath);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);

                cmd.Parameters.AddWithValue("@Query", 5);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetItemFieldDetailsModel cobj = new AssetItemFieldDetailsModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetFieldName = ds.Tables[0].Rows[i]["AssetFieldName"].ToString();
                    cobj.AssetFieldID = ds.Tables[0].Rows[i]["AssetFieldID"].ToString();
                    cobj.AssetFieldValue = ds.Tables[0].Rows[i]["AssetFieldValue"].ToString();





                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public List<AssetItemFieldDetailsModel> GetAssetDataById(string AssetItemPath, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetItemFieldDetailsModel> custlist = null;
            try
            {
                custlist = new List<AssetItemFieldDetailsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_page_render", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@AssetID", AssetItemPath);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);

                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetItemFieldDetailsModel cobj = new AssetItemFieldDetailsModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetFieldName = ds.Tables[0].Rows[i]["AssetFieldName"].ToString();
                    cobj.AssetFieldID = ds.Tables[0].Rows[i]["AssetFieldID"].ToString();
                    cobj.AssetFieldValue = ds.Tables[0].Rows[i]["AssetFieldValue"].ToString();





                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return Ok(false);return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public List<AssetItemFieldDetailsModel> GetAssetItemFieldDetailsByID(string AssetID, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetItemFieldDetailsModel> custlist = null;
            try
            {
                custlist = new List<AssetItemFieldDetailsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_page_render", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemPath", AssetID);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);
                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetItemFieldDetailsModel cobj = new AssetItemFieldDetailsModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetFieldName = ds.Tables[0].Rows[i]["AssetFieldName"].ToString();
                    cobj.AssetFieldID = ds.Tables[0].Rows[i]["AssetFieldID"].ToString();
                    cobj.AssetFieldValue = ds.Tables[0].Rows[i]["AssetFieldValue"].ToString();





                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public List<AssetItemComponentDetailsModel> GetAssetItemComponentDetails(string AssetItemPath, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetItemComponentDetailsModel> custlist = null;
            try
            {
                custlist = new List<AssetItemComponentDetailsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_page_render", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);
                cmd.Parameters.AddWithValue("@Query", 3);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetItemComponentDetailsModel cobj = new AssetItemComponentDetailsModel();
                    cobj.ComponentID = ds.Tables[0].Rows[i]["ComponentID"].ToString();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.ComponentPath = ds.Tables[0].Rows[i]["ComponentPath"].ToString();
                    cobj.LinkedAssetItem = ds.Tables[0].Rows[i]["LinkedAssetItem"].ToString();
                    cobj.PlaceholderPath = ds.Tables[0].Rows[i]["PlaceholderPath"].ToString();





                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public bool SaveAssetComponentDetails(string AssetItemComponentID , string AssetItemID, string ComponentPath, string LinkedAssetItem, string PlaceholderPath)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_components", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", AssetItemComponentID);
                cmd.Parameters.AddWithValue("@AssetItemID", AssetItemID);
                cmd.Parameters.AddWithValue("@ComponentPath", ComponentPath);
                cmd.Parameters.AddWithValue("@LinkedAssetItem", LinkedAssetItem);
                cmd.Parameters.AddWithValue("@PlaceholderPath", PlaceholderPath);
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public bool SaveComponentSortOrder(string AssetItemComponentID, string AssetItemID, string ComponentPath, string LinkedAssetItem, string PlaceholderPath, string MoveOrder)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_components", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", AssetItemComponentID);
                cmd.Parameters.AddWithValue("@AssetItemID", string.Empty);
                cmd.Parameters.AddWithValue("@ComponentPath", string.Empty);
                cmd.Parameters.AddWithValue("@LinkedAssetItem", string.Empty);
                cmd.Parameters.AddWithValue("@PlaceholderPath", string.Empty);
                cmd.Parameters.AddWithValue("@MoveOrder", MoveOrder);   
                cmd.Parameters.AddWithValue("@Query", 6);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }

        public SchemaDeleteModel DeleteAssetComponentDetails(string AssetItemComponentID)
        {
            SqlConnection con = null;
            SchemaDeleteModel SchemaDeleteModel = new SchemaDeleteModel();
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_components", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", AssetItemComponentID);
                cmd.Parameters.AddWithValue("@AssetItemID", "");
                cmd.Parameters.AddWithValue("@ComponentPath", "");
                cmd.Parameters.AddWithValue("@LinkedAssetItem", "");
                cmd.Parameters.AddWithValue("@PlaceholderPath", "");
                cmd.Parameters.AddWithValue("@Query", 3);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                SchemaDeleteModel.Error = string.Empty;
                SchemaDeleteModel.Status = true;
                SchemaDeleteModel.Message = "Schema has been deleted successfully";
                return SchemaDeleteModel;
            }
            catch (Exception ex)
            {
                throw ex;
                //SchemaDeleteModel.Error = ex.Message.ToString();
                //SchemaDeleteModel.Status = false;
                //SchemaDeleteModel.Message = "Opps! Error while deleting schema.";
                //return SchemaDeleteModel;
            }
            finally
            {
                con.Close();
            }
        }

        public List<AssetComponentModel> GetAssetComponentDetails(string AssetItemComponentID, string AssetItemID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetComponentModel> custlist = null;
            try
            {
                custlist = new List<AssetComponentModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_components", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", AssetItemComponentID);
                cmd.Parameters.AddWithValue("@AssetItemID", AssetItemID);
                cmd.Parameters.AddWithValue("@ComponentPath", "");
                cmd.Parameters.AddWithValue("@LinkedAssetItem", "");
                cmd.Parameters.AddWithValue("@PlaceholderPath", "");
                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetComponentModel cobj = new AssetComponentModel();
                    cobj.AssetItemComponentID = ds.Tables[0].Rows[i]["AssetItemComponentID"].ToString();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.ComponentPath = ds.Tables[0].Rows[i]["ComponentPath"].ToString();
                    cobj.LinkedAssetItem = ds.Tables[0].Rows[i]["LinkedAssetItem"].ToString();
                    cobj.PlaceholderPath = ds.Tables[0].Rows[i]["PlaceholderPath"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }

        public List<AssetMasterLayoutModel> GetAssetMasterLayoutDetails( string AssetItemID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetMasterLayoutModel> custlist = null;
            try
            {
                custlist = new List<AssetMasterLayoutModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_masterlayout", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", AssetItemID);
                cmd.Parameters.AddWithValue("@IsItemPageType", false);
                cmd.Parameters.AddWithValue("@MasterpagePath", string.Empty);
                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetMasterLayoutModel cobj = new AssetMasterLayoutModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.IsItemPageType= Convert.ToBoolean(ds.Tables[0].Rows[i]["IsItemPageType"].ToString());
                    cobj.MasterpagePath = ds.Tables[0].Rows[i]["MasterpagePath"].ToString();

                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public bool SaveAssetMasterLayoutDetails(string AssetItemID, bool IsItemPageType, string MasterpagePath)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_masterlayout", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", AssetItemID);
                cmd.Parameters.AddWithValue("@IsItemPageType", IsItemPageType);
                cmd.Parameters.AddWithValue("@MasterpagePath", MasterpagePath);
                cmd.Parameters.AddWithValue("@Query", 2);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }

        public bool InsertAssetItemSchema(string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string AssetItemSchema, string AssetItemSchemaMapped, string CurrentLanguageID, string CurrentVersionID)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_master", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", "");
                cmd.Parameters.AddWithValue("@ItemName", SchemaName);
                cmd.Parameters.AddWithValue("@ItemPath", SchemaPath);
                cmd.Parameters.AddWithValue("@IsPageItem", 0);
                cmd.Parameters.AddWithValue("@SchemaID", AssetItemSchema);
                cmd.Parameters.AddWithValue("@MasterPageLayoutPath", "");
                cmd.Parameters.AddWithValue("@ParentID", SchemaParent);
                cmd.Parameters.AddWithValue("@AssetType", AssetTypeID);
                cmd.Parameters.AddWithValue("@AssetItemSchemaMapped", AssetItemSchemaMapped);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", Convert.ToInt32(CurrentVersionID));
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }

        public string SetPreviewVersion(string CurrentSelectAssetItem, string CurrentLanguageID, string DefaultLanguageID, int PreviewVersion)
        {
            SqlConnection con = null;
            string previewVersionId = string.Empty;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_versions", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssetItemID", CurrentSelectAssetItem);
                cmd.Parameters.AddWithValue("@Language", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@DefaultLanguage", DefaultLanguageID);
                cmd.Parameters.AddWithValue("@PreviewVersion", PreviewVersion);
                

                cmd.Parameters.AddWithValue("@Query", 4);

                con.Open();

                //cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    previewVersionId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return previewVersionId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return string.Empty;
            }
            finally
            {
                con.Close();
            }
        }
        public string GetPreviewVersion(string AssetItemPath, string CurrentLanguageID, string DefaultLanguageID, int PreviewVersion)
        {
            SqlConnection con = null;
            string previewVersionId = string.Empty;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_versions", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssetItemPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@Language", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@DefaultLanguage", DefaultLanguageID);
                cmd.Parameters.AddWithValue("@PreviewVersion", PreviewVersion);


                cmd.Parameters.AddWithValue("@Query", 5);

                con.Open();

                //cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    previewVersionId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return previewVersionId;
            }
            catch (Exception ex)
            {
                throw ex;
                //  return string.Empty;
            }
            finally
            {
                con.Close();
            }
        }
        public string CreateNewVersion(string CurrentSelectAssetItem, string CurrentLanguageID, string DefaultLanguageID)
        {
            SqlConnection con = null;
            string newId = string.Empty;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_versions", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssetItemID", CurrentSelectAssetItem);
                cmd.Parameters.AddWithValue("@Language", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@DefaultLanguage", DefaultLanguageID);
                
                cmd.Parameters.AddWithValue("@Query", 2);

                con.Open();

                //cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return newId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return string.Empty;
            }
            finally
            {
                con.Close();
            }
        }
        public string DeleteVersion(string CurrentSelectAssetItem, string CurrentLanguageID, string DefaultLanguageID, string CurrentVersionID)
        {
            SqlConnection con = null;
            string lastversionId = string.Empty;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_versions", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssetItemID", CurrentSelectAssetItem);
                cmd.Parameters.AddWithValue("@Language", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@DefaultLanguage", DefaultLanguageID);
                cmd.Parameters.AddWithValue("@VersionID", CurrentVersionID);

                cmd.Parameters.AddWithValue("@Query", 6);

                con.Open();

                //cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    lastversionId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return lastversionId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return string.Empty;
            }
            finally
            {
                con.Close();
            }
        }
        public string InsertSchema(string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string FieldDataSourcePath)
        {
            SqlConnection con = null;
            //string result = "";
            string newId = string.Empty;
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", "");
                cmd.Parameters.AddWithValue("@SchemaName", SchemaName);
                cmd.Parameters.AddWithValue("@SchemaPath", SchemaPath);
                cmd.Parameters.AddWithValue("@ParentID", SchemaParent);
                cmd.Parameters.AddWithValue("@AssetTypeID", AssetTypeID);
                cmd.Parameters.AddWithValue("@FieldDataSourcePath", FieldDataSourcePath);
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();

               // cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                      newId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return newId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return string.Empty;
            }
            finally
            {
                con.Close();
            }
        }
        public bool InsertSchemaField(string SchemaID, string SchemaName, string SchemaFieldType)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema_fields", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", "");
                cmd.Parameters.AddWithValue("@SchemaID", SchemaID);
                cmd.Parameters.AddWithValue("@FieldTypeID", SchemaFieldType);
                cmd.Parameters.AddWithValue("@FieldName", SchemaName);
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool UpdateSchema(string SchemaID, string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string FieldDataSourcePath)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", SchemaID);
                cmd.Parameters.AddWithValue("@SchemaName", SchemaName);
                cmd.Parameters.AddWithValue("@SchemaPath", SchemaPath);
                cmd.Parameters.AddWithValue("@ParentID", SchemaParent);
                cmd.Parameters.AddWithValue("@AssetTypeID", AssetTypeID);
                cmd.Parameters.AddWithValue("@FieldDataSourcePath", FieldDataSourcePath);
                
                cmd.Parameters.AddWithValue("@Query", 2);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool UpdateAssetItemSchema(string SchemaID, string SchemaName, string SchemaPath, string SchemaParent, string AssetTypeID, string AssetItemSchema, string AssetItemSchemaMapped)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_master", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", SchemaID);
                cmd.Parameters.AddWithValue("@ItemName", SchemaName);
                cmd.Parameters.AddWithValue("@ItemPath", SchemaPath);
                cmd.Parameters.AddWithValue("@IsPageItem", 0);
                cmd.Parameters.AddWithValue("@SchemaID", AssetItemSchema);
                cmd.Parameters.AddWithValue("@MasterPageLayoutPath", "");
                cmd.Parameters.AddWithValue("@ParentID", SchemaParent);
                cmd.Parameters.AddWithValue("@AssetType", AssetTypeID);
                cmd.Parameters.AddWithValue("@AssetItemSchemaMapped", AssetItemSchemaMapped);
                cmd.Parameters.AddWithValue("@Query", 2);

 
                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }
        public SchemaDeleteModel DeleteAssetItemSchema(string SchemaID)
        {
            SqlConnection con = null;
            SchemaDeleteModel SchemaDeleteModel = new SchemaDeleteModel();
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_master", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", SchemaID);
                cmd.Parameters.AddWithValue("@ItemName", "");
                cmd.Parameters.AddWithValue("@ItemPath", "");
                cmd.Parameters.AddWithValue("@IsPageItem", 0);
                cmd.Parameters.AddWithValue("@SchemaID", "");
                cmd.Parameters.AddWithValue("@MasterPageLayoutPath", "");
                cmd.Parameters.AddWithValue("@ParentID", "");
                cmd.Parameters.AddWithValue("@AssetType", "");
                cmd.Parameters.AddWithValue("@Query", 3);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                SchemaDeleteModel.Error = string.Empty;
                SchemaDeleteModel.Status = true;
                SchemaDeleteModel.Message = "Schema has been deleted successfully";
                return SchemaDeleteModel;
            }
            catch (Exception ex)
            {
                throw ex;
                //SchemaDeleteModel.Error = ex.Message.ToString();
                //SchemaDeleteModel.Status = false;
                //SchemaDeleteModel.Message = "Opps! Error while deleting schema.";
                //return SchemaDeleteModel;
            }
            finally
            {
                con.Close();
            }
        }

        public SchemaDeleteModel DeleteSchema(string SchemaID)
        {
            SqlConnection con = null;
            SchemaDeleteModel SchemaDeleteModel = new SchemaDeleteModel();
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", SchemaID);
                cmd.Parameters.AddWithValue("@SchemaName", "");
                cmd.Parameters.AddWithValue("@SchemaPath", "");
                cmd.Parameters.AddWithValue("@ParentID", "");
                cmd.Parameters.AddWithValue("@AssetTypeID", "");
                cmd.Parameters.AddWithValue("@Query", 3);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                SchemaDeleteModel.Error = string.Empty;
                SchemaDeleteModel.Status = true;
                SchemaDeleteModel.Message = "Schema has been deleted successfully";
                return SchemaDeleteModel;
            }
            catch (Exception ex)
            {
                throw ex;
                //SchemaDeleteModel.Error = ex.Message.ToString();
                //SchemaDeleteModel.Status = false;
                //SchemaDeleteModel.Message = "Opps! Error while deleting schema.";
                //return SchemaDeleteModel;
            }
            finally
            {
                con.Close();
            }
        }


        public List<LanguageModel> GetLanguages()
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<LanguageModel> custlist = null;
            try
            {
                custlist = new List<LanguageModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_languages", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", "");
                cmd.Parameters.AddWithValue("@Code", "");
                cmd.Parameters.AddWithValue("@Language", "");
                cmd.Parameters.AddWithValue("@MarketRegion", "");
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    LanguageModel cobj = new LanguageModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.Code = ds.Tables[0].Rows[i]["Code"].ToString();
                    cobj.Language = ds.Tables[0].Rows[i]["Language"].ToString();
                    cobj.MarketRegion = ds.Tables[0].Rows[i]["MarketRegion"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }

        }
        public List<LanguageModel> GetLanguagesIdByCode(string languageCode)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<LanguageModel> custlist = null;
            try
            {
                custlist = new List<LanguageModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_languages", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Code", languageCode);
                cmd.Parameters.AddWithValue("@Query", 3);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    LanguageModel cobj = new LanguageModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }

        }
        public List<VersionModel> GetVersions(string CurrentSelectAssetItem, string CurrentLanguage_ID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<VersionModel> custlist = null;
            try
            {
                custlist = new List<VersionModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_versions", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Language", CurrentLanguage_ID);
                cmd.Parameters.AddWithValue("@AssetItemID", CurrentSelectAssetItem);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    VersionModel cobj = new VersionModel();
                    cobj.ID = ds.Tables[0].Rows[i]["AssetID"].ToString();
                    cobj.Number = ds.Tables[0].Rows[i]["Number"].ToString();
                    cobj.Text = ds.Tables[0].Rows[i]["Text"].ToString();
                  
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }

        }
        public List<VersionModel> GetLastVersion(string CurrentSelectAssetItem, string CurrentLanguage_ID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<VersionModel> custlist = null;
            try
            {
                custlist = new List<VersionModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_versions", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Language", CurrentLanguage_ID);
                cmd.Parameters.AddWithValue("@AssetItemID", CurrentSelectAssetItem);
                cmd.Parameters.AddWithValue("@Query", 3);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    VersionModel cobj = new VersionModel();
                    cobj.ID = ds.Tables[0].Rows[i]["AssetID"].ToString();
                    cobj.Number = ds.Tables[0].Rows[i]["Number"].ToString();
                    cobj.Text = ds.Tables[0].Rows[i]["Text"].ToString();
                    cobj.LastVersion = Convert.ToString(ds.Tables[0].Rows[i]["LastVersion"]);

                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }

        }
        public List<SchemaFieldType> GetFieldType()
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<SchemaFieldType> custlist = null;
            try
            {
                custlist = new List<SchemaFieldType>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_fields_type", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", "");
                cmd.Parameters.AddWithValue("@FieldName", "");
                cmd.Parameters.AddWithValue("@FieldType", "");
                cmd.Parameters.AddWithValue("@Query", 5);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    SchemaFieldType cobj = new SchemaFieldType();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.FieldName = ds.Tables[0].Rows[i]["FieldName"].ToString();
                    cobj.FieldType = ds.Tables[0].Rows[i]["FieldType"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public List<SchemaFieldType> GetFieldTypeBasedOnPath(string SchemaPath)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<SchemaFieldType> custlist = null;
            try
            {
                custlist = new List<SchemaFieldType>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_fields_type_based_on_path", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", "");
                cmd.Parameters.AddWithValue("@FieldName", "");
                cmd.Parameters.AddWithValue("@FieldType", "");
                cmd.Parameters.AddWithValue("@SchemaPath", SchemaPath);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    SchemaFieldType cobj = new SchemaFieldType();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.FieldName = ds.Tables[0].Rows[i]["FieldName"].ToString();
                    cobj.FieldType = ds.Tables[0].Rows[i]["FieldType"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
               // return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public List<SchemaFieldType> GetDropdownData(string SchemaFieldID, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<SchemaFieldType> custlist = null;
            try
            {
                custlist = new List<SchemaFieldType>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_fields_type", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", SchemaFieldID);
                cmd.Parameters.AddWithValue("@FieldName", "");
                cmd.Parameters.AddWithValue("@FieldType", "");
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);
                cmd.Parameters.AddWithValue("@Query", 6);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    SchemaFieldType cobj = new SchemaFieldType();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.FieldName = ds.Tables[0].Rows[i]["FieldName"].ToString();
                    cobj.FieldType = ds.Tables[0].Rows[i]["FieldType"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public List<WebSiteFieldModel> GetWebsiteFieldData(string AssetItemID)
        {

            SqlConnection con = null;
            DataSet ds = null;
            List<WebSiteFieldModel> custlist = null;
            try
            {
                custlist = new List<WebSiteFieldModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_websites", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemID", AssetItemID);
                cmd.Parameters.AddWithValue("@Query", 2);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    WebSiteFieldModel cobj = new WebSiteFieldModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.AssetFieldID = ds.Tables[0].Rows[i]["AssetFieldID"].ToString();
                    cobj.AssetFieldValue = ds.Tables[0].Rows[i]["AssetFieldValue"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.FieldName = ds.Tables[0].Rows[i]["FieldName"].ToString();
                    
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public List<WebsiteModel> GetAllWebsites(string AssetItemID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<WebsiteModel> custlist = null;
            try
            {
                custlist = new List<WebsiteModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_websites", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemID", AssetItemID);
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    WebsiteModel cobj = new WebsiteModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.ItemName = ds.Tables[0].Rows[i]["ItemName"].ToString();
                    cobj.ItemPath = ds.Tables[0].Rows[i]["ItemPath"].ToString();
                    cobj.IsPageItem = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsPageItem"].ToString());
                    cobj.MasterPageLayoutPath = ds.Tables[0].Rows[i]["MasterPageLayoutPath"].ToString();
                    cobj.ParentID = ds.Tables[0].Rows[i]["ParentID"].ToString();
                    cobj.AssetType = ds.Tables[0].Rows[i]["AssetType"].ToString();
                    cobj.AssetItemSchemaMapped = ds.Tables[0].Rows[i]["AssetItemSchemaMapped"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public List<ContentItemModel> GetAssetItemSchema(string SchemaID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<ContentItemModel> custlist = null;
            try
            {
                custlist = new List<ContentItemModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", SchemaID);
                cmd.Parameters.AddWithValue("@ItemName", "");
                cmd.Parameters.AddWithValue("@ItemPath", "");
                cmd.Parameters.AddWithValue("@IsPageItem", 0);
                cmd.Parameters.AddWithValue("@SchemaID", "");
                cmd.Parameters.AddWithValue("@MasterPageLayoutPath", "");
                cmd.Parameters.AddWithValue("@ParentID", "");
                cmd.Parameters.AddWithValue("@AssetType", "");
                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);
                

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    ContentItemModel cobj = new ContentItemModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.SchemaName = ds.Tables[0].Rows[i]["ItemName"].ToString();
                     cobj.SchemaPath = ds.Tables[0].Rows[i]["ItemPath"].ToString();
                    cobj.ParentID = ds.Tables[0].Rows[i]["ParentID"].ToString();
                    cobj.IsPageItem = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsPageItem"].ToString());
                    cobj.SchemaID = ds.Tables[0].Rows[i]["SchemaID"].ToString();
                    cobj.MasterPageLayoutPathaPath = ds.Tables[0].Rows[i]["MasterPageLayoutPath"].ToString();
                    cobj.AssetTypeID = ds.Tables[0].Rows[i]["AssetType"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
       }
        public List<MediaModel> GetMediaImageUrl(string MediaAssetID, string CurrentLanguageID, int CurrentVersionID)
        {



            SqlConnection con = null;
            DataSet ds = null;
            List<MediaModel> custlist = null;
            try
            {
                custlist = new List<MediaModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_media", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", MediaAssetID );
                //cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                //cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    MediaModel cobj = new MediaModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.MediaUrl = ds.Tables[0].Rows[i]["MediaUrl"].ToString();
                    
                    custlist.Add(cobj);
                }




                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public List<SchemaModel> GetSchema(string SchemaID, string CurrentLanguageID, string CurrentVersionID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<SchemaModel> custlist = null;
            try
            {
                custlist = new List<SchemaModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", SchemaID);
                cmd.Parameters.AddWithValue("@SchemaName", "");
                cmd.Parameters.AddWithValue("@SchemaPath", "");
                cmd.Parameters.AddWithValue("@ParentID", "");
                cmd.Parameters.AddWithValue("@AssetTypeID", "");
                cmd.Parameters.AddWithValue("@CurrentLanguageID", CurrentLanguageID);
                cmd.Parameters.AddWithValue("@CurrentVersionID", CurrentVersionID);
                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);
                string schemapath = string.Empty;
                if (ds.Tables[1] != null && ds.Tables[1].Rows != null)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        schemapath = schemapath + "/" + ds.Tables[1].Rows[i]["SchemaName"].ToString();

                    }
                }

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    SchemaModel cobj = new SchemaModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.SchemaName = ds.Tables[0].Rows[i]["SchemaName"].ToString();
                   // cobj.SchemaPath = ds.Tables[0].Rows[i]["SchemaPath"].ToString();
                    cobj.SchemaPath = schemapath;
                    cobj.ParentID = ds.Tables[0].Rows[i]["ParentID"].ToString();
                    cobj.AssetTypeID = ds.Tables[0].Rows[i]["AssetTypeID"].ToString();
                    cobj.AssetItemSchema = ds.Tables[0].Rows[i]["AssetItemSchema"].ToString();
                    cobj.AssetItemTreeeID = ds.Tables[0].Rows[i]["AssetItemSchemaMapped"].ToString();
                    cobj.AssetItemSchemaPath = ds.Tables[0].Rows[i]["AssetItemSchemaPath"].ToString();
                    cobj.FieldDataSourcePath = ds.Tables[0].Rows[i]["FieldDataSourcePath"].ToString();

                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public List<AssetItemModel> GetSchemaByAssetID(string AsesetItemID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssetItemModel> custlist = null;
            try
            {
                custlist = new List<AssetItemModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", AsesetItemID);
                cmd.Parameters.AddWithValue("@SchemaName", "");
                cmd.Parameters.AddWithValue("@SchemaPath", "");
                cmd.Parameters.AddWithValue("@ParentID", "");
                cmd.Parameters.AddWithValue("@AssetTypeID", "");
                cmd.Parameters.AddWithValue("@Query", 6);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssetItemModel cobj = new AssetItemModel();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.ItemName = ds.Tables[0].Rows[i]["ItemName"].ToString();
                    cobj.ItemPath = ds.Tables[0].Rows[i]["ItemPath"].ToString();
                    cobj.SchemaID = ds.Tables[0].Rows[i]["SchemaID"].ToString();
                    cobj.IsPageItem = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsPageItem"]);
                    cobj.MasterPageLayoutPath = ds.Tables[0].Rows[i]["MasterPageLayoutPath"].ToString();
                    cobj.ParentID = ds.Tables[0].Rows[i]["ParentID"].ToString();
                    cobj.AssetType = ds.Tables[0].Rows[i]["AssetType"].ToString();
                    cobj.AssetItemSchemaMapped = ds.Tables[0].Rows[i]["AssetItemSchemaMapped"].ToString();
                    custlist.Add(cobj);
                }


               

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
               // return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public bool UpdateAssetItemPath(string AssetItemID, string AssetItemPath, string AssetItemTreeID)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_schema", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", AssetItemID);
                cmd.Parameters.AddWithValue("@SchemaName", "");
                cmd.Parameters.AddWithValue("@SchemaPath", AssetItemPath);
                cmd.Parameters.AddWithValue("@ParentID", "");
                cmd.Parameters.AddWithValue("@AssetTypeID", "");
                cmd.Parameters.AddWithValue("@AssetItemTreeID", AssetItemTreeID);
                cmd.Parameters.AddWithValue("@Query", 5);
                

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool InsertPageContent(string PageUrl, string PageContent, string WebsiteLanguageID)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_insert_page_content", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                cmd.Parameters.AddWithValue("@PageContent", PageContent);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", WebsiteLanguageID);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
               // return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool UpdatePageContent(string PageUrl, string PageContent, string WebsiteLanguageID)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_update_page_content", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                cmd.Parameters.AddWithValue("@PageContent", PageContent);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", WebsiteLanguageID);

                con.Open();
                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }





        public List<DynamicContentModel> GetPageContent(string PageUrl, string WebsiteLanguageID)
        {

           
            SqlConnection con = null;
            DataSet ds = null;
            List<DynamicContentModel> custlist = null;
            try
            {
                custlist = new List<DynamicContentModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_get_page_content", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageUrl", PageUrl);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", WebsiteLanguageID);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DynamicContentModel cobj = new DynamicContentModel();
                    cobj.PageUrl = ds.Tables[0].Rows[i]["PageUrl"].ToString();
                    cobj.PageContent = ds.Tables[0].Rows[i]["PageContent"].ToString();
                    custlist.Add(cobj);
                }
                
                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
               // return custlist;
            }
            finally
            {
                con.Close();
            }
        }
       

             public List<AssertFieldsModel> GetAssetItemDetails(string AssetItemID, string AssetItemSchemaID, string AssetItemTreeeID, string SchemaFieldID, string AssetFieldID, string AssetFieldValue)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<AssertFieldsModel> custlist = null;
            try
            {
                custlist = new List<AssertFieldsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_field_details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemID", AssetItemID);
                cmd.Parameters.AddWithValue("@AssetItemSchemaID", AssetItemSchemaID);
                cmd.Parameters.AddWithValue("@AssetItemTreeeID", AssetItemTreeeID);
                cmd.Parameters.AddWithValue("@SchemaFieldID", SchemaFieldID);
                cmd.Parameters.AddWithValue("@AssetFieldID", AssetFieldID);
                cmd.Parameters.AddWithValue("@AssetFieldValue", AssetFieldValue);
                cmd.Parameters.AddWithValue("@Query", 4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AssertFieldsModel cobj = new AssertFieldsModel();
                    cobj.SchemaFieldID = ds.Tables[0].Rows[i]["SchemaFieldID"].ToString();
                    cobj.SchemaParentID = ds.Tables[0].Rows[i]["SchemaParentID"].ToString();
                    cobj.SchemaFieldName = ds.Tables[0].Rows[i]["SchemaFieldName"].ToString();
                    cobj.SchemaFieldType = ds.Tables[0].Rows[i]["SchemaFieldType"].ToString();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetFieldID = ds.Tables[0].Rows[i]["AssetFieldID"].ToString();
                    cobj.AssetFieldValue = ds.Tables[0].Rows[i]["AssetFieldValue"].ToString();
                    

                    custlist.Add(cobj);
                }
               
                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public string SaveAssetFields(string AssetItemID, string AssetItemSchemaID, string AssetItemTreeeID, string SchemaFieldID, string AssetFieldID, string AssetFieldValue)
        {
            SqlConnection con = null;
            //string result = "";
            string newId = string.Empty;
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_item_field_details", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssetItemID", AssetItemID);
                cmd.Parameters.AddWithValue("@AssetItemSchemaID", AssetItemSchemaID);
                cmd.Parameters.AddWithValue("@AssetItemTreeeID", AssetItemTreeeID);
                cmd.Parameters.AddWithValue("@SchemaFieldID", SchemaFieldID);
                cmd.Parameters.AddWithValue("@AssetFieldID", AssetFieldID);
                cmd.Parameters.AddWithValue("@AssetFieldValue", AssetFieldValue);
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();

                // cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return newId;
            }
            catch (Exception ex)
            {
                throw ex;
               // return string.Empty;
            }
            finally
            {
                con.Close();
            }
        }

        public List<SearchResultsModel> GetSearchResults(string SearchType, string SearchValue, string AssetItemTreeID)
        {
            SqlConnection con = null;
            DataSet ds = null;
            List<SearchResultsModel> custlist = null;
            try
            {
                custlist = new List<SearchResultsModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_get_search_results", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchType", SearchType);
                cmd.Parameters.AddWithValue("@SearchValue", SearchValue);
                cmd.Parameters.AddWithValue("@AssetItemTreeID", AssetItemTreeID);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    SearchResultsModel cobj = new SearchResultsModel();
                    cobj.AssetItemID = ds.Tables[0].Rows[i]["AssetItemID"].ToString();
                    cobj.AssetItemName = ds.Tables[0].Rows[i]["AssetItemName"].ToString();
                    cobj.AssetItemPath = ds.Tables[0].Rows[i]["AssetItemPath"].ToString();
                    cobj.AssetSchemaID = ds.Tables[0].Rows[i]["AssetSchemaID"].ToString();
                    cobj.AssetSchemaName = ds.Tables[0].Rows[i]["AssetSchemaName"].ToString();
                    cobj.AssetItemParentID = ds.Tables[0].Rows[i]["AssetItemParentID"].ToString();
                    cobj.AssetItemAssetTypeID = ds.Tables[0].Rows[i]["AssetItemAssetTypeID"].ToString();
                    cobj.AssetItemAssetType = ds.Tables[0].Rows[i]["AssetItemAssetType"].ToString();
                    cobj.AssetItemSchemaMapped = ds.Tables[0].Rows[i]["AssetItemSchemaMapped"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
               // return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public List<ContentTreeModel> GetContentTreeItems(string schemaID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<ContentTreeModel> custlist = null;
            try
            {
                custlist = new List<ContentTreeModel>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_get_contenttree_item", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchemaID", schemaID);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    ContentTreeModel cobj = new ContentTreeModel();
                    cobj.ParentSchemaName = ds.Tables[0].Rows[i]["ParentSchemaName"].ToString();
                    cobj.ParentSchemaID = ds.Tables[0].Rows[i]["ParentSchemaID"].ToString();
                    cobj.ChildSchemaName = ds.Tables[0].Rows[i]["ChildSchemaName"].ToString();
                    cobj.ChildSchemaID = ds.Tables[0].Rows[i]["ChildSchemaID"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
               // return custlist;
            }
            finally
            {
                con.Close();
            }
        }


        public List<PublishChildrenItem> GetChildrenItemsToPubish(string AssetItemId)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<PublishChildrenItem> custlist = null;
            try
            {
                custlist = new List<PublishChildrenItem>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_publish_subitem_get_all_children_items", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PublishAssetID", AssetItemId);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PublishChildrenItem cobj = new PublishChildrenItem();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.ParentID = ds.Tables[0].Rows[i]["ParentID"].ToString();
                    cobj.ItemPath = ds.Tables[0].Rows[i]["ItemPath"].ToString();
                    cobj.HierarchyLevel = ds.Tables[0].Rows[i]["HierarchyLevel"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }

        public bool InsertAssetInPublishQueue(string AssetItemId, bool IsPublishSubitems)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_publish_queue", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetID", AssetItemId);
                cmd.Parameters.AddWithValue("@PublishAssetPath", string.Empty );
                cmd.Parameters.AddWithValue("@PublishAssetPageID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPagePath", string.Empty);
                cmd.Parameters.AddWithValue("@IsPublishSubitems", IsPublishSubitems);
                cmd.Parameters.AddWithValue("@Query", 1);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool InsertAssetInPublishQueueBuild(string AssetItemId, bool IsPublishSubitems, string languageID)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_publish_queue_build", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PublishAssetID", AssetItemId);
                cmd.Parameters.AddWithValue("@IsPublishSubitems", IsPublishSubitems);
                cmd.Parameters.AddWithValue("@languageID", languageID);
                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
               // return false;
            }
            finally
            {
                con.Close();
            }
        }
        public List<DuplicateChildrenItem> GetChildrenItemsToDuplicate(string AssetItemId)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<DuplicateChildrenItem> custlist = null;
            try
            {
                custlist = new List<DuplicateChildrenItem>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_duplicate_item", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemId", AssetItemId);
                cmd.Parameters.AddWithValue("@IsDuplicateSubitems", false);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DuplicateChildrenItem cobj = new DuplicateChildrenItem();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.ParentID = ds.Tables[0].Rows[i]["ParentID"].ToString();
                    cobj.ItemPath = ds.Tables[0].Rows[i]["ItemPath"].ToString();
                    cobj.HierarchyLevel = ds.Tables[0].Rows[i]["HierarchyLevel"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {
                throw ex;
                //return custlist;
            }
            finally
            {
                con.Close();
            }
        }
        public bool InsertAssetInDuplicate(string AssetItemId, bool IsDuplicateSubitems)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_duplicate_item", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemId", AssetItemId);
                cmd.Parameters.AddWithValue("@IsDuplicateSubitems", IsDuplicateSubitems);
                cmd.Parameters.AddWithValue("@Query", 2);
                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool MoveAssetItem(string AssetItemId, string MoveAssetItemId)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_move_item", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemId", AssetItemId);
                cmd.Parameters.AddWithValue("@MoveUnderParentId", MoveAssetItemId);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public bool RenameAssetItem(string AssetItemId, string AssetItemName)
        {
            SqlConnection con = null;
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_rename_item", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssetItemId", AssetItemId);
                cmd.Parameters.AddWithValue("@AssetItemName", AssetItemName);
                cmd.Parameters.AddWithValue("@Query", 1);
                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public List<PublishQueue> GetAssetInPublishQueue(string PublishAssetPagePath, string LanguageID)
        {


            SqlConnection con = null;
            DataSet ds = null;
            List<PublishQueue> custlist = null;
            try
            {
                custlist = new List<PublishQueue>();
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_publish_queue", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPath", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPageID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPagePath", PublishAssetPagePath);
                cmd.Parameters.AddWithValue("@CurrentLanguageID", LanguageID);
                cmd.Parameters.AddWithValue("@Query",4);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PublishQueue cobj = new PublishQueue();
                    cobj.ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    cobj.PublishAssetID = ds.Tables[0].Rows[i]["PublishAssetID"].ToString();
                    cobj.PublishAssetPath = ds.Tables[0].Rows[i]["PublishAssetPath"].ToString();
                    cobj.PublishAssetPageID = ds.Tables[0].Rows[i]["PublishAssetPageID"].ToString();
                    cobj.PublishAssetPagePath = ds.Tables[0].Rows[i]["PublishAssetPagePath"].ToString();
                    custlist.Add(cobj);
                }

                return custlist;

            }
            catch (Exception ex)
            {

                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public string UploadAndSave(string fileurl, string contentType, byte[] fileData, string assetItemID, string assetFieldID, string assetSchemaID)
        {
            SqlConnection con = null;
            //string result = "";
            string newId = string.Empty;
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_asset_media_upload_files", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FileName", fileurl);
                cmd.Parameters.AddWithValue("@ContentType", contentType);
                cmd.Parameters.AddWithValue("@FileData", fileData);
                cmd.Parameters.AddWithValue("@AssetItemID", assetItemID);
                cmd.Parameters.AddWithValue("@AssetItemFieldID", assetFieldID);
                cmd.Parameters.AddWithValue("@SchemaFieldID", assetSchemaID);

                con.Open();

                //cmd.ExecuteScalar();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newId = Convert.ToString(result);
                    //Console.WriteLine($"Newly Inserted ID: {newId}");
                }
                // result = cmd.ExecuteScalar().ToString();
                return newId;



                // result = cmd.ExecuteScalar().ToString();
               // return true;
            }
            catch (Exception ex)
            {
                throw ex;
                //return Ok(false);
            }
            finally
            {
                con.Close();
            }
        }
        public SchemaDeleteModel DeleteAssetInPublishQueue(string ID)
        {
            SqlConnection con = null;
            SchemaDeleteModel SchemaDeleteModel = new SchemaDeleteModel();
            //string result = "";
            try
            {
                con = new SqlConnection(ConnenctionString);
                SqlCommand cmd = new SqlCommand("dca_curd_publish_queue", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", ID);
                cmd.Parameters.AddWithValue("@PublishAssetID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPath", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPageID", string.Empty);
                cmd.Parameters.AddWithValue("@PublishAssetPagePath", string.Empty);
                cmd.Parameters.AddWithValue("@Query", 3);

                con.Open();

                cmd.ExecuteScalar();
                // result = cmd.ExecuteScalar().ToString();
                SchemaDeleteModel.Error = string.Empty;
                SchemaDeleteModel.Status = true;
                SchemaDeleteModel.Message = "Schema has been deleted successfully";
                return SchemaDeleteModel;
            }
            catch (Exception ex)
            {
                throw ex;
                //SchemaDeleteModel.Error = ex.Message.ToString();
                //SchemaDeleteModel.Status = false;
                //SchemaDeleteModel.Message = "Opps! Error while deleting schema.";
                //return SchemaDeleteModel;
            }
            finally
            {
                con.Close();
            }
        }
    }
}
