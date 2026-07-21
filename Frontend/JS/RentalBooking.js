const API_BASE = "https://localhost:7274/api/RentalBookings";
const LIST_URL = `${API_BASE}/All`;

let bookings = [];

let apartment;

let updatedMode = false;
const tableBody = document.getElementById("bookingTableBody");
const emptyState = document.getElementById("emptyState");
const searchInput = document.getElementById("searchBooking");
const modal = document.getElementById("bookingModal");
const bookingForm = document.getElementById("bookingForm");
const modalTitle = document.getElementById("modalTitle");

function renderTable(data = bookings) {
  tableBody.innerHTML = "";
  if (data.length === 0) {
    emptyState.style.display = "flex";
    return;
  }
  emptyState.style.display = "none";

  data.forEach((b) => {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td style="font-weight: 500;">${b.bookingID}</td>
      <td style="font-weight: 500;">${b.customerID}</td>
      <td style="font-weight: 500;">${b.apartmentID}</td>
      <td style="font-weight: 500;">${new Date(b.endDate).toLocaleDateString()}</td>
      <td style="font-weight: 500;">${b.initialTotalDueAmount}</td>
      <td style="font-weight: 500;">${b.periodFee}</td>
      <td style="font-weight: 500;">${b.paymentDetails}</td>
      <td style="font-weight: 500;">${b.isActive}</td>
      <td class="actions-cell">
        <div class="action-btns">
          <button onclick="openModal(${b.bookingID})" class="btn-ghost edit">
            <span class="material-symbols-outlined">edit</span>
          </button>
          <button onclick="openModal(${b.bookingID})" class="btn-ghost edit">
            <span class="material-symbols-outlined">edit</span>
          </button>
          <button onclick="deleteBooking(${b.bookingID})" class="btn-ghost delete">
            <span class="material-symbols-outlined">delete</span>
          </button>
        </div>
      </td>
    `;
    tableBody.appendChild(row);
  });
}

function renderApartmentCard(apt) {
  const container = document.getElementById("apartmentCardContainer");
  const display = document.getElementById("apartmentDisplaySection");
  display.classList.remove("hidden");

  const statusStyle = apt.isAvailable
    ? "background-color: var(--tertiary-fixed); color: var(--on-tertiary-fixed);"
    : "background-color: #ffdad6; color: #93000a;";

  container.innerHTML = `
                <div class="apt-card">
                    <div class="apt-img">
                        <img src="https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&q=80&w=200">
                    </div>
                    <div class="apt-details">
                        <div style="display: flex; justify-content: space-between; align-items: flex-start;">
                            <div>
                                <h4 class="apt-title"> BULDING: #${apt.buildingID}</h4>
                                <p class="apt-meta">APARTMENT: #${apt.apartmentID} • ${apt.sizeM2} M</p>
                            </div>
                            <span class="badge" style="${statusStyle}">${apt.isAvailable ? "Available" : "Not Available"}</span>
                        </div>
                        <div class="apt-stats">
                            <div>
                                <span class="apt-stat-label">Rent</span>
                                <p class="apt-stat-val">$${apt.rentPricePerMonth.toLocaleString()} </p>
                                
                                <p class="apt-stat-val">$${apt.rentPricePerDay.toLocaleString()} </p>
                            </div>
                            <div>
                                <span class="apt-stat-label">Beds</span>
                                <p class="apt-stat-val">${apt.bedrooms}</p>
                            </div>
                            <div>
                                <span class="apt-stat-label">Baths</span>
                                <p class="apt-stat-val">${apt.bathrooms}</p>
                            </div>
                        </div>
                        <div class="amenities-row">
      ${
        apartment.hasBalcony
          ? `
        <div class="amenity-icon">
          <span class="material-symbols-outlined" style="font-size: 1.125rem;">balcony</span>
        </div>`
          : ""
      }
      ${
        apartment.furnished
          ? `
        <div class="amenity-icon">
          <span class="material-symbols-outlined" style="font-size: 1.125rem;">weekend</span>
        </div>`
          : ""
      }
      ${
        apartment.hasInternet
          ? `
        <div class="amenity-icon">
          <span class="material-symbols-outlined" style="font-size: 1.125rem;">wifi</span>
        </div>`
          : ""
      }
      ${
        apartment.parking
          ? `
        <div class="amenity-icon">
          <span class="material-symbols-outlined" style="font-size: 1.125rem;">local_parking</span>
        </div>`
          : ""
      }
      ${
        apartment.elevator
          ? `
        <div class="amenity-icon">
          <span class="material-symbols-outlined" style="font-size: 1.125rem;">elevator</span>
        </div>`
          : ""
      }
    </div>
                    </div>
                </div>
            `;
}

function openModal(id = 0) {
  modal.classList.add("active");
  if (!id) {
    modalTitle.textContent = "Add New Booking";
    bookingForm.reset();
    document.getElementById("bookingID").value = "";
    const today = new Date().toISOString().split("T")[0];
    document.getElementById("startDate").value = today;

    updatedMode = false;
  } else {
    updatedMode = true;

    modalTitle.textContent = "Edit Booking";
    const b = bookings.find((bk) => bk.bookingID === id);
    if (b) {
      document.getElementById("bookingID").value = b.bookingID;
      document.getElementById("userID").value = b.userID;
      document.getElementById("customerID").value = b.customerID;
      document.getElementById("apartmentID").value = b.apartmentID;
      document.getElementById("startDate").value = new Date(b.startDate)
        .toISOString()
        .split("T")[0];
      document.getElementById("endDate").value = new Date(b.endDate)
        .toISOString()
        .split("T")[0];
      document.getElementById("initialTotalDueAmount").value =
        b.initialTotalDueAmount;
      document.getElementById("initialCheckNotes").value = b.initialCheckNotes;
      document.getElementById("bookingType").value = b.bookingType;
      document.getElementById("periodFee").value = b.periodFee;
      document.getElementById("rentalPrice").value = b.rentalPrice;
      document.getElementById("paymentDetails").value = b.paymentDetails;

      searchApartmentById();
      document.getElementById("bookingForm").classList.remove("opacity-40");
    }
  }
}

function closeModal() {
  document.getElementById("userID").value = "";
  document.getElementById("customerID").value = "";
  document.getElementById("apartmentID").value = "";
  document.getElementById("startDate").value = "";
  document.getElementById("endDate").value = "";
  document.getElementById("initialTotalDueAmount").value = "";
  document.getElementById("initialCheckNotes").value = "";
  document.getElementById("bookingType").value = "";
  document.getElementById("periodFee").value = "";
  document.getElementById("paymentDetails").value = "";

  document.getElementById("apartmentCardContainer").innerHTML = "";
  document.getElementById("apartmentDisplaySection").classList.add("hidden");

  modal.classList.remove("active");
}

async function searchApartmentById() {
  try {
    const id = document
      .getElementById("apartmentID")
      .value.trim()
      .toUpperCase();

    apartment = await apiFetch(`https://localhost:7274/api/Apartments/${id}`, {
      method: "GET",
    });

    console.log(apartment);
    if (apartment) {
      renderApartmentCard(apartment);

      if (updatedMode) return;

      if (apartment.isAvailable) {
        document.getElementById("bookingForm").classList.remove("opacity-40");
        showToast("Apartment verified and available.", "success");
      } else {
        document.getElementById("bookingForm").classList.add("opacity-40");
        showToast("This unit is currently occupied.", "fail");
      }
    } else {
      document
        .getElementById("apartmentDisplaySection")
        .classList.add("hidden");
      document.getElementById("bookingForm").classList.add("opacity-40");
      showToast("Apartment ID not found.", "fail");
    }
  } catch (e) {
    showToast(`❌ Failed to load Apartment: ${e.message}`);
  }
}

