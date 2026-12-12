namespace DynamicContentApp.Models
{

    public class WebSiteFinalModel
    {
        public string? ID { get; set; }
        public string? HostName { get; set; }

        public string? RootItem { get; set; }

        public string? StartItem { get; set; }

        public string? Language { get; set; }

        public string? SiteName { get; set; }

        


    }
    public class ContentItemModel
    {
        public string? ID { get; set; }
        public string? SchemaName { get; set; }

        public string? SchemaPath { get; set; }

        public string? ParentID { get; set; }
        
        public bool? IsPageItem { get; set; }
        public string? SchemaID { get; set; }

        public string? MasterPageLayoutPathaPath { get; set; }

        public string? AssetTypeID { get; set; }

        public string? AssetItemTreeeID { get; set; }

    }
    public class SchemaModel
    {
        public string? ID { get; set; }
        public string? SchemaName { get; set; }

        public string? SchemaPath { get; set; }

        public string? ParentID { get; set; }
        public List<SchemaFields>? SchemaFields { get; set; }

        public string? AssetTypeID { get; set; }

        public string? AssetItemSchema { get; set; }
        public string? AssetItemTreeeID { get; set; }
        public string? AssetItemSchemaPath { get; set; }
        public string? FieldDataSourcePath { get; set; }


    }
    public class DynamicControllerViewModel
    {
        
        public string? ResultHtmlContent { get; set; }

       


    }
    public class AssetItemModel
    {
        public string? ID { get; set; }
        public string? ItemName { get; set; }

        public string? ItemPath { get; set; }

        public string? SchemaID { get; set; }
       

        public bool? IsPageItem { get; set; }

        public string? MasterPageLayoutPath { get; set; }
        public string? ParentID { get; set; }
        public string? AssetType { get; set; }
        public string? AssetItemSchemaMapped { get; set; }


    }

    public class SchemaDeleteModel
    {
        public bool? Status { get; set; }
        public string? Error { get; set; }

        public string? Message { get; set; }

    }

    public class SchemaInsertModel
    {
        public bool? Status { get; set; }
        public string? NewSchemaId { get; set; }
        public string? Error { get; set; }

        public string? Message { get; set; }

    }
    public class NewVersionInsertModel
    {
        public bool? Status { get; set; }
        public string? NewVersionId { get; set; }
        public string? Error { get; set; }

        public string? Message { get; set; }
        public string? PreviewVersionId { get; set; }

        public string? LastVersionId { get; set; }  

    }

    public class SchemaFieldType
    {
        public string? ID { get; set; }
        public string? FieldName { get; set; }

        public string? FieldType { get; set; }



    }

    public class LanguageModel
    {
        public string? ID { get; set; }
        public string? Language { get; set; }

        public string? MarketRegion { get; set; }
        public string? Code { get; set; }
        public string? AssetItemId { get; set; }



    }
    public class MediaModel
    {
        public string? ID { get; set; }
        public string? MediaUrl { get; set; }

       



    }
    public class VersionModel
    {
        public string? ID { get; set; }
        public string? Number { get; set; }
        public string? Text { get; set; }
        public string? AssetItemId { get; set; }
        public string? LastVersion { get; set; }




    }

    public class WebsiteModel
    {
        public string? ID { get; set; }
        public string? ItemName { get; set; }

        public string? ItemPath { get; set; }

        public bool? IsPageItem { get; set; }
        public string? MasterPageLayoutPath { get; set; }

        public string? ParentID { get; set; }
        public string? AssetType { get; set; }

        public string? AssetItemSchemaMapped { get; set; }

    }

    public class WebSiteFieldModel
    {
        public string? ID { get; set; }
        public string? AssetFieldID { get; set; }

        public string? AssetFieldValue { get; set; }
        public string? AssetSchemaID { get; set; }

        public string? AssetItemID { get; set; }

        public string? FieldName { get; set; }



    }

    public class AssetComponentModel
    {
        public string? AssetItemComponentID { get; set; }
        public string? AssetItemID { get; set; }

        public string? ComponentPath { get; set; }
        public string? LinkedAssetItem { get; set; }
        public string? PlaceholderPath { get; set; }

    }
    public class AssetMasterLayoutModel
    {
        public string? AssetItemID { get; set; }
        public bool? IsItemPageType { get; set; }

        public string? MasterpagePath { get; set; }
      

    }
    public class SchemaFields
    {
        public string? ID { get; set; }
        public string? SchemaID { get; set; }

        public SchemaFieldsType? SchemaFieldType{ get; set; }

        public string? FieldData { get; set; }
        public string? FieldName { get; set; }


    }

    public class SchemaFieldsType
    {
        public string? ID { get; set; }
        public string? FieldName { get; set; }

        public string? FieldType { get; set; }

       


    }

    public class AssetFieldsDataModel
    {
        public string? AssetItemID  { get; set; }
        public string? AssetItemSchemaID { get; set; }

        public string? SchemaFieldID { get; set; }

        public string? AssetFieldID { get; set; }
        public string? AssetFieldValue { get; set; }
        
            




    }

}
