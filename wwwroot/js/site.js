(function () {
    const wrapper = document.getElementById("appWrapper");
    const toggle = document.getElementById("sidebarToggle");
    const overlay = document.getElementById("sidebarOverlay");
    const isMobile = () => window.matchMedia("(max-width: 991.98px)").matches;

    // Stagger index for the sidebar entrance animation
    document.querySelectorAll(".sidebar-menu .menu-link").forEach((el, i) =>
        el.style.setProperty("--i", i));

    // Restore collapsed state on desktop
    try {
        if (!isMobile() && localStorage.getItem("sidebarCollapsed") === "1") {
            wrapper.classList.add("collapsed");
        }
    } catch (e) { /* storage unavailable */ }

    toggle?.addEventListener("click", () => {
        if (isMobile()) {
            wrapper.classList.toggle("sidebar-open");
        } else {
            const collapsed = wrapper.classList.toggle("collapsed");
            try { localStorage.setItem("sidebarCollapsed", collapsed ? "1" : "0"); } catch (e) { }
        }
    });

    overlay?.addEventListener("click", () => wrapper.classList.remove("sidebar-open"));
    document.addEventListener("keydown", e => {
        if (e.key === "Escape") wrapper.classList.remove("sidebar-open");
    });
})();