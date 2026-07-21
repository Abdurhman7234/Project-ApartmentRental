const API_BASE = "https://localhost:7274/api/Users";
const LIST_URL = `${API_BASE}/All`;

const UserID = document.getElementById("UserID");
const Password = document.getElementById("Password");
const Form = document.getElementById("loginForm");

async function apiFetch(url, options = {}) {
  const token = localStorage.getItem("token");

  const res = await fetch(url, {
    headers: {
      "Content-Type": "application/json",
      ...(token && { Authorization: "Bearer " + token }),
      ...(options.headers || {}),
    },
    ...options,
  });

  if (!res.ok) throw new Error(`HTTP ${res.status}`);

  const text = await res.text();
  return text ? JSON.parse(text) : null;
}

async function login() {
  const userID = document.getElementById("UserID").value;
  const password = document.getElementById("Password").value;

  try {
    const response = await apiFetch("http://localhost:5170/api/Users/Login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        userID: parseInt(userID),
        password: password,
      }),
    });

    // التحقق من أن الاستجابة صحيحة
    if (!response || response.error) {
      throw new Error(response?.error || "Invalid login response");
    }

    // تخزين بيانات المستخدم
    localStorage.setItem("user", JSON.stringify(response));

    // الانتقال للداشبورد
    window.location.href = "Dashboard.html";
  } catch (err) {
    alert("Login failed: " + err.message);
  }
}

async function getProfile() {
  const token = localStorage.getItem("token");

  const res = await fetch("https://localhost:5001/api/auth/profile", {
    headers: {
      Authorization: "Bearer " + token,
    },
  });

  console.log(await res.text());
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
