USE [TestDCA_V5]
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_fields_type]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_fields_type]
    @ID varchar(500)='', 
    @FieldName varchar(500), 
	@FieldType varchar(500),
    @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1,
    @Query int
AS
BEGIN
  --select * from AssetSchemaFields
if(@Query=1)
BEGIN
    INSERT INTO [dbo].[AssetFieldsType]
           (
           [FieldName]
           ,[FieldType]
         )
     VALUES
           (
           @FieldName, 
           @FieldType
           )
END
if(@Query=2)
    BEGIN
        UPDATE [dbo].[AssetFieldsType]
         SET 
           [FieldName] =  @FieldName,
            --[FieldData] =  @FieldData,
            [FieldType] = @FieldType
        WHERE ID= @ID
    END

if(@Query=3)
    BEGIN
           
        DELETE FROM [dbo].[AssetFieldsType]
            WHERE ID= @ID
    END

if(@Query=4)
    BEGIN
           
      SELECT  [ID]
      ,[FieldName]
      ,[FieldType]
     
      FROM 
        [dbo].[AssetFieldsType]

       WHERE ID= @ID
    END
    if(@Query=5)
    BEGIN
           
      SELECT  [ID]
      ,[FieldName]
      ,[FieldType]
     
      FROM 
        [dbo].[AssetFieldsType]

            Order BY [FieldType]
    END

   if(@Query=6)
    BEGIN
          -- Declare @ID as Varchar(500) 
        --set @ID='16E7CF1F-B810-4F75-981E-F51E5BCDEFBB'
           Declare @AssetItemfieldID as Varchar(100) ='742A803C-E018-4205-99C8-702598C9B5DA'
          Declare @FieldDataSourcePath as Varchar(500)
          Declare @FieldDataSourcePathNew as Varchar(500)

        set @FieldDataSourcePath=( select  AssetFieldValue from AssetItemFields 
        where assetitemid =(select top 1 ID from assetitem where AssetItemSchemaMapped =@ID) 
        and  AssetfieldID =@AssetItemfieldID
        )
     
        set @FieldDataSourcePath =(SELECT REPLACE(UPPER(@FieldDataSourcePath), 'LINK::', '') )
        set @FieldDataSourcePath=(SELECT  top 1 value as data
                FROM STRING_SPLIT(@FieldDataSourcePath, ';')
               ORDER BY data)
            --    OFFSET 1 ROWS
            --FETCH NEXT 1 ROWS ONLY;     
        print @FieldDataSourcePath


       -- set @FieldDataSourcePath=(Select Top 1 FieldDataSourcePath from AssetSchema where ID=@ID)
        Declare @ParentID as Varchar(500)
        set @ParentID=(
        Select Top 1  ait.AssetItemSchemaMapped 
        from assetitem ait  where  ait.ItemPath= LTRIM(@FieldDataSourcePath)
        )
         
        Select   
            ait.ID as ID ,
            ait.ItemName as FieldName, 
            ait.ItemPath as FieldType
        from assetitem ait
        where 
        ait.parentid = LTRIM(@ParentID)
        and LanguageID=@CurrentLanguageID
        and version =@CurrentVersionID
    END
   
        
END;


--select * from assetitem where id ='3230EAD9-34E6-46FE-9248-40A3D2A61E05'
--select  * from AssetItemFields 
--        where assetitemid =(select top 1 ID from assetitem where AssetItemSchemaMapped ='3230EAD9-34E6-46FE-9248-40A3D2A61E05') 
--        and  AssetfieldID ='742A803C-E018-4205-99C8-702598C9B5DA'

-- select * from assetitem where id ='3230EAD9-34E6-46FE-9248-40A3D2A61E05'
--select * from assetfieldsType where id ='742A803C-E018-4205-99C8-702598C9B5DA'
--select * from assetitem where AssetItemSchemaMapped ='3230EAD9-34E6-46FE-9248-40A3D2A61E05'
--exec dca_curd_asset_fields_type @ID = '3230EAD9-34E6-46FE-9248-40A3D2A61E05',     @FieldName='', 	@FieldType ='',  @CurrentLanguageID='D30C8FA2-3680-4080-BEA1-59222A625F26'	,    @Query =6
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_fields_type_based_on_path]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_fields_type_based_on_path]
    @ID varchar(500)='', 
    @FieldName varchar(500)='', 
	@FieldType varchar(500)='',
    @SchemaPath varchar(500)='',
    @Query int
AS
BEGIN
  --select * from AssetSchemaFields
if(@Query=1)
    BEGIN
     IF   UPPER(@SchemaPath) ='/UNIVERSALCMS'

                BEGIN 
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM 
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'ENTITYTYPE'
                            Order BY [FieldType]
                END 
     IF CHARINDEX('/CONTENT/', UPPER(@SchemaPath)) > 0 OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/CONTENT'

                BEGIN 
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM 
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'ENTITYTYPE'
                            Order BY [FieldType]
        END 
        IF CHARINDEX('/LANGUAGES/', UPPER(@SchemaPath)) > 0 OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/LANGUAGES'

        BEGIN 
            SELECT  [ID]
                ,[FieldName]
                ,[FieldType]
            FROM 
                [dbo].[AssetFieldsType]
                where 
                FieldCategory= 'ENTITYTYPE'
                    Order BY [FieldType]
        END 
                
     IF CHARINDEX('/SETTING/', UPPER(@SchemaPath)) > 0 OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/SETTING'

                BEGIN 
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM 
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'ENTITYTYPE'
                            Order BY [FieldType]
                END 
        IF CHARINDEX('/SCHEMA/', UPPER(@SchemaPath)) > 0  OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/SCHEMA'
                BEGIN 
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM 
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'DATATYPE'
                            Order BY [FieldType]
                END 
        IF CHARINDEX('/MEDIA/', UPPER(@SchemaPath)) > 0   OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/MEDIA' 
                BEGIN
                        SELECT  [ID]
                            ,[FieldName]
                            ,[FieldType]
                        FROM   
                            [dbo].[AssetFieldsType]
                         where 
                            FieldCategory= 'MEDIA_ENTITYTYPE'
                            Order BY [FieldType]
                END 
                IF CHARINDEX('/LAYOUT/', UPPER(@SchemaPath)) > 0   OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/LAYOUT'   
            BEGIN
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM   
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'LAYOUT_ENTITYTYPE'
                        Order BY [FieldType]
            END 
              
            IF CHARINDEX('/FORMS/', UPPER(@SchemaPath)) > 0  OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/FORMS'      
            BEGIN
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM   
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'FORM_ENTITYTYPE'
                        Order BY [FieldType]
            
            END
            IF CHARINDEX('/WEBSITES/', UPPER(@SchemaPath)) > 0   OR  UPPER(@SchemaPath) ='/UNIVERSALCMS/WEBSITES'   
            BEGIN
                    SELECT  [ID]
                        ,[FieldName]
                        ,[FieldType]
                    FROM   
                        [dbo].[AssetFieldsType]
                        where 
                        FieldCategory= 'SITE_ENTITYTYPE'
                        Order BY [FieldType]
            
            END
  END       
END;

--SELECT * FROM       [dbo].[AssetFieldsType]   where 
--                            FieldCategory= 'SCHEMA_ENTITYTYPE'
--                            SELECT * FROM       [dbo].[AssetFieldsType]   where 
--                            FieldCategory= 'DATATYPE'
--                            SELECT * FROM       [dbo].[AssetFieldsType]   where 
--                            FieldCategory= 'ENTITYTYPE'
--                            SELECT * FROM       [dbo].[AssetFieldsType]   where 
--                            FieldCategory= 'SCHEMA_ENTITYTYPE'
--                            SELECT * FROM       [dbo].[AssetFieldsType]   where 
--                            FieldCategory= 'LAYOUT_ENTITYTYPE'
                       
--                            SELECT * FROM       [dbo].[AssetFieldsType]   where 
--                            FieldCategory= 'MEDIA_ENTITYTYPE'

                            
                        
--exec dca_curd_asset_fields_type_based_on_path @ID = '',     @FieldName='', 	@FieldType ='',  @SchemaPath='/UniversalCMS/Content/ArticleSite', 	    @Query =1
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_item_components]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_item_components]
	@ID varchar(500)= '',
    @AssetItemID varchar(500)= '', 
	@ComponentPath varchar(500)= '', 
	@LinkedAssetItem  varchar(500)= '',
    @PlaceholderPath varchar(500)= '',
    @MoveOrder varchar(100) = '',
    @Query int

AS
BEGIN
      IF (@Query=1)
        BEGIN

        IF(@ID='')
                        BEGIN 
                        DECLARE @MaxSortOrder Varchar(500);
        set @MaxSortOrder= (SELECT  TOP 1  SortOrder FROM [dbo].[ComponentPresentation] 
        WHERE AssetItemID= @AssetItemID  ORDER BY SortOrder DESC);
               if(@MaxSortOrder is null)
               begin 
               set @MaxSortOrder=0
               end 
               --select @MaxSortOrder

                            INSERT INTO [dbo].[ComponentPresentation]
                                   (
                                   [AssetItemID]
                                   ,[ComponentPath]
                                   ,[LinkedAssetItem]
                                   ,[PlaceholderPath]
                                   ,[SortOrder]
                                  )
                             VALUES
                                   (
                                    @AssetItemID
                                   ,@ComponentPath
                                   ,@LinkedAssetItem
                                   ,@PlaceholderPath
                                   ,@MaxSortOrder +1
                                  )
                        END
        ELSE 
        BEGIN
                        
                                        UPDATE [dbo].[ComponentPresentation]
                                   SET 
                                      [AssetItemID] =  @AssetItemID,
                                     [ComponentPath] = @ComponentPath,
                                      [LinkedAssetItem] = @LinkedAssetItem,
                                      [PlaceholderPath] = @PlaceholderPath
                                        WHERE [ID] = @ID
                         
        END
       END

        if(@Query=3)
                BEGIN
                        DELETE FROM [dbo].[ComponentPresentation]
                    WHERE [ID] = @ID

                END
   
        if(@Query=4)
            BEGIN
                    SELECT 
                    [ID] as AssetItemComponentID
                ,[AssetItemID] as AssetItemID
                ,[ComponentPath] as ComponentPath
                ,[LinkedAssetItem] as LinkedAssetItem
                ,[PlaceholderPath] as PlaceholderPath
                ,SortOrder
        
                    FROM [dbo].[ComponentPresentation]
                        WHERE [AssetItemID] =  @AssetItemID
                        
                        ORDER BY SortOrder asc
                

            END  

             if(@Query=5)
            BEGIN
                    SELECT 
                     [ID] as AssetItemComponentID
                ,[AssetItemID] as AssetItemID
                ,[ComponentPath] as ComponentPath
                ,[LinkedAssetItem] as LinkedAssetItem
                ,[PlaceholderPath] as PlaceholderPath
        
                    FROM [dbo].[ComponentPresentation]
                        WHERE  [ID] =  @ID
                

            END  
            if(@Query=6)
            BEGIN
            DECLARE @SortOrderOfItem Varchar(500);
            DECLARE @SortOrderOfItemOther Varchar(500);
            DECLARE @AssetItemIDOther Varchar(500);
                        set @SortOrderOfItem= (SELECT  TOP 1  SortOrder FROM [dbo].[ComponentPresentation] 
                        WHERE ID= @ID  );
            if(@MoveOrder ='DOWN')
            
               BEGIN
                        
                        if(@SortOrderOfItem =1 or @SortOrderOfItem>1)
                               begin 
                                    set @SortOrderOfItem= @SortOrderOfItem+1
                                    set @AssetItemIDOther = (SELECT    AssetItemID  FROM [dbo].[ComponentPresentation] 
                                    WHERE id = @ID )
                                        UPDATE [dbo].[ComponentPresentation]
                                        SET SortOrder =  @SortOrderOfItem -1
                                        WHERE AssetItemID =@AssetItemIDOther
                                        and   sortorder = @SortOrderOfItem 

                                        UPDATE [dbo].[ComponentPresentation]
                                        SET SortOrder =  @SortOrderOfItem
                                        WHERE [ID] = @ID

                                       
                                end 
               END 
                if(@MoveOrder ='UP')
               BEGIN
                   BEGIN 
                    if( @SortOrderOfItem>1)
                                   begin 
                                        set @SortOrderOfItem= @SortOrderOfItem-1
                                        set @AssetItemIDOther = (SELECT    AssetItemID  FROM [dbo].[ComponentPresentation] 
                                        WHERE id = @ID )
                                            UPDATE [dbo].[ComponentPresentation]
                                            SET SortOrder =  @SortOrderOfItem +1
                                            WHERE AssetItemID =@AssetItemIDOther
                                            and   sortorder = @SortOrderOfItem
                                            
                                            UPDATE [dbo].[ComponentPresentation]
                                            SET SortOrder =  @SortOrderOfItem
                                            WHERE [ID] = @ID
                                    end 
                   END 
              END
            END      
END

 --exec dca_curd_asset_item_components  @ID='27156B9D-178F-4347-B769-48B485B6ED4C', @MoveOrder='UP' , @Query =6
  --exec dca_curd_asset_item_components  @ID='27156B9D-178F-4347-B769-48B485B6ED4C', @MoveOrder='DOWN' , @Query =6

--SELECT * FROM [TestDCA_V5].[dbo].[ComponentPresentation] where AssetItemId ='9004CFD8-518E-4308-952E-3891E77845DD' order by sortorder asc

--1 -F47DED06-3AAE-4E47-A8FA-9B94B1CE1CB4
--2- B0271ACB-B6BD-41D7-8115-F3539511F983
--3-10A665A1-CFA4-4878-A563-BC4FEAB5CFA1
--4- 27156B9D-178F-4347-B769-48B485B6ED4C
--SELECT   SortOrder FROM [dbo].[ComponentPresentation] WHERE AssetItemID= '9004CFD8-518E-4308-952E-3891E77845DD' ORDER BY SortOrder DESC
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_item_field_details]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_item_field_details]
	@AssetItemID varchar(500)= '',
    @AssetItemSchemaID varchar(500), 
	@AssetItemTreeeID varchar(500)='', 
    @SchemaFieldID varchar(500)= '',
    @AssetFieldID varchar(500)= '', 
    @AssetFieldValue NVARCHAR(MAX) = '' ,
    @Query int

AS
BEGIN
if(@Query=1)
BEGIN

if(@AssetFieldID = '')
    BEGIN 
    INSERT INTO [dbo].[AssetItemFields]
           (
           [AssetFieldID]
           ,[AssetFieldValue]
           ,[AssetSchemaID]
           ,[AssetItemID])
     VALUES
           (
          @SchemaFieldID
            ,@AssetFieldValue
            ,@AssetItemSchemaID
           ,@AssetItemID
           )
    END 
else 
    BEGIN 
    
    UPDATE [dbo].[AssetItemFields]
    SET 
       --[AssetFieldID] = @SchemaFieldID
      [AssetFieldValue] = @AssetFieldValue
      --,[AssetSchemaID] = @AssetItemSchemaID
      --,[AssetItemID] = @AssetItemID
    WHERE 
         ID= @AssetFieldID
    END

    --SELECT * FROM [AssetItemFields]
