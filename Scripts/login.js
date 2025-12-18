async function loginUser() {
    const email = document.getElementById("loginEmail").value;
    const password = document.getElementById("loginPassword").value;

    try {
        const res = await fetch("/Auth/DoLogin", {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            credentials: "same-origin",
            body: `email=${encodeURIComponent(email)}&password=${encodeURIComponent(password)}`
        });

        const data = await res.json();

        if (!data.success) {
            alert(data.message || "Login failed!");
            return false;
        }

        // ✅ Sync with localStorage as UI still uses it
        localStorage.setItem("loggedIn", "true");
        localStorage.setItem("user", JSON.stringify({
            fullname: data.fullName || "",
            email: data.email || email
        }));

        alert("Login successful ✅");
        window.location.href = "/Home/Index";
        return false;

    } catch (err) {
        alert("Login error: " + err.message);
        return false;
    }
}
