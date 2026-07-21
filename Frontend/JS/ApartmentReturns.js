const API_BASE = "https://localhost:7274/api/ApartmentReturns";
const LIST_URL = `${API_BASE}/All`;

let returns = [];

let booking;

let updatedMode = false;
const tableBody = document.getElementById("returnTableBody");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchReturn");
const modal = document.getElementById("modal");
const returnForm = document.getElementById("returnForm");
const modalTitle = document.getElementById("modalTitle");

function renderTable(data = returns) {
  tableBody.innerHTML = "";
  if (data.length === 0) {
    emptyState.style.display = "flex";
    return;
  }
  emptyState.style.display = "none";

  data.forEach((r) => {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td style="font-weight: 500;">${r.returnID}</td>
      <td style="font-weight: 500;">${r.bookingID}</td>
      <td style="font-weight: 500;">${new Date(r.actualReturnDate).toLocaleDateString()}</td>
      <td style="font-weight: 500;">${r.finalCheckNotes ?? "non"}</td>
      <td style="font-weight: 500;">${r.additionalCharges}</td> 
      <td style="font-weight: 500;">${r.actualTotalDueAmount}</td>
      <td style="font-weight: 500;">${r.totalRemaining}</td>
      <td style="font-weight: 500;">${r.totalRefundedAmount}</td>
      <td style="font-weight: 500;">${r.userID}</td>
      <td class="actions-cell">
        <div class="action-btns">
          <button onclick="openModal(${r.returnID})" class="btn-ghost edit">
            <span class="material-symbols-outlined">edit</span>
          </button>
          <button onclick="deleteReturn(${r.returnID})" class="btn-ghost delete">
            <span class="material-symbols-outlined">delete</span>
          </button>
        </div>
      </td>
    `;
    tableBody.appendChild(row);
  });
}

function renderBookingCard() {
  document.getElementById("search-prompt").classList.add("hidden");
  document
    .getElementById("booking-card-placeholder")
    .classList.remove("hidden");
  document.getElementById("returnForm").classList.remove("hidden");
}

function openModal(id = 0) {
  modal.classList.remove("modal-hidden");
  if (!id) {
    modalTitle.textContent = "Add New Return";
    returnForm.reset();
    document.getElementById("returnID").value = "";
    const today = new Date().toISOString().split("T")[0];
    document.getElementById("actualReturnDate").value = today;

    updatedMode = false;
  } else {
    updatedMode = true;

    modalTitle.textContent = "Edit Return";
    const r = returns.find((r) => r.returnID === id);
    if (r) {
      document.getElementById("returnID").value = r.returnID;
      document.getElementById("bookingID").value = r.bookingID;
      document.getElementById("actualReturnDate").value = new Date(
        r.actualReturnDate,
      )
        .toISOString()
        .split("T")[0];
      document.getElementById("finalCheckNotes").value = r.finalCheckNotes;
      document.getElementById("additionalCharges").value = r.additionalCharges;
      document.getElementById("refundAmount").value = r.refundAmount;
      document.getElementById("userID").value = r.UserID;

      searchApartmentById();
    }
  }
}

function closeModal() {
  modal.classList.add("modal-hidden");
  document.getElementById("search-prompt").classList.remove("hidden");
  document.getElementById("booking-card-placeholder").classList.add("hidden");
  document.getElementById("returnForm").classList.add("hidden");
  document.getElementById("searchBookingID").value = "";

  document.getElementById("returnID").value = "";
  document.getElementById("userID").value = "";
  document.getElementById("customerID").value = "";
  document.getElementById("bookingID").value = "";
  document.getElementById("refundAmount").value = "";
  document.getElementById("actualReturnDate").value = "";
  document.getElementById("finalCheckNotes").value = "";
  document.getElementById("additionalCharges").value = "";
  document.getElementById("paymentDetails").value = "";
}

async function searchBookingById() {
  const searchID = document
    .getElementById("searchBookingID")
    .value.toUpperCase()
    .trim();
  try {
    booking = await apiFetch(
      `https://localhost:7274/api/RentalBookings/${searchID}`,
      {
        method: "GET",
      },
    );
    if (!booking) {
      showToast("Booking ID not found in system", "fail");
    }

    if (booking.isActive) {
      document.getElementById("apartmentID").innerText = booking.apartmentID;
      document.getElementById("bookingID").innerText = booking.bookingID;
      document.getElementById("customerID").innerText = booking.customerID;
      document.getElementById("initialTotalDueAmount").innerText =
        booking.initialTotalDueAmount;
      document.getElementById("paymentDetails").innerText =
        booking.paymentDetails;
      document.getElementById("card-rent").innerText = booking.periodFee;
      document.getElementById("card-dates").innerText =
        `${new Date(booking.startDate).toISOString().split("T")[0]} — ${new Date(booking.endDate).toISOString().split("T")[0]}`;

      renderBookingCard();
      showToast("Booking data synchronized", "success");
    } else {
      showToast("Booking is Arady Returned!", "fail");
    }
  } catch (e) {
    showToast(`Booking With ID : ${searchID} Not Found `, "fail");
  }
}

