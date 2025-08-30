// Xử lý sự kiện khi click nút "Thêm vào giỏ"
document.addEventListener('DOMContentLoaded', function () {
    const addToCartButtons = document.querySelectorAll('.add-to-cart');

    addToCartButtons.forEach(button => {
        button.addEventListener('click', function () {
            const productId = this.getAttribute('data-product-id');
            const productCard = this.closest('.card');
            const productName = productCard.querySelector('.card-title').textContent;

            // Gọi API để thêm sản phẩm vào giỏ hàng
            addToCart(productId, productName);
        });
    });
});

async function addToCart(productId, productName) {
    try {
        // Gọi API backend để thêm vào giỏ hàng
        const response = await fetch('/Cart/Add', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ productId: parseInt(productId), quantity: 1 })
        });

        if (response.ok) {
            alert(`Đã thêm "${productName}" vào giỏ hàng!`);
            updateCartCount();
        } else {
            alert('Có lỗi xảy ra khi thêm vào giỏ hàng!');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Có lỗi xảy ra khi thêm vào giỏ hàng!');
    }
}

function updateCartCount() {
