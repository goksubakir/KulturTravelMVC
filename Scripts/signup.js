async function signupUser() {
    const fullName = document.getElementById("fullname").value;
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;
    const confirmPassword = document.getElementById("confirmPassword").value;

    if (password !== confirmPassword) {
        alert("Passwords do not match!");
        return false;
    }

    try {
        const res = await fetch("/Auth/Register", {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            credentials: "same-origin",
            body: `fullName=${encodeURIComponent(fullName)}&email=${encodeURIComponent(email)}&password=${encodeURIComponent(password)}`
        });

        const data = await res.json();

        if (!data.success) {
            alert(data.message || "Registration failed!");
            return false;
        }

        // ✅ Sync with localStorage as UI uses it
        localStorage.setItem("loggedIn", "true");
        localStorage.setItem("user", JSON.stringify({
            fullname: data.fullName || fullName,
            email: data.email || email
        }));

        alert("Registration successful ✅");
        window.location.href = "/Home/Index";
        return false;

    } catch (err) {
        alert("Registration error: " + err.message);
        return false;
    }
}
