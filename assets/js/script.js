/* cart */
document.addEventListener('DOMContentLoaded', function () {
  const cartIcon = document.querySelector('.cart-wrapper');
  const cartDropdown = cartIcon.querySelector('.group-hover\\:block');

  cartIcon.addEventListener('mouseenter', function () {
      clearTimeout(cartIcon.__timer);
      cartDropdown.classList.remove('hidden');
  });

  cartIcon.addEventListener('mouseleave', function () {
      cartIcon.__timer = setTimeout(() => {
          cartDropdown.classList.add('hidden');
      }, 1300);
  });

  cartDropdown.addEventListener('mouseenter', function () {
      clearTimeout(cartIcon.__timer);
  });

  cartDropdown.addEventListener('mouseleave', function () {
      cartIcon.__timer = setTimeout(() => {
          cartDropdown.classList.add('hidden');
      }, 1300);
  });
});

/* mobile menu */
document.addEventListener("DOMContentLoaded", function () {
  const hamburgerBtn = document.getElementById('hamburger');
  const mobileMenu = document.querySelector('.mobile-menu');

  hamburgerBtn.addEventListener('click', function () {
    mobileMenu.classList.toggle('hidden');
  });
});

/* swiper slider */
if (typeof Swiper !== 'undefined') {
  var swiper = new Swiper('.swiper', {
    slidesPerView: 2,
    loop: true,
    autoplay: {
        delay: 3000,
    },
    navigation: {
      nextEl: '.swiper-button-next',
      prevEl: '.swiper-button-prev',
    },
    breakpoints: {
        1024: {
            slidesPerView: 6,
        },
    },
  });

  var swiper = new Swiper('.main-slider', {
    slidesPerView: 1,
    loop: true,
    autoplay: {
      delay: 5000,
  },
    navigation: {
      nextEl: '.swiper-button-next',
      prevEl: '.swiper-button-prev',
    },
  });
}

/* search icon show/hide */
document.getElementById('search-icon').addEventListener('click', function() {
  var searchField = document.getElementById('search-field');
  if (searchField.classList.contains('hidden')) {
      searchField.classList.remove('hidden');
      searchField.classList.add('search-slide-down');
  } else {
      searchField.classList.add('hidden');
      searchField.classList.remove('search-slide-down');
  }
});

function toggleDropdown(id, show) {
  const dropdown = document.getElementById(id);
  if (show) {
      dropdown.classList.remove('hidden');
  } else {
      dropdown.classList.add('hidden');
  }
}

function changeImage(element) {
  var mainImage = document.getElementById('main-image');
  mainImage.src = element.getAttribute('data-full');
}

/* single page product count */
document.addEventListener('DOMContentLoaded', function () {
    const decreaseButton = document.getElementById('decrease');
    const increaseButton = document.getElementById('increase');
    const quantityInput = document.getElementById('quantity');
  
    if (decreaseButton && increaseButton && quantityInput) {
        decreaseButton.addEventListener('click', function () {
            let quantity = parseInt(quantityInput.value);
            if (quantity > 1) {
                quantity -= 1;
                quantityInput.value = quantity;
            }
            updateButtons();
        });
  
        increaseButton.addEventListener('click', function () {
            let quantity = parseInt(quantityInput.value);
            quantity += 1;
            quantityInput.value = quantity;
            updateButtons();
        });
  
        function updateButtons() {
            if (parseInt(quantityInput.value) === 1) {
                decreaseButton.setAttribute('disabled', true);
            } else {
                decreaseButton.removeAttribute('disabled');
            }
        }
    }
  });

/* single product tabs */
document.addEventListener('DOMContentLoaded', function () {
    const tabs = document.querySelectorAll('.tab');
    const contents = document.querySelectorAll('.tab-content');

    if (tabs.length > 0 && contents.length > 0) {
        tabs.forEach(tab => {
            tab.addEventListener('click', function () {
                tabs.forEach(t => {
                    t.classList.remove('active');
                    t.setAttribute('aria-selected', 'false');
                });
                contents.forEach(c => c.classList.add('hidden'));

                this.classList.add('active');
                this.setAttribute('aria-selected', 'true');
                document.querySelector(`#${this.id.replace('-tab', '-content')}`).classList.remove('hidden');
            });
        });

        tabs[0].click();
    }
});


/* shop page filter show/hide */
document.addEventListener('DOMContentLoaded', function() {
    const toggleButton = document.getElementById('products-toggle-filters');
    const filters = document.getElementById('filters');

    if (toggleButton && filters) {
        toggleButton.addEventListener('click', function() {
            if (filters.classList.contains('hidden')) {
                filters.classList.remove('hidden');
                this.textContent = 'Hide Filters';
            } else {
                filters.classList.add('hidden');
                this.textContent = 'Show Filters';
            }
        });
    }
});

/* shop page filter*/
document.addEventListener('DOMContentLoaded', function () {
    const selectElement = document.querySelector('select');
    const arrowDown = document.getElementById('arrow-down');
    const arrowUp = document.getElementById('arrow-up');

    if (selectElement && arrowDown && arrowUp) {
        selectElement.addEventListener('click', function () {
            arrowDown.classList.toggle('hidden');
            arrowUp.classList.toggle('hidden');
        });
    }
});

