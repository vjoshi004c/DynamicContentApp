

$(document).ready(function () {
    //$('#btnUploadMedia').click(function () {
    //   // alert("btnUploadMedia");
    //    $("#lblModelMediaTitle").html('');
    //    $("#lblModelMediaTitle").html('To Upload Media File');
    //    $("#customModalMedia").show();
    //    return false;

    //});
    $("#closeMediaModalBtn").on("click", function () {
        $("#customModalMedia").hide();
    });
    $("#uploadBtn").click(function () {
        //alert("uploadBtn");
        
        var fileInput = $("#fileInput")[0].files[0];

        var fileName = "UploadMediaFile";
        //var fileInput = $('#fileInput')[0].files[0];

        if (fileInput) {
            fileName = fileInput.name;
        }

        if (!fileInput) {
            $("#statusMessage").text("Please select a file first.");
           
            
            return;
        }

        const parentitemid = $("#hdnMediaParentId").val();
        // $("#" + parentitemid).val(selectedItemPath);
        //alert(parentitemid);
        var parentitemvalue = $("#" + parentitemid);
        //alert($("#" + parentitemid).val());
        var assetItemID = parentitemvalue.attr("assetitemid");
        //alert(assetItemID);
        var assetSchemaID = parentitemvalue.attr("schemafieldid");
        //alert(assetSchemaID);
        var assetFieldID = parentitemvalue.attr("assetfieldid");
        //alert("assetFieldID"+assetFieldID);
        var schemaPath = parentitemvalue.attr("schemaPath");
        //  alert(schemaPath);
        // Build the multi-part form payload
        var formData = new FormData();
        formData.append("uploadedFile", fileInput);
        formData.append("assetFieldID", assetFieldID);
        formData.append("assetSchemaID", assetSchemaID);
        formData.append("assetItemID", assetItemID);
        formData.append("schemaPath", schemaPath);
        
        
        
        
        //alert(formData);

        $.ajax({
            url: '/ContentTree/UploadAndSave', // Your C# Controller Endpoint
            type: 'POST',
            data: formData,
            contentType: false, // Required: Tells jQuery not to set headers
            processData: false, // Required: Tells jQuery not to convert data
            success: function (response) {
                $("#statusMessage").text(response.message).css("color", "green");
               // response.fileurl;

                //const selectedItemPath = schemaPath + "/" + fileName;
                //alert(fileName);
                //alert(response.fileurl);
                //const selectedItemID = $("#txtSelectedItemID").val();
                //$("#" + parentitemid).val(selectedItemID);
                //alert('parentitemid_'+ parentitemid);
                $("#" + parentitemid).val(response.fileurl);
                 var assetFieldID = parentitemvalue.attr("assetfieldid");
                    //alert("assetFieldID"+assetFieldID);
                parentitemvalue.attr("assetfieldid", response.assetFieldID); 
                //alert($("#" + parentitem).val(selectedItemPath));
                //alert(parentitemid + parentitemPath + selectedItemPath + selectedItemID);
                $("#hdnMediaParentId").val('');
                var mediaFileTxt = "MEDIAFILE_" +assetItemID+ "_"+ assetSchemaID;
                // alert('mediaFileTxt'+ mediaFileTxt);
//MEDIAFILE_70B85994-B66D-4C4E-BB0F-6EAC6D505BA2_BB07F1FC-8F63-47BA-83FE-C60E60D115E4
            },
            error: function () {
                $("#statusMessage").text("An error occurred during upload.").css("color", "red");
                $("#hdnMediaParentId").val('');
            }
        });

       
        //const parentitemPath = $("#hdnParentPath").val();

        
    });
    $('#openPopupBtn').click(function () {
        //alert("inside open popup button");
        //e.preventDefault(); // This stops the form from submitting and redirecting
        //e.stopPropagation();
        // Open the child popup window
        
        window.open('popup.html', 'DataSelectionPopup', 'width=400,height=300');
        //alert("inside open popup button");
        return false;
    });
    $('#openPopupBtnMasterPage').click(function () {
        $("#lblModelTitle").html('');
        const currenttitle = this.getAttribute('title');
        $("#lblModelTitle").html(currenttitle);
        const parentitem = this.getAttribute('parentitem');
        $("#hdnParentId").val(parentitem);

        // $("#btnSelectedItemPath").css("visibility", "hidden");
        // $("#btnSelectedItemPathSchema").css("visibility", "hidden");
        $("#btnSelectedItemPath").css("display", "none");
        $("#btnSelectedItemPathSchema").css("display", "none");
        $("#btnSelectedItemPathLink").css("display", "none");
        $("#btnSelectedItemPathMedia").css("display", "none");
        if (parentitem.indexOf('txtAssetItemSchema') <= -1) {
            // $("#btnSelectedItemPath").css("visibility", "visible");
            $("#btnSelectedItemPath").css("display", "block");
        }
        
       
        
        // alert($("#" + parentitem).val());
        const parentitemvalue = $("#" + parentitem).val();
        $("#txtSelectedItemPath").val(parentitemvalue);

        //const parentitemID = this.getAttribute('parentitemID');
        //const parentitemIDvalue = $("#" + parentitemID).val();
        //$("#txtSelectedItemID").val(parentitemIDvalue);
        $("#txtSelectedItemID").val('');

        

        $("#customModal").show();
        lookupTree('2EB94A78-CC78-4C33-84EA-C2B583A9C8BD', 'PageTemplate');
       // lookupTree('1049D17E-6C1C-45A9-9B75-5F779B61023E');
        /*
        master - 2EB94A78-CC78-4C33-84EA-C2B583A9C8BD
        component - E17E4A01-ECCA-4B9F-886C-7BE198091843
        schema - 1049D17E-6C1C-45A9-9B75-5F779B61023E
        content-D1B2BE76-C76B-447A-A30A-DDDF4959A8FC
        placeholder-8CEE3BBE-195F-416A-A204-1B15BE16AD66
        */
        
        //$('#customModal .modal-content').load('lookupTree #targetElement', function () {
        //    $('#customModal').show();
        //    lookupTree();
        //});

        return false;
    });
    $('#openPopupBtnAssetSchema').click(function () {
        $("#lblModelTitle").html('');
        const currenttitle = this.getAttribute('title');
        $("#lblModelTitle").html(currenttitle);
        const parentitem = this.getAttribute('parentitem');
        $("#hdnParentId").val(parentitem);
        // alert($("#" + parentitem).val());
        const parentitemvalue = $("#" + parentitem).val();
        $("#txtSelectedItemPath").val(parentitemvalue);
        $("#txtSelectedItemID").val('');
        $("#customModal").show();
        lookupTree('1049D17E-6C1C-45A9-9B75-5F779B61023E', 'Schema');
        return false;
    });
    $('#openPopupBtnAssetSchemaAdd').click(function () {
       // alert('openPopupBtnAssetSchemaAdd');
        $("#lblModelTitle").html('');
        const currenttitle = this.getAttribute('title');
        $("#lblModelTitle").html(currenttitle);
        const parentitem = this.getAttribute('parentitem');
        $("#hdnParentId").val(parentitem);
        // $("#btnSelectedItemPath").css("visibility", "hidden");
        // $("#btnSelectedItemPathSchema").css("visibility", "hidden");
        $("#btnSelectedItemPath").css("display", "none");
        $("#btnSelectedItemPathSchema").css("display", "none");
        $("#btnSelectedItemPathLink").css("display", "none");
        $("#btnSelectedItemPathMedia").css("display", "none");
        if (parentitem.indexOf('txtAssetItemSchema') > -1) {
            // $("#btnSelectedItemPathSchema").css("visibility", "visible");
            $("#btnSelectedItemPathSchema").css("display", "block");
        }

        const parentitemPath = this.getAttribute('parentitemPath');
        $("#hdnParentPath").val(parentitemPath);
        // alert($("#" + parentitem).val());
        const parentitemvalue = $("#" + parentitem).val();

        const parentitemvaluePath = $("#" + parentitemPath).val();
        $("#txtSelectedItemPath").val(parentitemvaluePath);
        $("#txtSelectedItemID").val(parentitemvalue);

       // alert(parentitem + parentitemPath + parentitemvalue + parentitemvaluePath);
        $("#customModal").show();
        lookupTree('1049D17E-6C1C-45A9-9B75-5F779B61023E', 'Schema');
        return false;
    });
    $('#openPopupBtnAssetMove').click(function () {
       // alert('openPopupBtnAssetMove');
        $("#lblModelTitle").html('');
        const currenttitle = this.getAttribute('title');
        $("#lblModelTitle").html(currenttitle);
        const parentitem = this.getAttribute('parentitem');
        $("#hdnParentId").val(parentitem);

        // $("#btnSelectedItemPath").css("visibility", "hidden");
        // $("#btnSelectedItemPathSchema").css("visibility", "hidden");
        $("#btnSelectedItemPath").css("display", "none");
        $("#btnSelectedItemPathSchema").css("display", "none");
        $("#btnSelectedItemPathLink").css("display", "none");
        $("#btnSelectedItemPathMedia").css("display", "none");
        if (parentitem.indexOf('txtMoveAssetID') > -1) {
            // $("#btnSelectedItemPathSchema").css("visibility", "visible");
            $("#btnSelectedItemPathSchema").css("display", "block");
        }
        

        const parentitemPath = this.getAttribute('parentitemPath');
        $("#hdnParentPath").val(parentitemPath);
        // alert($("#" + parentitem).val());
        const parentitemvalue = $("#" + parentitem).val();

        const parentitemvaluePath = $("#" + parentitemPath).val();
        $("#txtSelectedItemPath").val(parentitemvaluePath);
        $("#txtSelectedItemID").val(parentitemvalue);

        //alert(parentitem + parentitemPath + parentitemvalue + parentitemvaluePath);
        $("#customModal").show();
        lookupTree('4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE', 'UnivesalCMS');
        return false;
    });
    
    $('#openPopupBtnAssetSchemaEdit').click(function () {
        //alert('openPopupBtnAssetSchemaAdd');
        $("#lblModelTitle").html('');
        const currenttitle = this.getAttribute('title');
        $("#lblModelTitle").html(currenttitle);
        const parentitem = this.getAttribute('parentitem');
        $("#hdnParentId").val(parentitem);

        // $("#btnSelectedItemPath").css("visibility", "hidden");
        // $("#btnSelectedItemPathSchema").css("visibility", "hidden");
        $("#btnSelectedItemPath").css("display", "none");
        $("#btnSelectedItemPathSchema").css("display", "none");
        $("#btnSelectedItemPathLink").css("display", "none");
        $("#btnSelectedItemPathMedia").css("display", "none");
        if (parentitem.indexOf('txtAssetItemSchema') > -1) {
            // $("#btnSelectedItemPathSchema").css("visibility", "visible");
            $("#btnSelectedItemPathSchema").css("display", "block");
        }
        

        const parentitemPath = this.getAttribute('parentitemPath');
        $("#hdnParentPath").val(parentitemPath);
        // alert($("#" + parentitem).val());
        const parentitemvalue = $("#" + parentitem).val();

        const parentitemvaluePath = $("#" + parentitemPath).val();
        $("#txtSelectedItemPath").val(parentitemvaluePath);
        $("#txtSelectedItemID").val(parentitemvalue);

        //alert(parentitem + parentitemPath + parentitemvalue + parentitemvaluePath);
        $("#customModal").show();
        lookupTree('1049D17E-6C1C-45A9-9B75-5F779B61023E', 'Schema');
        return false;
    });
    
       
    $("#closeModalBtn").on("click", function () {
        $("#customModal").hide();
    });
    $("#closeModalBtnSecond").on("click", function () {
        $("#customModal").hide();
    });
    $("#btnSelectedItemPathSchema").on("click", function () {
        const parentitemid = $("#hdnParentId").val();
        const parentitemPath = $("#hdnParentPath").val();
        const selectedItemPath = $("#txtSelectedItemPath").val();
        const selectedItemID = $("#txtSelectedItemID").val();
        $("#" + parentitemid).val(selectedItemID);
        $("#" + parentitemPath).val(selectedItemPath);
        //alert($("#" + parentitem).val(selectedItemPath));
        //alert(parentitemid + parentitemPath + selectedItemPath + selectedItemID);
        $("#hdnParentId").val('');
        $("#hdnParentPath").val('');
        $("#customModal").hide();
    });


    $("#btnSelectedItemPath").on("click", function () {
        const parentitemid = $("#hdnParentId").val();
        const selectedItemPath = $("#txtSelectedItemPath").val();
        $("#" + parentitemid).val(selectedItemPath);
        //alert($("#" + parentitem).val(selectedItemPath));
        $("#hdnParentId").val('');
        $("#customModal").hide();
    });

    $("#btnSelectedItemPathLink").on("click", function () {

        const parentitemid = $("#hdnParentId").val();

        let parentitemPath = '';
        if ($("#hdnParentPath").length && $("#hdnParentPath").val().trim() !== '') {
            parentitemPath = $("#hdnParentPath").val();
        }
        //const parentitemid = $("#hdnParentId").val();
        const parentitempath = $("#hdnParentPath").val();
        const selectedItemPath = $("#txtSelectedItemPath").val();
        const selectedItemID = $("#txtSelectedItemID").val();
        // $("#" + parentitemid).val(selectedItemPath);
        if (parentitemPath !== '') {
            $("#" + parentitempath).val(selectedItemPath);
        }
        //$("#" + parentitemid).val(selectedItemID);

         $("#" + parentitemid).val("LINK::" + selectedItemID + ";" + selectedItemPath);
        //alert($("#" + parentitem).val(selectedItemPath));
        $("#hdnParentId").val('');
        $("#hdnParentPath").val('');

        $("#customModal").hide();
    });

    $("#btnSelectedItemPathMedia").on("click", function () {

        const parentitemid = $("#hdnParentId").val();

        let parentitemPath = '';
        if ($("#hdnParentPath").length && $("#hdnParentPath").val().trim() !== '') {
            parentitemPath = $("#hdnParentPath").val();
        }
        //const parentitemid = $("#hdnParentId").val();
        const parentitempath = $("#hdnParentPath").val();
        const selectedItemPath = $("#txtSelectedItemPath").val();
        const selectedItemID = $("#txtSelectedItemID").val();
        // $("#" + parentitemid).val(selectedItemPath);
        if (parentitemPath !== '') {
            $("#" + parentitempath).val(selectedItemPath);
        }
        //$("#" + parentitemid).val(selectedItemID);

         $("#" + parentitemid).val("MEDIA::" + selectedItemID + ";" + selectedItemPath);
        //alert($("#" + parentitem).val(selectedItemPath));
        $("#hdnParentId").val('');
        $("#hdnParentPath").val('');

        $("#customModal").hide();
    });
    $("#closeModalBtnExternalLInk").on("click", function () {
        $("#customModalExternalLInk").hide();
    });
    $("#closeModalBtnSecondExternalLInk").on("click", function () {
        $("#customModalExternalLInk").hide();
    });
    $("#btnSelectedItemPathSchemaExternalLInk").on("click", function () {
        const parentitemid = $("#hdnParentIdExternalLInk").val();
        const parentitemPath = $("#hdnParentPathExternalLInk").val();
        const selectedItemPath = $("#txtSelectedItemPathExternalLInk").val();
        const selectedItemID = $("#txtSelectedItemIDExternalLInk").val();
        $("#" + parentitemid).val(selectedItemID);
        $("#" + parentitemPath).val(selectedItemPath);
        //alert($("#" + parentitem).val(selectedItemPath));
        //alert(parentitemid + parentitemPath + selectedItemPath + selectedItemID);
        

        $("#hdnParentIdExternalLInk").val('');
        $("#hdnParentPathExternalLInk").val('');
        $("#customModalExternalLInk").hide();
    });



 
     $("#SuccessFailureModalBtn1").on("click", function () {
        $("#lblModelTitle").html("");    
        $("#customSuccessFailureModal").hide();
    });
     $("#SuccessFailureModalBtn2").on("click", function () {
        $("#lblModelTitle").html("");
        $("#customSuccessFailureModal").hide();
     });

    $("#btnSelectedItemPathExternalLInk").on("click", function () {
        const parentitemid = $("#hdnParentIdExternalLInk").val();
        const parentitemPath = $("#hdnParentPathExternalLInk").val();
        const selectedItemPath = $("#txtSelectedItemPathExternalLInk").val();
        $("#" + parentitemid).val(selectedItemPath);
        $("#" + parentitemPath).val(selectedItemPath);
        //alert($("#" + parentitem).val(selectedItemPath));
        if (!selectedItemPath.includes("http")) {
            alert("Please enter a valid external link starting with http or https.");
            return;
        }
        $("#hdnParentIdExternalLInk").val('');
        $("#customModalExternalLInk").hide();
    });

   
    $('#btnSaveMasterLayout').click(function (e) {
        e.preventDefault(); // This stops the form from submitting and redirecting
        e.stopPropagation();
       // alert("inside #btnSaveMasterLayout");
        
        // Open the child popup window
        var masterpagePath = $("#txtMasterPageItem").val();
       // var isItemPageType = $("#chkIsItemPageType").val();
        var isItemPageType = $('#chkIsItemPageType').is(':checked'); 
        var assetItemID = $('[id="txtSchemaID"]').val();

        if (assetItemID == '') {
             showAlert("Alert! AssetItemID   should not be blank.Please select AssetItemID");
           // alert("AssetItemID   should not be blank.Please select AssetItemID");
            return false;
        }
        //alert(txtSchemaID+ ' '+masterpagePath + ' ' + isItemPageType);
        //if (isItemPageType == '') {
        //    alert("IsItemPageType   should not be blank.Please select IsItemPageType");
        //    return false;
        //}
        if (masterpagePath == '') {
             // $("#lblModelSuccessFailure").html("");
             //   $("#lblModelSuccessFailure").html("Alert! Master rendering path should not be blank. Please enter path.");
             // $("#customSuccessFailureModal").show();
             showAlert("Alert! Master rendering path should not be blank. Please enter path.");
            //alert("Masterpage Path  should not be blank. Please enter Masterpage Path");
            return false;
        }
        saveAssetMasterLayoutDetails(assetItemID, isItemPageType, masterpagePath);

        //window.open('popup.html', 'DataSelectionPopup', 'width=400,height=300');
        //alert("inside open popup button");
        return false;
    });


    $('#btnSeaarchAsset').click(function (e) {
        e.preventDefault(); // This stops the form from submitting and redirecting
        e.stopPropagation();
        //alert("inside #btnSeaarchAsset");
           var assetItemTreeID = $("#hdnCurrentSelectAssetItem").val();

           if(assetItemTreeID == '') {
               assetItemTreeID='4FDB8DDB-C19C-4DCA-AD64-5C2A52F969DE';

        }
       
         var searchType = $('#ddlSerach').find("option:selected").text();
          //alert(searchType);
                                                       if (searchType.toUpperCase() === "--SELECT--"  ) {
                                                                   // alert("assetTypeID" + record.assetTypeID);
                                                                 showAlert("Alert! searchType is not selected.Please select search type");
                                                                return false;
                                                        }
             var searchValue = $("#txtSearchValue").val();

          
        // alert(searchValue);
        if (searchValue == '') {
             showAlert("Alert! searchValue  should not be blank.Please enter search value");
            return false;
        }  
        //alert( "$('#dynamicSearchResultDiv')");
         $("#dynamicSearchResultDiv").css("display", "block");
         $('#dynamicSearchResultDiv').html("<p style=\"color: red;font-weight: bold;\" >Searching for " + searchType + " with value: " + searchValue + "</p>");
       // alert(searchValue);
         $("#dynamicSearchResultDiv").empty();
        const optionsData = [
                                // { value: "0", text: "-Select Field Type -" }
                                    //{ value: "1", text: "Text" },
                                    //{ value: "2", text: "Multiline" },
                                    //{ value: "3", text: "HtmlText" }
                            ];
       getSearhResult(searchType, searchValue,optionsData, assetItemTreeID);

        if(optionsData.length >0)
               {

                //alert('optionsData length  ' +optionsData.length)
               }
                 const form = $('<div>').attr({ style: 'padding-top:0.8em;width:100%;background-color:#f2f2f2;border-color:black', });
             //const form = $('<form>').attr({ method: 'post', action: 'submitFields', id: 'frmAssetFieldDetailsContainer' });
                          const SchemaSpanHeader = $('<div>').attr({ style: 'padding-bottom:0.2em;width:100%', });
                          const AssetFieldNameHeaderLabel = $("<h2>", {     class: "form-label",  text: 'Total Search results- '+ optionsData.length, style:'width:100%;background-color:rgb(230, 230, 230);border-color:black' });
                             SchemaSpanHeader.append(AssetFieldNameHeaderLabel);
                       form.append(SchemaSpanHeader);
                       var count = 0 ;

                         $.each(optionsData, function (index, item) {

                             count= count+1;
                              const maindiv  = $('<div>').attr({ style: 'padding-top:0.8em;width:100%;background-color:white;margin-top:1.0em;margin-bottom:1.0em;border-color:black', });

                            var AssetItemID = item.AssetItemID;
                           var AssetItemName = item.AssetItemName
                                var AssetItemPath = item.AssetItemPath
                                var AssetSchemaID = item.AssetSchemaID
                                var AssetSchemaName = item.AssetSchemaName  
                                var AssetItemParentID = item.AssetItemParentID
                                 var AssetItemAssetTypeID = item.AssetItemAssetTypeID
                                var AssetItemAssetType = item.AssetItemAssetType
                                  var AssetItemSchemaMapped = item.AssetItemSchemaMapped
                                 // alert(AssetItemID +'-'+ AssetItemName+'_'+ AssetItemPath+'-'+ AssetSchemaID +'- '+ AssetSchemaName+'-'+ AssetItemParentID +' -'+ AssetItemAssetTypeID +'- '+ AssetItemAssetType +' -'+ AssetItemSchemaMapped);

                                  const SchemaSpanCount = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelCount = $("<label>", {   class: "form-label",  text:'Search Result : '+count, style:'width:100%;background-color:white;border-color:none;color:red'});
                                    SchemaSpanCount.append(AssetFieldNameLabelCount);
                                     maindiv.append(SchemaSpanCount);


                                   const SchemaSpanAssetItemID = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetItemID = $("<label>", {   class: "form-label",  text:'AssetItemID : ' + AssetItemID, style:'width:100%;background-color:white;border-color:none;color:red'});
                                    SchemaSpanAssetItemID.append(AssetFieldNameLabelAssetItemID);
                                     maindiv.append(SchemaSpanAssetItemID);

                                        const SchemaSpanAssetItemName = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetItemName = $("<label>", {     class: "form-label",  text:'AssetItemName : ' + AssetItemName, style:'width:100%;background-color:white;border-color:none;color:red' });
                                    SchemaSpanAssetItemName.append(AssetFieldNameLabelAssetItemName);
                                     maindiv.append(SchemaSpanAssetItemName);

                                       const SchemaSpanAssetItemPath = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetItemPath = $("<label>", {    class: "form-label",  text:'AssetItemPath : ' + AssetItemPath, style:'width:100%;background-color:white;border-color:none;color:red;font-weight:bold' });
                                    SchemaSpanAssetItemPath.append(AssetFieldNameLabelAssetItemPath);
                                     maindiv.append(SchemaSpanAssetItemPath);

                                      const SchemaSpanAssetSchemaID = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetSchemaID = $("<label>", {    class: "form-label",  text:'AssetSchemaID : ' + AssetSchemaID, style:'width:100%;background-color:white;border-color:none' });
                                    SchemaSpanAssetSchemaID.append(AssetFieldNameLabelAssetSchemaID);
                                     maindiv.append(SchemaSpanAssetSchemaID);

                                        const SchemaSpanAssetSchemaName = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetSchemaName = $("<label>", {    class: "form-label",  text:'AssetSchemaName : ' + AssetSchemaName, style:'width:100%;background-color:white;border-color:none' });
                                    SchemaSpanAssetSchemaName.append(AssetFieldNameLabelAssetSchemaName);
                                     maindiv.append(SchemaSpanAssetSchemaName);

                                        const SchemaSpanAssetItemParentID = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetItemParentID = $("<label>", {    class: "form-label",  text:'AssetItemParentID : ' + AssetItemParentID, style:'width:100%;background-color:white;border-color:none' });
                                    SchemaSpanAssetItemParentID.append(AssetFieldNameLabelAssetItemParentID);
                                     maindiv.append(SchemaSpanAssetItemParentID);

                                    //    const SchemaSpanAssetItemAssetTypeID = $('<div>').attr({ style: 'padding-top:0.8em;width:100%', });
                                    //const AssetFieldNameLabelAssetItemAssetTypeID = $("<label>", {    class: "form-label",  text:'AssetItemAssetTypeID : ' + AssetItemAssetTypeID, style:'width:100%;background-color:white;border-color:none' });
                                    //SchemaSpanAssetItemAssetTypeID.append(AssetFieldNameLabelAssetItemAssetTypeID);
                                    // maindiv.append(SchemaSpanAssetItemAssetTypeID);

                                        const SchemaSpanAssetItemAssetType = $('<div>').attr({ style: 'padding-top:1.0em;padding-left:1.0em;width:100%', });
                                    const AssetFieldNameLabelAssetItemAssetType = $("<label>", {    class: "form-label",  text:'AssetItemAssetType : ' + AssetItemAssetType, style:'width:100%;background-color:white;border-color:green' });
                                    SchemaSpanAssetItemAssetType.append(AssetFieldNameLabelAssetItemAssetType);
                                     maindiv.append(SchemaSpanAssetItemAssetType);

                                    // const SchemaSpanAssetItemSchemaMapped = $('<div>').attr({ style: 'padding-top:0.8em;width:100%', });
                                    //const AssetFieldNameLabelAssetItemSchemaMapped = $("<label>", {    class: "form-label",  text:'AssetItemSchemaMapped : ' + AssetItemSchemaMapped, style:'width:100%;background-color:white;border-color:none' });
                                    //SchemaSpanAssetItemSchemaMapped.append(AssetFieldNameLabelAssetItemSchemaMapped);
                                    // maindiv.append(SchemaSpanAssetItemSchemaMapped);
                                      form.append(maindiv);

                             })


                         $("#dynamicSearchResultDiv").append(form);

        return false;
    });

   
});
function showAlert(finalmessage) {

             $("#lblModelSuccessFailure").html("");
               $("#lblModelSuccessFailure").html(finalmessage);
             $("#customSuccessFailureModal").show();
    }

 function getSearhResult( searchType, searchValue ,optionsData, assetItemTreeID) {

       // alert("assetItemTreeID -"+assetItemTreeID);
        
         var requestData1 = {
                     SearchType: searchType, 
                     SearchValue: searchValue,
                     AssetItemTreeID:assetItemTreeID
                         };
        //alert('IDSchema ' + ' ' + IDSchema2);
        $.ajax({
            type: "GET",
        url: "/ContentTree/GetSearchResults",
        data: requestData1,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
            success: function (response) {
            console.log("Success:", response);
                         if(response.length>0)
                        {
                            //alert('response length  ' +response.length);
                            $.each(response, function (index, record) {

                                var AssetItemID = record.assetItemID
                                var AssetItemName = record.assetItemName
                                var AssetItemPath = record.assetItemPath
                                var AssetSchemaID = record.assetSchemaID
                                var AssetSchemaName = record.assetSchemaName  
                                var AssetItemParentID = record.assetItemParentID
                                 var AssetItemAssetTypeID = record.assetItemAssetTypeID
                                var AssetItemAssetType = record.assetItemAssetType
                                  var AssetItemSchemaMapped = record.assetItemSchemaMapped
                                // checkChildCount1(record.childSchemaID);
                                // var childhiddenCount = $("#hdnChildCount1").val();
                                // var myUl1 = $("#myUL1").find("ul[id='" + IDSchema + "']");
                               //alert(AssetItemID +'-'+ AssetItemName+'_'+ AssetItemPath+'-'+ AssetSchemaID +'- '+ AssetSchemaName+'-'+ AssetItemParentID +' -'+ AssetItemAssetTypeID +'- '+ AssetItemAssetType +' -'+ AssetItemSchemaMapped);
                                let newElement2= { AssetItemID:AssetItemID, AssetItemName:AssetItemName,AssetItemPath:AssetItemPath  ,AssetSchemaID:AssetSchemaID ,AssetSchemaName:AssetSchemaName ,AssetItemParentID:AssetItemParentID,AssetItemAssetTypeID:AssetItemAssetTypeID,AssetItemAssetType:AssetItemAssetType,AssetItemSchemaMapped:AssetItemSchemaMapped};
                                         optionsData.push(newElement2);
                               
                               //var myUl1 = $(IDSchema1)

                                //alert('myUl1  ' +myUl1.html());
                                //if (parseInt(childhiddenCount) > 0) {
                                //    myUl1.append("<li><span  onclick=GetChildOfSelectedUL1('lup_" + record.childSchemaID + "'); tag='" + record.childSchemaID + "' id='lup_" + record.childSchemaID + "' class='caret default-color'>" + record.childSchemaName + "</span><ul id='lup_" + record.childSchemaID + "'  tag='" + record.childSchemaID + "' class='nested'><li></li></ul></li>");
                                //   //alert("inside myUl1 parent");
                                //}
                                //else {
                                //    myUl1.append("<li><span id='lup_" + record.childSchemaID + "' tag='" + record.childSchemaID + "' onclick=GetChildOfSelectedLI1('lup_" + record.childSchemaID + "'); class='caretli'>" + record.childSchemaName + "</span></li>");
                                //   //alert("inside myUl1 child");
                                // }
                             });

                         }
                     },
                error: function (xhr, status, error) {
                                    console.error("Error occurred:", error);
                                        }
            });

             
        }




    


