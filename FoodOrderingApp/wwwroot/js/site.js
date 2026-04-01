/* ═══════════════════════════════════════════════════════════
   TastyBites — Site JavaScript
   Cart AJAX • Fly-to-Cart Animation • UI Interactions
   ═══════════════════════════════════════════════════════════ */

// ── Initialize on page load ────────────────────────────────
document.addEventListener('DOMContentLoaded', function () {
    initNavbar();
    initUserMenu();
    loadCartCount();
    initCartButtons();
});

// ═══════ INIT CART BUTTONS ════════════════════════════════
function initCartButtons() {
    const qtyBtns = document.querySelectorAll('.qty-btn');
    qtyBtns.forEach(btn => {
        btn.addEventListener('click', function() {
            const id = this.getAttribute('data-id');
            const qty = this.getAttribute('data-qty');
            if (id && qty) {
                updateCartQuantity(id, parseInt(qty));
            }
        });
    });

    const removeBtns = document.querySelectorAll('.btn-remove');
    removeBtns.forEach(btn => {
        btn.addEventListener('click', function() {
            const id = this.getAttribute('data-id');
            if (id) {
                removeFromCart(id);
            }
        });
    });
}

// ═══════ NAVBAR ════════════════════════════════════════════
function initNavbar() {
    const toggle = document.getElementById('navToggle');
    const links = document.getElementById('navLinks');
    if (toggle && links) {
        toggle.addEventListener('click', function () {
            links.classList.toggle('show');
        });
    }

    // Sticky navbar shadow on scroll
    const navbar = document.getElementById('mainNavbar');
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 10) {
                navbar.style.boxShadow = '0 4px 30px rgba(255,94,0,0.4)';
            } else {
                navbar.style.boxShadow = '0 4px 20px rgba(255,94,0,0.3)';
            }
        });
    }
}

// ═══════ USER DROPDOWN ═════════════════════════════════════
function initUserMenu() {
    const btn = document.getElementById('userMenuBtn');
    const dropdown = document.getElementById('userDropdown');
    if (btn && dropdown) {
        btn.addEventListener('click', function (e) {
            e.stopPropagation();
            dropdown.classList.toggle('show');
        });
        document.addEventListener('click', function () {
            dropdown.classList.remove('show');
        });
    }
}

// ═══════ CART OPERATIONS ═══════════════════════════════════
function loadCartCount() {
    fetch('/Cart/GetCount')
        .then(r => r.json())
        .then(data => {
            updateBadge(data.cartCount);
        })
        .catch(() => { /* not logged in */ });
}

function addToCart(foodItemId, btn) {
    fetch('/Cart/Add', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: 'foodItemId=' + foodItemId + '&quantity=1'
    })
    .then(r => {
        if (r.status === 401 || r.redirected) {
            window.location.href = '/Account/Login';
            return null;
        }
        return r.json();
    })
    .then(data => {
        if (!data) return;
        if (data.success) {
            updateBadge(data.cartCount);
            flyToCart(btn);
            showToast('Added to cart!');

            // Button feedback
            var text = btn.querySelector('.btn-text');
            if (text) {
                btn.classList.add('added');
                text.textContent = '✓ Added';
                setTimeout(() => {
                    btn.classList.remove('added');
                    text.textContent = 'Add to Cart';
                }, 1500);
            }
        }
    })
    .catch(() => {
        window.location.href = '/Account/Login';
    });
}

function removeFromCart(foodItemId) {
    fetch('/Cart/Remove', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: 'foodItemId=' + foodItemId
    })
    .then(r => r.json())
    .then(data => {
        if (data.success) {
            updateBadge(data.cartCount);
            var item = document.getElementById('cartItem-' + foodItemId);
            if (item) {
                item.style.opacity = '0';
                item.style.transform = 'translateX(-30px)';
                setTimeout(() => {
                    item.remove();
                    updateCartTotals(data.cartTotal);
                    checkEmptyCart();
                }, 300);
            }
        }
    });
}

function updateCartQuantity(foodItemId, quantity) {
    if (quantity <= 0) {
        removeFromCart(foodItemId);
        return;
    }
    fetch('/Cart/UpdateQuantity', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: 'foodItemId=' + foodItemId + '&quantity=' + quantity
    })
    .then(r => r.json())
    .then(data => {
        if (data.success) {
            updateBadge(data.cartCount);
            updateCartTotals(data.cartTotal);
            // Reload page to refresh quantities
            location.reload();
        }
    });
}

function updateBadge(count) {
    var badge = document.getElementById('cartBadge');
    if (badge) {
        badge.textContent = count;
        badge.classList.remove('pulse');
        void badge.offsetWidth; // force reflow
        badge.classList.add('pulse');
    }
}

function updateCartTotals(total) {
    var subtotal = document.getElementById('cartSubtotal');
    var cartTotal = document.getElementById('cartTotal');
    if (subtotal) subtotal.textContent = '$' + parseFloat(total).toFixed(2);
    if (cartTotal) cartTotal.textContent = '$' + parseFloat(total).toFixed(2);
}

function checkEmptyCart() {
    var list = document.getElementById('cartItemsList');
    if (list && list.children.length === 0) {
        location.reload();
    }
}

// ═══════ FLY TO CART ANIMATION ═════════════════════════════
function flyToCart(btn) {
    var cart = document.getElementById('cartLink');
    if (!cart || !btn) return;

    var btnRect = btn.getBoundingClientRect();
    var cartRect = cart.getBoundingClientRect();

    var flyer = document.createElement('div');
    flyer.className = 'fly-to-cart';
    flyer.textContent = '🛒';
    flyer.style.left = btnRect.left + 'px';
    flyer.style.top = btnRect.top + 'px';
    document.body.appendChild(flyer);

    // Trigger animation
    requestAnimationFrame(() => {
        flyer.style.left = cartRect.left + 'px';
        flyer.style.top = cartRect.top + 'px';
        flyer.style.transform = 'scale(0.2)';
        flyer.style.opacity = '0.3';
    });

    setTimeout(() => flyer.remove(), 900);
}

// ═══════ TOAST NOTIFICATION ════════════════════════════════
function showToast(message) {
    // Remove any existing toast
    var existing = document.querySelector('.toast');
    if (existing) existing.remove();

    var toast = document.createElement('div');
    toast.className = 'toast success';
    toast.textContent = '✓ ' + message;
    document.body.appendChild(toast);

    requestAnimationFrame(() => toast.classList.add('show'));
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 2500);
}

// ═══════ ADMIN: UPDATE ORDER STATUS ════════════════════════
function updateOrderStatus(orderId, status) {
    fetch('/Admin/UpdateOrderStatus', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: 'orderId=' + orderId + '&status=' + status
    })
    .then(r => r.json())
    .then(data => {
        if (data.success) {
            var badge = document.getElementById('statusBadge-' + orderId);
            if (badge) {
                badge.textContent = status;
                badge.className = 'status-badge ' +
                    (status === 'Delivered' ? 'status-delivered' :
                     status === 'Preparing' ? 'status-preparing' : 'status-pending');
            }
            showToast('Order status updated!');
        }
    });
}

// ═══════ IMAGE UPLOAD PREVIEW ══════════════════════════════
function previewImage(input) {
    var preview = document.getElementById('imagePreview');
    if (!preview) return;

    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            preview.innerHTML = '<img src="' + e.target.result + '" alt="Preview" />';
            preview.style.display = 'block';
        };
        reader.readAsDataURL(input.files[0]);
    }
}