/* =========================================================
   TLEE JEWELRY - CORE UTILITIES & GLOBAL CART STATE
   ========================================================= */
const isLocalDevServer = ['5500', '3000', '8000', '8080'].includes(window.location.port)
    && ['localhost', '127.0.0.1'].includes(window.location.hostname);
const API_BASE_URL = (window.location.protocol === 'file:' || isLocalDevServer)
    ? 'http://localhost:5221/api'
    : `${window.location.origin}/api`;

// Toast notification helper
function showToast(message, type = 'info') {
    let toastContainer = document.getElementById('tlee-toast-container');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.id = 'tlee-toast-container';
        toastContainer.style.position = 'fixed';
        toastContainer.style.top = '24px';
        toastContainer.style.right = '24px';
        toastContainer.style.zIndex = '999999';
        toastContainer.style.display = 'flex';
        toastContainer.style.flexDirection = 'column';
        toastContainer.style.gap = '12px';
        toastContainer.style.maxWidth = '380px';
        toastContainer.style.pointerEvents = 'none';
        document.body.appendChild(toastContainer);
    }

    const toast = document.createElement('div');
    toast.style.pointerEvents = 'auto';
    toast.style.padding = '14px 20px';
    toast.style.borderRadius = '8px';
    toast.style.fontSize = '14px';
    toast.style.fontWeight = '500';
    toast.style.boxShadow = '0 10px 25px rgba(0,0,0,0.15)';
    toast.style.color = '#fff';
    toast.style.fontFamily = "'Be Vietnam Pro', sans-serif";
    toast.style.transition = 'all 0.3s ease';
    toast.style.transform = 'translateY(-10px)';
    toast.style.opacity = '0';

    if (type === 'success') {
        toast.style.backgroundColor = '#244B3B'; // Brand Green
        toast.style.borderLeft = '4px solid #A38048'; // Gold accent
    } else if (type === 'error') {
        toast.style.backgroundColor = '#c53030'; // Red
        toast.style.borderLeft = '4px solid #742a2a';
    } else {
        toast.style.backgroundColor = '#2b6cb0'; // Blue
    }

    toast.textContent = message;
    toastContainer.appendChild(toast);

    requestAnimationFrame(() => {
        toast.style.transform = 'translateY(0)';
        toast.style.opacity = '1';
    });

    setTimeout(() => {
        toast.style.transform = 'translateY(-10px)';
        toast.style.opacity = '0';
        setTimeout(() => {
            if (toast.parentNode) toast.parentNode.removeChild(toast);
        }, 300);
    }, 3500);
}

// Format VND currency
function formatMoney(amount) {
    return new Intl.NumberFormat('vi-VN').format(Math.round(amount)) + '₫';
}

// Default cart items (matching mockup designs)
const DEFAULT_CART_ITEMS = [
    {
        id: 1,
        name: "Nhẫn trang sức thanh lịch",
        category: "TLEE JEWELRY",
        price: 1290000,
        image: "assets/images/Nhẫn trang sức thanh lịch cart.png",
        quantity: 1
    },
    {
        id: 2,
        name: "Dây chuyền vàng Elegance",
        category: "TLEE JEWELRY",
        price: 1850000,
        image: "assets/images/Dây chuyền vàng Elegance trang 404.png",
        quantity: 1
    }
];

function getCart() {
    try {
        const stored = localStorage.getItem('tlee_cart');
        if (stored === null) {
            localStorage.setItem('tlee_cart', JSON.stringify(DEFAULT_CART_ITEMS));
            return [...DEFAULT_CART_ITEMS];
        }
        return JSON.parse(stored) || [];
    } catch (e) {
        return [...DEFAULT_CART_ITEMS];
    }
}

function saveCart(cart) {
    try {
        localStorage.setItem('tlee_cart', JSON.stringify(cart));
        updateCartBadge();
    } catch (e) {
        console.error('Lỗi khi lưu giỏ hàng:', e);
    }
}

// Update header cart badge across all pages
function updateCartBadge() {
    const cart = getCart();
    const totalCount = cart.reduce((sum, item) => sum + (parseInt(item.quantity, 10) || 1), 0);

    const cartLinks = document.querySelectorAll('a.tlee-icon[href="cart.html"], a.tlee-icon[href="/cart"], .cart-wrapper a');
    cartLinks.forEach(link => {
        let badge = link.querySelector('.tlee-cart-badge');
        if (!badge) {
            badge = document.createElement('span');
            badge.className = 'tlee-cart-badge';
            badge.style.position = 'absolute';
            badge.style.top = '-6px';
            badge.style.right = '-8px';
            badge.style.background = '#A58E69';
            badge.style.color = '#FFFFFF';
            badge.style.fontSize = '10px';
            badge.style.fontWeight = 'bold';
            badge.style.minWidth = '18px';
            badge.style.height = '18px';
            badge.style.borderRadius = '9px';
            badge.style.display = 'flex';
            badge.style.alignItems = 'center';
            badge.style.justifyContent = 'center';
            badge.style.padding = '0 3px';
            badge.style.border = '2px solid #FFFFFF';
            badge.style.boxSizing = 'border-box';
            badge.style.zIndex = '5';
            if (window.getComputedStyle(link).position === 'static') {
                link.style.position = 'relative';
            }
            link.appendChild(badge);
        }
        badge.textContent = totalCount;
        badge.style.display = totalCount > 0 ? 'flex' : 'none';
    });
}

