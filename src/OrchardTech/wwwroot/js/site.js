const toast = document.getElementById('store-toast');
let toastTimer;

function showToast(message, error = false) {
    clearTimeout(toastTimer);
    toast.classList.toggle('is-error', error);
    toast.textContent = message;
    toastTimer = setTimeout(() => {
        toast.textContent = '';
    }, 2000);
}

if (toast?.textContent.trim()) {
    showToast(toast.textContent);
}

const purchase = document.querySelector('.product-purchase');
purchase?.addEventListener('submit', async event => {
    event.preventDefault();
    const button = purchase.querySelector('button[type="submit"]');
    if (button.disabled) return;
    button.disabled = true;
    try {
        const response = await fetch(purchase.action, {
            method: 'POST',
            headers: { 'X-Requested-With': 'XMLHttpRequest' },
            body: new FormData(purchase)
        });
        if (!response.ok) {
            showToast(response.status === 404 ? 'Không tìm thấy sản phẩm.' : 'Không thể thêm vào giỏ hàng.', true);
            return;
        }
        const result = await response.json();
        document.getElementById('cart-count').textContent = result.count;
        showToast(result.message);
    } catch {
        showToast('Không thể cập nhật giỏ hàng. Vui lòng thử lại.', true);
    } finally {
        button.disabled = false;
    }
});

window.addEventListener('pageshow', event => {
    if (event.persisted) window.location.reload();
});

document.querySelectorAll('[data-password-toggle]').forEach(button => {
    const field = document.getElementById(button.dataset.passwordToggle);
    if (!field) return;

    button.addEventListener('click', () => {
        const reveal = field.type === 'password';
        field.type = reveal ? 'text' : 'password';
        button.textContent = reveal ? 'Ẩn' : 'Hiện';
        button.setAttribute('aria-label', reveal ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
    });
});

const confirmDelete = document.getElementById('confirm-delete');
if (confirmDelete) {
    let pendingDelete = null;
    for (const form of document.querySelectorAll('[data-confirm-delete]')) {
        form.addEventListener('submit', event => {
            event.preventDefault();
            pendingDelete = form;
            confirmDelete.querySelector('p').textContent = form.dataset.confirmDelete;
            confirmDelete.returnValue = 'cancel';
            confirmDelete.showModal();
        });
    }
    confirmDelete.addEventListener('close', () => {
        if (confirmDelete.returnValue === 'delete' && pendingDelete) {
            pendingDelete.submit();
        }
        pendingDelete = null;
    });
}
