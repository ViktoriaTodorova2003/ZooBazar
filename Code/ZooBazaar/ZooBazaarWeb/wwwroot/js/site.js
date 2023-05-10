var themeCheckbox = document.getElementById("theme");
themeCheckbox.addEventListener("change", function () {
    if (themeCheckbox.checked) {
        @Model.DarkMode = true;
    } else {
        @Model.DarkMode = false;
    }
    document.forms[0].submit();
});