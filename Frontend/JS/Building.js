const API_BASE = "https://localhost:7274/api/Buildings";

const LIST_URL = `${API_BASE}/All`;

let buildings = [];

const tableBody = document.getElementById("buildingTableBody");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchBuilding");
const modal = document.getElementById("buildingModal");
const buildingForm = document.getElementById("buildingForm");
const modalTitle = document.getElementById("modalTitle");

function renderTable(data = buildings) {
  tableBody.innerHTML = "";
  if (data.length === 0) {
    emptyState.style.display = "flex";
    return;
  }
  emptyState.style.display = "none";

  data.forEach((buld) => {
    const initials = buld.name
      ? buld.name
          .split(" ")
          .map((b) => b[0])
          .join("")
          .toUpperCase()
      : "?";

    const row = document.createElement("tr");
    row.innerHTML = `
                    <td style="color: var(--on-surface-variant); font-weight: 500;">${buld.buildingID}</td>
                    <td>
                        <div class="customer-info">
                        <div class="initials-avatar">${initials}</div>
                        <span style="font-weight: 600; white-space: nowrap; text-align: center;">${buld.name}</span>
                        </div>
                    </td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; font-family: monospace;">${buld.floorsCount}</td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; text-align: center;">${buld.constructionYear}</td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; text-align: center;">${buld.totalApartments}</td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; text-align: center;">${buld.location}</td>
                    <td class="actions-cell">
                        <div class="action-btns">
                            <button onclick="openModal(${buld.buildingID})" class="btn-ghost edit">
                                <span class="material-symbols-outlined" style="font-size: 20px;">edit</span>
                            </button>
                            <button onclick="deleteBuilding(${buld.buildingID})" class="btn-ghost delete">
                                <span class="material-symbols-outlined" style="font-size: 20px;">delete</span>
                            </button>
                        </div>
                    </td>
                `;
    tableBody.appendChild(row);
  });
}

function openModal(id = 0) {
  modal.style.display = "flex";
  if (!id) {
    modalTitle.textContent = "Add New Building";
    buildingForm.reset();
    document.getElementById("buildingID").value = -1;
  } else {
    modalTitle.textContent = "Edit Building";
    const buld = buildings.find((b) => b.buildingID === id);
    if (buld) {
      document.getElementById("buildingID").value = buld.buildingID;
      document.getElementById("name").value = buld.name;
      document.getElementById("floorsCount").value = buld.floorsCount;
      document.getElementById("constructionYear").value = buld.constructionYear;
      document.getElementById("totalApartments").value = buld.totalApartments;
      document.getElementById("location").value = buld.location;
    }
  }
}

function closeModal() {
  modal.style.display = "none";
}

async function addNewBuilding() {
  const building = {
    name: document.getElementById("name").value,
    floorsCount: parseInt(document.getElementById("floorsCount").value),
    constructionYear: parseInt(
      document.getElementById("constructionYear").value,
    ),
    totalApartments: parseInt(document.getElementById("totalApartments").value),
    location: document.getElementById("location").value,
  };

  if (
    !building.name ||
    !building.floorsCount ||
    !building.constructionYear ||
    !building.totalApartments ||
    !building.location
  ) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch("https://localhost:7274/api/Buildings", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(building),
    });

    if (!response.ok) {
      throw new Error("Failed to add building");
    }

    let newBuilding = null;

    // ✅ تأكد إذا في body
    if (response.status === 201) {
      newBuilding = await response.json();
    }

    // fallback لو ما رجع body
    if (!newBuilding) {
      await loadBuildings(); // إعادة تحميل من السيرفر
    } else {
      buildings.push(newBuilding);
      renderTable();
    }

    showToast("Building added successfully", "success");

    // تنظيف الحقول
    document.getElementById("name").value = "";
    document.getElementById("floorsCount").value = "";
    document.getElementById("constructionYear").value = "";
    document.getElementById("totalApartments").value = "";
    document.getElementById("location").value = "";
  } catch (error) {
    console.error(error);
    showToast("Error adding building", "error");
  }
}

