/// <reference path="../sneat/assets/vendor/libs/jquery/jquery.js" />

$(document).on("click", "#saveCategoryBtn", function () {
    var $error = $("#newCategoryError");
    var $input = $("#newCategoryName");
    var name = $input.val().trim();

    $error.text("");

    if (name === "") {
        $error.text("Kategori adı boş olamaz.");
        return;
    }

    $.ajax({
        url: "/Admin/Category/AddAjax",
        type: "POST",
        data: { Name: name },
        success: function (res) {
            if (!res.success) {
                $error.text(res.message || "Kategori eklenemedi.");
                return;
            }

            $("#CategoryId").append(new Option(res.name, res.id, true, true));
            $input.val("");
            $("#cancelCategoryBtn").trigger("click");

            toastr.success(res.name + " isimli kategori eklendi.", "Başarılı");
        },
        error: function (xhr) {
            $error.text("Kategori eklenirken bir hata oluştu. (" + xhr.status + ")");
        }
    });
});