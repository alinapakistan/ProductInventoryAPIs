const baseUrl = "http://localhost:5276/api/products";

function loadProducts() {
    fetch(baseUrl)
        .then(res => res.json())
        .then(data => display(data));
}

function loadAvailable() {
    fetch(`${baseUrl}/available`)
        .then(res => res.json())
        .then(data => display(data));
}

function filterCategory() {
    const category = document.getElementById("categoryFilter").value;
    fetch(`${baseUrl}/category/${category}`)
        .then(res => res.json())
        .then(data => display(data));
}

function addProduct() {
    const product = {
        name: document.getElementById("name").value,
        category: document.getElementById("category").value,
        price: parseFloat(document.getElementById("price").value),
        stockQuantity: parseInt(document.getElementById("stock").value)
    };

    fetch(baseUrl, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(product)
    })
    .then(res => res.json())
    .then(() => {
        alert("Product Added!");
        loadProducts();
    });
}

function display(products) {
    const table = document.getElementById("productTable");
    table.innerHTML = "";

    products.forEach(p => {
        table.innerHTML += `
            <tr>
                <td>${p.id}</td>
                <td>${p.name}</td>
                <td>${p.category}</td>
                <td>${p.price}</td>
                <td>${p.stockQuantity}</td>
                <td>${p.isAvailable}</td>
            </tr>
        `;
    });
}