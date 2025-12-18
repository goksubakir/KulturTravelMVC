/* ========== USER AVATAR AND NAME DISPLAY (FOR ALL PAGES) ========== */
document.addEventListener("DOMContentLoaded", () => {
    const nav = document.querySelector("nav");
    if (!nav) return; // Exit if no nav
    
    const user = JSON.parse(localStorage.getItem("user") || "null");
    const loggedIn = localStorage.getItem("loggedIn");
  
    // If user is logged in
    if (loggedIn === "true" && user) {
      // Remove login link (with MVC route)
      const loginLink = nav.querySelector('a[href*="Login"]');
      if (loginLink) loginLink.remove();

      // Don't create if avatar already exists
      if (nav.querySelector(".avatar-container")) return;

      // Create avatar container (for dropdown)
      const avatarContainer = document.createElement("div");
      avatarContainer.classList.add("avatar-container");

      // Create avatar box
      const avatar = document.createElement("div");
      avatar.classList.add("avatar-box");
      avatar.innerHTML = `
        <img src="/Content/images/7.png" alt="avatar" class="avatar-img">
        <span>${user.fullname}</span>
        <svg class="dropdown-arrow" width="8" height="8" viewBox="0 0 12 12" fill="currentColor">
          <path d="M2 4L6 8L10 4" stroke="currentColor" stroke-width="2" fill="none"/>
        </svg>
      `;

      // Create dropdown menu
      const dropdownMenu = document.createElement("div");
      dropdownMenu.classList.add("avatar-dropdown");
      dropdownMenu.innerHTML = `
        <a href="/Reservation/MyReservations" class="dropdown-item">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M19 21l-7-5-7 5V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2z"></path>
          </svg>
          My Reservations
        </a>
        <div class="dropdown-divider"></div>
        <a href="#" class="dropdown-item logout-btn">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path>
            <polyline points="16 17 21 12 16 7"></polyline>
            <line x1="21" y1="12" x2="9" y2="12"></line>
          </svg>
          Sign Out
        </a>
      `;

      avatarContainer.appendChild(avatar);
      avatarContainer.appendChild(dropdownMenu);
      nav.appendChild(avatarContainer);

      // Dropdown toggle action
      avatar.addEventListener("click", (e) => {
        e.stopPropagation();
        avatarContainer.classList.toggle("active");
      });

      // Close dropdown when clicked outside
      document.addEventListener("click", (e) => {
        if (!avatarContainer.contains(e.target)) {
          avatarContainer.classList.remove("active");
        }
      });

      // Logout action (direct sign out)
      const logoutBtn = dropdownMenu.querySelector(".logout-btn");
      logoutBtn.addEventListener("click", (e) => {
        e.preventDefault();
        localStorage.clear();
        window.location.href = "/";
      });
    }
});

