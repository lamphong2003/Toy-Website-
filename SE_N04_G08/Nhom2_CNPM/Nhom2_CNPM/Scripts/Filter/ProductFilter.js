function toggleDropdown() {
    const dropdown = document.getElementById("filter-dropdown");
    dropdown.style.display = dropdown.style.display === "block" ? "none" : "block";
}

function filterProducts(order) {
    fetch(`/Product/Filter?sortOrder=${order}`)
        .then(res => res.text())
        .then(html => {
            document.getElementById("product-container").innerHTML = html;
            toggleDropdown();
        })
        .catch(err => console.error("Lỗi lọc sản phẩm:", err));
}

window.onclick = function (event) {
    if (!event.target.matches('.icon-filter')) {
        var dropdown = document.getElementById("filter-dropdown");
        if (dropdown) dropdown.style.display = "none";
    }
}