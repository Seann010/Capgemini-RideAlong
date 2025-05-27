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

    window.toggleCommentInput = function (postId) {
        const commentInputArea = document.getElementById(`comment-input-${postId}`);
        if (commentInputArea.style.display === 'none') {
            commentInputArea.style.display = 'block';
        } else {
            commentInputArea.style.display = 'none';
        }
    };

    window.submitComment = async function (event, postId) {
        event.preventDefault();
        console.log("[DEBUG] Comment submission started");

        const form = event.target;
        const formData = new FormData(form);
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

        try {
            const response = await fetch('/Post/AddComment', {
                method: 'POST',
                body: formData,
                headers: {
                    'RequestVerificationToken': token
                }
            });

            if (!response.ok) {
                throw new Error('Failed to submit comment');
            }

            window.location.reload();
        } catch (error) {
            console.error("[ERROR] Comment submission failed:", error);
            alert(`Comment failed: ${error.message}`);
        }
    };


    window.toggleLike = async function (postId) {
        const likeButton = document.querySelector(`.post[data-post-id="${postId}"] .like-btn`) ||
            document.querySelector(`.comment[data-comment-id="${postId}"] .like-btn`);
        const likeCountSpan = likeButton.querySelector('.like-count');
        const svg = likeButton.querySelector('svg path');
        const isLiked = likeButton.classList.contains('active');
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

        try {
            const response = await fetch(`/Post/${isLiked ? 'Unlike' : 'Like'}?postId=${postId}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token
                }
            });

            if (!response.ok) {
                throw new Error('Failed to toggle like');
            }

            const data = await response.json();
            likeCountSpan.textContent = data.likes;
            if (isLiked) {
                likeButton.classList.remove('active');
                svg.setAttribute('fill', 'none');
            } else {
                likeButton.classList.add('active');
                svg.setAttribute('fill', 'currentColor');
            }
        } catch (error) {
            console.error("[ERROR] Like toggle failed:", error);
            alert(`Like toggle failed: ${error.message}`);
        }
    };
});