document.addEventListener('DOMContentLoaded', function () {
    updateCartBadge();
});

/* =========================================================
   SINGLE PRODUCT PAGE - THÊM VÀO GIỎ HÀNG
   ========================================================= */
document.addEventListener('DOMContentLoaded', function () {
    const addCartBtn = document.querySelector('.tlee-add-cart');
    if (addCartBtn) {
        addCartBtn.addEventListener('click', function () {
            const titleEl = document.querySelector('.tlee-product-title');
            const title = titleEl ? titleEl.textContent.trim() : 'Nhẫn Vàng Đính Đá Aurora';

            const priceEl = document.querySelector('.tlee-product-price');
            const priceText = priceEl ? priceEl.textContent : '1290000';
            const price = parseInt(priceText.replace(/[^\d]/g, ''), 10) || 1290000;

            const imgEl = document.querySelector('.tlee-product-image img');
            const image = imgEl ? imgEl.getAttribute('src') : 'assets/images/Nhẫn vàng đính đá Aurora trang check out.png';

            const qtyInput = document.getElementById('tlee-quantity') || document.getElementById('quantity');
            const quantity = qtyInput ? (parseInt(qtyInput.value, 10) || 1) : 1;

            const cart = getCart();
            const existing = cart.find(item => item.name === title);
            if (existing) {
                existing.quantity += quantity;
            } else {
                cart.push({
                    id: Date.now(),
                    name: title,
                    category: 'TLEE JEWELRY',
                    price: price,
                    image: image,
                    quantity: quantity
                });
            }

            saveCart(cart);
            showToast(`Đã thêm ${quantity} x "${title}" vào giỏ hàng!`, 'success');
        });
    }
});

/* =========================================================
   CART PAGE - GIỎ HÀNG (TÍNH TOÁN, CẬP NHẬT, XÓA, MÃ GIẢM GIÁ)
   ========================================================= */