async function updateBuilding(id) {
  const updatedbuilding = {
    name: document.getElementById("name").value,
    floorsCount: parseInt(document.getElementById("floorsCount").value),
    constructionYear: parseInt(
      document.getElementById("constructionYear").value,
    ),
    totalApartments: parseInt(document.getElementById("totalApartments").value),
    location: document.getElementById("location").value,
  };
  if (
    !updatedbuilding.name ||
    !updatedbuilding.floorsCount ||
    !updatedbuilding.constructionYear ||
    !updatedbuilding.totalApartments ||
    !updatedbuilding.location
  ) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch(`https://localhost:7274/api/Buildings/${id}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(updatedbuilding),
    });

    if (!response.ok) {
      throw new Error("Update failed");
    }

    const index = buildings.findIndex((b) => b.buildingID === id);
    if (index !== -1) {
      buildings[index] = updatedbuilding;
    }

    loadBuildings();
    showToast("Building updated successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Error updating building", "error");
  }
}

async function deleteBuilding(id) {
  const confirmed = confirm(
    `Are you sure you want to delete building ID = ${id}?`,
  );
  if (!confirmed) return;

  try {
    const response = await fetch(`https://localhost:7274/api/Buildings/${id}`, {
      method: "DELETE",
    });

    if (!response.ok) {
      throw new Error("Failed to delete");
    }

    await loadBuildings();

    // customers = customers.filter(c => c.customerID !== id);
    // renderTable();

    showToast("Building deleted successfully", "success");
  } catch (error) {
    console.error(error);
    showToast(
      "Building was not deleted because it has data linked to it.",
      "error",
    );
  }
}

function showToast(message, type = "success") {
  const toast = document.getElementById("toast");
  const toastMsg = document.getElementById("toastMessage");
  const toastIcon = document.getElementById("toastIcon");

  toastMsg.textContent = message;
  toastIcon.textContent = type === "success" ? "check_circle" : "info";
  toastIcon.style.color = type === "success" ? "#51df8e" : "#a9c7ff";

  toast.classList.add("show");
  setTimeout(() => {
    toast.classList.remove("show");
  }, 3000);
}

async function apiFetch(url, options = {}) {
  const res = await fetch(url, {
    headers: {
      "Content-Type": "application/json",
      ...(options.headers || {}),
    },
    ...options,
  });

  // ✅ fetch() only fails for network problems.
  //    HTTP 404/500 still "succeed", so we check res.ok ourselves.
  if (!res.ok) throw new Error(`HTTP ${res.status}`);

  // ✅ Some endpoints may return empty body, so parse safely.
  const text = await res.text();
  return text ? JSON.parse(text) : null;
}

async function loadBuildings() {
  try {
    // ✅ Get raw users from API
    const users = await apiFetch(LIST_URL, { method: "GET" });

    buildings = users.map((b) => ({
      buildingID: b.buildingID,
      name: b.name,
      floorsCount: b.floorsCount,
      constructionYear: b.constructionYear,
      totalApartments: b.totalApartments,
      location: b.location,
    }));

    renderTable();
    showToast("✅ Loaded buildings");
  } catch (e) {
    showToast(`❌ Failed to load customers: ${e.message}`, "fail");
  } finally {
    //setLoading(false);
    //UI.btnReload.disabled = false;
  }
}

buildingForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const id = document.getElementById("buildingID").value;

  if (id > 0) {
    updateBuilding(id);
  } else {
    addNewBuilding();
  }

  closeModal();
});

searchInput.addEventListener("input", (e) => {
  const term = e.target.value.toLowerCase();
  const filtered = customers.filter((c) => c.name.toLowerCase().includes(term));
  renderTable(filtered);
});

loadBuildings();
