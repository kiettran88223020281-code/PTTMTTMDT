// KietDesk Studio UI helpers
document.addEventListener("DOMContentLoaded", function () {
    // 1. Live image preview khi chọn file upload ở Create / Edit
    const fileInput = document.getElementById("PictureUpload");
    const previewImg = document.getElementById("picturePreview");
    if (fileInput && previewImg) {
        fileInput.addEventListener("change", function (event) {
            const file = event.target.files && event.target.files[0];
            if (!file) return;
            const reader = new FileReader();
            reader.onload = function (e) {
                previewImg.src = e.target.result;
                previewImg.classList.remove("d-none");
            };
            reader.readAsDataURL(file);
        });
    }

    // 2. Đồng bộ nhanh mã Thể loại (Genre) khi người dùng chọn Danh mục (GenreID)
    // Vẫn cho phép người dùng sửa tay ô Genre để kiểm thử validation [GenreAttribute]
    const genreSelect = document.getElementById("GenreID");
    const genreCodeInput = document.getElementById("Genre");
    if (genreSelect && genreCodeInput) {
        if (!genreCodeInput.value && genreSelect.value) {
            genreCodeInput.value = genreSelect.value;
        }
        genreSelect.addEventListener("change", function () {
            if (this.value) {
                genreCodeInput.value = this.value;
            }
        });
    }
});
