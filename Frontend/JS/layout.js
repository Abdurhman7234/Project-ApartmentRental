async function loadComponent(selector, url) {
  const container = document.querySelector(selector);

  if (!container) return;

  const response = await fetch(url);

  container.innerHTML = await response.text();
}

function setActiveLink() {
  const currentPage = window.location.pathname.split("/").pop().toLowerCase();

  const links = document.querySelectorAll(".nav-link");

  links.forEach((link) => {
    const linkPage = link.getAttribute("href").split("/").pop().toLowerCase();

    if (currentPage === linkPage) {
      link.classList.add("active");
    }
  });
}

document.addEventListener("DOMContentLoaded", async () => {
  await loadComponent("#sidebar", "components/sidebar.html");

  setActiveLink();
});
