const API_BASE_URL = "https://localhost:7089"; 

const loginForm = document.getElementById("loginForm");
const messageEl = document.getElementById("message");

loginForm.addEventListener("submit", async (e) => {
  e.preventDefault();

  const email = document.getElementById("email").value.trim();
  const password = document.getElementById("password").value;

  messageEl.textContent = "جاري تسجيل الدخول...";
  messageEl.style.color = "#444";

  try {
    const response = await fetch(`${API_BASE_URL}/api/Auth/login`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({ email, password })
    });

    const data = await response.json().catch(() => ({}));

    if (!response.ok) {
      messageEl.textContent = data.message || "بيانات الدخول غير صحيحة";
      messageEl.style.color = "#c62828";
      return;
    }

    const token = data.token || data.Token || data.accessToken;
    if (token) {
      localStorage.setItem("jwtToken", token);
    }

    messageEl.textContent = "تم تسجيل الدخول بنجاح وحفظ التوكن!";
    messageEl.style.color = "#2e7d32";
  } catch (err) {
    messageEl.textContent = "تعذر الاتصال بالـ API (تأكدي أن المشروع شغال و CORS مفعّل)";
    messageEl.style.color = "#c62828";
  }
});