const API_BASE = "https://localhost:7274/api/Customers";

const LIST_URL = `${API_BASE}/All`;

let customers = [];

const tableBody = document.getElementById("customerTableBody");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchCustomer");
const modal = document.getElementById("customerModal");
const customerForm = document.getElementById("customerForm");
const modalTitle = document.getElementById("modalTitle");

function renderTable(data = customers) {
  tableBody.innerHTML = "";
  if (data.length === 0) {
    emptyState.style.display = "flex";
    return;
  }
  emptyState.style.display = "none";

  data.forEach((cust) => {
    const initials = cust.name
      ? cust.name
          .split(" ")
          .map((n) => n[0])
          .join("")
          .toUpperCase()
      : "?";

    const row = document.createElement("tr");
    row.innerHTML = `
                    <td style="color: var(--on-surface-variant); font-weight: 500;">${cust.customerID}</td>
                    <td>
                        <div class="customer-info">
                        <div class="initials-avatar">${initials}</div>
                        <span style="font-weight: 600; text-align: center;">${cust.name}</span>
                        </div>
                    </td>
                    <td style="color: var(--on-surface-variant); font-weight: 500;">${cust.phone}</td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; font-family: monospace;">${cust.nationalNum}</td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; text-align: center;">${cust.numberOfRentedApartments ?? 0}</td>
                    <td class="actions-cell">
                        <div class="action-btns">
                            <button onclick="openModal(${cust.customerID})" class="btn-ghost edit">
                                <span class="material-symbols-outlined" style="font-size: 20px;">edit</span>
                            </button>
                            <button onclick="deleteCustomer(${cust.customerID})" class="btn-ghost delete">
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
    modalTitle.textContent = "Add New Customer";
    customerForm.reset();
    document.getElementById("customerId").value = "";
    document.getElementById("NumberOfRentedApartments").value = 0;
  } else {
    modalTitle.textContent = "Edit Customer";
    const cust = customers.find((c) => c.customerID === id);
    if (cust) {
      document.getElementById("customerId").value = cust.customerID;
      document.getElementById("customerName").value = cust.name;
      document.getElementById("customerPhone").value = cust.phone;
      document.getElementById("nationalNum").value = cust.nationalNum;
      document.getElementById("NumberOfRentedApartments").value =
        cust.numberOfRentedApartments;
    }
  }
}

function closeModal() {
  modal.style.display = "none";
}

async function addNewCustomer() {
  const customer = {
    name: document.getElementById("customerName").value,
    phone: document.getElementById("customerPhone").value,
    nationalNum: document.getElementById("nationalNum").value,
    numberOfRentedApartments: 0,
  };

  if (!customer.name || !customer.nationalNum) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch(API_BASE, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(customer),
    });

    if (!response.ok) {
      throw new Error("Failed to add customer");
    }

    let newCustomer = null;

    if (response.status === 201) {
      newCustomer = await response.json();
    }

    if (!newCustomer) {
      await loadCustomers();
    } else {
      customers.push(newCustomer);
      renderTable();
    }

    showToast("Customer added successfully", "success");

    document.getElementById("customerName").value = "";
    document.getElementById("customerPhone").value = "";
    document.getElementById("nationalNum").value = "";
  } catch (error) {
    console.error(error);
    showToast("Error adding customer", "error");
  }
}

async function updateCustomer(id) {
  const updatedCustomer = {
    customerID: id,
    name: document.getElementById("customerName").value,
    phone: document.getElementById("customerPhone").value,
    nationalNum: document.getElementById("nationalNum").value,
    numberOfRentedApartments: 0,
  };
  if (!updatedCustomer.name || !updatedCustomer.nationalNum) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch(`${API_BASE}/${id}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(updatedCustomer),
    });

    if (!response.ok) {
      throw new Error("Update failed");
    }

    const index = customers.findIndex((c) => c.customerID === id);
    if (index !== -1) {
      customers[index] = updatedCustomer;
    }

    loadCustomers();
    showToast("Customer updated successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Error updating customer", "error");
  }
}

async function deleteCustomer(id) {
  const confirmed = confirm(
    `Are you sure you want to delete customer ID = ${id}?`,
  );
  if (!confirmed) return;

  try {
    const response = await fetch(`${API_BASE}/${id}`, {
      method: "DELETE",
    });

    if (!response.ok) {
      throw new Error("Failed to delete");
    }

    await loadCustomers();

    // customers = customers.filter(c => c.customerID !== id);
    // renderTable();

    showToast("Customer deleted successfully", "success");
  } catch (error) {
    console.error(error);
    showToast(
      "Customer was not deleted because it has data linked to it.",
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

async function loadCustomers() {
  try {
    // ✅ Get raw users from API
    const users = await apiFetch(LIST_URL, { method: "GET" });

    customers = users.map((u) => ({
      customerID: u.customerID,
      name: u.name,
      phone: u.phone,
      nationalNum: u.nationalNum,
      numberOfRentedApartments: u.numberOfRentedApartments,
    }));

    renderTable();
    showToast("✅ Loaded customers");
  } catch (e) {
    //setError(`❌ Failed to load customers: ${e.message}`);
  } finally {
    //setLoading(false);
    //UI.btnReload.disabled = false;
  }
}

customerForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const id = document.getElementById("customerId").value;

  if (id > 0) {
    updateCustomer(id);
  } else {
    addNewCustomer();
  }

  closeModal();
});

searchInput.addEventListener("input", (e) => {
  const term = e.target.value.toLowerCase();
  const filtered = customers.filter((c) => c.name.toLowerCase().includes(term));
  renderTable(filtered);
});

loadCustomers();