async function addNewBooking() {
  const booking = {
    userID: document.getElementById("userID").value,
    customerID: document.getElementById("customerID").value,
    apartmentID: document.getElementById("apartmentID").value,
    startDate: document.getElementById("startDate").value,
    endDate: document.getElementById("endDate").value,
    initialTotalDueAmount: document.getElementById("initialTotalDueAmount")
      .value,
    initialCheckNotes: document.getElementById("initialCheckNotes").value,
    bookingType: document.getElementById("bookingType").value,
    periodFee: document.getElementById("periodFee").value,
    paymentDetails: document.getElementById("paymentDetails").value,
    rentalPrice: document.getElementById("rentalPrice").value,
  };

  try {
    const response = await fetch(API_BASE, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(booking),
    });

    if (!response.ok) throw new Error("Failed to add booking");

    let newBooking = null;
    if (response.status === 201) newBooking = await response.json();

    if (!newBooking) {
      await loadBookings();
    } else {
      bookings.push(newBooking);
      renderTable();
    }

    showToast("Booking added successfully", "success");
    bookingForm.reset();
  } catch (error) {
    console.error(error);
    showToast("Error adding booking", "fail");
  }
}

async function updateBooking(id) {
  const updatedBooking = {
    bookingID: id,
    userID: document.getElementById("userID").value,
    customerID: document.getElementById("customerID").value,
    apartmentID: document.getElementById("apartmentID").value,
    startDate: document.getElementById("startDate").value,
    endDate: document.getElementById("endDate").value,
    initialTotalDueAmount: document.getElementById("initialTotalDueAmount")
      .value,
    initialCheckNotes: document.getElementById("initialCheckNotes").value,
    bookingType: document.getElementById("bookingType").value,
    periodFee: document.getElementById("periodFee").value,
    paymentDetails: document.getElementById("paymentDetails").value,
    rentalPrice: document.getElementById("rentalPrice").value,
  };

  try {
    const response = await fetch(`${API_BASE}/${id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(updatedBooking),
    });

    if (!response.ok) throw new Error("Update failed");

    const index = bookings.findIndex((b) => b.bookingID === id);
    if (index !== -1) bookings[index] = updatedBooking;

    await loadBookings();
    showToast("Booking updated successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Error updating booking", "fail");
  }
}

async function deleteBooking(id) {
  const confirmed = confirm(
    `Are you sure you want to delete booking ID = ${id}?`,
  );
  if (!confirmed) return;

  try {
    const response = await fetch(`${API_BASE}/${id}`, { method: "DELETE" });
    if (!response.ok) throw new Error("Failed to delete");

    await loadBookings();
    showToast("Booking deleted successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Booking was not deleted because it has linked data.", "error");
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

async function loadBookings() {
  try {
    const data = await apiFetch(LIST_URL, { method: "GET" });
    bookings = data.map((b) => ({
      bookingID: b.bookingID,
      userID: b.userID,
      customerID: b.customerID,
      apartmentID: b.apartmentID,
      startDate: b.startDate,
      endDate: b.endDate,
      initialTotalDueAmount: b.initialTotalDueAmount,
      initialCheckNotes: b.initialCheckNotes,
      bookingType: b.bookingType,
      periodFee: b.periodFee,
      rentalPrice: b.rentalPrice,
      paymentDetails: b.paymentDetails,
      isActive: b.isActive,
    }));
    renderTable();
    showToast("✅ Loaded bookings");
  } catch (e) {
    showToast(`❌ Failed to load bookings: ${e.message}`);
  }
}

bookingForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const id = document.getElementById("bookingID").value;
  if (id > 0) updateBooking(id);
  else addNewBooking();
  closeModal();
});

searchInput.addEventListener("input", (e) => {
  const term = e.target.value.toLowerCase();
  const filtered = bookings.filter((b) =>
    b.initialCheckNotes.toLowerCase().includes(term),
  );
  renderTable(filtered);
});

document.getElementById("endDate").addEventListener("change", (e) => {
  const endDate = new Date(e.target.value);
  const startDate = new Date(document.getElementById("startDate").value);
  const periodFee = document.getElementById("periodFee");
  const bookingType = document.getElementById("bookingType");

  if (bookingType.value === "1") {
    const diffMonths =
      (endDate.getFullYear() - startDate.getFullYear()) * 12 +
      (endDate.getMonth() - startDate.getMonth());
    console.log(diffMonths);
    periodFee.value = apartment.rentPricePerMonth * diffMonths;
  } else {
    const diffTime = endDate - startDate;
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    console.log(diffTime);
    periodFee.value = apartment.rentPricePerDay * diffDays;
  }
});

document.getElementById("bookingType").addEventListener("change", (e) => {
  bookingType = document.getElementById("bookingType").value;
  if ((bookingType = 1))
    document.getElementById("rentalPrice").value = apartment.rentPricePerDay;
  else
    document.getElementById("rentalPrice").value = apartment.rentPricePerMonth;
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

loadBookings();
