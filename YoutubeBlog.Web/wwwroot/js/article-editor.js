$(function () {
    $("#Content").summernote({
        height: 300,
        styleTags: ["p", "h2", "h3", "h4", "blockquote"],   // "Kod" ve Başlık 1 menüde çıkmasın
        lang: "tr-TR",
        disableDragAndDrop: true,
        toolbar: [
            ["style", ["style"]],
            ["font", ["bold", "italic", "underline", "clear"]],
            ["para", ["ul", "ol"]],
            ["insert", ["link"]]
        ],
        callbacks: {
            onImageUpload: function () { }   // yapıştırılan resimleri şimdilik alma
        }
    });

    // Editör boşsa gerçekten boş gönder, doğrulama yakalasın
    $("#Content").closest("form").on("submit", function () {
        if ($("#Content").summernote("isEmpty")) $("#Content").val("");
    });
});