$(function () {
    const modal = new bootstrap.Modal("#confirmModal");
    let pendingForm = null;

    // data-confirm taşıyan form gönderilince önce pencereyi aç
    $(document).on("submit", "form[data-confirm]", function (e) {
        e.preventDefault();
        pendingForm = this;
        $("#confirmMessage").text($(this).attr("data-confirm"));
        modal.show();
    });

    // Onaylanırsa bekleyen formu gönder
    $("#confirmOk").on("click", function () {
        if (pendingForm !== null) pendingForm.submit();
    });
});