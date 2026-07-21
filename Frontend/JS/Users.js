const API_BASE = "https://localhost:7274/api/Users";
const LIST_URL = `${API_BASE}/All`;

let Users = [];

const tableBody = document.getElementById("UserTableBody");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchUser");
const modal = document.getElementById("UserModal");
const UserForm = document.getElementById("UserForm");
const modalTitle = document.getElementById("modalTitle");

function renderTable(data = Users) {
  tableBody.innerHTML = "";
  if (data.length === 0) {
    emptyState.style.display = "flex";
    return;
  }
  emptyState.style.display = "none";

  data.forEach((user) => {
    const initials = user.name
      ? user.name
          .split(" ")
          .map((n) => n[0])
          .join("")
          .toUpperCase()
      : "?";
    const row = document.createElement("tr");
    row.innerHTML = `
                        <td style="color: var(--on-surface-variant); font-weight: 500;">${user.userID}</td>

                    <td>
                        <div class="User-info">
                            <div class="initials-avatar">${initials}</div>
                            <span style="font-weight: 600;">${user.name}</span>
                        </div>
                    </td>
                    <td style="color: var(--on-surface-variant); font-weight: 500; font-family: monospace;">${user.phone}</td>
                    <td class="actions-cell">
                        <div class="action-btns">
                            <button onclick="openModal(${user.userID})" class="btn-ghost edit">
                                <span class="material-symbols-outlined" style="font-size: 20px;">edit</span>
                            </button>
                            <button onclick="deleteUser(${user.userID})" class="btn-ghost delete">
                                <span class="material-symbols-outlined" style="font-size: 20px;">delete</span>
                            </button>
                        </div>
                    </td>
                `;
    tableBody.appendChild(row);
  });
}

function openModal(userID = 0) {
  modal.style.display = "flex";
  if (userID == 0) {
    modalTitle.textContent = "Add New U";
    UserForm.reset();
    document.getElementById("userID").value = "";
  } else {
    modalTitle.textContent = "Edit User";
    const user = Users.find((u) => u.userID === userID);
    if (user) {
      document.getElementById("userID").value = user.userID;
      document.getElementById("userName").value = user.name;
      document.getElementById("userPhone").value = user.phone;
      document.getElementById("password").value = user.password;
    }
  }
}

function closeModal() {
  modal.style.display = "none";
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

async function loadUsers() {
  try {
    // ✅ Get raw users from API
    const data = await apiFetch(LIST_URL, { method: "GET" });

    Users = data.map((u) => ({
      userID: u.userID,
      name: u.name,
      phone: u.phone,
      password: u.password,
    }));

    renderTable();
    showToast("✅ Loaded Users");
  } catch (e) {
    showToast(`❌ Failed to load users: ${e.message}`, "fail");
  } finally {
    //setLoading(false);
    //UI.btnReload.disabled = false;
  }
}

async function addNewUser() {
  const user = {
    name: document.getElementById("userName").value,
    phone: document.getElementById("userPhone").value,
    password: document.getElementById("password").value,
  };

  if (!user.name || !user.phone || !user.password) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch("https://localhost:7274/api/Users", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(user),
    });

    if (!response.ok) {
      throw new Error("Failed to add user");
    }

    let newUser = null;

    // ✅ تأكد إذا في body
    if (response.status === 201) {
      newUser = await response.json();
    }

    // fallback لو ما رجع body
    if (!newUser) {
      await loadUsers(); // إعادة تحميل من السيرفر
    } else {
      Users.push(newUser);
      renderTable();
    }

    showToast("User added successfully", "success");

    // تنظيف الحقول
    document.getElementById("userName").value = "";
    document.getElementById("userPhone").value = "";
    document.getElementById("password").value = "";
  } catch (error) {
    console.error(error);
    showToast("Error adding user", "error");
  }
  closeModal();
}

async function updateUser(userID) {
  const updatedUser = {
    userID: userID,
    name: document.getElementById("userName").value,
    phone: document.getElementById("userPhone").value,
    password: document.getElementById("password").value,
  };
  if (!updatedUser.name || !updatedUser.phone || !updatedUser.password) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch(`https://localhost:7274/api/Users/${userID}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(updatedUser),
    });

    if (!response.ok) {
      throw new Error("Update failed");
    }

    const index = Users.findIndex((u) => u.userID === userID);
    if (index !== -1) {
      Users[index] = updatedUser;
    }

    closeModal();
    loadUsers();
    showToast("User updated successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Error updating user", "error");
  }
}

async function deleteUser(id) {
  const confirmed = confirm(`Are you sure you want to delete User ID = ${id}?`);
  if (!confirmed) return;

  try {
    const response = await fetch(`https://localhost:7274/api/Users/${id}`, {
      method: "DELETE",
    });

    if (!response.ok) {
      throw new Error("Failed to delete");
    }

    await loadUsers();

    // customers = customers.filter(c => c.customerID !== id);
    // renderTable();

    showToast("User deleted successfully", "success");
  } catch (error) {
    console.error(error);
    showToast(
      "User was not deleted because it has data linked to it.",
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

UserForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const userID = document.getElementById("userID").value;

  if (userID > 0) {
    updateUser(userID);
  } else {
    addNewUser();
  }

  //closeModal();
});

searchInput.addEventListener("input", (e) => {
  const term = e.target.value.toLowerCase();
  const filtered = Users.filter((u) => u.name.toLowerCase().includes(term));
  renderTable(filtered);
});

loadUsers();