END 

if(@Query=4)
BEGIN
Select 
                                ass.ID as SchemaFieldID, 
                                ass.SchemaName  as SchemaFieldName,
                                ass.ParentID as SchemaParentID, 
                               -- aft.FieldName AS SchemaFieldName, 
                                AFT.FieldType AS SchemaFieldType,
                                @AssetItemID  as AssetItemID,
                                @AssetItemSchemaID as AssetSchemaID,
                               -- aif.ID as AssetFieldID,
                               (select ID from AssetitemFields where AssetItemId= @AssetItemID and AssetFieldID=  ass.ID) as AssetFieldID , 
                                --aif.AssetFieldValue AS AssetFieldValue
                                (select AssetFieldValue from AssetitemFields where AssetItemId= @AssetItemID and AssetFieldID=  ass.ID) as AssetFieldValue 
                                   -- ait.ID as AssetItemMainID
                        FROM AssetSchema as ass 
                        inner join  AssetFieldsType aft 
                                on ass.AssetTypeID = aft.ID
                        where 
                               ass.parentid = @AssetItemSchemaID

--            if not exists( select Top 1 *  from AssetItemFields where assetitemid =@AssetItemID)
--            BEGIN
--                    Select 
--                                ass.ID as SchemaFieldID, 
--                                ass.SchemaName  as SchemaFieldName,
--                                ass.ParentID as SchemaParentID, 
--                               -- aft.FieldName AS SchemaFieldName, 
--                                AFT.FieldType AS SchemaFieldType,
--                                aif.AssetItemID as AssetItemID,
--                                aif.AssetSchemaID as AssetSchemaID,
--                                aif.ID as AssetFieldID, 
--                                aif.AssetFieldValue AS AssetFieldValue
--                                   -- ait.ID as AssetItemMainID
--                        FROM AssetSchema as ass
--                        inner join  AssetFieldsType aft 
--                                on ass.AssetTypeID = aft.ID
--                        -- left join AssetItem ait
--                        -- on ass.id = ait.SchemaID
--                        left JOIN AssetitemFields aif
--                                on aif.id= aif.AssetFieldID
--                        where 
--                                ass.parentid = @AssetItemSchemaID
                                
        
--            END
--ELSE
--            BEGIN 
--                    select 
--                            aif.AssetFieldID AS SchemaFieldID, 
--                               ass.SchemaName as SchemaFieldName,
--                               ass.ParentID as SchemaParentID, 
--                               -- aft.FieldName AS SchemaFieldName, 
--                                aft.FieldType AS SchemaFieldType,
--                               aif.AssetItemID as AssetItemID,
--                               aif.AssetSchemaID as AssetSchemaID,
--                                aif.ID as AssetFieldID, 
--                               aif.AssetFieldValue AS AssetFieldValue
--                   from AssetItemFields  aif
--                   INNER JOIN AssetSchema ass 
--                   on 
--                        ass.id = aif.AssetFieldID
--                   inner join 
--                        AssetFieldsType aft 
--                    on 
--                        ass.AssetTypeID = aft.ID
--                   where 
--                        AssetSchemaid=@AssetItemSchemaID AND AssetItemID=@AssetItemID
--                        --where aif.AssetSchemaid='3CECF310-6B73-4C48-89B0-3E6BF151A819' AND aif.AssetItemID='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
          

--            END 
END
        
END;
-- where aif.AssetSchemaid='3CECF310-6B73-4C48-89B0-3E6BF151A819' AND aif.AssetItemID='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
           --select Top 1 *  from AssetItemFields where assetitemid ='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
           --select count(*) from AssetItemFields where assetitemid ='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
           -- select * from AssetItemFields where AssetSchemaid='3CECF310-6B73-4C48-89B0-3E6BF151A819' AND AssetItemID='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
           --select * from AssetItemFields where Assetschemaid ='3CECF310-6B73-4C48-89B0-3E6BF151A819' and assetitemid= '982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
           -- delete  from AssetItemFields where Assetschemaid ='3CECF310-6B73-4C48-89B0-3E6BF151A819' and assetitemid= '982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
-- exec dca_curd_asset_item_field_details @AssetItemID ='',    @AssetItemSchemaID ='3CECF310-6B73-4C48-89B0-3E6BF151A819',	@AssetItemTreeeID ='',    @Query =4
--exec dca_curd_asset_item_field_details @AssetItemID ='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF',    @AssetItemSchemaID ='3CECF310-6B73-4C48-89B0-3E6BF151A819',	@AssetItemTreeeID ='', @SchemaFieldID = '147430C6-719E-4C1E-83C3-0D038B5F2DC9',  @AssetFieldID = '',     @AssetFieldValue = 'cms overview shot description' ,   @Query =1
-- select *   FROM AssetFieldsType
--select * from AssetItemFields where AssetSchemaid='3CECF310-6B73-4C48-89B0-3E6BF151A819' AND AssetItemID='982C5020-54F1-4DA3-84AD-74BE7BAEE4DF'
--select * from assetitem 



GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_item_master]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_item_master]
	@ID varchar(500)= '',
    @ItemName varchar(500), 
	@ItemPath varchar(500)='', 
	@SchemaID  varchar(500),
    @IsPageItem varchar(500)=0,
    @MasterPageLayoutPath  varchar(500)= '',
    @ParentID varchar(500),
    @AssetType varchar(500),
    @AssetItemSchemaMapped varchar(500)='',
    @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1,
    @Query int

AS
BEGIN
  --select * from AssetItem
if(@Query=1)
BEGIN
    INSERT INTO [dbo].[AssetItem]
           (
           [ItemName]
           ,[ItemPath]
           ,[SchemaID]
           ,[IsPageItem]
           ,[MasterPageLayoutPath]
           ,[ParentID]
           ,[AssetItemSchemaMapped]
           ,[AssetType]
           ,LanguageID
           , Version
           , IsPreviewVersion)
     VALUES
           (
           @ItemName
           ,@ItemPath
           ,@SchemaID
           ,@IsPageItem
           ,@MasterPageLayoutPath
           ,@ParentID
           ,@AssetItemSchemaMapped
           ,@AssetType
           ,@CurrentLanguageID
           , @CurrentVersionID 
           ,1)


END
        if(@Query=2)

      

        IF EXISTS (SELECT * FROM  [AssetItem] where ID = @ID)
            BEGIN
                UPDATE [dbo].[AssetItem]
           SET 
              [ItemName] =  @ItemName,
              [ItemPath] = @ItemPath,
              [SchemaID] = @SchemaID,
              --[IsPageItem] = @IsPageItem, 
              --[MasterPageLayoutPath] = @MasterPageLayoutPath,
              [ParentID] = @ParentID, 
                [AssetType] = @AssetType,
               [AssetItemSchemaMapped]= @AssetItemSchemaMapped

                WHERE [ID] = @ID

            END
            else
            Begin
                        INSERT INTO [dbo].[AssetItem]
           (
           [ItemName]
           ,[ItemPath]
           ,[SchemaID]
           ,[IsPageItem]
           ,[MasterPageLayoutPath]
           ,[ParentID]
           ,[AssetItemSchemaMapped]
           ,[AssetType])
     VALUES
           (
           @ItemName
           ,@ItemPath
           ,@SchemaID
           ,@IsPageItem
           ,@MasterPageLayoutPath
           ,@ParentID
           ,@AssetItemSchemaMapped
           ,@AssetType)

            END 

        if(@Query=3)
            BEGIN
                    DELETE FROM [dbo].[AssetItem]
                WHERE [ID] = @ID

            END
   
           if(@Query=4)
            BEGIN
                    SELECT [ID]
              ,[ItemName]
              ,[ItemPath]
              ,[SchemaID]
              ,[IsPageItem]
              ,[MasterPageLayoutPath]
              ,[ParentID]
              ,[AssetType]
              ,AssetItemSchemaMapped
                    FROM [dbo].[AssetItem]
                     WHERE [ID] = @ID
                

            END
        
END;
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_item_masterlayout]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_item_masterlayout]
	@ID varchar(500),
    @IsItemPageType bit, 
	@MasterpagePath varchar(500),
    @Query int

AS
BEGIN
      IF (@Query=2)
        BEGIN          
            UPDATE [dbo].[AssetItem]
            SET 
            [IsPageItem] =  @IsItemPageType,
            [MasterPageLayoutPath] = @MasterpagePath
            WHERE [ID] = @ID
                         
       END
        if(@Query=4)
            BEGIN
                    SELECT 
                    [ID] as AssetItemID
                ,[IsPageItem] as IsItemPageType
                ,[MasterPageLayoutPath] as MasterpagePath
                    FROM [dbo].[AssetItem]
                        WHERE [ID] = @ID
                

            END  
        
END
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_languages]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_languages]
    @ID varchar(100)='', 
    @Code varchar(100)='',  
	@Language varchar(100)='', 
    @MarketRegion varchar(100)='', 
     @AssetTreeID varchar(100)='',
    @Query int
AS
BEGIN


if(@Query=1)
    BEGIN
    Declare @languageRootID  as Varchar(100) = '60ECC04F-DFC5-4FB4-8757-C4C0BF57211D'
    Declare @AssetItemSchemaMapped as varchar(100)
    Set @AssetItemSchemaMapped=  (SELECT  AssetItemSchemaMapped FROM [dbo].[AssetItem]WHERE id= @languageRootID)
    Declare @AssetItemID as varchar(100)

    Select 
        id AS 'ID',
        itemname as 'Language' ,
        'Code' AS 'Code',
        'MarketRegion' as 'MarketRegion'
        --SchemaID
    From 
        assetitem 
    Where  
        parentid = @AssetItemSchemaMapped
    END   
    
    if(@Query=2)
    BEGIN
   

    Select 
        ID ,
        ItemName,
        ItemPath,
       schemaid,
       AssetItemSchemaMapped,
        ParentID
    From 
        AssetItem 
    Where  
        ID = @AssetTreeID
    END  

     if(@Query=3)
    BEGIN
   

    SELECT 
        AssetItemID as 'ID' 
    FROM
     ASSETITEMFIELDS 
    WHERE 
        ASSETFIELDID = '48E2AD38-9CC1-4031-9F79-CD192B7B2DFB' 
    and 
        AssetFieldValue = @Code

    END  
END;

--dca_curd_asset_languages  @Query=3, @Code='en-US'
--select * from assetitem where id ='FA7B39A4-42FC-46E9-8BF0-6E3D61428DF2'
--exec dca_curd_asset_languages 	    @Query =1

--select * from assetitemfields where assetitemid = '30C7A471-007F-4437-9D3A-05546529D225'
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_media]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_media]
	@ID varchar(500)= '',
	@CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1,
    @Query int

AS
BEGIN
if(@Query=1)
BEGIN
select 
@ID as 'ID',
AssetFieldValue as 'MediaUrl'
from assetitemfields 
where assetitemid =(select  id  from assetitem where
AssetItemSchemaMapped=@ID and LanguageID=@CurrentLanguageID and Version=@CurrentVersionID)
and assetfieldid='BB07F1FC-8F63-47BA-83FE-C60E60D115E4'
END
END

--select  id  from assetitem where
--AssetItemSchemaMapped='19E5C756-26F3-4B60-BB0C-2E0C3CCE00A1' and LanguageID='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' and Version=30




   
  
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_media_upload_files]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_media_upload_files]
	@FileName nvarchar(255)= '',
    @ContentType nvarchar(100)='', 
	@FileData varbinary(MAX), 
    @AssetItemID varchar(100)= '',
    @AssetItemFieldID varchar(100)= '', 
    @SchemaFieldID varchar(100) = '' 
  

AS
BEGIN

if(@AssetItemFieldID !='')
begin 
select * from [AssetMediaUploadedFiles]
if exists( select  * from [AssetMediaUploadedFiles] where assetitemid = @AssetItemID and schemafieldid =@SchemaFieldID and AssetItemFieldID=@AssetItemFieldID)
        begin 
            UPDATE [dbo].[AssetMediaUploadedFiles]
               SET [FileName] = @FileName
                  ,[ContentType] = @ContentType 
                  ,[FileData] = @FileData 
                  --,[UploadedOn] = @AssetItemID
                  ,[AssetItemID]=@AssetItemID
                  ,[AssetItemFieldID] = @AssetItemFieldID
                  ,[SchemaFieldID] = @SchemaFieldID
    
             WHERE [AssetItemID]=@AssetItemID
                  and [AssetItemFieldID] = @AssetItemFieldID
                  and [SchemaFieldID] = @SchemaFieldID

                   update assetitemfields set assetfieldvalue = @FileName  where [AssetItemID]=@AssetItemID
                  and [ID] = @AssetItemFieldID
                  and [AssetFieldID] = @SchemaFieldID  

                  select AssetItemFieldID from [AssetMediaUploadedFiles] WHERE [AssetItemID]=@AssetItemID
                  and [AssetItemFieldID] = @AssetItemFieldID
                  and [SchemaFieldID] = @SchemaFieldID 
               
                  --select * from assetitemfields where assetitemid ='994EAA66-D0C7-4003-8C6F-81467F429959'
                 
    end 
      else 
      begin 
            DECLARE @InsertedID2s TABLE (ID varchar(500));


            INSERT INTO [dbo].[AssetMediaUploadedFiles]
                       ([FileName]
                       ,[ContentType]
                       ,[FileData]
                       ,[AssetItemID]
                       ,[AssetItemFieldID]
                       ,[SchemaFieldID])
                       OUTPUT INSERTED.ID INTO @InsertedID2s
                 VALUES
                       (
                        @FileName
                       ,@ContentType 
                       ,@FileData   
                       ,@AssetItemID
                       ,@AssetItemFieldID
                       ,@SchemaFieldID
                      )
        update assetitemfields set assetfieldvalue = @FileName  where [AssetItemID]=@AssetItemID
                  and [ID] = @AssetItemFieldID
                  and [AssetFieldID] = @SchemaFieldID  
            SELECT ID FROM @InsertedID2s;
      end 
end 
else 
begin


 --Declare @AssetSchemaFieldName as Varchar(500)
 --Declare @AssetSchemaFieldTypeID as Varchar(500)
 --Declare @AssetSchemaFieldTypeName as Varchar(500)
 --set @AssetSchemaFieldName= (SELECT schemaname FROM ASSETSCHEMA WHERE ID =@SchemaFieldID)
 --set @AssetSchemaFieldTypeID= (SELECT AssetTypeId FROM ASSETSCHEMA WHERE ID =@SchemaFieldID)
 --set @AssetSchemaFieldTypeName= (SELECT * FROM ASSETSCHEMA WHERE ID =@SchemaFieldID)

  Declare @AssetSchemaID as Varchar(500)
  set @AssetSchemaID= (SELECT schemaid FROM AssetItem WHERE ID =@AssetItemID)
  DECLARE @InsertedIDs TABLE (ID varchar(500));
 INSERT INTO [dbo].[AssetItemFields]
           (
           [AssetFieldID]
           ,[AssetFieldValue]
           ,[AssetSchemaID]
           ,[AssetItemID])
     OUTPUT INSERTED.ID INTO @InsertedIDs
     VALUES
     (
           @SchemaFieldID
           ,'Image_Url'
           ,@AssetSchemaID
           ,@AssetItemID)
 

