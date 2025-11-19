// Events page sidebar collapse functionality
document.addEventListener("DOMContentLoaded", () => {
    const sidebar = document.getElementById("eventsSidebar")
    const headerToggleBtn = document.getElementById("headerSidebarToggle")
    const toggleButtonText = document.getElementById("toggleButtonText")

    if (headerToggleBtn && sidebar && toggleButtonText) {
        headerToggleBtn.addEventListener("click", () => {
            sidebar.classList.toggle("collapsed")
            headerToggleBtn.classList.toggle("sidebar-collapsed")

            // Update button text based on sidebar state
            if (sidebar.classList.contains("collapsed")) {
                toggleButtonText.textContent = "Show Sidebar"
            } else {
                toggleButtonText.textContent = "Hide Sidebar"
            }
        })
    }
})

document.addEventListener("DOMContentLoaded", () => {
    // Navbar logic (common)
    const navbarToggle = document.querySelector(".navbar-toggle")
    const navbarMenu = document.querySelector(".navbar-menu")

    if (navbarToggle && navbarMenu) {
        navbarToggle.addEventListener("click", () => {
            navbarMenu.classList.toggle("active")
            navbarToggle.classList.toggle("active")
        })

        document.addEventListener("click", (event) => {
            if (!navbarToggle.contains(event.target) && !navbarMenu.contains(event.target)) {
                navbarMenu.classList.remove("active")
                navbarToggle.classList.remove("active")
            }
        })

        navbarMenu.querySelectorAll(".navbar-link").forEach((link) => {
            link.addEventListener("click", () => {
                navbarMenu.classList.remove("active")
                navbarToggle.classList.remove("active")
            })
        })
    }

    // File input logic
    const fileInput = document.getElementById("fileInput")
    const fileNameDisplay = document.getElementById("selectedFileName")
    if (fileInput && fileNameDisplay) {
        fileInput.addEventListener("change", function () {
            fileNameDisplay.value = this.files.length > 0 ? this.files[0].name : "No file selected"
        })
    }

    // ReportIssues Form
    const reportForm = document.getElementById("reportForm")
    if (reportForm) {
        const progressBar = document.getElementById("progressBar")

        const fields = [
            reportForm.querySelector('[name="Location"]'),
            reportForm.querySelector('[name="Category"]'),
            reportForm.querySelector('[name="Description"]'),
            reportForm.querySelector('[name="FileUpload"]'),
        ]

        function updateProgress() {
            let filled = 0
            fields.forEach((field) => {
                if (!field) return
                if (field.type === "file") {
                    if (field.files.length > 0) filled++
                } else if (field.value.trim() !== "") {
                    filled++
                }
            })

            const progressPercent = (filled / fields.length) * 100
            if (progressBar) progressBar.style.width = progressPercent + "%"

            if (progressPercent === 100) {
                progressBar?.classList.add("progress-complete")
            } else {
                progressBar?.classList.remove("progress-complete")
            }
        }

        fields.forEach((field) => {
            if (!field) return
            field.addEventListener("input", updateProgress)
            field.addEventListener("change", updateProgress)
        })

        reportForm.addEventListener("submit", (e) => {
            e.preventDefault()

            const formData = new FormData(reportForm)

            fetch(reportForm.action, {
                method: "POST",
                body: formData,
            })
                .then((response) => response.text())
                .then((html) => {
                    const parser = new DOMParser()
                    const doc = parser.parseFromString(html, "text/html")
                    const updatedForm = doc.querySelector(".form-container")

                    if (updatedForm) {
                        document.querySelector(".form-container").innerHTML = updatedForm.innerHTML

                        const success = document.querySelector(".form-success-message")
                        if (success) {
                            success.scrollIntoView({ behavior: "smooth" })

                            // Redirect to Feedback after 1.2s
                            setTimeout(() => {
                                window.location.href = "/ReportIssues/Feedback"
                            }, 1200)
                        }
                    }
                })
                .catch((error) => console.error("Error submitting report:", error))
        })
    }

    // Feedback Form
    const feedbackForm = document.getElementById("feedbackForm")
    if (feedbackForm) {
        feedbackForm.addEventListener("submit", (e) => {
            e.preventDefault()

            const formData = new FormData(feedbackForm)

            fetch(feedbackForm.action, {
                method: "POST",
                body: formData,
            })
                .then((response) => response.text())
                .then((html) => {
                    const parser = new DOMParser()
                    const doc = parser.parseFromString(html, "text/html")
                    const updatedForm = doc.querySelector(".form-container")

                    if (updatedForm) {
                        document.querySelector(".form-container").innerHTML = updatedForm.innerHTML

                        const success = document.querySelector(".form-success-message")
                        if (success) {
                            success.scrollIntoView({ behavior: "smooth" })

                            // Redirect to homepage after 1.2s
                            setTimeout(() => {
                                window.location.href = "/"
                            }, 1200)
                        }
                    }
                })
                .catch((error) => console.error("Error submitting feedback:", error))
        })
    }
})
