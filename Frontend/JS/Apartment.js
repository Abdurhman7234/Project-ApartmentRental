const API_BASE = "https://localhost:7274/api/Apartments";
const LIST_URL = `${API_BASE}/All`;

let Apartments = [];

const grid = document.getElementById("apartmentsGrid");
const empty = document.getElementById("emptyState");
const modal = document.getElementById("modalBackdrop");
const apartmentForm = document.getElementById("apartmentForm");
const modalTitle = document.getElementById("modalTitle");

function renderApartments(data = Apartments) {
  grid.innerHTML = "";

  if (data.length === 0) {
    grid.style.display = "none";
    empty.style.display = "block";
    return;
  }

  grid.style.display = "grid";
  empty.style.display = "none";

  data.forEach((apt) => {
    const card = document.createElement("div");
    card.className = "apartment-card";
    card.innerHTML = `
                    <div class="card-image">
                        <img src="https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?auto=format&fit=crop&q=80&w=800" alt="Apartment">
                        <span class="badge ${apt.isAvailable ? "badge-available" : "badge-rented"}">${apt.isAvailable ? "Available" : "Not Available"}</span>
                        <div class="card-actions">
                            <button class="action-btn edit-btn" onclick="openModal(${apt.apartmentID})"><span class="material-symbols-outlined">edit</span></button>
                            <button class="action-btn delete-btn" onclick="deleteApartment(${apt.apartmentID})"><span class="material-symbols-outlined">delete</span></button>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="card-header">
                            <div>
                                <h4 class="card-title">Apartment #${apt.apartmentID}</h4>
                                <p class="card-subtitle">Building: ${apt.buildingID}</p>
                            </div>
                            <div class="card-price-container">
                                <p class="card-price">$${apt.rentPricePerMonth}</p>
                                <p class="card-price-label">Per Month</p>
                                <p class="card-price">$${apt.rentPricePerDay}</p>
                                <p class="card-price-label">Per Day</p>
                            </div>
                        </div>
                        <p class="card-desc">${apt.description || "No description"}</p>
                        <div class="card-specs">
                            <div class="spec-item"><span class="material-symbols-outlined">bed</span> ${apt.bedrooms || 2}</div>
                            <div class="spec-item"><span class="material-symbols-outlined">bathtub</span> ${apt.bathrooms || 1}</div>
                            <div class="spec-item"><span class="material-symbols-outlined">straighten</span> ${apt.sizeM2}m²</div>
                        </div>
                        <div class="card-footer">
                            ${apt.hasInternet ? '<span class="material-symbols-outlined amenity-icon">wifi</span>' : ""}
                            ${apt.parking ? '<span class="material-symbols-outlined amenity-icon">directions_car</span>' : ""}
                            ${apt.hasBalcony ? '<span class="material-symbols-outlined amenity-icon">deck</span>' : ""}
                            ${apt.elevator ? '<span class="material-symbols-outlined amenity-icon">elevator</span>' : ""}
                        </div>
                    </div>
                `;
    grid.appendChild(card);
  });
}

function filterApartments() {
  const query = document.getElementById("globalSearch").value.toLowerCase();
  const filtered = apartments.filter(
    (apt) =>
      apt.description.toLowerCase().includes(query) ||
      apt.buildingId.toLowerCase().includes(query) ||
      apt.typeId.toLowerCase().includes(query),
  );
  renderApartments(filtered);
}

