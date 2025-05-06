let currentUser = {
    id: 1,
    name: "John Doe",
    handle: "johndoe",
    avatar: "/api/placeholder/48/48"
};

let posts = [
    {
        id: 1,
        user_id: 2,
        user: {
            name: "Jane Smith",
            handle: "janesmith",
            avatar: "/api/placeholder/48/48"
        },
        festival_id: 1,
        festival_name: "Coachella",
        description: "Amazing performances today at the main stage! The crowd was electric! #goodvibes",
        likes: 24,
        created_at: "2025-05-04T18:30:00",
        liked_by_me: false
    },
    {
        id: 2,
        user_id: 3,
        user: {
            name: "Alex Johnson",
            handle: "alexj",
            avatar: "/api/placeholder/48/48"
        },
        festival_id: 2,
        festival_name: "Glastonbury",
        description: "Rain can't stop the fun at Glastonbury! Loving every moment of this experience. Anyone heading to the Pyramid Stage later?",
        likes: 17,
        created_at: "2025-05-04T15:45:00",
        liked_by_me: true
    }
];

const postsContainer = document.getElementById('posts-container');
const postInput = document.getElementById('post-input');
const charCount = document.getElementById('char-count');
const postButton = document.getElementById('post-button');
const festivalSelect = document.getElementById('festival-select');


postInput.addEventListener('input', updateCharCount);
postButton.addEventListener('click', createPost);
renderPosts();

function updateCharCount() {
    const count = postInput.value.length;
    charCount.textContent = count;
    postButton.disabled = count === 0 || count > 500 || festivalSelect.value === '';
}

festivalSelect.addEventListener('change', function () {
    const count = postInput.value.length;
    postButton.disabled = count === 0 || count > 500 || festivalSelect.value === '';
});

function createPost() {
    const description = postInput.value.trim();
    const festivalId = parseInt(festivalSelect.value);

    if (!description || !festivalId) return;

    const newPost = {
        id: Math.floor(Math.random() * 1000) + 3,
        user_id: currentUser.id,
        user: currentUser,
        festival_id: festivalId,
        festival_name: festivalSelect.options[festivalSelect.selectedIndex].text,
        description: description,
        likes: 0,
        created_at: new Date().toISOString(),
        liked_by_me: false
    };

    posts.unshift(newPost);

    postInput.value = '';
    festivalSelect.value = '';
    charCount.textContent = '0';
    postButton.disabled = true;

    renderPosts();

    console.log("Post created:", newPost);

}

function renderPosts() {
    postsContainer.innerHTML = '';

    posts.forEach(post => {
        const postElement = createPostElement(post);
        postsContainer.appendChild(postElement);
    });
}

function createPostElement(post) {
    const postDiv = document.createElement('div');
    postDiv.className = 'post';
    postDiv.setAttribute('data-post-id', post.id);

    const postDate = new Date(post.created_at);
    const timeString = postDate.toLocaleString();

    postDiv.innerHTML = `
                <div class="post-header">
                    <div class="user-avatar">
                        <img src="${post.user.avatar}" alt="${post.user.name}">
                    </div>
                    <div class="user-info">
                        <div class="user-name">${post.user.name}</div>
                    </div>
                </div>
                <div class="festival-tag">${post.festival_name}</div>
                <div class="post-content">${post.description}</div>
                <div class="post-time">${timeString}</div>
                <div class="post-actions">
                    <button class="action-btn comment-btn">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path d="M21 12C21 16.9706 16.9706 21 12 21C10.2289 21 8.56734 20.5308 7.15369 19.7023L3 21L4.29066 16.8571C3.46602 15.4425 3 13.7836 3 12C3 7.02944 7.02944 3 12 3C16.9706 3 21 7.02944 21 12Z" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                        </svg>
                        Comment
                    </button>
                    <button class="action-btn like-btn ${post.liked_by_me ? 'active' : ''}" onclick="toggleLike(${post.id})">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path d="M12 21.35L10.55 20.03C5.4 15.36 2 12.28 2 8.5C2 5.42 4.42 3 7.5 3C9.24 3 10.91 3.81 12 5.09C13.09 3.81 14.76 3 16.5 3C19.58 3 22 5.42 22 8.5C22 12.28 18.6 15.36 13.45 20.04L12 21.35Z" stroke="currentColor" fill="${post.liked_by_me ? 'currentColor' : 'none'}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                        </svg>
                        <span class="like-count">${post.likes}</span>
                    </button>
                    <button class="action-btn share-btn">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path d="M18 8C19.6569 8 21 6.65685 21 5C21 3.34315 19.6569 2 18 2C16.3431 2 15 3.34315 15 5C15 6.65685 16.3431 8 18 8Z" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                            <path d="M6 15C7.65685 15 9 13.6569 9 12C9 10.3431 7.65685 9 6 9C4.34315 9 3 10.3431 3 12C3 13.6569 4.34315 15 6 15Z" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                            <path d="M18 22C19.6569 22 21 20.6569 21 19C21 17.3431 19.6569 16 18 16C16.3431 16 15 17.3431 15 19C15 20.6569 16.3431 22 18 22Z" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                            <path d="M8.59 13.51L15.42 17.49" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                            <path d="M15.41 6.51L8.59 10.49" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                        </svg>
                        Share
                    </button>
                </div>
            `;

    return postDiv;
}

window.toggleLike = function (postId) {
    const post = posts.find(p => p.id === postId);
    if (!post) return;

    post.liked_by_me = !post.liked_by_me;
    post.likes += post.liked_by_me ? 1 : -1;

    const postElement = document.querySelector(`.post[data-post-id="${postId}"]`);
    const likeButton = postElement.querySelector('.like-btn');
    const likeCount = postElement.querySelector('.like-count');

    if (post.liked_by_me) {
        likeButton.classList.add('active');
    } else {
        likeButton.classList.remove('active');
    }

    likeCount.textContent = post.likes;

    console.log(`Post ${postId} ${post.liked_by_me ? 'liked' : 'unliked'}`);
};

function fetchPosts() {
}