document.addEventListener('DOMContentLoaded', function () {
    const cartTableBody = document.getElementById('cart-items');
    if (!cartTableBody) return;

    let cart = getCart();

    function renderCart() {
        cart = getCart();
        cartTableBody.innerHTML = '';

        if (cart.length === 0) {
            cartTableBody.innerHTML = `
                <tr>
                    <td colspan="4" style="text-align:center;padding:50px 20px;color:#777;">
                        <p style="font-size:16px;margin-bottom:14px;">Giỏ hàng của bạn đang trống.</p>
                        <a href="shop.html" style="display:inline-block;padding:10px 24px;background:#244B3B;color:#FFFFFF;border-radius:25px;text-decoration:none;font-weight:600;font-size:13px;">Khám phá sản phẩm ngay</a>
                    </td>
                </tr>
            `;
            updateCartSummary();
            return;
        }

        cart.forEach((item, index) => {
            const tr = document.createElement('tr');
            tr.className = 'tlee-cart-row';
            tr.dataset.index = index;
            tr.innerHTML = `
                <td class="product-column">
                    <div class="tlee-product-info">
                        <img src="${item.image}" alt="${item.name}">
                        <div>
                            <p class="tlee-product-name">${item.name}</p>
                            <span class="tlee-product-category">${item.category || 'TLEE JEWELRY'}</span>
                        </div>
                    </div>
                </td>
                <td class="tlee-product-price">${formatMoney(item.price)}</td>
                <td>
                    <div class="tlee-quantity-control">
                        <button type="button" class="cart-decrement" aria-label="Giảm số lượng">−</button>
                        <p class="quantity">${item.quantity}</p>
                        <button type="button" class="cart-increment" aria-label="Tăng số lượng">+</button>
                    </div>
                </td>
                <td class="tlee-product-total">${formatMoney(item.price * item.quantity)}</td>
            `;
            cartTableBody.appendChild(tr);
        });

        attachRowEvents();
        updateCartSummary();
    }

    function attachRowEvents() {
        cartTableBody.querySelectorAll('.tlee-cart-row').forEach(row => {
            const index = parseInt(row.dataset.index, 10);
            const decBtn = row.querySelector('.cart-decrement');
            const incBtn = row.querySelector('.cart-increment');

            if (incBtn) {
                incBtn.onclick = function () {
                    cart[index].quantity = (parseInt(cart[index].quantity, 10) || 1) + 1;
                    saveCart(cart);
                    renderCart();
                };
            }

            if (decBtn) {
                decBtn.onclick = function () {
                    if (cart[index].quantity > 1) {
                        cart[index].quantity -= 1;
                        saveCart(cart);
                        renderCart();
                    } else {
                        const removedName = cart[index].name;
                        cart.splice(index, 1);
                        saveCart(cart);
                        renderCart();
                        showToast(`Đã xóa "${removedName}" khỏi giỏ hàng.`, 'info');
                    }
                };
            }
        });
    }

    function updateCartSummary() {
        const totalItems = cart.reduce((sum, item) => sum + (parseInt(item.quantity, 10) || 1), 0);
        const subtotal = cart.reduce((sum, item) => sum + item.price * (parseInt(item.quantity, 10) || 1), 0);

        // Header item count
        const countHeading = document.querySelector('.tlee-cart-card-heading span');
        if (countHeading) {
            countHeading.textContent = `${totalItems} sản phẩm`;
        }

        // Coupon discount
        const appliedCoupon = localStorage.getItem('tlee_coupon');
        let discount = 0;
        let shippingFee = subtotal >= 2000000 || subtotal === 0 ? 0 : 30000;

        if (appliedCoupon === 'TLEE10' || appliedCoupon === 'GIAM10') {
            discount = Math.round(subtotal * 0.1);
        } else if (appliedCoupon === 'FREESHIP') {
            shippingFee = 0;
        } else if (appliedCoupon === 'WELCOME') {
            discount = 50000;
        }

        const grandTotal = Math.max(0, subtotal + shippingFee - discount);

        // Subtotal (Tạm tính)
        const summaryLines = document.querySelectorAll('.tlee-summary-line');
        if (summaryLines.length >= 1) {
            const subtotalVal = summaryLines[0].querySelector('p:last-child');
            if (subtotalVal) subtotalVal.textContent = formatMoney(subtotal);
        }

        // Shipping fee (Phí vận chuyển)
        const shippingLine = document.querySelector('.tlee-shipping-line');
        if (shippingLine) {
            const shipVal = shippingLine.querySelector('p:last-child');
            if (shipVal) shipVal.textContent = shippingFee === 0 ? 'Miễn phí' : formatMoney(shippingFee);
        }

        // Grand Total (Tổng thanh toán)
        const totalEl = document.querySelector('.tlee-summary-total p:last-child');
        if (totalEl) {
            totalEl.textContent = formatMoney(grandTotal);
        }
    }

    // Coupon Apply
    const couponInput = document.querySelector('.tlee-coupon input');
    const couponBtn = document.querySelector('.tlee-coupon button');
    if (couponBtn && couponInput) {
        couponBtn.addEventListener('click', function () {
            const code = couponInput.value.trim().toUpperCase();
            if (!code) {
                showToast('Vui lòng nhập mã giảm giá!', 'error');
                return;
            }

            if (code === 'TLEE10' || code === 'GIAM10') {
                localStorage.setItem('tlee_coupon', code);
                showToast('Áp dụng mã TLEE10 thành công: Giảm 10% tổng đơn hàng!', 'success');
                updateCartSummary();
            } else if (code === 'FREESHIP') {
                localStorage.setItem('tlee_coupon', code);
                showToast('Áp dụng mã FREESHIP thành công: Miễn phí vận chuyển!', 'success');
                updateCartSummary();
            } else if (code === 'WELCOME') {
                localStorage.setItem('tlee_coupon', code);
                showToast('Áp dụng mã WELCOME thành công: Giảm 50.000₫!', 'success');
                updateCartSummary();
            } else {
                showToast('Mã giảm giá không hợp lệ hoặc đã hết hạn!', 'error');
            }
        });
    }

    // Clear Cart (Xóa giỏ hàng)
    const clearCartBtn = document.querySelector('.tlee-outline-button');
    if (clearCartBtn) {
        clearCartBtn.addEventListener('click', function () {
            if (cart.length === 0) {
                showToast('Giỏ hàng hiện đang trống.', 'info');
                return;
            }
            saveCart([]);
            localStorage.removeItem('tlee_coupon');
            renderCart();
            showToast('Đã xóa toàn bộ sản phẩm trong giỏ hàng!', 'info');
        });
    }

    // Update Cart (Cập nhật giỏ hàng)
    const updateCartBtn = document.querySelector('.tlee-primary-button');
    if (updateCartBtn) {
        updateCartBtn.addEventListener('click', function () {
            saveCart(cart);
            renderCart();
            showToast('Giỏ hàng đã được cập nhật thành công!', 'success');
        });
    }

    // Checkout link safety
    const checkoutBtn = document.querySelector('.tlee-checkout-button');
    if (checkoutBtn) {
        checkoutBtn.addEventListener('click', function (e) {
            if (cart.length === 0) {
                e.preventDefault();
                showToast('Giỏ hàng của bạn đang trống! Vui lòng chọn sản phẩm trước khi thanh toán.', 'error');
            }
        });
    }

    // Initial render
    renderCart();
});

/* =========================================================
   CHECKOUT PAGE - THANH TOÁN & ĐẶT HÀNG
   ========================================================= */