function openModal(apartmentID = 0) {
  modal.classList.add("active");

  if (!apartmentID) {
    modalTitle.textContent = "Add New Apartment";
    apartmentForm.reset();
    document.getElementById("apartmentId").value = "";
  } else {
    modalTitle.textContent = "Edit Apartment";
    const apartment = Apartments.find((a) => a.apartmentID === apartmentID);
    if (apartment) {
      document.getElementById("apartmentID").value = apartment.apartmentID;
      document.getElementById("buildingID").value = apartment.buildingID;
      document.getElementById("typeID").value = apartment.typeID;
      document.getElementById("sizeM2").value = apartment.sizeM2;
      document.getElementById("rentPricePerMonth").value =
        apartment.rentPricePerMonth;
      document.getElementById("rentPricePerDay").value =
        apartment.rentPricePerDay;
      document.getElementById("description").value = apartment.description;
      document.getElementById("isAvailable").value = apartment.isAvailable;
      document.getElementById("bedrooms").value = apartment.bedrooms;
      document.getElementById("bathrooms").value = apartment.bathrooms;
      document.getElementById("hasBalcony").value = apartment.hasBalcony;
      document.getElementById("furnished").value = apartment.furnished;
      document.getElementById("hasInternet").value = apartment.hasInternet;
      document.getElementById("parking").value = apartment.parking;
      document.getElementById("elevator").value = apartment.elevator;
    }
  }
}

function closeModal() {
  modal.classList.remove("active");
  apartmentForm.reset();
  document.getElementById("apartmentID").value = "";
  modalTitle.textContent = "Add New Apartment";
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

async function loadApartments() {
  try {
    const data = await apiFetch(LIST_URL, { method: "GET" });

    Apartments = data.map((a) => ({
      apartmentID: a.apartmentID,
      buildingID: a.buildingID,
      typeID: a.typeID,
      sizeM2: a.sizeM2,
      rentPricePerMonth: a.rentPricePerMonth,
      rentPricePerDay: a.rentPricePerDay,
      isAvailable: a.isAvailable,
      bedrooms: a.bedrooms,
      bathrooms: a.bathrooms,
      hasBalcony: a.hasBalcony,
      furnished: a.furnished,
      hasInternet: a.hasInternet,
      parking: a.parking,
      elevator: a.elevator,
      notes: a.notes,
      description: a.description,
    }));

    renderApartments();
    showToast("✅ Loaded Apartments");
  } catch (e) {
    showToast(`❌ Failed to load Apartments: ${e.message}`, "fail");
  } finally {
    //setLoading(false);
    //UI.btnReload.disabled = false;
  }
}

async function addNewApartment() {
  const Apartment = {
    buildingID: document.getElementById("buildingID").value,
    typeID: document.getElementById("typeID").value,
    sizeM2: parseFloat(document.getElementById("sizeM2").value),
    rentPricePerMonth: parseFloat(
      document.getElementById("rentPricePerMonth").value,
    ),
    rentPricePerDay: parseFloat(
      document.getElementById("rentPricePerDay").value,
    ),
    isAvailable: document.getElementById("isAvailable").checked,
    bedrooms: parseInt(document.getElementById("bedrooms").value),
    bathrooms: parseInt(document.getElementById("bathrooms").value),
    hasBalcony: document.getElementById("hasBalcony").checked,
    furnished: document.getElementById("furnished").checked,
    hasInternet: document.getElementById("hasInternet").checked,
    parking: document.getElementById("parking").checked,
    elevator: document.getElementById("elevator").checked,
    description: document.getElementById("description").value,
    notes: "fafa",
  };

  if (
    !Apartment.buildingID ||
    !Apartment.typeID ||
    !Apartment.sizeM2 ||
    !Apartment.rentPricePerMonth ||
    !Apartment.rentPricePerDay ||
    !Apartment.bedrooms ||
    !Apartment.bathrooms
  ) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch("https://localhost:7274/api/Apartments", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(Apartment),
    });

    if (!response.ok) {
      throw new Error("Failed to add Apartment");
    }

    let newApartment = null;

    // ✅ تأكد إذا في body
    if (response.status === 201) {
      newUser = await response.json();
    }

    if (!newApartment) {
      await loadApartments();
    } else {
      Apartments.push(newApartment);
      renderTable();
    }

    showToast("Apartment added successfully", "success");

    document.getElementById("apartmentID").value = "";
    document.getElementById("buildingID").value = "";
    document.getElementById("typeID").value = "";
    document.getElementById("sizeM2").value = "";
    document.getElementById("rentPricePerMonth").value = "";
    document.getElementById("rentPricePerDay").value = "";
    document.getElementById("description").value = "";
    document.getElementById("isAvailable").value = "";
    document.getElementById("bedrooms").value = "";
    document.getElementById("bathrooms").value = "";
    document.getElementById("hasBalcony").value = "";
    document.getElementById("furnished").value = "";
    document.getElementById("hasInternet").value = "";
    document.getElementById("parking").value = "";
    document.getElementById("elevator").value = "";
  } catch (error) {
    console.error(error);
    showToast("Error adding user", "error");
  }
  closeModal();
}

