$(document).ready(function () {
//alert("inside dynamic editor ");
 const $editor = $("#editor");
    const $sourceEditor = $("#sourceEditor");

    function executeCommand(command, value = null) {
        $editor.focus();
        document.execCommand(command, false, value);
    }

    // Toolbar commands
    $(".toolbar button[data-command]").on("click", function () {
        const command = $(this).data("command");
        executeCommand(command);
    });

    // Format block
    $("#formatBlock").on("change", function () {
        const value = $(this).val();

        if (value) {
            executeCommand("formatBlock", value);
        }

        $(this).val("");
    });

    // Insert hyperlink
    $("#createLink").on("click", function () {
        const url = prompt("Enter URL:");

        if (url) {
            executeCommand("createLink", url);
        }
    });

    // Insert image
    $("#insertImage").on("click", function () {
        const imageUrl = prompt("Enter image URL:");

        if (imageUrl) {
            executeCommand("insertImage", imageUrl);
        }
    });

    // Toggle HTML source mode
    $("#toggleSource").on("click", function () {
        if ($editor.is(":visible")) {
            $sourceEditor.val($editor.html());

            $editor.addClass("hidden");
            $sourceEditor.removeClass("hidden");

            $(this).text("Visual");
        } else {
            $editor.html($sourceEditor.val());

            $sourceEditor.addClass("hidden");
            $editor.removeClass("hidden");

            $(this).text("HTML");
        }
    });

    // Keep hidden input updated
    function updateHiddenContent() {
        let html;

        if ($editor.is(":visible")) {
            html = $editor.html();
        } else {
            html = $sourceEditor.val();
        }

        $("#content").val(html);
        $("#output").text(html);
    }

    $editor.on("input", updateHiddenContent);
    $sourceEditor.on("input", updateHiddenContent);

    // Submit form
    $("#editorForm").on("submit", function (event) {
        event.preventDefault();

        updateHiddenContent();

        console.log("HTML content:");
        console.log($("#content").val());

        alert("HTML content captured successfully.");
    });

    updateHiddenContent();


});