document.addEventListener('DOMContentLoaded', function () {
    const checkoutPage = document.getElementById('checkout-page');
    const checkoutForm = document.getElementById('checkout-form');
    if (!checkoutPage && !checkoutForm) return;

    const cart = getCart();

    // 1. Render Order Summary from Cart
    function renderCheckoutSummary() {
        const orderSummaryCard = document.querySelector('.checkout-card.order-summary');
        if (!orderSummaryCard) return;

        // Update product count
        const productCountEl = orderSummaryCard.querySelector('.order-heading .product-count');
        const totalItems = cart.reduce((sum, item) => sum + (parseInt(item.quantity, 10) || 1), 0);
        if (productCountEl) {
            productCountEl.textContent = `${String(totalItems).padStart(2, '0')} sản phẩm`;
        }

        // Remove existing static order-product elements
        const existingProducts = orderSummaryCard.querySelectorAll('.order-product');
        existingProducts.forEach(el => el.remove());

        const voucherForm = orderSummaryCard.querySelector('.voucher-form');

        if (cart.length === 0) {
            const emptyEl = document.createElement('div');
            emptyEl.className = 'order-product';
            emptyEl.style.padding = '20px 0';
            emptyEl.style.textAlign = 'center';
            emptyEl.style.color = '#777';
            emptyEl.innerHTML = `<p>Giỏ hàng trống. <a href="shop.html" style="color:#244B3B;font-weight:600;text-decoration:underline;">Chọn sản phẩm ngay</a></p>`;
            if (voucherForm) {
                orderSummaryCard.insertBefore(emptyEl, voucherForm);
            }
        } else {
            cart.forEach(item => {
                const productEl = document.createElement('div');
                productEl.className = 'order-product';
                productEl.innerHTML = `
                    <div class="product-image">
                        <img src="${item.image}" alt="${item.name}">
                    </div>
                    <div class="product-information">
                        <p class="product-name">${item.name}</p>
                        <p class="product-quantity">Số lượng: ${item.quantity}</p>
                        <p class="product-price">${formatMoney(item.price * item.quantity)}</p>
                    </div>
                `;
                if (voucherForm) {
                    orderSummaryCard.insertBefore(productEl, voucherForm);
                }
            });
        }

        updateCheckoutTotals();
    }

    function updateCheckoutTotals() {
        const subtotal = cart.reduce((sum, item) => sum + item.price * (parseInt(item.quantity, 10) || 1), 0);
        let shippingFee = subtotal >= 2000000 || subtotal === 0 ? 0 : 30000;
        let discount = 0;

        const coupon = localStorage.getItem('tlee_coupon');
        if (coupon === 'TLEE10' || coupon === 'GIAM10') {
            discount = Math.round(subtotal * 0.1);
        } else if (coupon === 'FREESHIP') {
            shippingFee = 0;
        } else if (coupon === 'WELCOME') {
            discount = 50000;
        }

        const grandTotal = Math.max(0, subtotal + shippingFee - discount);

        // Update labels
        const priceDetails = document.querySelector('.price-details');
        if (priceDetails) {
            const rows = priceDetails.querySelectorAll('.price-row');
            if (rows.length >= 1) {
                const subtotalVal = rows[0].querySelector('.price-value');
                if (subtotalVal) subtotalVal.textContent = formatMoney(subtotal);
            }
            if (rows.length >= 2) {
                const shipVal = rows[1].querySelector('.price-value');
                if (shipVal) shipVal.textContent = shippingFee === 0 ? 'Miễn phí' : formatMoney(shippingFee);
            }
        }

        // Total Row
        const totalValueEl = document.querySelector('.total-row .total-value');
        if (totalValueEl) {
            totalValueEl.textContent = formatMoney(grandTotal);
        }
    }

    // 2. Voucher handling in Checkout
    const voucherInput = document.querySelector('.voucher-input');
    const voucherBtn = document.querySelector('.voucher-button');
    if (voucherBtn && voucherInput) {
        voucherBtn.addEventListener('click', function () {
            const code = voucherInput.value.trim().toUpperCase();
            if (!code) {
                showToast('Vui lòng nhập mã giảm giá!', 'error');
                return;
            }

            if (code === 'TLEE10' || code === 'GIAM10' || code === 'FREESHIP' || code === 'WELCOME') {
                localStorage.setItem('tlee_coupon', code);
                showToast(`Áp dụng mã ${code} thành công!`, 'success');
                updateCheckoutTotals();
            } else {
                showToast('Mã giảm giá không hợp lệ hoặc đã hết hạn!', 'error');
            }
        });
    }

    // 3. Pre-fill customer info if logged in
    try {
        const storedUser = localStorage.getItem('tlee_user');
        if (storedUser) {
            const user = JSON.parse(storedUser);
            const nameInput = document.getElementById('billing-name');
            const emailInput = document.getElementById('billing-email');

            if (nameInput && !nameInput.value) {
                const fullName = `${user.firstName || ''} ${user.lastName || ''}`.trim();
                if (fullName) nameInput.value = fullName;
            }
            if (emailInput && !emailInput.value) {
                if (user.email) emailInput.value = user.email;
            }
        }
    } catch (e) {}

    // 4. Payment Method Switch (Bank details preview)
    const paymentRadios = document.querySelectorAll('input[name="payment-method"]');
    paymentRadios.forEach(radio => {
        radio.addEventListener('change', function () {
            let bankInfo = document.getElementById('tlee-bank-info');
            if (this.value === 'bank') {
                if (!bankInfo) {
                    bankInfo = document.createElement('div');
                    bankInfo.id = 'tlee-bank-info';
                    bankInfo.style.marginTop = '12px';
                    bankInfo.style.padding = '14px 16px';
                    bankInfo.style.background = '#F9F7F2';
                    bankInfo.style.border = '1px dashed #A58E69';
                    bankInfo.style.borderRadius = '8px';
                    bankInfo.style.fontSize = '13px';
                    bankInfo.style.color = '#292D29';
                    bankInfo.style.lineHeight = '1.7';
                    bankInfo.innerHTML = `
                        <p style="font-weight:600;color:#244B3B;margin-bottom:6px;"><i class="fas fa-university"></i> THÔNG TIN CHUYỂN KHOẢN:</p>
                        <p><strong>Ngân hàng:</strong> Vietcombank (VCB)</p>
                        <p><strong>Số tài khoản:</strong> 1029384756</p>
                        <p><strong>Chủ tài khoản:</strong> CTY TNHH TLEE JEWELRY</p>
                        <p><strong>Nội dung:</strong> [Họ tên] - [SĐT đặt hàng]</p>
                    `;
                    const bankOption = document.querySelector('input[value="bank"]').closest('.payment-option');
                    if (bankOption) bankOption.appendChild(bankInfo);
                } else {
                    bankInfo.style.display = 'block';
                }
            } else {
                if (bankInfo) bankInfo.style.display = 'none';
            }
        });
    });

    // 5. Submit Order
    if (checkoutForm) {
        checkoutForm.addEventListener('submit', async function (e) {
            e.preventDefault();

            if (cart.length === 0) {
                showToast('Giỏ hàng của bạn đang trống! Vui lòng chọn sản phẩm trước khi đặt hàng.', 'error');
                return;
            }

            const fullName = document.getElementById('billing-name')?.value.trim();
            const email = document.getElementById('billing-email')?.value.trim();
            const phone = document.getElementById('billing-phone')?.value.trim();
            const address = document.getElementById('billing-address')?.value.trim();
            const city = document.getElementById('billing-city')?.value.trim();
            const district = document.getElementById('billing-state')?.value.trim();
            const ward = document.getElementById('billing-zip')?.value.trim();
            const notes = document.getElementById('shipping-note')?.value.trim() || '';

            if (!fullName || !email || !phone || !address || !city || !district || !ward) {
                showToast('Vui lòng điền đầy đủ tất cả các trường thông tin bắt buộc (*)', 'error');
                return;
            }

            // Payment method
            const selectedPayment = document.querySelector('input[name="payment-method"]:checked')?.value || 'cod';

            const subtotal = cart.reduce((sum, item) => sum + item.price * (parseInt(item.quantity, 10) || 1), 0);
            let shippingFee = subtotal >= 2000000 || subtotal === 0 ? 0 : 30000;
            let discount = 0;
            const coupon = localStorage.getItem('tlee_coupon');
            if (coupon === 'TLEE10' || coupon === 'GIAM10') discount = Math.round(subtotal * 0.1);
            else if (coupon === 'FREESHIP') shippingFee = 0;
            else if (coupon === 'WELCOME') discount = 50000;

            const submitBtn = checkoutForm.querySelector('.place-order-button');
            const originalText = submitBtn ? submitBtn.innerHTML : '';
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin" style="margin-right:8px;"></i> ĐANG XỬ LÝ ĐẶT HÀNG...';
            }

            const payload = {
                fullName: fullName,
                email: email,
                phone: phone,
                address: address,
                city: city,
                district: district,
                ward: ward,
                notes: notes,
                paymentMethod: selectedPayment,
                shippingFee: shippingFee,
                discountAmount: discount,
                couponCode: coupon || null,
                items: cart.map(item => ({
                    productId: item.id > 10000 ? null : item.id,
                    name: item.name,
                    price: item.price,
                    quantity: parseInt(item.quantity, 10) || 1,
                    image: item.image
                }))
            };

            try {
                const response = await fetch(`${API_BASE_URL}/orders`, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await response.json();

                if (response.ok && data.success) {
                    // Clear cart
                    saveCart([]);
                    localStorage.removeItem('tlee_coupon');

                    // Show success modal
                    showOrderSuccessModal(data.orderCode || 'TLEE000001', data.totalAmount || (subtotal + shippingFee - discount));
                } else {
                    showToast(data.message || 'Không thể tạo đơn hàng. Vui lòng kiểm tra lại thông tin.', 'error');
                }
            } catch (err) {
                console.error('Lỗi khi gửi đơn hàng:', err);
                showToast('Không thể kết nối đến máy chủ Backend. Vui lòng thử lại!', 'error');
            } finally {
                if (submitBtn) {
                    submitBtn.disabled = false;
                    submitBtn.innerHTML = originalText;
                }
            }
        });
    }

    function showOrderSuccessModal(orderCode, totalAmount) {
        const modal = document.createElement('div');
        modal.id = 'tlee-order-modal';
        modal.style.position = 'fixed';
        modal.style.top = '0';
        modal.style.left = '0';
        modal.style.right = '0';
        modal.style.bottom = '0';
        modal.style.background = 'rgba(0, 0, 0, 0.65)';
        modal.style.zIndex = '999999';
        modal.style.display = 'flex';
        modal.style.alignItems = 'center';
        modal.style.justifyContent = 'center';
        modal.style.padding = '20px';
        modal.style.backdropFilter = 'blur(4px)';

        modal.innerHTML = `
            <div style="background:#FFFFFF;border-radius:16px;max-width:520px;width:100%;padding:40px 30px;text-align:center;box-shadow:0 25px 60px rgba(0,0,0,0.3);font-family:'Be Vietnam Pro',sans-serif;">
                <div style="width:75px;height:75px;background:#EAF3EE;border-radius:50%;display:flex;align-items:center;justify-content:center;margin:0 auto 20px;color:#244B3B;font-size:36px;">
                    <i class="fas fa-check"></i>
                </div>
                <h2 style="font-family:'Playfair Display',serif;font-size:28px;color:#244B3B;margin-bottom:12px;font-weight:600;">ĐẶT HÀNG THÀNH CÔNG!</h2>
                <p style="color:#555;font-size:15px;margin-bottom:16px;">
                    Mã đơn hàng: <strong style="color:#244B3B;font-size:17px;letter-spacing:1px;">#${orderCode}</strong>
                </p>
                <div style="background:#F9F7F2;padding:15px;border-radius:8px;margin-bottom:20px;font-size:14px;color:#333;">
                    Tổng thanh toán: <strong style="color:#244B3B;font-size:16px;">${formatMoney(totalAmount)}</strong>
                </div>
                <p style="color:#777;font-size:13px;line-height:1.7;margin-bottom:30px;">
                    Cảm ơn quý khách đã tin tưởng và lựa chọn <strong>TLEE JEWELRY</strong>. Chúng tôi sẽ liên hệ qua số điện thoại để xác nhận đơn hàng trong thời gian sớm nhất.
                </p>
                <div style="display:flex;gap:14px;justify-content:center;">
                    <a href="index.html" style="padding:13px 26px;border:1px solid #244B3B;border-radius:30px;color:#244B3B;text-decoration:none;font-weight:600;font-size:13px;transition:all 0.3s ease;">Về trang chủ</a>
                    <a href="shop.html" style="padding:13px 26px;background:#244B3B;border:1px solid #244B3B;border-radius:30px;color:#FFFFFF;text-decoration:none;font-weight:600;font-size:13px;transition:all 0.3s ease;">Tiếp tục mua sắm</a>
                </div>
            </div>
        `;

        document.body.appendChild(modal);
    }

    renderCheckoutSummary();
});