Declare @AssetItemFieldIDNew as Varchar(500)
              SET @AssetItemFieldIDNew= (SELECT ID FROM @InsertedIDs);

INSERT INTO [dbo].[AssetMediaUploadedFiles]
           ([FileName]
           ,[ContentType]
           ,[FileData]
           ,[AssetItemID]
           ,[AssetItemFieldID]
           ,[SchemaFieldID])
     VALUES
           (
            @FileName
           ,@ContentType 
           ,@FileData   
           ,@AssetItemID
           ,@AssetItemFieldIDNew
           ,@SchemaFieldID
          )

           SELECT ID FROM @InsertedIDs;
end 

END
--Declare @binaryData as VARBINARY(MAX)
--SET @binaryData = CAST(CAST('test image2' AS VARCHAR(MAX)) AS VARBINARY(MAX));
--exec dca_curd_asset_media_upload_files @FileName ='/UniversalCMS/Media/Icon/IconSchema/Icon_Schema.png?assetItemID=70B85994-B66D-4C4E-BB0F-6EAC6D505BA2&assetItemFieldID=&schemaFieldID=BB07F1FC-8F63-47BA-83FE-C60E60D115E4',  
--@ContentType ='mage/png',	
--@FileData =@binaryData,    
--@AssetItemID ='70B85994-B66D-4C4E-BB0F-6EAC6D505BA2' ,
--@SchemaFieldID ='BB07F1FC-8F63-47BA-83FE-C60E60D115E4',   
--@AssetItemFieldID  ='47186A9A-9A34-4C88-B0FD-1C84DAAE535D'

--select * from assetitem where id ='70B85994-B66D-4C4E-BB0F-6EAC6D505BA2'  --DDEC57D8-3B6E-43B3-9F9C-A9FC28D387A2
--select * from assetitemfields where assetitemid ='70B85994-B66D-4C4E-BB0F-6EAC6D505BA2'
--select * from AssetMediaUploadedFiles where assetitemid ='70B85994-B66D-4C4E-BB0F-6EAC6D505BA2'
--delete from  assetitemfields where assetitemid ='8B1A6A7D-487E-409C-A21B-D674C9EFC940'

--delete from AssetMediaUploadedFiles where assetitemid ='8B1A6A7D-487E-409C-A21B-D674C9EFC940'

--/UniversalCMS/Media/Icon/ItemIcon/Icon_Media.jpg?
--assetItemID=9AF16C03-F102-434A-BA14-6C00A3AB042C
--&assetItemFieldID=17BA7E64-E65D-46DC-94B1-E8864E3C8FD0
--&schemaFieldID=BB07F1FC-8F63-47BA-83FE-C60E60D115E4

--delete from assetitemfields where id ='A1FBC3C6-B2E4-4D4F-A2B6-406FDE7816FA'

--select * from assetitemfields where id ='A1FBC3C6-B2E4-4D4F-A2B6-406FDE7816FA'

GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_schema]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_schema]
	@ID varchar(500)= '',
    @SchemaName varchar(500), 
	@SchemaPath varchar(500)='', 
	@ParentID  varchar(500)='',
    @AssetTypeID varchar(500)='',
    @FieldDataSourcePath varchar(500)='',
    @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1,
    @AssetItemTreeID  varchar(500)='',
    @Query int

AS
BEGIN
if(@Query=1)
BEGIN
DECLARE @InsertedIDs TABLE (ID varchar(500));
    INSERT INTO [dbo].[AssetSchema]
           (
           [SchemaName]
           ,[SchemaPath]
           ,[AssetTypeID]
           ,[ParentID]
           ,[FieldDataSourcePath])
     OUTPUT INSERTED.ID INTO @InsertedIDs
     VALUES
           (
           @SchemaName,
           @SchemaPath,
           @AssetTypeID,
           @ParentID,
           @FieldDataSourcePath);

      SELECT ID FROM @InsertedIDs;
     --SELECT SCOPE_IDENTITY();
END
if(@Query=2)
    BEGIN
        UPDATE [dbo].[AssetSchema]
         SET 
            [SchemaName] =  @SchemaName,
            [SchemaPath] =  @SchemaPath,
            [AssetTypeID]=  @AssetTypeID,
            [ParentID] = [ParentID],
            [FieldDataSourcePath]=@FieldDataSourcePath
        WHERE ID= @ID
    END

if(@Query=3)
    BEGIN
            DELETE FROM [dbo].[AssetSchema]
            WHERE ID= @ID
            Declare @AssetId as Varchar(500)
             set @AssetId=(Select Top 1 ID from assetitem where AssetItemSchemaMapped= @ID)
            -- select * from AssetMediaUploadedFiles
             Delete from AssetMediaUploadedFiles where AssetItemID=@AssetId 
              DELETE from ComponentPresentation where AssetItemID=@AssetId
            DELETE from AssetItemFields where AssetItemID=@AssetId
             DELETE FROM  assetitem where AssetItemSchemaMapped= @ID

    END
   
   if(@Query=4)
    BEGIN


        DECLARE @ParentIDOfSchema Varchar(500);
        set @ParentIDOfSchema= (SELECT  [ParentID] FROM [dbo].[AssetSchema]  WHERE ID= @ID);
        if exists(
            Select 1 from assetschema ass 
            inner join assetitem aii
            on ass.id= aii.AssetItemSchemaMapped
            and 
            ass.ParentID = aii.ParentID
            and 
            ass.parentid =@ParentIDOfSchema
           and aii.AssetItemSchemaMapped =@ID
             and aii.LanguageID =@CurrentLanguageID
             and aii.Version = @CurrentVersionID
            )
            --select * from assetitem where SchemaID ='2EB94A78-CC78-4C33-84EA-C2B583A9C8BD'
            --Select *   from assetschema where id = '2EB94A78-CC78-4C33-84EA-C2B583A9C8BD' 
           BEGIN 
                 Select 
             aii.ID as ID,
             aii.itemname  AS SchemaName, 
             aii.ItemPath AS SchemaPath ,
             aii.parentid AS parentID, 
             aii.assettype AS AssetTypeID ,
             aii.SchemaID as AssetItemSchema,
             (Select Top 1 SchemaPath  from assetschema where id = aii.SchemaID ) as AssetItemSchemaPath ,
             
           
             --CASE aii.SchemaID
             --       WHEN '' THEN ''  
             --       When null then ''
             --   ELSE 
             --       (Select Top 1 SchemaPath  from assetschema where id = aii.SchemaID )
             --       END  as  AssetItemSchemaPath  ,

                -- CASE 
                --    WHEN LEN(ISNULL(aii.SchemaID, '')) = 0 
                --    THEN '' 
                --    ELSE  (Select Top 1 SchemaPath  from assetschema where id = aii.SchemaID )
                --END AS AssetItemSchemaPath,
                aii.SchemaID as AssetItemSchemaPath,
                '' as 'FieldDataSourcePath',
             --ass.SchemaPath as AssetItemSchemaPath,
            aii.AssetItemSchemaMapped as AssetItemSchemaMapped
             from assetschema ass 
             inner join assetitem aii
             on ass.id= aii.AssetItemSchemaMapped
             and 
             ass.ParentID = aii.ParentID
            
             and 
             ass.parentid =@ParentIDOfSchema
            
             and aii.AssetItemSchemaMapped =@ID 
              and aii.LanguageID =@CurrentLanguageID
             and aii.Version = @CurrentVersionID;

                WITH BreadcrumbCTE AS (
                SELECT 
                    ID, 
                    SchemaName, 
                   ParentID, 
                    1 AS [Level] -- Track depth
                FROM AssetSchema
                WHERE ID = @ID

                UNION ALL
                SELECT 
                    c.ID, 
                    c.SchemaName, 
                    c.ParentID, 
                    b.[Level] + 1 AS [Level]
                FROM AssetSchema c
                INNER JOIN BreadcrumbCTE b ON c.ID = b.ParentID
  
                )
                SELECT ID, SchemaName, ParentID,Level
                FROM BreadcrumbCTE
                ORDER BY [Level] desc
           
            END  
            ELSE 
            BEGIN 
                SELECT [ID] as ID
                     ,[SchemaName] AS SchemaName
                    ,[SchemaPath] AS SchemaPath 
                    ,[AssetTypeID]AS AssetTypeID
                     ,[ParentID] AS parentID
                     ,'' as AssetItemSchema
                     ,'' as AssetItemSchemaPath 
                     , [FieldDataSourcePath] as 'FieldDataSourcePath'
                      ,[ID] as AssetItemSchemaMapped
                    FROM [dbo].[AssetSchema]
                WHERE ID=@ID;
                WITH BreadcrumbCTE AS (
                SELECT 
                    ID, 
                    SchemaName, 
                   ParentID, 
                    1 AS [Level] -- Track depth
                FROM AssetSchema
                WHERE ID = @ID

                UNION ALL
                SELECT 
                    c.ID, 
                    c.SchemaName, 
                    c.ParentID, 
                    b.[Level] + 1 AS [Level]
                FROM AssetSchema c
                INNER JOIN BreadcrumbCTE b ON c.ID = b.ParentID
  
                )
                SELECT ID, SchemaName, ParentID,Level
                FROM BreadcrumbCTE
                ORDER BY [Level] desc
            END   

    END
      if(@Query=5)
    BEGIN
       
   

           UPDATE [dbo].[AssetItem]
           SET 
              [ItemPath] = @SchemaPath
         WHERE  AssetItemSchemaMapped =@AssetItemTreeID 
         
        -- DECLARE @AssetItemSchemaMapped Varchar(500);
        --set @AssetItemSchemaMapped= ( SELECT AssetItemSchemaMapped FROM ASSETITEM   WHERE ID= @ID);

          UPDATE [dbo].[AssetSchema]
           SET 
              SchemaPath = @SchemaPath
         WHERE  [ID] =@AssetItemTreeID
    END
    if(@Query=6)
    BEGIN
       
   SELECT [ID]
      ,[ItemName]
      ,[ItemPath]
      ,[SchemaID]
      ,[IsPageItem]
      ,[MasterPageLayoutPath]
      ,[ParentID]
      ,[AssetType]
      ,[AssetItemSchemaMapped]
  FROM [dbo].[AssetItem]

  where id =@ID

    END
END;

--exec [dbo].[dca_curd_asset_schema]	@ID='EB60F493-F53B-4388-B17E-B3D1A3A0456E',    @SchemaName='', 	@SchemaPath ='', 	@ParentID  ='',   @AssetTypeID ='',  @Query =4

--exec [dbo].[dca_curd_asset_schema]	@ID='11CD8862-0CFA-4EB7-A670-9ABDF8217B29',    @SchemaName='', 	@SchemaPath ='', 	@ParentID  ='',   @AssetTypeID ='',  @Query =4

--SELECT [ID] as ID
--                     ,[SchemaName] AS SchemaName
--                    ,[SchemaPath] AS SchemaPath 
--                    ,[AssetTypeID]AS AssetTypeID
--                     ,[ParentID] AS parentID
--                     ,'' as AssetItemSchema
--                      ,''as AssetItemSchemaMapped
--                    FROM [dbo].[AssetSchema]
--                WHERE ID='11CD8862-0CFA-4EB7-A670-9ABDF8217B29';

--select * from assetitem where id ='43CFF9C3-D583-4634-B6AE-0B099CFA20E3'
--select * from assetSchema where id ='42E0C3D6-2DFE-4B26-A4F2-2EFA988E37CC'

-- UPDATE [dbo].[AssetItem]
--           SET 
--              [ItemPath] = '/UniversalCMS/Content/SharedData/Blog/header3'

--         WHERE  id ='42E0C3D6-2DFE-4B26-A4F2-2EFA988E37CC'
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_schema_fields]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_schema_fields]
	@ID varchar(500)= '',
    @SchemaID varchar(500), 
	@FieldTypeID varchar(500), 
	--@FieldData  varchar(500)='',
    @FieldName  varchar(500),
    @Query int
AS
BEGIN
  --select * from AssetSchemaFields
if(@Query=1)
BEGIN
    INSERT INTO [dbo].[AssetSchemaFields]
           (
           [SchemaID]
           ,[FieldTypeID]
          -- ,[FieldData]
           ,[FieldName])
     VALUES
           (
           @SchemaID, 
           @FieldTypeID,
          -- @FieldData, 
           @FieldName )
END
if(@Query=2)
    BEGIN
        UPDATE [dbo].[AssetSchemaFields]
         SET 
            [FieldTypeID] =  @FieldTypeID,
            --[FieldData] =  @FieldData,
            [FieldName] = @FieldName
        WHERE ID= @ID
    END

if(@Query=3)
    BEGIN
           
        DELETE FROM [dbo].[AssetSchemaFields]
            WHERE ID= @ID
    END

    if(@Query=4)
    BEGIN
           
      SELECT TOP (1000) [ID]
      ,[SchemaID]
      ,[FieldTypeID]
     -- ,[FieldData]
      ,[FieldName]
  FROM [TestPFP].[dbo].[AssetSchemaFields]

            WHERE ID= @ID
    END
   
   
        
END;

--exec dca_curd_asset_schema_fields @ID = '0183C8A4-A2A0-4F34-A180-C245C03771CA',    @SchemaID='', 	@FieldTypeID ='',  	@FieldData  ='',     @FieldName ='',     @Query =4
--exec dca_curd_asset_schema_fields @ID = '0183C8A4-A2A0-4F34-A180-C245C03771CA',    @SchemaID='710FBE40-8EBD-4FDE-BA99-282501FA809A', 	@FieldTypeID ='1E0C6229-01D2-45E5-8A66-65F2964DDD8F',  	@FieldData  ='Test of Footer SingleText second',     @FieldName ='Title',     @Query =2
--exec dca_curd_asset_schema_fields @ID = '',  @SchemaID='710FBE40-8EBD-4FDE-BA99-282501FA809A', 	@FieldTypeID ='1E0C6229-01D2-45E5-8A66-65F2964DDD8F',  	@FieldData  ='Test of Footer SingleText forth',     @FieldName ='Title',     @Query =1
--exec dca_curd_asset_schema_fields @ID = 'A3FD697A-010F-415F-9974-08FE96DAFDDB',    @SchemaID='710FBE40-8EBD-4FDE-BA99-282501FA809A', 	@FieldTypeID ='1E0C6229-01D2-45E5-8A66-65F2964DDD8F',  	@FieldData  ='Test of Footer SingleText forth',     @FieldName ='Title',     @Query =3
--select * from AssetSchemaFields where schemaid = '710FBE40-8EBD-4FDE-BA99-282501FA809A'
--select * from AssetSchemaFields where id = '0183C8A4-A2A0-4F34-A180-C245C03771CA'
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_asset_versions]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_asset_versions]
    @DefaultLanguage varchar(100)='',  
    @Language varchar(100)='',  
	@AssetItemID varchar(100)='', 
    @PreviewVersion  int = 1,
     @AssetItemPath varchar(100)='', 
     @VersionID int =0,
    @Query int
