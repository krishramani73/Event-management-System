document.addEventListener('DOMContentLoaded', function () {
    const menuBtn = document.getElementById('menu-btn');
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('overlay');

    if (menuBtn && sidebar && overlay) {
        // Function to toggle the sidebar
        const toggleSidebar = () => {
            sidebar.classList.toggle('sidebar-open');
            overlay.classList.toggle('overlay-visible');
        };

        // Event listener for the menu button
        menuBtn.addEventListener('click', toggleSidebar);

        // Event listener for the overlay to close the sidebar
        overlay.addEventListener('click', toggleSidebar);
    }
});