/* =========================================================
   TLEE JEWELRY - AUTHENTICATION & FORM HANDLING (LOGIN / REGISTER)
   ========================================================= */
document.addEventListener('DOMContentLoaded', function () {
    // 1. REGISTER FORM HANDLING
    const registerEmail = document.getElementById('register-email');
    if (registerEmail) {
        const registerForm = registerEmail.closest('form');
        const registerPassword = document.getElementById('register-password');
        const registerConfirmPassword = document.getElementById('register-confirm-password');

        if (registerForm) {
            registerForm.addEventListener('submit', async function (e) {
                e.preventDefault();

                const email = registerEmail.value.trim();
                const password = registerPassword ? registerPassword.value : '';
                const confirmPassword = registerConfirmPassword ? registerConfirmPassword.value : '';

                if (!email) {
                    showToast('Vui lòng nhập địa chỉ email!', 'error');
                    registerEmail.focus();
                    return;
                }

                if (!password || password.length < 6) {
                    showToast('Mật khẩu phải có ít nhất 6 ký tự!', 'error');
                    if (registerPassword) registerPassword.focus();
                    return;
                }

                if (password !== confirmPassword) {
                    showToast('Mật khẩu xác nhận không khớp! Vui lòng kiểm tra lại.', 'error');
                    if (registerConfirmPassword) registerConfirmPassword.focus();
                    return;
                }

                const submitBtn = registerForm.querySelector('button[type="submit"]');
                const originalText = submitBtn ? submitBtn.textContent : '';
                if (submitBtn) {
                    submitBtn.disabled = true;
                    submitBtn.textContent = 'Đang xử lý đăng ký...';
                }

                try {
                    const response = await fetch(`${API_BASE_URL}/auth/register`, {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                        },
                        body: JSON.stringify({
                            email: email,
                            password: password,
                            confirmPassword: confirmPassword
                        })
                    });

                    const data = await response.json();

                    if (response.ok && data.success) {
                        showToast(data.message || 'Đăng ký thành công!', 'success');
                        registerForm.reset();
                        const loginEmail = document.getElementById('login-email');
                        if (loginEmail) {
                            loginEmail.value = email;
                            const loginPassword = document.getElementById('login-password');
                            if (loginPassword) loginPassword.focus();
                        }
                    } else {
                        showToast(data.message || 'Đăng ký không thành công. Vui lòng thử lại.', 'error');
                    }
                } catch (err) {
                    console.error('Lỗi kết nối API đăng ký:', err);
                    showToast('Không thể kết nối đến máy chủ Backend. Vui lòng thử lại sau!', 'error');
                } finally {
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        submitBtn.textContent = originalText;
                    }
                }
            });
        }
    }

    // 2. LOGIN FORM HANDLING
    const loginEmail = document.getElementById('login-email');
    if (loginEmail) {
        const loginForm = loginEmail.closest('form');
        const loginPassword = document.getElementById('login-password');
        const rememberMe = document.getElementById('remember-me');

        if (loginForm) {
            loginForm.addEventListener('submit', async function (e) {
                e.preventDefault();

                const email = loginEmail.value.trim();
                const password = loginPassword ? loginPassword.value : '';

                if (!email) {
                    showToast('Vui lòng nhập địa chỉ email!', 'error');
                    loginEmail.focus();
                    return;
                }

                if (!password) {
                    showToast('Vui lòng nhập mật khẩu!', 'error');
                    if (loginPassword) loginPassword.focus();
                    return;
                }

                const submitBtn = loginForm.querySelector('button[type="submit"]');
                const originalText = submitBtn ? submitBtn.textContent : '';
                if (submitBtn) {
                    submitBtn.disabled = true;
                    submitBtn.textContent = 'Đang đăng nhập...';
                }

                try {
                    const response = await fetch(`${API_BASE_URL}/auth/login`, {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                        },
                        body: JSON.stringify({
                            email: email,
                            password: password
                        })
                    });

                    const data = await response.json();

                    if (response.ok && data.success) {
                        showToast(data.message || 'Đăng nhập thành công!', 'success');
                        if (rememberMe && rememberMe.checked) {
                            localStorage.setItem('tlee_saved_email', email);
                        } else {
                            localStorage.removeItem('tlee_saved_email');
                        }
                        if (data.user) {
                            localStorage.setItem('tlee_user', JSON.stringify(data.user));
                        }
                        setTimeout(() => {
                            window.location.href = 'index.html';
                        }, 1500);
                    } else {
                        showToast(data.message || 'Email hoặc mật khẩu không chính xác!', 'error');
                    }
                } catch (err) {
                    console.error('Lỗi kết nối API đăng nhập:', err);
                    showToast('Không thể kết nối đến máy chủ Backend. Vui lòng thử lại sau!', 'error');
                } finally {
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        submitBtn.textContent = originalText;
                    }
                }
            });

            // Restore saved email if exists
            const savedEmail = localStorage.getItem('tlee_saved_email');
            if (savedEmail) {
                loginEmail.value = savedEmail;
                if (rememberMe) rememberMe.checked = true;
            }
        }
    }
});
/* =========================================================
   TLEE JEWELRY - SCROLL REVEAL, HEADER GLASS & BACK TO TOP
   ========================================================= */
