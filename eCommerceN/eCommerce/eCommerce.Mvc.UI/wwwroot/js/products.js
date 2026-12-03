/**
 * @typedef {Object} Product
 * @property {number} productId
 * @property {string} productName
 * @property {string|null} description
 * @property {number} unitPrice
 * @property {number} discount
 * @property {string} shoeType
 * @property {string|null} gender
 * @property {string|null} picture
 */

/**
 * @typedef {Object} SearchResult
 * @property {Product[]} products
 * @property {number} totalRecords
 * @property {number} totalPages
 * @property {number} pageNumber
 * @property {number} pageSize
 */

/**
 * @template {HTMLElement} T
 * @param {string} id
 * @param {new () => T} elementType
 * @returns {T}
 */
function getRequiredElement(id, elementType) {
    const element = document.getElementById(id);
    if (!(element instanceof elementType)) {
        throw new Error(`Required element "${id}" was not found or has an unexpected type.`);
    }
    return element;
}

/**
 * @param {string|undefined} value
 * @param {string} name
 * @returns {string}
 */
function getRequiredUrl(value, name) {
    if (!value) {
        throw new Error(`The ${name} URL is missing from the product section.`);
    }
    return value;
}

const productSection = getRequiredElement("all-products", HTMLElement);
const searchUrl = getRequiredUrl(productSection.dataset.searchUrl, "search");
const detailsUrl = getRequiredUrl(productSection.dataset.detailsUrl, "details");
const cartUrl = getRequiredUrl(productSection.dataset.cartUrl, "cart");

const productsContainer = getRequiredElement("productsContainer", HTMLElement);
const paginationContainer = getRequiredElement("paginationContainer", HTMLElement);
const productsCount = getRequiredElement("productsCount", HTMLElement);
const searchTermInput = getRequiredElement("searchTerm", HTMLInputElement);
const shoeTypeInput = getRequiredElement("shoeType", HTMLInputElement);
const genderInput = getRequiredElement("gender", HTMLSelectElement);
const minPriceInput = getRequiredElement("minPrice", HTMLInputElement);
const maxPriceInput = getRequiredElement("maxPrice", HTMLInputElement);
const pageSizeInput = getRequiredElement("pageSize", HTMLSelectElement);
const filterButton = getRequiredElement("filterBtn", HTMLButtonElement);
const clearButton = getRequiredElement("clearBtn", HTMLButtonElement);

const dummyImages = [
    "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1608231387042-66d1773070a5?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1600185365483-26d7a4cc7519?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1460353581641-37baddab0fa2?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1495555961986-6d4c1ecb7be3?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1552346154-21d32810aba3?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1514989940723-e8e51635b782?auto=format&fit=crop&w=800&q=80"
];

let currentPage = 1;

/** @type {Record<string, string>} */
const htmlEntities = {
    "&": "&amp;",
    "<": "&lt;",
    ">": "&gt;",
    '"': "&quot;",
    "'": "&#39;"
};

/**
 * @param {unknown} value
 * @returns {string}
 */
function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, (character) =>
        htmlEntities[character] ?? character);
}

/** @param {number} pageNumber */
async function loadProducts(pageNumber = 1) {
    currentPage = pageNumber;

    const params = new URLSearchParams();
    params.append("PageNumber", String(currentPage));
    params.append("PageSize", pageSizeInput.value);
    params.append("SearchTerm", searchTermInput.value);
    params.append("ShoeType", shoeTypeInput.value);
    params.append("Gender", genderInput.value);
    params.append("MinPrice", minPriceInput.value);
    params.append("MaxPrice", maxPriceInput.value);

    try {
        productsContainer.innerHTML = "<p>Loading products...</p>";

        const response = await fetch(`${searchUrl}?${params.toString()}`, {
            method: "GET",
            headers: { Accept: "application/json" }
        });

        if (!response.ok) {
            throw new Error(`Unable to load products (HTTP ${response.status}).`);
        }

        /** @type {SearchResult} */
        const result = await response.json();

        productsCount.textContent = String(result.totalRecords);
        displayProducts(result.products);
        displayPagination(result.pageNumber, result.totalPages);
    } catch (error) {
        console.error("Product search failed:", error);
        productsContainer.innerHTML =
            "<p>Something went wrong while loading products.</p>";
        paginationContainer.innerHTML = "";
    }
}

