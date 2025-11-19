// Requests Page JavaScript - Sidebar Toggle Functionality

document.addEventListener("DOMContentLoaded", () => {
    const sidebar = document.getElementById("requestsSidebar")
    const toggleButton = document.getElementById("headerSidebarToggle")
    const toggleButtonText = document.getElementById("toggleButtonText")
    const splitContainer = document.querySelector(".events-split-container")

    if (toggleButton && sidebar) {
        toggleButton.addEventListener("click", () => {
            sidebar.classList.toggle("collapsed")
            toggleButton.classList.toggle("sidebar-collapsed")

            if (sidebar.classList.contains("collapsed")) {
                toggleButtonText.textContent = "Show Filters"
            } else {
                toggleButtonText.textContent = "Hide Filters"
            }
        })
    }

    // Save sidebar state to localStorage
    const sidebarState = localStorage.getItem("requestsSidebarCollapsed")
    if (sidebarState === "true" && sidebar && toggleButton) {
        sidebar.classList.add("collapsed")
        toggleButton.classList.add("sidebar-collapsed")
        toggleButtonText.textContent = "Show Filters"
    }

    // Update localStorage when sidebar is toggled
    if (toggleButton && sidebar) {
        toggleButton.addEventListener("click", () => {
            const isCollapsed = sidebar.classList.contains("collapsed")
            localStorage.setItem("requestsSidebarCollapsed", isCollapsed)
        })
    }
})