async function updateApartment(apartmentID) {
  const updatedApartment = {
    apartmentID: apartmentID,
    buildingID: document.getElementById("buildingID").value,
    typeID: document.getElementById("typeID").value,
    sizeM2: parseFloat(document.getElementById("sizeM2").value),
    rentPricePerMonth: parseFloat(
      document.getElementById("rentPricePerMonth").value,
    ),
    rentPricePerDay: parseFloat(
      document.getElementById("rentPricePerDay").value,
    ),
    isAvailable: document.getElementById("isAvailable").checked,
    bedrooms: parseInt(document.getElementById("bedrooms").value),
    bathrooms: parseInt(document.getElementById("bathrooms").value),
    hasBalcony: document.getElementById("hasBalcony").checked,
    furnished: document.getElementById("furnished").checked,
    hasInternet: document.getElementById("hasInternet").checked,
    parking: document.getElementById("parking").checked,
    elevator: document.getElementById("elevator").checked,
    description: document.getElementById("description").value,
    notes: "fafa",
  };

  if (
    !updatedApartment.buildingID ||
    !updatedApartment.typeID ||
    !updatedApartment.sizeM2 ||
    !updatedApartment.rentPricePerMonth ||
    !updatedApartment.rentPricePerDay ||
    !updatedApartment.bedrooms ||
    !updatedApartment.bathrooms
  ) {
    showToast("Please fill required fields", "warning");
    return;
  }

  try {
    const response = await fetch(
      `https://localhost:7274/api/Apartments/${apartmentID}`,
      {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(updatedApartment),
      },
    );

    if (!response.ok) throw new Error("Update failed");

    const index = Apartments.findIndex((a) => a.id === apartmentID);
    if (index !== -1) {
      Apartments[index] = {
        ...Apartments[index],
        ...updatedApartment,
      };
    }

    closeModal();
    loadApartments();
    showToast("Apartment updated successfully", "success");
  } catch (error) {
    console.error(error);
    showToast("Error updating Apartment", "error");
  }
}

async function deleteApartment(apartmentID) {
  const confirmed = confirm(
    `Are you sure you want to delete Apartment ID = ${apartmentID}?`,
  );
  if (!confirmed) return;

  try {
    const response = await fetch(
      `https://localhost:7274/api/Apartments/${apartmentID}`,
      {
        method: "DELETE",
      },
    );

    if (!response.ok) {
      throw new Error("Failed to delete");
    }

    await loadApartments();

    // customers = customers.filter(c => c.customerID !== id);
    // renderTable();

    showToast("Apartment deleted successfully", "success");
  } catch (error) {
    console.error(error);
    showToast(
      "Apartment was not deleted because it has data linked to it.",
      "error",
    );
  }
}

function saveApartment() {
  const apartmentID = document.getElementById("apartmentID").value;

  if (apartmentID > 0) {
    updateApartment(apartmentID);
  } else {
    addNewApartment();
  }

  //closeModal();
}

function showToast(msg) {
  const toast = document.createElement("div");
  toast.className = "toast";
  toast.innerHTML = `<span class="material-symbols-outlined">check_circle</span> ${msg}`;
  document.getElementById("toastContainer").appendChild(toast);
  setTimeout(() => toast.remove(), 3000);
}

window.onload = () => loadApartments();