/** @param {Product[]} products */
function displayProducts(products) {
    if (products.length === 0) {
        productsContainer.innerHTML = `
            <div class="no-products">
                <span>👟</span>
                <h2>No Products Available</h2>
                <p>Try changing your filters.</p>
            </div>
        `;
        paginationContainer.innerHTML = "";
        return;
    }

    let html = '<div class="shoe-product-grid">';

    products.forEach((product, index) => {
        const actualPrice = Number(product.unitPrice);
        const discount = Number(product.discount || 0);
        const sellingPrice = actualPrice - (actualPrice * discount / 100);
        const image = dummyImages[index % dummyImages.length];
        const formattedSellingPrice = sellingPrice.toLocaleString("en-IN", {
            maximumFractionDigits: 2
        });
        const formattedActualPrice = actualPrice.toLocaleString("en-IN", {
            maximumFractionDigits: 2
        });
        const productId = encodeURIComponent(String(product.productId));
        const productDetailsUrl = detailsUrl.replace("__id__", productId);
        const productCartUrl = cartUrl.replace("__id__", productId);

        html += `
            <div class="shoe-product-card">
                <div class="shoe-product-image">
                    <span class="discount-badge">${discount}% OFF</span>
                    <img src="${escapeHtml(image)}"
                         alt="${escapeHtml(product.productName)}"
                         title="${escapeHtml(product.productName)}"
                         onerror="this.src='${dummyImages[0]}'" />
                    <span class="image-label">SOLESTYLE</span>
                </div>
                <div class="shoe-product-info">
                    <div class="product-rating">
                        <span>★★★★★</span>
                        <small>4.5/5</small>
                    </div>
                    <h3>${escapeHtml(product.productName)}</h3>
                    <p class="shoe-product-description">
                        ${escapeHtml(product.description)}
                    </p>
                    <div class="product-price">
                        <span class="selling-price">₹${formattedSellingPrice}</span>
                        <span class="actual-price">₹${formattedActualPrice}</span>
                        <span class="discount-text">${discount}% OFF</span>
                    </div>
                    <div class="product-card-buttons">
                        <a class="details-btn" href="${escapeHtml(productDetailsUrl)}">
                            View Details
                        </a>
                        <a class="cart-btn" href="${escapeHtml(productCartUrl)}">
                            🛒 Add To Cart
                        </a>
                    </div>
                </div>
            </div>
        `;
    });

    html += "</div>";
    productsContainer.innerHTML = html;
}

/**
 * @param {number} pageNumber
 * @param {number} totalPages
 */
function displayPagination(pageNumber, totalPages) {
    if (totalPages <= 1) {
        paginationContainer.innerHTML = "";
        return;
    }

    let html = `
        <button type="button" class="pagination-btn"
                data-page="${pageNumber - 1}" ${pageNumber === 1 ? "disabled" : ""}>
            Previous
        </button>
    `;

    for (let page = 1; page <= totalPages; page++) {
        html += `
            <button type="button"
                    class="pagination-btn ${page === pageNumber ? "active" : ""}"
                    data-page="${page}">
                ${page}
            </button>
        `;
    }

    html += `
        <button type="button" class="pagination-btn"
                data-page="${pageNumber + 1}" ${pageNumber === totalPages ? "disabled" : ""}>
            Next
        </button>
    `;
    paginationContainer.innerHTML = html;
}

filterButton.addEventListener("click", () => {
    void loadProducts(1);
});

clearButton.addEventListener("click", () => {
    searchTermInput.value = "";
    shoeTypeInput.value = "";
    genderInput.value = "";
    minPriceInput.value = "";
    maxPriceInput.value = "";
    pageSizeInput.value = "8";
    void loadProducts(1);
});

paginationContainer.addEventListener("click", (event) => {
    if (!(event.target instanceof Element)) {
        return;
    }

    const button = event.target.closest("button[data-page]");
    if (!(button instanceof HTMLButtonElement) || button.disabled) {
        return;
    }

    const page = Number(button.dataset.page);
    if (Number.isInteger(page) && page > 0) {
        void loadProducts(page);
    }
});

void loadProducts(1);
