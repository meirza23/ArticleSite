(function () {

    // --- Fotoğraf önizlemesi ---
    const input = /** @type {HTMLInputElement|null} */ (document.getElementById("upload"));
    const avatar = /** @type {HTMLImageElement|null} */ (document.getElementById("uploadedAvatar"));

    if (input !== null && avatar !== null) {

        input.addEventListener("change", function () {
            const files = input.files;
            if (files === null || files.length === 0) return;

            const reader = new FileReader();

            reader.onload = function () {
                if (typeof reader.result === "string")
                    avatar.src = reader.result;
            };

            reader.readAsDataURL(files[0]);
        });
    }

    // --- Şifre göster / gizle ---
    const toggles = document.querySelectorAll(".toggle-password");

    toggles.forEach(function (toggle) {

        toggle.addEventListener("click", function () {
            const group = toggle.closest(".input-group");
            if (group === null) return;

            const field = /** @type {HTMLInputElement|null} */ (group.querySelector("input"));
            const icon = toggle.querySelector("i");
            if (field === null || icon === null) return;

            if (field.type === "password") {
                field.type = "text";
                icon.className = "bx bx-show";
            } else {
                field.type = "password";
                icon.className = "bx bx-hide";
            }
        });
    });

})();