AS
BEGIN


if(@Query=1)
  
  Begin
    Select  
        id as AssetID,
        version as Number,
        -- 'Version-' + CONVERT(VARCHAR(100), version) +'(PreviewVersion-'+ CONVERT(varchar(1), IsPreviewVersion) +')' as Text

        CASE
            WHEN IsPreviewVersion = 1 THEN 
            'Version-' + CONVERT(VARCHAR(100), version) +'(Preview Version) ' 

            WHEN IsPreviewVersion = 0  or IsPreviewVersion is null THEN 
            'Version-' + CONVERT(VARCHAR(100), version) 
            
            ELSE 'Unknown'
            END AS Text
        
    From 
        assetitem 

      where AssetItemSchemaMapped = @AssetItemID and LanguageID = @Language
      order by version desc

    END  
    
    if(@Query=2)
  
  Begin

    DECLARE @ExistedHigherVersion INT = 0;
    DECLARE @InsertedIDs TABLE (ID VARCHAR(500));
    Set @ExistedHigherVersion =
               (    Select 
                        TOP 1 version 
                    From        
                        assetitem 
                  where 
                            AssetItemSchemaMapped = @AssetItemID 
                  and    
                            LanguageID = @Language
                  order by version desc
                  )

      print @ExistedHigherVersion

     if(@ExistedHigherVersion <> 0)
            begin

                  INSERT INTO [dbo].[AssetItem]
                       ([ItemName]
                       ,[ItemPath]
                       ,[SchemaID]
                       ,[IsPageItem]
                       ,[MasterPageLayoutPath]
                       ,[ParentID]
                       ,[AssetType]
                       ,[AssetItemSchemaMapped]
                       ,[LanguageID]
                       ,[Version]
                       ,[IsPreviewVersion])
                    OUTPUT INSERTED.ID INTO @InsertedIDs
                   select 
                            ItemName, 
                            ItemPath,
                            SchemaID,
                            IsPageItem,
                            MasterPageLayoutPath,
                            ParentID,
                            AssetType,
                            AssetItemSchemaMapped,
                            LanguageID,
                            @ExistedHigherVersion+1,
                            0
                        from 
                            AssetItem  
                         where 
                            AssetItemSchemaMapped =@AssetItemID and LanguageID =@Language and version = @ExistedHigherVersion

                           
                             select version FROM ASSETITEM WHERE ID = (SELECT ID FROM @InsertedIDs)

            end 
        else
            begin 
                    DECLARE @ExistedHigherVersionDefaultLanguage INT = 0;
                   set @ExistedHigherVersionDefaultLanguage =
                   (    Select 
                            TOP 1 version 
                        From        
                            assetitem 
                      where 
                                AssetItemSchemaMapped = @AssetItemID
                      and    
                                LanguageID = @DefaultLanguage
                      order by version desc
                      )
                      INSERT INTO [dbo].[AssetItem]
                           ([ItemName]
                           ,[ItemPath]
                           ,[SchemaID]
                           ,[IsPageItem]
                           ,[MasterPageLayoutPath]
                           ,[ParentID]
                           ,[AssetType]
                           ,[AssetItemSchemaMapped]
                           ,[LanguageID]
                           ,[Version])
                        OUTPUT INSERTED.ID INTO @InsertedIDs
                       select 
                                ItemName, 
                                ItemPath,
                                SchemaID,
                                IsPageItem,
                                MasterPageLayoutPath,
                                ParentID,
                                AssetType,
                                AssetItemSchemaMapped,
                                @Language,
                                1
                            from 
                                AssetItem  
                             where 
                                AssetItemSchemaMapped =@AssetItemID and LanguageID =@DefaultLanguage and Version = @ExistedHigherVersionDefaultLanguage
                                --SELECT ID FROM @InsertedIDs

                                 select version FROM ASSETITEM WHERE ID = (SELECT ID FROM @InsertedIDs)
            end  
    END   
    if(@Query=3)
  
  Begin
    Select  top 1
        id as AssetID,
        version as Number,
        'Version-' + CONVERT(VARCHAR(100), version)  as Text,
        version as LastVersion
    From 
        assetitem 

      where AssetItemSchemaMapped = @AssetItemID and LanguageID = @Language
      order by version desc

    END  
    if(@Query=4) -- to set preview version
  
  Begin
  if exists (
    Select  
        id as AssetID,
        version as Number,
        'Version-' + CONVERT(VARCHAR(100), version)  as Text,
        version as LastVersion
    From 
        assetitem 
      where AssetItemSchemaMapped = @AssetItemID and LanguageID = @Language 
      )
      begin 
        Update  assetitem  set IsPreviewVersion = 0 where AssetItemSchemaMapped = @AssetItemID and LanguageID = @Language  
        Update assetitem set IsPreviewVersion = 1 
        where AssetItemSchemaMapped = @AssetItemID and LanguageID = @Language  and version = @PreviewVersion
     
     select Version from assetitem  where AssetItemSchemaMapped = @AssetItemID and LanguageID = @Language  and version = @PreviewVersion
     
     end 

      
     END
      if(@Query=5) -- to get preview version
  
  Begin
  if exists (
    Select  
        id as AssetID,
        version as Number,
        'Version-' + CONVERT(VARCHAR(100), version)  as Text,
        version as LastVersion
    From 
        assetitem 
      where ItemPath = @AssetItemPath and LanguageID = @Language 
      and IsPreviewVersion = 1
      )
      begin 
        
     select Version from assetitem 
     where ItemPath = @AssetItemPath and LanguageID = @Language  and IsPreviewVersion = 1
     
     end 
     else 
     begin 
     select Top 1 Version 
     from assetitem 
      where ItemPath = @AssetItemPath and LanguageID = @Language
      order by version desc 

     end 

      
     END
   if(@Query=6) -- to delete version of asset item 
  
  Begin

  BEGIN TRY
    BEGIN TRANSACTION;
                    Declare @AssetItemNew as Varchar(500)
                    SET @AssetItemNew  = (Select id from assetitem where AssetItemSchemaMapped =@AssetItemID and LanguageID = @Language  and version =  @VersionID )
                     DELETE FROM AssetItemFields WHERE ASSETITEMID =@AssetItemNew 
                    DELETE FROM ComponentPresentation WHERE ASSETITEMID =@AssetItemNew
                      DELETE 
                          FROM [dbo].[AssetItem]
                      WHERE
                               ID =@AssetItemNew
                         Select top 1 version from [dbo].[AssetItem] where AssetItemSchemaMapped =@AssetItemID   order by version desc

                                                      
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
                    IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;


                    print ERROR_NUMBER()
                    print ERROR_MESSAGE()
    END CATCH;
  END 
END


--exec dca_curd_asset_versions 	    @Query =1, @Language= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' , @AssetItemID='A04C8611-3048-4DA7-946E-25DEFDEB95AE'

--select * from assetitem where AssetItemSchemaMapped = '784BC6D8-CB57-4726-993A-2991CEED917B'

--delete from assetitem where AssetItemSchemaMapped = '784BC6D8-CB57-4726-993A-2991CEED917B' and version >2

--exec dca_curd_asset_versions 	    @Query =2, @DefaultLanguage= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' ,@Language= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' , @AssetItemID='784BC6D8-CB57-4726-993A-2991CEED917B'

--exec dca_curd_asset_versions 	    @Query =2, @DefaultLanguage= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' ,@Language= '75D751D6-AD63-434E-9C96-800D2C1761EE' , @AssetItemID='784BC6D8-CB57-4726-993A-2991CEED917B'  -- for spanish

--exec dca_curd_asset_versions 	    @Query =4, @DefaultLanguage= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' ,@Language= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' , @AssetItemID='7E063781-8632-4075-A6C2-C6C49DB1BE53' , @PreviewVersion=1







