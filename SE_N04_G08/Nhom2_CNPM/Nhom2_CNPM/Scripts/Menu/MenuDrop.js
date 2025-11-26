
    function toggleMenu() {
        var dropdown = document.getElementById("menuDropdown");
    dropdown.style.display = dropdown.style.display === "block" ? "none" : "block";
    }

    // Đóng menu khi click bên ngoài
    document.addEventListener("click", function (event) {
        var menu = document.getElementById("menuDropdown");
    var toggle = document.querySelector(".menu-toggle");

    if (!menu.contains(event.target) && !toggle.contains(event.target)) {
        menu.style.display = "none";
        }
    });