function saveAssetMasterLayoutDetails(assetItemID, isItemPageType, masterpagePath) {
  //alert(assetItemID + ' ' + isItemPageType + ' ' + masterpagePath );

    $.ajax({
        type: "GET",
        url: "/ContentTree/SaveAssetMasterLayoutDetails", // PageName/MethodName
        //data: JSON.stringify(requestData),
        data: { AssetItemID: assetItemID, IsItemPageType: isItemPageType, MasterpagePath: masterpagePath },
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response == true) {
                showAlert("Alert! Successfully updated master layout settings");
                //alert("Successfully saved:" );
            }
            else {
                showAlert("Alert! Oops! Failed while updating master layout settings");
                //alert("Failed while saving");
            }
         
        },
        error: function (xhr, status, error) {

            console.error("Error occurred:", error);
            //alert("Error occurred:" + error);
        }
    });
}
// Optional: A custom function the popup can call directly
function receiveDataFromPopup(data) {
    $('#txtAssetItemSchema').val(data);
}

//function getAssetMasterLayoutDetails(assetItemID) {
//    //alert(assetItemID + ' ' + isItemPageType + ' ' + masterpagePath );

//    $.ajax({
//        type: "GET",
//        url: "/ContentTree/GetAssetMasterLayoutDetails", // PageName/MethodName
//        //data: JSON.stringify(requestData),
//        data: { AssetItemID: assetItemID },
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        success: function (response) {
//            var RecordCount = response.length;
//            alert("Total records received: " + RecordCount);
//            $.each(response, function (index, record) {
//                alert(record.masterpagePath + ' ' + record.isItemPageType);
//                //$("#masterPageDiv #txtSchemaID").val(record.assetItemID);
//                $("#masterPageDiv #chkIsItemPageType").val(record.isItemPageType);
//                $("#masterPageDiv #txtMasterPageItem").val(record.masterpagePath);
//            });

//        },
//        error: function (xhr, status, error) {

//            console.error("Error occurred:", error);
//            //alert("Error occurred:" + error);
//        }
//    });
//}

function lookupTree(IDSchema1, rootItemText) {
        //alert("inside lookup");
    //var IDSchema1 = "lup_1049D17E-6C1C-45A9-9B75-5F779B61023E";

   // const myUL1Div = $('#myUL1h1').innerHTML="Category heading";
    var IDSchema2 = "lup_" + IDSchema1;
    const ul = document.getElementById('myUL1');
    ul.innerHTML = '';
    ul.innerHTML = "<li tag='" + IDSchema1 + "'><span id='" + IDSchema1 + "' tag='" + IDSchema1 + "' class='caret_lup default-color'>" +rootItemText+"</span><ul id='" + IDSchema2 +"' class='nested' ></ul></li>";

  
    //alert(IDSchema1);
    var childChildCountarr = [];
    getDbData1(IDSchema2);
        //ViewContentItem1(IDSchema1.replace('lup_','') );
       // alert("befor lookup tree" + IDSchema1);
       // if (IDSchema1 = "lup_1049D17E-6C1C-45A9-9B75-5F779B61023E") {
            //alert("lookup tree" + IDSchema1);
            var toggler = document.getElementsByClassName("caret_lup");
            var i;
                    for (i = 0; i < toggler.length; i++) {
                        toggler[i].addEventListener("click", function (e) {
                            this.parentElement.querySelector(".nested").classList.toggle("active");
                            this.classList.toggle("caret_lup-down");
                            const idSchema = this.getAttribute('id');
                    

                            const allchildLi = this.parentElement.querySelectorAll('ul li');

                            allchildLi.forEach(span => {
                                span.remove();
                            });
                           // alert("lookup tree" + idSchema);
                            getDbData1('lup_'+ idSchema);
                            const spans = document.querySelectorAll('span.highlight');
                            spans.forEach(span => {
                                span.classList.remove('highlight');
                            });
                            this.classList.toggle("highlight");
                            //const spans1 = document.querySelectorAll('span.highlight');
                            //spans1.forEach(span => {
                            //    setupcontextmenu(this);

                            //});
                            ViewContentItem1(idSchema);

                        });
                    }

           // }

    }


    function getDbData1( IDSchema ) {

        //alert(getDbData1);
        IDSchema2 = IDSchema.replace('lup_', '');
         var requestData1 = {
                     SchemaID: IDSchema
                         };
        //alert('IDSchema ' + ' ' + IDSchema2);
        $.ajax({
            type: "GET",
        url: "/ContentTree/GetChildSchema",
        data: {SchemaID: IDSchema2 },
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
            success: function (response) {
            console.log("Success:", response);
                         if(response.length>0)
                        {
                            //alert('response length  ' +response.length);
                            $.each(response, function (index, record) {
                                checkChildCount1(record.childSchemaID);
                                var childhiddenCount = $("#hdnChildCount1").val();
                                var myUl1 = $("#myUL1").find("ul[id='" + IDSchema + "']");
                               //alert(IDSchema);
                                //var myUl1 = $(IDSchema1)

                                //alert('myUl1  ' +myUl1.html());
                                if (parseInt(childhiddenCount) > 0) {
                                    myUl1.append("<li><span  onclick=GetChildOfSelectedUL1('lup_" + record.childSchemaID + "'); tag='" + record.childSchemaID + "' id='lup_" + record.childSchemaID + "' class='caret default-color'>" + record.childSchemaName + "</span><ul id='lup_" + record.childSchemaID + "'  tag='" + record.childSchemaID + "' class='nested'><li></li></ul></li>");
                                   //alert("inside myUl1 parent");
                                }
                                else {
                                    myUl1.append("<li><span id='lup_" + record.childSchemaID + "' tag='" + record.childSchemaID + "' onclick=GetChildOfSelectedLI1('lup_" + record.childSchemaID + "'); class='caretli'>" + record.childSchemaName + "</span></li>");
                                   //alert("inside myUl1 child");
                                 }
                             });

                         }
                     },
                error: function (xhr, status, error) {
                                    console.error("Error occurred:", error);
                                        }
            });
        }
    

    function checkChildCount1( IDSchema ) {
             //alert('checkChildCount1 ' +' '+IDSchema);
            var childCount= 0;
    var requestData = {
        SchemaID: IDSchema
                         };
    $.ajax({
        type: "GET",
    url: "/ContentTree/GetChildSchema",
    data: {SchemaID: IDSchema },
    contentType: "application/json; charset=utf-8",
    dataType: "json",
    async: false,
    success: function (response) {
                         if(response.length>0)
    {
        $("#hdnChildCount1").val(response.length);
                             //alert('children count length greater' +$("#hdnChildCount1").val()+ ' '+ response.length);
                         }
    else
    {
        $("#hdnChildCount1").val("0");
                                //alert('children count length greater' +$("#hdnChildCount1").val()+ ' '+ response.length);
                         }
                     },
    error: function (xhr, status, error) {
        console.error("Error occurred:", error);
                    }
            });
             

        }






    function  GetChildOfSelectedLI1(childSchemaID) {
        //alert('GetChildOfSelectedLI' + ' ' + childSchemaID);
    addEventListener_caretli1(childSchemaID)
    ViewContentItem1(childSchemaID) ;

    };


    function getSchema1( IDSchema ) {
       // alert('getSchema1' + ' ' + IDSchema);
    $.ajax({
        type: "GET",
    url: "/ContentTree/GetSchema", // PageName/MethodName
    //data: JSON.stringify(requestData),
    data: {SchemaID: IDSchema },
    contentType: "application/json; charset=utf-8",
    dataType: "json",
    async: false,
    success: function (response) {
        $.each(response, function (index, record) {
           // alert('getSchema1' + ' ' + record.schemaPath + ' ' + record.id);
           // alert(record.schemaPath, record.id);
            $("#txtSelectedItemPath").val(record.schemaPath);
            $("#txtSelectedItemID").val(record.assetItemTreeeID);
        });
                      },
    error: function (xhr, status, error) {
        console.error("Error occurred:", error);
                     }
             });
                        // var  AssetItemID = $("#editSchemaForm #txtSchemaID").val();
                        // var  AssetItemSchemaID = $("#editSchemaForm #txtAssetItemSchema").val();
                        //  var  AssetItemTreeeID = $("#editSchemaForm #txtAssetItemTreeeID").val();

                       // ViewContentDetailItem( AssetItemID, AssetItemSchemaID,AssetItemTreeeID);

         }




    function  GetChildOfSelectedUL1(childSchemaID) {
        //alert('GetChildOfSelectedUL1' + ' ' + childSchemaID);
       
    getDbData1( childSchemaID );
    addEventListener_caret1(childSchemaID);
    ViewContentItem1(childSchemaID) ;
    };



function addEventListener_caret1(childSchemaID) {
    //alert('addEventListener_caret1' + ' ' + childSchemaID);
    //childSchemaID1 = 'lup_'+ childSchemaID;
    var toggler = document.getElementById(childSchemaID);
    //alert('addEventListener_caret1 toggler' + ' ' + toggler);
   // alert('addEventListener_caret1 toggler.parentElement' + ' ' + toggler.parentElement);
    // const contextMenu = document.getElementById("contextMenu");
    //const editdiv = document.getElementById("editdiv");
    //const removediv = document.getElementById("removediv");
    var i;
    toggler.parentElement.querySelector(".nested").classList.toggle("active");
    toggler.classList.toggle("caret_lup-down");
    const idSchema = toggler.getAttribute('id');
    //alert('addEventListener_caret1_idSchema' + ' ' + idSchema);
    const allchildLi = toggler.parentElement.querySelectorAll('ul li');


               allchildLi.forEach(span => {
        span.remove();
               });
                
    getDbData1(childSchemaID);
    const spans = document.querySelectorAll('span.highlight');
                spans.forEach(span => {
        span.classList.remove('highlight');
                });
    if (toggler) {
        toggler.classList.add('highlight');
                      //setupcontextmenu(toggler);
                    }


     }
    function ViewContentItem1( currentitemid) {
           
                              var content=$("#" +currentitemid).html();
        //alert(content + ' ' + currentitemid);
        currentitemid = currentitemid.replace('lup_', '');
        //alert(content + ' ' + currentitemid);
    getSchema1( currentitemid );
                                  // var assetid = $("#editSchemaForm #txtSchemaID").val();

               }

function addEventListener_caretli1(childSchemaID) {
    //alert('addEventListener_caretli1' + ' ' + childSchemaID);
         // e.preventDefault();
         //e.stopPropagation();
          var togglerli = document.getElementById(childSchemaID);

          //alert(togglerli.getAttribute("id"));
       // var j;

      //  for (j = 0; j < togglerli.length; j++) {
            //togglerli.addEventListener("click", function () {
               // alert('inside caretli')
                //this.parentElement.querySelector(".nested").classList.toggle("active");
                //this.classList.toggle("caret-down");
                const spans = document.querySelectorAll('span.highlight');
                // 2. Loop through each span and remove the class
                spans.forEach(span => {
        span.classList.remove('highlight');
                });

    //togglerli.classList.toggle("highlight");
    if (togglerli) {
        // alert(togglerli.getAttribute("id"));
        togglerli.classList.add('highlight');
                    }

    //setupcontextmenu(togglerli);

    return;

     }


