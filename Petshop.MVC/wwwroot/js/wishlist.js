const wishlistTableBody = document.getElementById("wishlistTB");


function addToWishlist(productId) {
    fetch('/wishlist/add/' + productId, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.ok) {
                //loadWishlist(); // Sepeti güncelle
            } else {
                // Hata durumunda yapılacak işlemler
                alert('Failed to add product to basket.');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('An error occurred while adding the product to the basket.');
        });
}
function removeFromWishlist(productId, element) {
    fetch('/wislist/remove/' + productId, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.ok) {
                loadWishlist(); // Sepeti güncelle
                element.closest('tr').remove(); // Ürünü DOM'dan kaldır
            } else {
                // Hata durumunda yapılacak işlemler
                alert('Failed to remove product from basket.');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('An error occurred while removing the product from the basket.');
        });
}