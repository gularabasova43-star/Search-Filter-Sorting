var searchBtn=document.querySelector(".search-btn");

searchBtn.addEventListener("click", function () {
    var searchText = document.querySelector(".input").value;

    fetch(`Product/Search?searchText=${searchText}`)
        .then(response => response.text())
        .then(response => {
           var productList = document.querySelector(".product-list");
            productList.innerHTML = response;
        });
});
var categoryBtns = document.querySelectorAll(".category-btn");
categoryBtns.forEach(btn => {
    btn.addEventListener("click", function () {
        var categoryId = this.getAttribute("category-id");

        fetch(`Product/CategoryFilter?categoryId=${categoryId}`)
            .then(response => response.text())
            .then(response => {
                var productList = document.querySelector(".product-list");
                productList.innerHTML = response;
            });
    });
});
var sortings = document.querySelector(".sortings");


sortings.addEventListener("change", function (e) {
        var sorting=e.target.value;
        
    

        fetch(`Product/Sorting?sortingType=${sorting}`)
            .then(response => response.text())
            .then(response => {
                var productList = document.querySelector(".product-list");
                productList.innerHTML = response;
            });
    });
let priceRange = document.querySelector(".price-range");
let priceValue = document.querySelector(".price-value");

priceRange.addEventListener("input", function () {
    let maxPrice = this.value;

    // ekranda qiyməti göstər
    priceValue.innerText = maxPrice;

    fetch(`/Product/PriceFilter?maxPrice=${maxPrice}`)
        .then(response => response.text())
        .then(html => {
            document.querySelector(".product-list").innerHTML = html;
        });
});