async function addNewReturn() {
  const Return = {
    bookingID: document.getElementById("searchBookingID").value,
    actualReturnDate: document.getElementById("actualReturnDate").value, // بدون new Date()
    finalCheckNotes: document.getElementById("finalCheckNotes").value,
    additionalCharges: parseFloat(
      document.getElementById("additionalCharges").value,
    ),
    actualTotalDueAmount: parseFloat(
      document.getElementById("actualTotalDueAmount").value,
    ),
    totalRemaining: parseFloat(document.getElementById("totalRemaining").value),
    totalRefundedAmount: parseFloat(
      document.getElementById("totalRefundedAmount").value,
    ),
    userID: document.getElementById("userID").value,
  };

  console.log(Return);
  try {
    const response = await fetch(API_BASE, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(Return),
    });

    if (!response.ok) throw new Error("Failed to add Return");

    let newReturn = null;
    if (response.status === 201) newReturn = await response.json();

    if (!newReturn) {
      await loadReturns();
    } else {
      Returns.push(newReturn);
      renderTable();
    }

    showToast("Return added successfully", "success");
    ReturnForm.reset();
  } catch (error) {
    console.error(error);
    showToast("Error adding Return", "fail");
  }
}

async function updateReturn(id) {
  const updatedReturn = {
    ReturnID: id,
    userID: document.getElementById("userID").value,
    customerID: document.getElementById("customerID").value,
    apartmentID: document.getElementById("apartmentID").value,
    startDate: document.getElementById("startDate").value,
    endDate: document.getElementById("endDate").value,
    initialTotalDueAmount: document.getElementById("initialTotalDueAmount")
      .value,
    initialCheckNotes: document.getElementById("initialCheckNotes").value,
    ReturnType: document.getElementById("ReturnType").value,
    periodFee: document.getElementById("periodFee").value,
    paymentDetails: document.getElementById("paymentDetails").value,
  };

  try {
    const response = await fetch(`${API_BASE}/${id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(updatedReturn),
    });

    if (!response.ok) throw new Error("Update failed");

    const index = Returns.findIndex((b) => b.ReturnID === id);
    if (index !== -1) Returns[index] = updatedReturn;

    await loadReturns();
    showToast("Return updated successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Error updating Return", "fail");
  }
}

async function deleteReturn(id) {
  const confirmed = confirm(
    `Are you sure you want to delete Return ID = ${id}?`,
  );
  if (!confirmed) return;

  try {
    const response = await fetch(`${API_BASE}/${id}`, { method: "DELETE" });
    if (!response.ok) throw new Error("Failed to delete");

    await loadReturns();
    showToast("Return deleted successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Return was not deleted because it has linked data.", "error");
  }
}

async function apiFetch(url, options = {}) {
  const res = await fetch(url, {
    headers: { "Content-Type": "application/json", ...(options.headers || {}) },
    ...options,
  });
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  const text = await res.text();
  return text ? JSON.parse(text) : null;
}

async function loadReturns() {
  try {
    const data = await apiFetch(LIST_URL, { method: "GET" });
    returns = data.map((r) => ({
      returnID: r.returnID,
      bookingID: r.bookingID,
      actualReturnDate: r.actualReturnDate,
      finalCheckNotes: r.finalCheckNotes,
      additionalCharges: r.additionalCharges,
      actualTotalDueAmount: r.actualTotalDueAmount,
      totalRemaining: r.totalRemaining,
      totalRefundedAmount: r.totalRefundedAmount,
      userID: r.userID,
    }));
    renderTable();
    showToast("✅ Loaded Returns");
  } catch (e) {
    showToast(`❌ Failed to load Returns: ${e.message}`);
  }
}

function calculateRentalPrice() {
  const actualReturnDate = new Date(
    document.getElementById("actualReturnDate").value,
  );
  const startDate = new Date(booking.startDate); // تحويل النص إلى Date
  const diffDays = Math.ceil(
    (actualReturnDate - startDate) / (1000 * 60 * 60 * 24),
  );

  const additionalCharges =
    parseFloat(document.getElementById("additionalCharges").value) || 0;
  const rentalPrice = parseFloat(booking.rentalPrice) || 0;
  const initialTotalDueAmount = parseFloat(booking.initialTotalDueAmount) || 0;

  const actualTotalDueAmount = document.getElementById("actualTotalDueAmount");
  const totalRefundedAmount = document.getElementById("totalRefundedAmount");
  const totalRemaining = document.getElementById("totalRemaining");

  console.log(diffDays);

  if (booking.bookingType === 2) {
    // يومي
    actualTotalDueAmount.value = diffDays * rentalPrice + additionalCharges;
  } else if (booking.bookingType === 1) {
    // شهري
    const diffMonths = Math.ceil(diffDays / 30);
    actualTotalDueAmount.value = diffMonths * rentalPrice + additionalCharges;
  }

  const diffDueAmount = actualTotalDueAmount.value - initialTotalDueAmount;

  if (diffDueAmount > 0) {
    totalRemaining.value = diffDueAmount;
    totalRefundedAmount.value = 0;
  } else if (diffDueAmount < 0) {
    totalRemaining.value = 0;
    totalRefundedAmount.value = Math.abs(diffDueAmount);
  } else {
    totalRemaining.value = 0;
    totalRefundedAmount.value = 0;
  }
}

returnForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const id = document.getElementById("returnID").value;
  if (id > 0) updateReturn(id);
  else addNewReturn();
  //closeModal();
});

searchInput.addEventListener("input", (e) => {
  const term = e.target.value.toLowerCase();
  const filtered = returns.filter((b) =>
    b.initialCheckNotes.toLowerCase().includes(term),
  );
  renderTable(filtered);
});

document.getElementById("additionalCharges").addEventListener("change", (e) => {
  calculateRentalPrice();
});

document.getElementById("actualReturnDate").addEventListener("change", (e) => {
  calculateRentalPrice();
});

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

loadReturns();
