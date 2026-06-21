// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

window.appModal = (function () {
    let modal;

    function ensureModal() {
        if (!modal) {
            const el = document.getElementById('appModal');
            modal = new bootstrap.Modal(el);
        }
        return modal;
    }

    async function open(url, title) {
        const res = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
        const html = await res.text();
        document.getElementById('appModalTitle').textContent = title || 'Edit';
        document.getElementById('appModalBody').innerHTML = html;
        ensureModal().show();
    }

    async function submit(form, successRedirect) {
        const formData = new FormData(form);
        const res = await fetch(form.action, {
            method: form.method || 'POST',
            body: formData,
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        const contentType = res.headers.get('content-type') || '';
        if (contentType.includes('application/json')) {
            const json = await res.json();
            if (json && json.success) {
                ensureModal().hide();
                window.location.href = successRedirect || window.location.href;
                return;
            }
        }

        const html = await res.text();
        document.getElementById('appModalBody').innerHTML = html;
    }

    return { open, submit };
})();