document.addEventListener('DOMContentLoaded', function () {
    // Auto-attach scroll reveal to key sections & cards if not already tagged
    const autoTargets = document.querySelectorAll(
        'section:not(#tlee-about-section), .tlee-product-card, .tlee-category-card, .tlee-review-card'
    );
    autoTargets.forEach((el, idx) => {
        if (!el.classList.contains('tlee-reveal')) {
            el.classList.add('tlee-reveal');
            el.style.setProperty('--stagger', String(idx % 5));
        }
    });

    const revealItems = document.querySelectorAll('.tlee-reveal');
    if ('IntersectionObserver' in window) {
        const observer = new IntersectionObserver(
            (entries, obs) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('is-visible');
                        obs.unobserve(entry.target);
                    }
                });
            },
            { threshold: 0.1, rootMargin: '0px 0px -35px 0px' }
        );
        revealItems.forEach((item) => observer.observe(item));
    } else {
        revealItems.forEach((item) => item.classList.add('is-visible'));
    }

    // Sticky header glassmorphism on scroll
    const headerEl = document.querySelector('header');
    const backToTopBtn = document.createElement('button');
    backToTopBtn.type = 'button';
    backToTopBtn.className = 'tlee-back-to-top';
    backToTopBtn.setAttribute('aria-label', 'Lên đầu trang');
    backToTopBtn.title = 'Lên đầu trang';
    backToTopBtn.innerHTML = '<i class="fa-solid fa-arrow-up"></i>';
    document.body.appendChild(backToTopBtn);

    backToTopBtn.addEventListener('click', () => {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });

    const onScroll = () => {
        const y = window.scrollY || window.pageYOffset;
        if (headerEl) {
            headerEl.classList.toggle('tlee-header-scrolled', y > 30);
        }
        backToTopBtn.classList.toggle('show', y > 380);
    };

    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();
});
