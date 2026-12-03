// Minimal Cart & Lightbox
const Cart = {
    items: [],

    init() {
        try {
            const saved = localStorage.getItem('hw_simple_cart');
            if (saved) this.items = JSON.parse(saved);
        } catch (e) {
            this.items = [];
        }
        this.updateBadge();
        this.renderDrawer();
    },

    save() {
        localStorage.setItem('hw_simple_cart', JSON.stringify(this.items));
        this.updateBadge();
        this.renderDrawer();
    },

    add(car) {
        const found = this.items.find(i => i.id === car.id);
        if (found) {
            found.qty += 1;
        } else {
            this.items.push({
                id: car.id,
                name: car.name,
                price: parseFloat(car.price),
                image: car.image,
                qty: 1
            });
        }
        this.save();
        this.openDrawer();
    },

    remove(id) {
        this.items = this.items.filter(i => i.id !== id);
        this.save();
    },

    clear() {
        this.items = [];
        this.save();
    },

    total() {
        return this.items.reduce((sum, item) => sum + (item.price * item.qty), 0);
    },

    count() {
        return this.items.reduce((sum, item) => sum + item.qty, 0);
    },

    updateBadge() {
        const el = document.getElementById('cartCountBadge');
        if (el) el.textContent = this.count();
    },

    renderDrawer() {
        const container = document.getElementById('cartDrawerItems');
        const totalEl = document.getElementById('cartDrawerTotal');
        const checkoutBtn = document.getElementById('btnDrawerCheckout');
        if (!container) return;

        if (this.items.length === 0) {
            container.innerHTML = '<div style="padding:40px 16px;text-align:center;color:#737373;font-size:0.85rem;">Your cart is empty.</div>';
            if (totalEl) totalEl.textContent = '$0.00';
            if (checkoutBtn) checkoutBtn.style.opacity = '0.4';
            return;
        }

        if (checkoutBtn) checkoutBtn.style.opacity = '1';
        container.innerHTML = this.items.map(item => `
            <div class="cart-item">
                <img src="${item.image}" class="cart-thumb" alt="${item.name}" onerror="this.src='/favicon.ico';">
                <div style="flex:1;min-width:0;">
                    <div style="font-weight:600;font-size:0.85rem;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">${item.name}</div>
                    <div style="font-size:0.8rem;color:#737373;">$${item.price.toFixed(2)} × ${item.qty}</div>
                </div>
                <button type="button" onclick="Cart.remove(${item.id})" style="border:none;background:none;color:#a3a3a3;cursor:pointer;font-size:1.1rem;padding:4px;">×</button>
            </div>
        `).join('');

        if (totalEl) totalEl.textContent = `$${this.total().toFixed(2)}`;
    },

    openDrawer() {
        const drawer = document.getElementById('cartDrawer');
        if (drawer && typeof bootstrap !== 'undefined') {
            const bs = bootstrap.Offcanvas.getInstance(drawer) || new bootstrap.Offcanvas(drawer);
            bs.show();
        }
    },

    openCheckout() {
        if (this.items.length === 0) {
            alert('Your cart is empty.');
            return;
        }
        // Close drawer then open checkout modal
        const drawer = document.getElementById('cartDrawer');
        if (drawer && typeof bootstrap !== 'undefined') {
            const bsDrawer = bootstrap.Offcanvas.getInstance(drawer);
            if (bsDrawer) bsDrawer.hide();
        }
        setTimeout(() => {
            const modal = document.getElementById('checkoutModal');
            if (modal && typeof bootstrap !== 'undefined') {
                const bsModal = bootstrap.Modal.getInstance(modal) || new bootstrap.Modal(modal);
                bsModal.show();
            }
        }, 300);
    },

    checkout(e) {
        e.preventDefault();
        if (this.items.length === 0) return;
        const form = e.target;
        const btn = form.querySelector('button[type="submit"]');

        const order = {
            customerName: form.customerName.value,
            email: form.email.value,
            address: form.address.value,
            total: this.total(),
            items: this.items.map(i => ({
                carId: i.id,
                carName: i.name,
                unitPrice: i.price,
                quantity: i.qty
            }))
        };

        btn.disabled = true;
        btn.textContent = 'Processing...';

        fetch('/api/order', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(order)
        })
        .then(res => res.json())
        .then(data => {
            btn.disabled = false;
            btn.textContent = 'Complete Order';
            Cart.clear();

            const modal = document.getElementById('checkoutModal');
            if (modal) {
                const bsModal = bootstrap.Modal.getInstance(modal);
                if (bsModal) bsModal.hide();
            }

            alert(`✅ Order placed!\nOrder ID: ${data.orderId}`);
        })
        .catch(err => {
            btn.disabled = false;
            btn.textContent = 'Complete Order';
            alert('Something went wrong. Please try again.');
        });
    }
};

// Easy, Reliable Image Zoom Lightbox
function openImageModal(imgSrc, name) {
    const box = document.getElementById('simpleLightbox');
    const img = document.getElementById('lightboxImg');
    const title = document.getElementById('lightboxName');

    if (box && img) {
        img.src = imgSrc;
        img.classList.remove('zoomed');
        if (title) title.textContent = name;
        box.classList.add('active');
        document.body.style.overflow = 'hidden';
    }
}

function closeImageModal() {
    const box = document.getElementById('simpleLightbox');
    const img = document.getElementById('lightboxImg');
    if (box) {
        box.classList.remove('active');
        if (img) img.classList.remove('zoomed');
        document.body.style.overflow = '';
    }
}

function toggleLightboxZoom() {
    const img = document.getElementById('lightboxImg');
    if (img) {
        img.classList.toggle('zoomed');
    }
}

document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') closeImageModal();
});

document.addEventListener('DOMContentLoaded', () => {
    Cart.init();
});