GO
/****** Object:  StoredProcedure [dbo].[dca_curd_AssetFields]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_AssetFields]
	@ID varchar(500)= '',
    @FieldName varchar(500), 
	@FieldType varchar(500), 
    @Query int
AS
BEGIN
  --select * from AssetSchemaFields
if(@Query=1)
BEGIN
    INSERT INTO [dbo].[AssetFields]
           (
           [FieldName],
           [FieldType])
     VALUES
           (
          @FieldName,
           @FieldType
           )
END
if(@Query=2)
    BEGIN
        UPDATE [dbo].[AssetFields]
   SET 
      [FieldName] = @FieldName,
      [FieldType] = @FieldType
        WHERE ID= @ID
    END

if(@Query=3)
    BEGIN
           
       DELETE FROM [dbo].[AssetFields]
            WHERE ID= @ID
    END

    if(@Query=4)
    BEGIN
           
     SELECT [ID]
      ,[FieldName]
      ,[FieldType]
  FROM [dbo].[AssetFields]
            
    END
   
   
        
END;

--EXEC dca_curd_AssetFields  @ID = '0E6A14C7-B8EB-4042-AC5A-450DCE5B3FFA',    @FieldName ='', 	@FieldType ='',     @Query =4

--SELECT * FROM AssetFields




GO
/****** Object:  StoredProcedure [dbo].[dca_curd_duplicate_item]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROCEDURE [dbo].[dca_curd_duplicate_item]
    @AssetItemId varchar(100)='', 
    @IsDuplicateSubitems bit = 0 ,
    @Query int
AS
BEGIN
   if(@Query=1)
    BEGIN
           
                    SELECT 
                        assetitemschemamapped as 'ID', 
                        ParentID, 
                        ItemPath, 
                        1 AS HierarchyLevel
                    FROM AssetItem
                    WHERE ParentID = @AssetItemId
               

    END 


if(@Query=2)
    BEGIN
     SET NOCOUNT ON;
    --Declare @AssetItemId as Varchar(500)
	--set @AssetItemId='4B3E4E17-A292-4CCB-8B4D-4EDE467A8B65'
    Declare @AssetItemSchemaMapped as Varchar(500)
    -- set @AssetItemSchemaMapped=(SELECT AssetItemSchemaMapped from ASSETITEM WHERE ID =  @AssetItemId)
    set @AssetItemSchemaMapped=@AssetItemId
    --set @AssetItemId= (SELECT ID from ASSETITEM WHERE AssetItemSchemaMapped =  @AssetItemSchemaMapped)
            --DECLARE @InsertedIDs TABLE (ID VARCHAR(500));
      
            --INSERT INTO ASSETSCHEMA 
            --                    (
            --                        [SchemaName] 
            --                       ,[SchemaPath]
            --                       ,[ParentID]
            --                       ,[AssetTypeID]
            --                       ,[FieldDataSourceID]
            --                       ,[FieldDataSourcePath]
            --                    )
            --                    OUTPUT INSERTED.ID INTO @InsertedIDs
            --                    SELECT  
            --                        [SchemaName]+'_Copy'
            --                       ,[SchemaPath]
            --                       ,[ParentID]
            --                       ,[AssetTypeID]
            --                       ,[FieldDataSourceID]
            --                       ,[FieldDataSourcePath]
            --                    FROM 
            --                        ASSETSCHEMA
            --                     WHERE 
            --                        ID =  @AssetItemSchemaMapped;
        
            --SET @AssetSchemaNewInsertdID= (SELECT ID FROM @InsertedIDs);

            --select * from assetitem WHERE AssetItemSchemaMapped =  @AssetItemSchemaMapped 

                Declare @AssetSchemaNewInsertdID as Varchar(500)=''

                Declare @AssetItemIdCursor  as Varchar(500)
            --DECLARE db_cursor CURSOR FOR 
            DECLARE db_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT ID from ASSETITEM  WHERE AssetItemSchemaMapped =  @AssetItemSchemaMapped 


 
            OPEN db_cursor
            FETCH NEXT FROM db_cursor INTO @AssetItemIdCursor 
    
             WHILE @@FETCH_STATUS = 0  
 
             BEGIN 
             --select @AssetItemIdCursor
            
                         BEGIN TRY
                         BEGIN TRANSACTION;
                                --*****************
                                if(@AssetSchemaNewInsertdID ='')
                                    BEGIN 
                                        DECLARE @InsertedIDs TABLE (ID VARCHAR(500))
                                        --select * from assetschema where ID =  @AssetItemSchemaMapped;
                                        INSERT INTO ASSETSCHEMA 
                                        (
                                            [SchemaName] 
                                            ,[SchemaPath]
                                            ,[ParentID]
                                            ,[AssetTypeID]
                                            ,[FieldDataSourceID]
                                            ,[FieldDataSourcePath]
                                        )
                                        OUTPUT INSERTED.ID INTO @InsertedIDs
                                        SELECT  
                                            [SchemaName]+'_Copy'
                                            ,[SchemaPath]
                                            ,[ParentID]
                                            ,[AssetTypeID]
                                            ,[FieldDataSourceID]
                                            ,[FieldDataSourcePath]
                                        FROM 
                                            ASSETSCHEMA
                                            WHERE 
                                            ID =  @AssetItemSchemaMapped;

                                                 SET @AssetSchemaNewInsertdID= (SELECT ID FROM @InsertedIDs);
                                        END 
                                        --else 
                                        --begin 
                                        --  SET @AssetSchemaNewInsertdID= (SELECT ID FROM ASSETSCHEMA where );
                                        --end 
                                        
                           -- select @AssetSchemaNewInsertdID as '@AssetSchemaNewInsertdID'
                           -- select @AssetItemIdCursor as '@AssetItemIdCursor'
                                        DECLARE @InsertedAssetItemIDs TABLE (ID VARCHAR(500));
                                        INSERT INTO [dbo].[AssetItem]
                                               (
                                               [ItemName]
                                               ,[ItemPath]
                                               ,[SchemaID]
                                               ,[IsPageItem]
                                               ,[MasterPageLayoutPath]
                                               ,[ParentID]
                                               ,[AssetType]
                                               ,[AssetItemSchemaMapped]
                                               ,[LanguageID]
                                                ,[Version]
                                                ,[IsPreviewVersion])
                                        OUTPUT INSERTED.ID INTO @InsertedAssetItemIDs
                                        SELECT  
                                            [ItemName]+'_Copy'
                                           ,[ItemPath]+'_Copy'
                                           ,[SchemaID]
                                           ,[IsPageItem]
                                           ,[MasterPageLayoutPath]
                                           ,[ParentID]
                                           ,[AssetType]
                                           ,@AssetSchemaNewInsertdID
                                            ,[LanguageID]
                                            ,[Version]
                                            ,[IsPreviewVersion]
                                        FROM 
                                            AssetItem
                                         WHERE 
                                            ID =  @AssetItemIdCursor;

                                        Declare @AssetItemNewInsertdID as Varchar(500)
                                        -- SELECT ID FROM @InsertedAssetItemIDs
                                        SET @AssetItemNewInsertdID= (SELECT ID FROM @InsertedAssetItemIDs);
                                        delete  from @InsertedAssetItemIDs
                                            
                                          -- select @AssetItemNewInsertdID as '@AssetItemNewInsertdID'
                                        INSERT INTO [dbo].[AssetItemFields]
                                            (
                                            [AssetFieldID]
                                            ,[AssetFieldValue]
                                            ,[AssetSchemaID]
                                            ,[AssetItemID]
                                            )
                                        SELECT  
                                            [AssetFieldID]
                                            ,[AssetFieldValue]
                                            ,[AssetSchemaID]
                                            ,@AssetItemNewInsertdID
                                        FROM 
                                            assetitemfields
                                        WHERE 
                                            AssetItemId =  @AssetItemIdCursor;

                                        INSERT INTO [dbo].[AssetMediaUploadedFiles]
                                               (
                                                   [FileName]
                                                   ,[ContentType]
                                                   ,[FileData]
                                                   ,[UploadedOn]
                                                   ,[AssetItemID]
                                                   ,[AssetItemFieldID]
                                                   ,[SchemaFieldID]
                                                   )
                                               SELECT  
                                                   [FileName]
                                                   ,[ContentType]
                                                   ,[FileData]
                                                   ,[UploadedOn]
                                                   ,@AssetItemNewInsertdID
                                                   ,[AssetItemFieldID]
                                                   ,[SchemaFieldID]
                                               FROM 
                                                    [AssetMediaUploadedFiles]
                                               WHERE 
                                                    AssetItemID =  @AssetItemId;



                                            INSERT INTO [dbo].[ComponentPresentation]
                                               (
                                               [AssetItemID]
                                               ,[ComponentPath]
                                               ,[LinkedAssetItem]
                                               ,[PlaceholderPath]
                                               )
                                            SELECT  
                                                @AssetItemNewInsertdID
                                                ,[ComponentPath]
                                                ,[LinkedAssetItem]
                                                ,[PlaceholderPath]
                                            FROM 
                                                componentpresentation
                                            WHERE 
                                                AssetItemId =  @AssetItemIdCursor;
                    COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                    IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;

                    print ERROR_NUMBER()
                    print ERROR_MESSAGE()
            END CATCH;

        --*************************
            FETCH NEXT FROM db_cursor INTO @AssetItemIdCursor 
        END 
        CLOSE db_cursor  
        DEALLOCATE db_cursor 

    END  
END

--exec  dca_curd_duplicate_item @AssetItemId ='32546B74-F641-41B9-BDC8-23195E001189',     @IsDuplicateSubitems  = 0 ,    @Query=2




  

GO
/****** Object:  StoredProcedure [dbo].[dca_curd_duplicate_item_old]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create  PROCEDURE [dbo].[dca_curd_duplicate_item_old]
    @AssetItemId varchar(100)='', 
    @IsDuplicateSubitems bit = 0 ,
    @Query int
AS
BEGIN
   if(@Query=1)
    BEGIN
           
                    SELECT 
                        assetitemschemamapped as 'ID', 
                        ParentID, 
                        ItemPath, 
                        1 AS HierarchyLevel
                    FROM AssetItem
                    WHERE ParentID = @AssetItemId
               

    END 


if(@Query=2)
    BEGIN
     SET NOCOUNT ON;
    --Declare @AssetItemId as Varchar(500)
	--set @AssetItemId='4B3E4E17-A292-4CCB-8B4D-4EDE467A8B65'
    Declare @AssetItemSchemaMapped as Varchar(500)
   -- set @AssetItemSchemaMapped=(SELECT AssetItemSchemaMapped from ASSETITEM WHERE ID =  @AssetItemId)
    set @AssetItemSchemaMapped=@AssetItemId
    set @AssetItemId= (SELECT ID from ASSETITEM WHERE AssetItemSchemaMapped =  @AssetItemSchemaMapped)

    DECLARE @InsertedIDs TABLE (ID VARCHAR(500));
   -- SELECT AssetItemSchemaMapped from ASSETITEM WHERE ID =  @AssetItemId
   -- SELECT * FROM ASSETITEM WHERE ID =  @AssetItemId
   --SELECT * FROM ASSETSCHEMA WHERE ID = (SELECT AssetItemSchemaMapped from ASSETITEM WHERE ID =  @AssetItemId)
   --OUTPUT inserted.TargetIdentityColumn INTO @InsertedIDs(NewID) -- Captures the IDs
  
            INSERT INTO ASSETSCHEMA 
            (
                [SchemaName] 
               ,[SchemaPath]
               ,[ParentID]
               ,[AssetTypeID]
               ,[FieldDataSourceID]
               ,[FieldDataSourcePath]
            )
            OUTPUT INSERTED.ID INTO @InsertedIDs
            SELECT  
                [SchemaName]+'_Copy'
               ,[SchemaPath]
               ,[ParentID]
               ,[AssetTypeID]
               ,[FieldDataSourceID]
               ,[FieldDataSourcePath]
            FROM 
                ASSETSCHEMA
             WHERE 
                ID =  @AssetItemSchemaMapped;

              Declare @AssetSchemaNewInsertdID as Varchar(500)
              SET @AssetSchemaNewInsertdID= (SELECT ID FROM @InsertedIDs);

           

        DECLARE @InsertedAssetItemIDs TABLE (ID VARCHAR(500));
            INSERT INTO [dbo].[AssetItem]
                   (
                   [ItemName]
                   ,[ItemPath]
                   ,[SchemaID]
                   ,[IsPageItem]
                   ,[MasterPageLayoutPath]
                   ,[ParentID]
                   ,[AssetType]
                   ,[AssetItemSchemaMapped])
            OUTPUT INSERTED.ID INTO @InsertedAssetItemIDs
            SELECT  
                [ItemName]+'_Copy'
               ,[ItemPath]+'_Copy'
               ,[SchemaID]
               ,[IsPageItem]
               ,[MasterPageLayoutPath]
               ,[ParentID]
               ,[AssetType]
               ,@AssetSchemaNewInsertdID
            FROM 
                AssetItem
             WHERE 
                ID =  @AssetItemId;

            --SELECT * FROM assetitem WHERE id = 'C4DEB6F3-C7B9-4C39-A6BC-5BB94F217950'
             Declare @AssetItemNewInsertdID as Varchar(500)
              SET @AssetItemNewInsertdID= (SELECT ID FROM @InsertedAssetItemIDs);
               --SELECT * FROM ASSETitem WHERE ID =@AssetItemNewInsertdID

               INSERT INTO [dbo].[AssetItemFields]
                   (
                   [AssetFieldID]
                   ,[AssetFieldValue]
                   ,[AssetSchemaID]
                   ,[AssetItemID]
                   )
                SELECT  
                    [AssetFieldID]
                    ,[AssetFieldValue]
                    ,[AssetSchemaID]
                    ,@AssetItemNewInsertdID
                FROM 
                    assetitemfields
                WHERE 
                    AssetItemId =  @AssetItemId;

            --INSERT INTO [dbo].[AssetMediaUploadedFiles]
            --       (
            --           [FileName]
            --           ,[ContentType]
            --           ,[FileData]
            --           ,[UploadedOn]
            --           ,[AssetItemID]
            --           ,[AssetItemFieldID]
            --           ,[SchemaFieldID]
            --           )
            --       SELECT  
            --           [FileName]
            --           ,[ContentType]
            --           ,[FileData]
            --           ,[UploadedOn]
            --           ,@AssetItemNewInsertdID
            --           ,[AssetItemFieldID]
            --           ,[SchemaFieldID]
            --       FROM 
            --            [AssetMediaUploadedFiles]
            --       WHERE 
            --            AssetItemID =  @AssetItemId;



                INSERT INTO [dbo].[ComponentPresentation]
                   (
                   [AssetItemID]
                   ,[ComponentPath]
                   ,[LinkedAssetItem]
                   ,[PlaceholderPath]
                   )
                   SELECT  
                       @AssetItemNewInsertdID
                       ,[ComponentPath]
                       ,[LinkedAssetItem]
                       ,[PlaceholderPath]
                   FROM 
                        componentpresentation
                   WHERE 
                        AssetItemId =  @AssetItemId;
    END  
END
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_move_item]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create  PROCEDURE [dbo].[dca_curd_move_item]
    @AssetItemId varchar(100)='', 
    @MoveUnderParentId varchar(100)='',
    @Query int
AS
BEGIN
   if(@Query=1)
    BEGIN
           BEGIN TRY
                         BEGIN TRANSACTION;
                
                                update assetschema set parentid =@MoveUnderParentId where id =@AssetItemId

                                update assetitem set parentid =@MoveUnderParentId  where AssetItemSchemaMapped = @AssetItemId
                        COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                    IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;

                    print ERROR_NUMBER()
                    print ERROR_MESSAGE()
            END CATCH;
      

    END 



  
END

--exec  dca_curd_move_item @MoveUnderParentId ='32546B74-F641-41B9-BDC8-23195E001189' ,     @AssetItemId  = '1B458096-DEF6-4278-9F96-7E100C8DC6B5' ,    @Query=1
--exec  dca_curd_move_item @MoveUnderParentId ='387891B0-720D-413D-A6CD-6F5955D1FC0F' ,     @AssetItemId  = '1B458096-DEF6-4278-9F96-7E100C8DC6B5' ,    @Query=1






  

GO
/****** Object:  StoredProcedure [dbo].[dca_curd_page_render]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_curd_page_render]
    @AssetItemPath varchar(500) ='',
    @AssetID varchar(500) ='',
     @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1,
     @Query int
	
AS
BEGIN
Declare @AssetItemId as Varchar(500)
set @AssetItemId=(Select Top 1 ID from AssetItem where ItemPath=@AssetItemPath 
and LanguageID =@CurrentLanguageID AND VERSION = @CurrentVersionID )
Declare @AssetItemsSchemaId as Varchar(500)
set @AssetItemsSchemaId=(Select Top 1 schemaid from AssetItem where ItemPath=@AssetItemPath 
and LanguageID =@CurrentLanguageID AND VERSION = @CurrentVersionID )


if(@Query=1)
    begin
        select ait.ID, ait.ItemPath, ait.ItemName, ait.SchemaID, ait.IsPageItem, ait.MasterPageLayoutPath 
        from assetitem ait
        where ait.ID=@AssetItemId
    end 
if(@Query=2)
    begin
        --select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        --from  AssetItemFields aif
        --inner join AssetSchema ass
        --on aif.AssetFieldID= ass.ID
        --where  aif.AssetItemID=@AssetItemId
      
        select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        from  AssetItemFields aif
        inner join AssetSchema ass
        on aif.AssetFieldID= ass.ID
        where  aif.AssetItemID=@AssetItemId
        and aif.assetschemaid =@AssetItemsSchemaId

        
    end

if(@Query=3)
    begin
        select cp.id as ComponentID, cp.AssetItemID, cp.ComponentPath, 
        cp.LinkedAssetItem, cp.PlaceholderPath
        from ComponentPresentation cp where cp.AssetItemID= @AssetItemId
     end 

     if(@Query=4)
    begin


        select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        from  AssetItemFields aif
        inner join AssetSchema ass
        on aif.AssetFieldID= ass.ID
        where  aif.AssetItemID=@AssetID
    end
    if(@Query=5)
    begin
    --Declare @AssetItemId as Varchar(500)
        set @AssetItemId=(Select Top 1 ID from AssetItem where AssetItemSchemaMapped=@AssetID)

        select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        from  AssetItemFields aif
        inner join AssetSchema ass
        on aif.AssetFieldID= ass.ID
        where  aif.AssetItemID=@AssetItemId
    end
    
   
END;
--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Media/Project/Product/accessmanager',@AssetID='/UniversalCMS/Media/Project/Product/accessmanager',@Query =4


--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Content/ProductWS/ProductPrice',@Query =2

--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Content/SharedData/Product/ProducPricing',@Query =2


--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Content/Article First',@Query =3

--select * from assetitem where id = 'BDBC9384-B794-4DE8-9DEF-979C0E2EE7EA'

--select * from assetitemfields where assetitemid ='81045220-19F1-440F-8ACE-61C35294BDA8'
--select * from assetitem where id ='81045220-19F1-440F-8ACE-61C35294BDA8'

--select * from assetschema where id ='0D2F6EA3-B092-493B-8FFE-FDB718FD10D0'
--MEDIA::DE12368C-9FC6-4622-BFE9-F34EAC549B65;/UniversalCMS/Media/Project/Product/websitemanager

--select * from assetschema where parentid  ='0D2F6EA3-B092-493B-8FFE-FDB718FD10D0'

GO
/****** Object:  StoredProcedure [dbo].[dca_curd_page_render_old]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create  PROCEDURE [dbo].[dca_curd_page_render_old]
    @AssetItemPath varchar(500) ='',
    @AssetID varchar(500) ='',
     @Query int
	
AS
BEGIN
Declare @AssetItemId as Varchar(500)
set @AssetItemId=(Select Top 1 ID from AssetItem where ItemPath=@AssetItemPath)
Declare @AssetItemsSchemaId as Varchar(500)
set @AssetItemsSchemaId=(Select Top 1 schemaid from AssetItem where ItemPath=@AssetItemPath)


if(@Query=1)
    begin
        select ait.ID, ait.ItemPath, ait.ItemName, ait.SchemaID, ait.IsPageItem, ait.MasterPageLayoutPath 
        from assetitem ait
        where ait.ID=@AssetItemId
    end 
if(@Query=2)
    begin
        --select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        --from  AssetItemFields aif
        --inner join AssetSchema ass
        --on aif.AssetFieldID= ass.ID
        --where  aif.AssetItemID=@AssetItemId
      
        select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        from  AssetItemFields aif
        inner join AssetSchema ass
        on aif.AssetFieldID= ass.ID
        where  aif.AssetItemID=@AssetItemId
        and aif.assetschemaid =@AssetItemsSchemaId

        
    end

if(@Query=3)
    begin
        select cp.id as ComponentID, cp.AssetItemID, cp.ComponentPath, cp.LinkedAssetItem, cp.PlaceholderPath from ComponentPresentation cp where cp.AssetItemID= @AssetItemId
     end 

     if(@Query=4)
    begin


        select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        from  AssetItemFields aif
        inner join AssetSchema ass
        on aif.AssetFieldID= ass.ID
        where  aif.AssetItemID=@AssetID
    end
    if(@Query=5)
    begin
    --Declare @AssetItemId as Varchar(500)
        set @AssetItemId=(Select Top 1 ID from AssetItem where AssetItemSchemaMapped=@AssetID)

        select aif.AssetItemID, aif.AssetSchemaID , ass.SchemaName as AssetFieldName,aif.AssetFieldID, aif.AssetFieldValue
        from  AssetItemFields aif
        inner join AssetSchema ass
        on aif.AssetFieldID= ass.ID
        where  aif.AssetItemID=@AssetItemId
    end
    
   
END;
--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Media/Project/Product/accessmanager',@AssetID='/UniversalCMS/Media/Project/Product/accessmanager',@Query =4


--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Content/ProductWS/ProductPrice',@Query =2

--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Content/SharedData/Product/ProducPricing',@Query =2


--exec dca_curd_page_render @AssetItemPath = '/UniversalCMS/Content/Article First',@Query =3

--select * from assetitem where id = 'BDBC9384-B794-4DE8-9DEF-979C0E2EE7EA'

--select * from assetitemfields where assetitemid ='81045220-19F1-440F-8ACE-61C35294BDA8'
--select * from assetitem where id ='81045220-19F1-440F-8ACE-61C35294BDA8'

--select * from assetschema where id ='0D2F6EA3-B092-493B-8FFE-FDB718FD10D0'
--MEDIA::DE12368C-9FC6-4622-BFE9-F34EAC549B65;/UniversalCMS/Media/Project/Product/websitemanager

--select * from assetschema where parentid  ='0D2F6EA3-B092-493B-8FFE-FDB718FD10D0'

GO
/****** Object:  StoredProcedure [dbo].[dca_curd_publish_queue]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROCEDURE [dbo].[dca_curd_publish_queue]
    @ID varchar(100)='', 
    @PublishAssetID varchar(100)='',  
	@PublishAssetPath varchar(500)='',
    @PublishAssetPageID varchar(500)='',
    @PublishAssetPagePath varchar(500)='',
    @IsPublishSubitems bit = 0 ,
     @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1,
    @Query int
AS
BEGIN
  --select * from AssetSchemaFields
if(@Query=1)
BEGIN

IF NOT EXISTS (Select Top 1 ID  from PublishQueue where PublishAssetID=@PublishAssetID)
BEGIN 
  Declare @PublishAssetPathData as Varchar(500)
   set @PublishAssetPathData=(Select Top 1 itempath from AssetItem where AssetItemSchemaMapped=@PublishAssetID)

   if(@PublishAssetPathData !='')
   begin
   Declare @PublishAssetPageIDData as Varchar(500) 
   set @PublishAssetPageIDData=( Select Top 1 id from assetitem where itempath = @PublishAssetPathData and masterpagelayoutpath != '')
   Declare @PublishAssetPagePathData as Varchar(500)
   set @PublishAssetPagePathData=( Select Top 1 itempath from assetitem where id = @PublishAssetPageIDData )


    INSERT INTO [dbo].[PublishQueue]
           (
           [PublishAssetID]
           ,[PublishAssetPath]
           ,[PublishAssetPageID]
           ,[PublishAssetPagePath]
           ,[PublishDate ]
         )
     VALUES
           (
           @PublishAssetID, 
           @PublishAssetPathData,
            @PublishAssetID, 
          @PublishAssetPagePathData,
             GETDATE()
           )

           end 
    end 
END
if(@Query=2)
    BEGIN
        UPDATE [dbo].[PublishQueue]
         SET 
           [PublishDate ] =  GETDATE()
        WHERE ID= @ID
    END

if(@Query=3)
    BEGIN
           
        DELETE FROM [dbo].[PublishQueue]
            WHERE ID= @ID
    END

 if(@Query=4)
    BEGIN
           
      SELECT [ID]
          ,[PublishAssetID]
          ,[PublishAssetPath]
          ,[PublishDate]
          ,[PublishAssetPageID]
          ,[PublishAssetPagePath]
     FROM [dbo].[PublishQueue]
        where PublishAssetPagePath = @PublishAssetPagePath
        AND LanguageID=@CurrentLanguageID;
    END


   
        
END;
--exec dca_curd_asset_fields_type @ID = '0E6A14C7-B8EB-4042-AC5A-450DCE5B3FFA',     @FieldName='', 	@FieldType ='',  	    @Query =4
GO
/****** Object:  StoredProcedure [dbo].[dca_curd_publish_queue_build]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROCEDURE [dbo].[dca_curd_publish_queue_build]
   
    @PublishAssetID varchar(100)='' ,
	@IsPublishSubitems bit = 0,
	@languageID varchar(100)= 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23'
	
AS
BEGIN
Declare @VersonNumber as int =0
Set @VersonNumber=(Select  top 1 version 
	 From assetitem 
      where AssetItemSchemaMapped = @PublishAssetID and LanguageID = @languageID and IsPreviewVersion = 1
      order by version desc)

	 

		if(@VersonNumber is null)
		begin 
		 select @VersonNumber as 'if VersonNumber is 0'	
		Set @VersonNumber=(Select  top 1 version 
		From assetitem 
		where AssetItemSchemaMapped = @PublishAssetID and LanguageID = @languageID 
		order by version desc)
		update assetitem set IsPreviewVersion = 0 where AssetItemSchemaMapped = @PublishAssetID and LanguageID = @languageID
		update assetitem set IsPreviewVersion = 1 where AssetItemSchemaMapped = @PublishAssetID and LanguageID = @languageID  and version = @VersonNumber

		end 
	 select @VersonNumber as 'VersonNumber'	
	  

CREATE TABLE #FinalResults (
    PublishAssetID VARCHAR(100),
    PublishAssetPath VARCHAR(500),
    PublishDate Datetime ,
	PublishAssetPageID VARCHAR(100),
    PublishAssetPagePath VARCHAR(500),
	LanguageID VARCHAR(100),
	VersonNumber int 

);
  --select * from assetitem
--IF NOT EXISTS (Select Top 1 ID  from PublishQueue where PublishAssetID=@PublishAssetID and LanguageID= @languageID and VERSION= @VersonNumber )
	--BEGIN 

	Declare @PublishAssetItemID as Varchar(500)
	set @PublishAssetItemID=(Select Top 1 id from assetitem where AssetItemSchemaMapped= @PublishAssetID and LanguageID= @languageID and VERSION= @VersonNumber)
	  Declare @PublishAssetPathData as Varchar(500)
	  -- set @PublishAssetPathData=(Select Top 1 itempath from assetitem where AssetItemSchemaMapped= @PublishAssetID)
	    set @PublishAssetPathData=(Select Top 1 itempath from assetitem where id= @PublishAssetItemID)
		 select @PublishAssetItemID as 'PublishAssetItemID'
	   select @PublishAssetPathData as 'PublishAssetPath'
	   Declare @IsPublishItemAvailable  as bit =0
	   -- Get assetitem where publish item path  existed on it's masterpagelayoutpath field-- FOR MASTER LAYOUT ITEM PUBLISH
	   if exists (Select @PublishAssetID as 'PublishAssetID',  @PublishAssetPathData as 'PublishAssetPath',   GetDate() as 'PublishDate',   ID as 'PublishAssetPagID',  ItemPath  as'PublishAssetPagePath'  
						   from assetitem where  MasterPageLayoutPath=@PublishAssetPathData)
		   begin 

		   set @IsPublishItemAvailable= 1

					INSERT INTO #FinalResults (PublishAssetID, PublishAssetPath, PublishDate, PublishAssetPageID, PublishAssetPagePath, LanguageID,VersonNumber)
					Select
				   @PublishAssetID as 'PublishAssetID',
				   @PublishAssetPathData as 'PublishAssetPath',
				   GetDate() as 'PublishDate',
				   ID as 'PublishAssetPagID',
				   ItemPath  as 'PublishAssetPagePath'  ,
				    @languageID as 'LanguageID',
					@VersonNumber as 'VersonNumber'
					from assetitem where MasterPageLayoutPath=@PublishAssetPathData
		   end 


		   --if publish item has masterpagelayout path existed- means item is page type
		if(@IsPublishItemAvailable != 1)
			begin
				   if exists( Select Top 1 itempath from assetitem where AssetItemSchemaMapped=@PublishAssetID and LanguageID= @languageID and VERSION= @VersonNumber and masterpagelayoutpath != '')
				   begin 
						set @IsPublishItemAvailable= 1
						select @IsPublishItemAvailable as 'publishstatus under assetitem' 
						--if exists (Select
						--			   @PublishAssetID as 'PublishAssetID',
						--			   @PublishAssetPathData as 'PublishAssetPath',
						--			   GetDate() as 'PublishDate',
						--			   ID as 'PublishAssetPagID',
						--			   ItemPath  as'PublishAssetPagePath' 
						--			   from assetitem where AssetItemSchemaMapped=@PublishAssetID and LanguageID= @languageID and VERSION= @VersonNumber
						--			   )
					   --begin 
								INSERT INTO #FinalResults (PublishAssetID, PublishAssetPath, PublishDate, PublishAssetPageID, PublishAssetPagePath , LanguageID,VersonNumber)
								Select
							   @PublishAssetID as 'PublishAssetID',
							   @PublishAssetPathData as 'PublishAssetPath',
							   GetDate() as 'PublishDate',
							   ID as 'PublishAssetPagID',
							   ItemPath  as'PublishAssetPagePath' ,
							    @languageID as 'LanguageID',
							@VersonNumber as 'VersonNumber'
								from assetitem where AssetItemSchemaMapped=@PublishAssetID and LanguageID= @languageID and VERSION= @VersonNumber
					   --end 
				   end 
			end 
			--IF PUBISH ASSET ITEM ID OR PATH EXISTED ON ANY ASSETFIELDVALUE OF assetitemfields Table 
			if(@IsPublishItemAvailable != 1)
			begin 
				select @IsPublishItemAvailable as 'publishstatus' 
				if exists (	Select
					   @PublishAssetID as 'PublishAssetID',
					   @PublishAssetPathData as 'PublishAssetPath',
					   GetDate() as 'PublishDate',
					   ID as 'PublishAssetPagID',
					   ItemPath  as'PublishAssetPagePath'  from assetitem where ID IN (
				select AssetItemID from assetitemfields where assetfieldvalue =@PublishAssetPathData or assetfieldvalue like '%' +  @PublishAssetItemID + '%')
				)

				begin 

						Declare @IsPublishSubItemsNested as bit = 0 
						set @IsPublishSubItemsNested= 0 
						Declare @LanguageNested as Varchar(500) 
						set @LanguageNested=@languageID

						Declare @PublishAssetItemIDNested as Varchar(500)
						Declare @PublishAssetItemSchemaMappedNested as Varchar(500)
						Declare @PublishMasterPageLayoutPathNested as Varchar(500)
						Declare @PublishAssetItemPathNested  Varchar(500)
					
						DECLARE publish_cursor CURSOR LOCAL FAST_FORWARD FOR
							Select
							  -- @PublishAssetID as 'PublishAssetID',
							   --@PublishAssetPathData as 'PublishAssetPath',
							   --GetDate() as 'PublishDate',
							   ID as 'PublishAssetItemIDNested',
							   AssetItemSchemaMapped as 'PublishAssetItemSchemaMappedNested',
								ItemPath  as'PublishAssetItemPathNested',
								MasterPageLayoutPath as 'PublishMasterPageLayoutPathNested'
								from assetitem where ID IN (select AssetItemID from assetitemfields where assetfieldvalue =@PublishAssetPathData or assetfieldvalue like '%' +  @PublishAssetItemID + '%');

					OPEN publish_cursor;
					FETCH NEXT FROM publish_cursor INTO @PublishAssetItemIDNested, @PublishAssetItemSchemaMappedNested, @PublishAssetItemPathNested, @PublishMasterPageLayoutPathNested;
					WHILE @@FETCH_STATUS = 0
					BEGIN
					      
						 if(@PublishMasterPageLayoutPathNested != '')
						 begin 
						 select @PublishMasterPageLayoutPathNested as 'PublishMasterPageLayoutPathNested'
								INSERT INTO #FinalResults (PublishAssetID, PublishAssetPath, PublishDate, PublishAssetPageID, PublishAssetPagePath , LanguageID,VersonNumber)
									Select
										   @PublishAssetID as 'PublishAssetID',
										   @PublishAssetPathData as 'PublishAssetPath',
										   GetDate() as 'PublishDate',
										   ID as 'PublishAssetPagID',
										   ItemPath  as'PublishAssetPagePath' ,
											@languageID as 'LanguageID',
											@VersonNumber as 'VersonNumber'
										   from assetitem where ID IN (
									select AssetItemID from assetitemfields where assetfieldvalue =@PublishAssetPathData or assetfieldvalue like '%' +  @PublishAssetItemID + '%')
						 end 
						 else
						 begin 
						 select @PublishMasterPageLayoutPathNested as 'PublishMasterPageLayoutPathNested exe'
						 select  @PublishAssetItemSchemaMappedNested as ' @PublishAssetItemSchemaMappedNested exe'
								--exec dca_curd_publish_queue_build @PublishAssetID = @PublishAssetItemSchemaMappedNested, @IsPublishSubitems  =@IsPublishSubItemsNested,	@languageID = @LanguageNested
						 end 
						 FETCH NEXT FROM publish_cursor INTO @PublishAssetItemIDNested, @PublishAssetItemSchemaMappedNested, @PublishAssetItemPathNested,@PublishMasterPageLayoutPathNested ;
	
					END
					CLOSE publish_cursor;
					DEALLOCATE publish_cursor;
				end 
			--select * from assetitemfields where assetfieldvalue =@PublishAssetPathData
			end 

			if(@IsPublishItemAvailable != 1)
			begin 
					select @IsPublishItemAvailable as 'publishstatus' 
					if exists (	Select
						   @PublishAssetID as 'PublishAssetID',
						   @PublishAssetPathData as 'PublishAssetPath',
						   GetDate() as 'PublishDate',
						   ID as 'PublishAssetPagID',
						   ItemPath  as'PublishAssetPagePath'  from assetitem where ID IN (
								select AssetItemID from componentpresentation where Componentpath =@PublishAssetPathData or linkedassetitem = @PublishAssetPathData or placeholderpath  =@PublishAssetPathData  )
			
					)
					INSERT INTO #FinalResults (PublishAssetID, PublishAssetPath, PublishDate, PublishAssetPageID, PublishAssetPagePath, LanguageID,VersonNumber)
					Select
						   @PublishAssetID as 'PublishAssetID',
						   @PublishAssetPathData as 'PublishAssetPath',
						   GetDate() as 'PublishDate',
						   ID as 'PublishAssetPagID',
						   ItemPath  as'PublishAssetPagePath' ,
							@languageID as 'LanguageID',
							@VersonNumber as 'VersonNumber'
							from assetitem where ID IN (
								select AssetItemID from componentpresentation where Componentpath =@PublishAssetPathData or linkedassetitem = @PublishAssetPathData or placeholderpath  =@PublishAssetPathData  )
					--select * from componentpresentation 
			end 
	--END  
	--select PublishAssetID, PublishAssetPath, PublishDate, PublishAssetPageID, PublishAssetPagePath  , LanguageID,VersonNumber from  #FinalResults
	
	--select count(*)  as finalresultscount from  #FinalResults

	IF EXISTS (SELECT 1 FROM #FinalResults)
		BEGIN
	
			Delete from PublishQueue where PublishAssetID=@PublishAssetID and PublishAssetPath=@PublishAssetPathData and LanguageID= @languageID 

			INSERT INTO [dbo].[PublishQueue]
				   (
				   [PublishAssetID]
				   ,[PublishAssetPath]
				   ,[PublishAssetPageID]
				   ,[PublishAssetPagePath]
				   ,[PublishDate ]
				   ,[LanguageID]
				   ,[Version]
				 )
			select  
						PublishAssetID,
						PublishAssetPath,
						PublishAssetPageID,
						PublishAssetPagePath  ,
						PublishDate,
						LanguageID,
						VersonNumber
			from #FinalResults
			
		end 
		DROP TABLE #FinalResults;
END
--select * from publishqueue
--exec dca_curd_publish_queue_build @PublishAssetID = '7B24B71B-8DCE-4C57-B495-627A4F5261CC',@IsPublishSubitems  = 0,	@languageID = 'ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23' --english--media item 
--exec dca_curd_publish_queue_build @PublishAssetID = '7A5FD00C-3697-4C72-9BEF-A3E5B7536163',@IsPublishSubitems  = 0,	@languageID = 'D30C8FA2-3680-4080-BEA1-59222A625F26'-- spanish



--exec dca_curd_publish_queue_build @PublishAssetID = '0377C6DF-102D-4A44-903F-8038A9209FDC'  --/UniversalCMS/Media/System

--exec dca_curd_publish_queue_build @PublishAssetID = '0377C6DF-102D-4A44-903F-8038A9209FDC' Asset Name: ' --/UniversalCMS/Content/SharedData/Article/Header

--Declare @VersonNumber as int =0
--Set @VersonNumber=(Select  top 1 version  
--	 From assetitem 
--      where AssetItemSchemaMapped ='7A5FD00C-3697-4C72-9BEF-A3E5B7536163' and LanguageID = 'D30C8FA2-3680-4080-BEA1-59222A625F26' and IsPreviewVersion = 1
--      order by version desc)

--	 	 select @VersonNumber as 'VersonNumber'	

--		if(@VersonNumber is null)
--		begin 
--		 select @VersonNumber as 'if VersonNumber is 0'	
--		Set @VersonNumber=(Select  top 1 version 
--		From assetitem 
--		where AssetItemSchemaMapped ='7A5FD00C-3697-4C72-9BEF-A3E5B7536163' and LanguageID = 'D30C8FA2-3680-4080-BEA1-59222A625F26'
--		order by version desc)
--		update assetitem set IsPreviewVersion = 0  where AssetItemSchemaMapped ='7A5FD00C-3697-4C72-9BEF-A3E5B7536163' and LanguageID = 'D30C8FA2-3680-4080-BEA1-59222A625F26'
--		update assetitem set IsPreviewVersion = 1 where AssetItemSchemaMapped ='7A5FD00C-3697-4C72-9BEF-A3E5B7536163' and LanguageID = 'D30C8FA2-3680-4080-BEA1-59222A625F26' and version = @VersonNumber

--		end 
--	 select @VersonNumber as 'VersonNumber'	

--	 Select  * 
--	 From assetitem 
--      where AssetItemSchemaMapped ='7A5FD00C-3697-4C72-9BEF-A3E5B7536163' and LanguageID = 'D30C8FA2-3680-4080-BEA1-59222A625F26' and IsPreviewVersion = 1





GO
/****** Object:  StoredProcedure [dbo].[dca_curd_rename_item]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create  PROCEDURE [dbo].[dca_curd_rename_item]
    @AssetItemId varchar(100)='', 
    @AssetItemName varchar(100)='',
    @Query int
AS
BEGIN
   if(@Query=1)
    BEGIN
           BEGIN TRY
                         BEGIN TRANSACTION;
                
                                update assetschema set schemaname =@AssetItemName where id =@AssetItemId

                                update assetitem set itemname =@AssetItemName  where AssetItemSchemaMapped = @AssetItemId

                                --todo to update item path accordingly 
                                -- todo to update path on component items plus whereever it has path setup
                        COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                    IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;

                    print ERROR_NUMBER()
                    print ERROR_MESSAGE()
            END CATCH;
      

    END 



  
END

--exec  dca_curd_rename_item @AssetItemName ='test3333' ,     @AssetItemId  = '1B458096-DEF6-4278-9F96-7E100C8DC6B5' ,    @Query=1
--exec  dca_curd_rename_item @AssetItemName ='test4444' ,     @AssetItemId  = '1B458096-DEF6-4278-9F96-7E100C8DC6B5' ,    @Query=1






  

GO
/****** Object:  StoredProcedure [dbo].[dca_curd_websites]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROCEDURE [dbo].[dca_curd_websites]
   @AssetItemID varchar(100)='', 
    @Query int
AS
BEGIN

 if(@Query=1)
BEGIN
 SELECT asi.[ID]
      ,asi.[ItemName]
      ,asi.[ItemPath]
      ,asi.[SchemaID]
      ,asi.[IsPageItem]
      ,asi.[MasterPageLayoutPath]
      ,asi.[ParentID]
      ,asi.[AssetType]
      ,asi.[AssetItemSchemaMapped]
  FROM [dbo].[AssetItem] asi
  inner join AssetSchema ass
 on asi.AssetItemSchemaMapped = ass.id 
 --where ass.ParentID='78610893-8DF7-41DF-BD14-C458BE7F3038'
  where ass.ParentID = @AssetItemID;

END
if(@Query=2)
    BEGIN
         SELECT aif.[ID]
      ,aif.[AssetFieldID]
      ,aif.[AssetFieldValue]
      ,aif.[AssetSchemaID]
      ,aif.[AssetItemID]
      ,ascc.[SchemaName] as 'FieldName'
  FROM [dbo].[AssetItemFields]  aif
  inner join AssetSchema ascc 
  on aif.AssetFieldID=ascc.ID

        where [AssetItemID] =  @AssetItemID 
        
    END

   



 


   
        
END;
 
--exec dca_curd_websites @AssetItemID='700CDED0-5934-4C10-A596-D623F318BD4F' ,@Query=2
--exec dca_curd_asset_fields_type @ID = '0E6A14C7-B8EB-4042-AC5A-450DCE5B3FFA',     @FieldName='', 	@FieldType ='',  	    @Query =4
--Asset ID: 


--Asset Item TreeID:
GO
/****** Object:  StoredProcedure [dbo].[dca_get_contenttree_item]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_get_contenttree_item]
	@SchemaID  VARCHAR(100) = ''
	
AS




if( @SchemaID ='')
BEGIN
  SELECT * 
            FROM [AssetSchema] ASP 
            where asp.ParentID IS NULL
		
END
ELSE
    BEGIN 
   -- select count(*) from [AssetSchema] 
     --select count(*) as ChildChildCount, newschema.ParentSchemaID, newschema.ParentSchemaName, newschema.ChildSchemaID, newschema.ChildSchemaName  from [AssetSchema] 
     --inner join 
    -- (
		  SELECT 
            asp.SchemaName  AS ParentSchemaName,
            asp.ID AS ParentSchemaID,
            ass.SchemaName AS ChildSchemaName, 
            ass.id AS ChildSchemaID
           
           
        FROM 
        [AssetSchema] asp
        Inner JOIN 
    [AssetSchema] ass ON asp.ID = ass.ParentID
            where asp.id = @SchemaID
            ORDER BY  ass.SchemaName
            --) as newschema
            --on ID= newschema.ChildSchemaID
            --group by newschema.ParentSchemaID, newschema.ParentSchemaName, newschema.ChildSchemaID, newschema.ChildSchemaName
    END

-- EXEC dca_get_contenttree_item @SchemaID ='4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE'

--EXEC dca_get_contenttree_item 


--select count(*) from assetschema where ParentID in ('1049D17E-6C1C-45A9-9B75-5F779B61023E',
--'111035FA-612A-4EB5-9CBC-8DF91E9152A3',
--'D1B2BE76-C76B-447A-A30A-DDDF4959A8FC',
--'DC30B818-0EF8-4BF9-84E2-812EC508A483')
GO
/****** Object:  StoredProcedure [dbo].[dca_get_page_content]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_get_page_content]
	@PageUrl  varchar(500) ,
	 @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1
	

AS
BEGIN

		SELECT 
                PageUrl,
				PageContent

	            FROM 
	                 dbo.PageContent  
					 WHERE   PageUrl = @PageUrl	
					 and LanguageID=@CurrentLanguageID
END;
GO
/****** Object:  StoredProcedure [dbo].[dca_get_schema]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_get_schema]
	@SchemaID  VARCHAR(100) = NULL
	

AS

if( @SchemaID!= NULL)
BEGIN
		select asf.SchemaID  , asa.SchemaName, asa.SchemaPath, asf.FieldID, af.FieldName, af.FieldType
		from AssetSchema asa 
		inner join AssetSchemaFields  asf 
		on asa.ID = asf.SchemaID
		inner join AssetFields af 
		on asf.FieldID= af.ID
		where asa.id= @SchemaID 
END
else 
BEGIN 
		select asf.SchemaID  , asa.SchemaName, asa.SchemaPath, asf.FieldID, af.FieldName, af.FieldType
		from AssetSchema asa 
		inner join AssetSchemaFields  asf 
		on asa.ID = asf.SchemaID
		inner join AssetFields af 
		on asf.FieldID= af.ID
		order by asa.SchemaName
END

-- EXEC dca_get_schema @SchemaID ='74826E3E-C2EA-45DC-A328-43F115F45161'
--EXEC dca_get_schema 
GO
/****** Object:  StoredProcedure [dbo].[dca_get_search_results]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_get_search_results]
		@SearchType  VARCHAR(100) = NULL,
		@SearchValue  VARCHAR(100) = NULL, 
		@AssetItemTreeID  VARCHAR(100) = NULL
	

AS

if(UPPER(@SearchType)= 'ASSETID')
BEGIN
		--SELECT 
		--asi.[ID] AS 'AssetItemID'
  --    ,asi.[ItemName] AS 'AssetItemName'
  --    ,asi.[ItemPath] AS 'AssetItemPath'
  --    ,asi.[SchemaID] AS 'AssetSchemaID'
	 -- ,ass.SchemaName AS 'AssetSchemaName'
  --    ,asi.[ParentID] AS 'AssetItemParentID'
  --    ,asi.[AssetType] AS	'AssetItemAssetTypeID'
	 -- ,aft.[FieldType] AS	'AssetItemAssetType'
  --    ,asi.[AssetItemSchemaMapped] AS 'AssetItemSchemaMapped'
		--from assetitem asi
		--inner join AssetSchema ass 
		--on asi.SchemaID = ass.ID
		--inner join AssetFieldsType aft 
		--on asi.AssetType= aft.ID
		--where asi.id = @SearchValue


			--Declare  @PublishAssetID1 varchar(100)='5DE5FE0F-C185-49B5-99AA-40373176DF17'  

			--DECLARE @StartParentID INT = 1;

			WITH HierarchyCTE AS (
				SELECT 
					ID AS 'AssetItemID',
					ItemPath AS 'AssetItemPath',
					ItemName  AS 'AssetItemName',
					SchemaID  AS 'AssetSchemaID',
					'SchemaName'  AS 'AssetSchemaName',
					ParentID AS 'AssetItemParentID',
					AssetType AS	'AssetItemAssetTypeID',
					'FieldType' AS	'AssetItemAssetType',
					assetitemschemamapped AS 'AssetItemSchemaMapped',
					1 AS HierarchyLevel
					
				FROM AssetItem
				WHERE ParentID = @AssetItemTreeID
				UNION ALL
				SELECT 
					child.ID AS 'AssetItemID',
					child.ItemPath AS 'AssetItemPath',
					child.ItemName  AS 'AssetItemName',
					child.SchemaID  AS 'AssetSchemaID',
					'SchemaName'  AS 'AssetSchemaName',
					child.ParentID AS 'AssetItemParentID',
					AssetType AS	'AssetItemAssetTypeID',
					'FieldType' AS	'AssetItemAssetType',
					child.assetitemschemamapped AS 'AssetItemSchemaMapped',
					parent.HierarchyLevel + 1 AS HierarchyLevel
				FROM AssetItem child
				INNER JOIN HierarchyCTE parent ON child.ParentID = parent.AssetItemSchemaMapped
			)

			SELECT 
					hcte.AssetItemID,
					hcte.AssetItemPath,
					hcte.AssetItemName,
					hcte.AssetSchemaID,
					ass.SchemaName as AssetSchemaName,
					hcte.AssetItemParentID,
					hcte.AssetItemAssetTypeID,
					aft.FieldType as AssetItemAssetType,
					hcte.AssetItemSchemaMapped,
					hcte.HierarchyLevel
			FROM HierarchyCTE hcte
			inner join AssetSchema ass 
			on hcte.AssetSchemaID = ass.ID
			inner join AssetFieldsType aft 
			on hcte.AssetItemAssetTypeID= aft.ID
			 where hcte.AssetItemID = @SearchValue
			ORDER BY HierarchyLevel;
			



		

END
if(UPPER(@SearchType)= 'ASSETNAME')
BEGIN
		--SELECT 
		--asi.[ID] AS 'AssetItemID'
  --    ,asi.[ItemName] AS 'AssetItemName'
  --    ,asi.[ItemPath] AS 'AssetItemPath'
  --    ,asi.[SchemaID] AS 'AssetSchemaID'
	 -- ,ass.SchemaName AS 'AssetSchemaName'
  --    ,asi.[ParentID] AS 'AssetItemParentID'
  --    ,asi.[AssetType] AS	'AssetItemAssetTypeID'
	 -- ,aft.[FieldType] AS	'AssetItemAssetType'
  --    ,asi.[AssetItemSchemaMapped] AS 'AssetItemSchemaMapped'
		--from assetitem asi
		--inner join AssetSchema ass 
		--on asi.SchemaID = ass.ID
		--inner join AssetFieldsType aft 
		--on asi.AssetType= aft.ID
		--where asi.ItemName  LIKE '%' + @SearchValue + '%';

		--DECLARE @StartParentID2 INT = 1;
		--select * from assetitem 

			WITH HierarchyCTE AS (
				SELECT 
					ID AS 'AssetItemID',
					ItemPath AS 'AssetItemPath',
					ItemName  AS 'AssetItemName',
					SchemaID  AS 'AssetSchemaID',
					'SchemaName'  AS 'AssetSchemaName',
					ParentID AS 'AssetItemParentID',
					AssetType AS	'AssetItemAssetTypeID',
					'FieldType' AS	'AssetItemAssetType',
					assetitemschemamapped AS 'AssetItemSchemaMapped',
					1 AS HierarchyLevel
					
				FROM AssetItem
				WHERE ParentID = @AssetItemTreeID
				UNION ALL
				SELECT 
					child.ID AS 'AssetItemID',
					child.ItemPath AS 'AssetItemPath',
					child.ItemName  AS 'AssetItemName',
					child.SchemaID  AS 'AssetSchemaID',
					'SchemaName'  AS 'AssetSchemaName',
					child.ParentID AS 'AssetItemParentID',
					child.AssetType AS	'AssetItemAssetTypeID',
					'FieldType' AS	'AssetItemAssetType',
					child.assetitemschemamapped AS 'AssetItemSchemaMapped',
					parent.HierarchyLevel + 1 AS HierarchyLevel
				FROM AssetItem child
				INNER JOIN HierarchyCTE parent ON child.ParentID = parent.AssetItemSchemaMapped
			)

			SELECT 
					hcte.AssetItemID,
					hcte.AssetItemPath,
					hcte.AssetItemName,
					hcte.AssetSchemaID,
					ass.SchemaName as AssetSchemaName,
					hcte.AssetItemParentID,
					hcte.AssetItemAssetTypeID,
					aft.FieldType as AssetItemAssetType,
					hcte.AssetItemSchemaMapped,
					hcte.HierarchyLevel
			FROM HierarchyCTE hcte
			inner join AssetSchema ass 
			on hcte.AssetSchemaID = ass.ID
			inner join AssetFieldsType aft 
			on hcte.AssetItemAssetTypeID= aft.ID
			 where hcte.AssetItemName  LIKE '%' + @SearchValue + '%'
			ORDER BY HierarchyLevel;
END

if(UPPER(@SearchType)= 'SCHEMANAME')
BEGIN
		--WITH HierarchyCTE AS (
		--		SELECT 
		--			ID AS 'AssetItemID',
		--			ItemPath AS 'AssetItemPath',
		--			ItemName  AS 'AssetItemName',
		--			SchemaID  AS 'AssetSchemaID',
		--			'SchemaName'  AS 'AssetSchemaName',
		--			ParentID AS 'AssetItemParentID',
		--			AssetType AS	'AssetItemAssetTypeID',
		--			'FieldType' AS	'AssetItemAssetType',
		--			assetitemschemamapped AS 'AssetItemSchemaMapped',
		--			1 AS HierarchyLevel
					
		--		FROM AssetItem
		--		WHERE ParentID = @AssetItemTreeID
		--		UNION ALL
		--		SELECT 
		--			child.ID AS 'AssetItemID',
		--			child.ItemPath AS 'AssetItemPath',
		--			child.ItemName  AS 'AssetItemName',
		--			child.SchemaID  AS 'AssetSchemaID',
		--			'SchemaName'  AS 'AssetSchemaName',
		--			child.ParentID AS 'AssetItemParentID',
		--			child.AssetType AS	'AssetItemAssetTypeID',
		--			'FieldType' AS	'AssetItemAssetType',
		--			child.assetitemschemamapped AS 'AssetItemSchemaMapped',
		--			parent.HierarchyLevel + 1 AS HierarchyLevel
		--		FROM AssetItem child
		--		INNER JOIN HierarchyCTE parent ON child.ParentID = parent.AssetItemSchemaMapped
		--	)

		--	SELECT 
		--			hcte.AssetItemID,
		--			hcte.AssetItemPath,
		--			hcte.AssetItemName,
		--			hcte.AssetSchemaID,
		--			ass.SchemaName as AssetSchemaName,
		--			hcte.AssetItemParentID,
		--			hcte.AssetItemAssetTypeID,
		--			aft.FieldType as AssetItemAssetType,
		--			hcte.AssetItemSchemaMapped,
		--			hcte.HierarchyLevel
		--	FROM HierarchyCTE hcte
		--	inner join AssetSchema ass 
		--	on hcte.AssetSchemaID = ass.ID
		--	inner join AssetFieldsType aft 
		--	on hcte.AssetItemAssetTypeID= aft.ID
		--	 where AssetSchemaName  LIKE '%' + @SearchValue + '%'
		--	ORDER BY HierarchyLevel;
		SELECT 
		asi.[ID] AS 'AssetItemID'
      ,asi.[ItemName] AS 'AssetItemName'
      ,asi.[ItemPath] AS 'AssetItemPath'
      ,asi.[SchemaID] AS 'AssetSchemaID'
	  ,ass.SchemaName AS 'AssetSchemaName'
      ,asi.[ParentID] AS 'AssetItemParentID'
      ,asi.[AssetType] AS	'AssetItemAssetTypeID'
	  ,aft.[FieldType] AS	'AssetItemAssetType'
      ,asi.[AssetItemSchemaMapped] AS 'AssetItemSchemaMapped'
		from assetitem asi
		inner join AssetSchema ass 
		on asi.SchemaID = ass.ID
		inner join AssetFieldsType aft 
		on asi.AssetType= aft.ID
		where ass.SchemaName  LIKE '%' + @SearchValue + '%';
		
END

if(UPPER(@SearchType)= 'ASSETTYPE')
BEGIN
		--WITH HierarchyCTE AS (
		--		SELECT 
		--			ID AS 'AssetItemID',
		--			ItemPath AS 'AssetItemPath',
		--			ItemName  AS 'AssetItemName',
		--			SchemaID  AS 'AssetSchemaID',
		--			'SchemaName'  AS 'AssetSchemaName',
		--			ParentID AS 'AssetItemParentID',
		--			AssetType AS	'AssetItemAssetTypeID',
		--			'FieldType' AS	'AssetItemAssetType',
		--			assetitemschemamapped AS 'AssetItemSchemaMapped',
		--			1 AS HierarchyLevel
					
		--		FROM AssetItem
		--		WHERE ParentID = @AssetItemTreeID
		--		UNION ALL
		--		SELECT 
		--			child.ID AS 'AssetItemID',
		--			child.ItemPath AS 'AssetItemPath',
		--			child.ItemName  AS 'AssetItemName',
		--			child.SchemaID  AS 'AssetSchemaID',
		--			'SchemaName'  AS 'AssetSchemaName',
		--			child.ParentID AS 'AssetItemParentID',
		--			child.AssetType AS	'AssetItemAssetTypeID',
		--			'FieldType' AS	'AssetItemAssetType',
		--			child.assetitemschemamapped AS 'AssetItemSchemaMapped',
		--			parent.HierarchyLevel + 1 AS HierarchyLevel
		--		FROM AssetItem child
		--		INNER JOIN HierarchyCTE parent ON child.ParentID = parent.AssetItemSchemaMapped
		--	)

		--	SELECT 
		--			hcte.AssetItemID,
		--			hcte.AssetItemPath,
		--			hcte.AssetItemName,
		--			hcte.AssetSchemaID,
		--			ass.SchemaName as AssetSchemaName,
		--			hcte.AssetItemParentID,
		--			hcte.AssetItemAssetTypeID,
		--			aft.FieldType as AssetItemAssetType,
		--			hcte.AssetItemSchemaMapped,
		--			hcte.HierarchyLevel
		--	FROM HierarchyCTE hcte
		--	inner join AssetSchema ass 
		--	on hcte.AssetSchemaID = ass.ID
		--	inner join AssetFieldsType aft 
		--	on hcte.AssetItemAssetTypeID= aft.ID
		--	 where AssetItemAssetType  LIKE '%' + @SearchValue + '%'
		--	ORDER BY HierarchyLevel;
		SELECT 
		asi.[ID] AS 'AssetItemID'
      ,asi.[ItemName] AS 'AssetItemName'
      ,asi.[ItemPath] AS 'AssetItemPath'
      ,asi.[SchemaID] AS 'AssetSchemaID'
	  ,ass.SchemaName AS 'AssetSchemaName'
      ,asi.[ParentID] AS 'AssetItemParentID'
      ,asi.[AssetType] AS	'AssetItemAssetTypeID'
	  ,aft.[FieldType] AS	'AssetItemAssetType'
      ,asi.[AssetItemSchemaMapped] AS 'AssetItemSchemaMapped'
		from assetitem asi
		inner join AssetSchema ass 
		on asi.SchemaID = ass.ID
		inner join AssetFieldsType aft 
		on asi.AssetType= aft.ID
		where aft.[FieldType]  LIKE '%' + @SearchValue + '%';
		
END

-- EXEC dca_get_search_results @SearchType ='AssetSchema', @SearchValue='ProductHeader', @AssetItemTreeID='D1B2BE76-C76B-447A-A30A-DDDF4959A8FC'
-- EXEC dca_get_search_results @SearchType ='AssetName', @SearchValue='Footer', @AssetItemTreeID='D1B2BE76-C76B-447A-A30A-DDDF4959A8FC'


GO
/****** Object:  StoredProcedure [dbo].[dca_insert_asset_item]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_insert_asset_item]
	@ItemName  varchar(200), 
	@ItemPath varchar(200), 
	@SchemaID  varchar(200),
	@IsPageItem bit = 0,
	@MasterPageLayoutPath  varchar(200) =''

AS

  if(@IsPageItem = 0)
  Begin 
       INSERT INTO dbo.AssetItem (
           
	            ItemName ,
	            ItemPath ,
				SchemaID,
				 IsPageItem,
				MasterPageLayoutPath
	            
        )
        VALUES (
           @ItemName  ,
			 @ItemPath,
				@SchemaID,
				0,
				''
			 )
   
        
END
ELSE
BEGIN 
 INSERT INTO dbo.AssetItem (
           
	            ItemName ,
	            ItemPath ,
				SchemaID,
				IsPageItem,
				MasterPageLayoutPath
	           
	            
        )
        VALUES (
           @ItemName  ,
			 @ItemPath,
				@SchemaID,
				@IsPageItem,
				@MasterPageLayoutPath
			 )
END

/* 
Delete from AssetItem
select * from AssetItem
exec dca_insert_asset_item  @ItemName='FirstAssetItem' , @ItemPath='/Content/MySite/Data/FirstAssetItem', @SchemaID='E9E34FBE-0F61-4B16-BA71-E938365FBA61', @IsPageItem=1,@MasterPageLayoutPath= '/Content/Layout/FirstMaster'
exec dca_insert_asset_item  @ItemName='BottomContent' , @ItemPath='/Content/MySite/Data/BottomContent', @SchemaID='608AD90B-52F0-451A-8FE8-DB284ED0E3E4', @IsPageItem=0,@MasterPageLayoutPath= ''
exec dca_insert_asset_item  @ItemName='Header' , @ItemPath='/Content/MySite/Data/Header', @SchemaID='710FBE40-8EBD-4FDE-BA99-282501FA809A', @IsPageItem=0,@MasterPageLayoutPath= ''
exec dca_insert_asset_item  @ItemName='MainNagivation' , @ItemPath='/Content/MySite/Data/MainNagivation', @SchemaID='A23BE558-72E9-4326-B2C7-BC5C99F38B34', @IsPageItem=0,@MasterPageLayoutPath= ''
exec dca_insert_asset_item  @ItemName='SecondAssetItem' , @ItemPath='/Content/MySite/Data/SecondAssetItem', @SchemaID='EB60F493-F53B-4388-B17E-B3D1A3A0456E', @IsPageItem=1,@MasterPageLayoutPath= '/Content/Layout/SecondMaster'
exec dca_insert_asset_item  @ItemName='TopContent' , @ItemPath='/Content/MySite/Data/TopContent', @SchemaID='A6676449-07F1-4DEA-B456-6D4BE646E351', @IsPageItem=0,@MasterPageLayoutPath= ''
exec dca_insert_asset_item  @ItemName='Footer' , @ItemPath='/Content/MySite/Data/Footer', @SchemaID='608AD90B-52F0-451A-8FE8-DB284ED0E3E4', @IsPageItem=0,@MasterPageLayoutPath= ''
exec dca_insert_asset_item  @ItemName='MiddleContent' , @ItemPath='/Content/MySite/Data/MiddleContent', @SchemaID='74826E3E-C2EA-45DC-A328-43F115F45161', @IsPageItem=0,@MasterPageLayoutPath= ''

select * from AssetItem

*/
GO
/****** Object:  StoredProcedure [dbo].[dca_insert_asset_item_fields]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_insert_asset_item_fields]
	@AssetFieldID varchar(200), 
	@AssetFieldValue varchar(200), 
	@AssetSchemaID  varchar(200)

AS
BEGIN
  
       INSERT INTO dbo.AssetItemFields (
           
	            AssetFieldID ,
	            AssetFieldValue ,
				AssetSchemaID
	           
	            
        )
        VALUES (
           @AssetFieldID  ,
			 @AssetFieldValue,
				@AssetSchemaID
			 )
   
        
END;
GO
/****** Object:  StoredProcedure [dbo].[dca_insert_page_content]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_insert_page_content]
	@PageUrl  varchar(500), 
	@PageContent nvarchar(MAX),
	 @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1

AS
BEGIN
  
       INSERT INTO dbo.PageContent (
           
	            PageUrl ,
	            PageContent ,
				PageUpdatedDate,
				LanguageID
	           
	            
        )
        VALUES (
            @PageUrl ,
	          @PageContent,
			  GetDate(),
			  @CurrentLanguageID
   
        ); 
END;
GO
/****** Object:  StoredProcedure [dbo].[dca_publish_subitem_get_all_children_items]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROCEDURE [dbo].[dca_publish_subitem_get_all_children_items]
    @PublishAssetID varchar(100)=''  
	
AS
BEGIN


DECLARE @StartParentID INT = 1;

WITH HierarchyCTE AS (
    SELECT 
        assetitemschemamapped as 'ID', 
        ParentID, 
        ItemPath, 
        1 AS HierarchyLevel
    FROM AssetItem
    WHERE ParentID = @PublishAssetID
    UNION ALL
    SELECT 
        child.assetitemschemamapped as 'ID', 
        child.ParentID, 
        child.ItemPath, 
        parent.HierarchyLevel + 1 AS HierarchyLevel
    FROM AssetItem child
    INNER JOIN HierarchyCTE parent ON child.ParentID = parent.ID
)

SELECT ID, ParentID, ItemPath, HierarchyLevel
FROM HierarchyCTE
ORDER BY HierarchyLevel, ItemPath;


   
        
END;
--exec [dca_get_all_children_items] @PublishAssetID = '4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE'-- CONTENT


--select * from assetitem where itempath like '%/UniversalCMS/Content%' 

--select * from assetitem where id ='20AAA705-042D-4924-9B0B-4854480FA837'

--select * from assetitem where assetitemschemamapped ='D1B2BE76-C76B-447A-A30A-DDDF4959A8FC'

--delete from assetitem where itempath =''
GO
/****** Object:  StoredProcedure [dbo].[dca_update_page_content]    Script Date: 12/23/2026 9:06:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[dca_update_page_content]
	@PageUrl  varchar(500), 
	@PageContent nvarchar(MAX),
	 @CurrentLanguageID varchar(100)='ABA8A444-C2F0-4EF5-AD74-A7CDB1D90C23',
    @CurrentVersionID int = 1
AS
BEGIN

		UPDATE dbo.PageContent 
        SET
				PageContent= @PageContent ,
				PageUpdatedDate= GetDate()
        WHERE   PageUrl = @PageUrl
		and LanguageID=@CurrentLanguageID
				
END;

-- EXEC  dca_update_page_content 'http://localhost:5287/product/index?id=2',  'tEST HTML '
-- SELECT *  FROM [TestPFP].[dbo].[PageContent]

  --DELETE FROM PageContent
GO
