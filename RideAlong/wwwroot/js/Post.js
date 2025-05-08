document.addEventListener('DOMContentLoaded', function () {
    console.log("[DEBUG] DOM loaded - initializing post form");

    const postForm = document.getElementById('post-form');
    if (!postForm) {
        console.error("[ERROR] Post form not found!");
        return;
    }

    const postInput = document.getElementById('post-input');
    const charCount = document.getElementById('char-count');
    const postButton = document.getElementById('post-button');
    const festivalSelect = document.getElementById('festival-select');

    updateFormState();

    postInput?.addEventListener('input', updateFormState);
    festivalSelect?.addEventListener('change', updateFormState);
    postForm.addEventListener('submit', handleFormSubmit);

    function updateFormState() {
        const textLength = postInput?.value.length || 0;
        const festivalSelected = festivalSelect?.value !== '';

        if (charCount) charCount.textContent = textLength;
        if (postButton) {
            postButton.disabled = textLength === 0 || textLength > 500 || !festivalSelected;
        }

        console.log(`[DEBUG] Form state - Chars: ${textLength}, Festival selected: ${festivalSelected}`);
    }

    async function handleFormSubmit(event) {
        event.preventDefault();
        console.log("[DEBUG] Form submission started");

        if (!postButton) return;

        try {
            postButton.disabled = true;
            postButton.textContent = 'Posting...';

            const formData = new FormData(postForm);
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

            for (let [key, value] of formData.entries()) {
                console.log(`[DEBUG] Form field - ${key}: ${value}`);
            }

            const response = await fetch(postForm.action, {
                method: 'POST',
                body: formData,
                headers: {
                    'RequestVerificationToken': token
                }
            });

            console.log(`[DEBUG] Server response - Status: ${response.status}, Redirected: ${response.redirected}`);

            if (response.redirected) {
                window.location.href = response.url;
            } else {
                const result = await response.text();
                console.log("[DEBUG] Server response content:", result);

                if (!response.ok) {
                    throw new Error(result || 'Server returned an error');
                }
                window.location.reload();
            }
        } catch (error) {
            console.error("[ERROR] Form submission failed:", error);
            alert(`Post failed: ${error.message}`);
        } finally {
            if (postButton) {
                postButton.disabled = false;
                postButton.textContent = 'Post';
            }
        }
    }
});