// CRUD Logic
let Maintenances = [
  {
    id: 1,
    name: "Adrian Bennett",
    phone: "+1 202-555-0143",
    nid: "US-992144",
  },
  {
    id: 2,
    name: "Elena Rodriguez",
    phone: "+1 202-555-0182",
    nid: "US-887122",
  },
  {
    id: 3,
    name: "Marcus Thorne",
    phone: "+1 202-555-0199",
    nid: "US-771233",
  },
  {
    id: 4,
    name: "Sarah Jenkins",
    phone: "+1 202-555-0111",
    nid: "US-554321",
  },
];

const tableBody = document.getElementById("MaintenanceTableBody");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchMaintenance");
const modal = document.getElementById("MaintenanceModal");
const MaintenanceForm = document.getElementById("MaintenanceForm");
const modalTitle = document.getElementById("modalTitle");

function renderTable(data = Maintenances) {
  tableBody.innerHTML = "";
  if (data.length === 0) {
    emptyState.style.display = "flex";
    return;
  }
  emptyState.style.display = "none";

  data.forEach((cust) => {
    const initials = cust.name
      .split(" ")
      .map((n) => n[0])
      .join("")
      .toUpperCase();
    const row = document.createElement("tr");
    row.innerHTML = `
                    <td>
                        <div class="Maintenance-info">
                            <div class="initials-avatar">${initials}</div>
                            <span style="font-weight: 600;">${cust.name}</span>
                        </div>
                    </td>
                    <td style="color: var(--on-surface-variant); font-weight: 500;">${cust.phone}</td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; font-family: monospace;">${cust.nid}</td>
                    <td class="actions-cell">
                        <div class="action-btns">
                            <button onclick="editMaintenance(${cust.id})" class="btn-ghost edit">
                                <span class="material-symbols-outlined" style="font-size: 20px;">edit</span>
                            </button>
                            <button onclick="deleteMaintenance(${cust.id})" class="btn-ghost delete">
                                <span class="material-symbols-outlined" style="font-size: 20px;">delete</span>
                            </button>
                        </div>
                    </td>
                `;
    tableBody.appendChild(row);
  });
}

function openModal(isEdit = false) {
  modal.style.display = "flex";
  if (!isEdit) {
    modalTitle.textContent = "Add New Maintenance";
    MaintenanceForm.reset();
    document.getElementById("MaintenanceId").value = "";
  }
}

function closeModal() {
  modal.style.display = "none";
}

function editMaintenance(id) {
  const cust = Maintenances.find((c) => c.id === id);
  if (cust) {
    modalTitle.textContent = "Edit Maintenance";
    document.getElementById("MaintenanceId").value = cust.id;
    document.getElementById("MaintenanceName").value = cust.name;
    document.getElementById("MaintenancePhone").value = cust.phone;
    document.getElementById("MaintenanceNationalId").value = cust.nid;
    openModal(true);
  }
}

function deleteMaintenance(id) {
  if (confirm("Are you sure you want to delete this record?")) {
    Maintenances = Maintenances.filter((c) => c.id !== id);
    renderTable();
    showToast("Maintenance record deleted", "info");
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

MaintenanceForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const id = document.getElementById("MaintenanceId").value;
  const name = document.getElementById("MaintenanceName").value;
  const phone = document.getElementById("MaintenancePhone").value;
  const nid = document.getElementById("MaintenanceNationalId").value;

  if (id) {
    const index = Maintenances.findIndex((c) => c.id == id);
    Maintenances[index] = { ...Maintenances[index], name, phone, nid };
    showToast("Maintenance information updated");
  } else {
    const newId = Maintenances.length
      ? Math.max(...Maintenances.map((c) => c.id)) + 1
      : 1;
    Maintenances.push({ id: newId, name, phone, nid });
    showToast("New Maintenance added successfully");
  }

  closeModal();
  renderTable();
});

searchInput.addEventListener("input", (e) => {
  const term = e.target.value.toLowerCase();
  const filtered = Maintenances.filter(
    (c) =>
      c.name.toLowerCase().includes(term) ||
      c.nid.toLowerCase().includes(term) ||
      c.phone.toLowerCase().includes(term),
  );
  renderTable(filtered);
});

// Initialize
renderTable();
