document.addEventListener('click', async function (e) {
    const btn = e.target.closest('.like-btn');
    if (!btn) return;
    e.preventDefault();

    const postId = btn.dataset.postId;
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    if (!tokenInput) return;

    const formData = new FormData();
    formData.append('postId', postId);
    formData.append('__RequestVerificationToken', tokenInput.value);

    try {
        const res = await fetch('/Posts/ToggleLike', { method: 'POST', body: formData });
        if (!res.ok) return;
        const data = await res.json();
        btn.classList.toggle('liked', data.liked);
        const countEl = btn.querySelector('.like-count');
        if (countEl) countEl.textContent = data.count;
    } catch (err) {
        console.error('Like request failed', err);
    }
});
