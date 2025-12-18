/* CONTACT FORM */
function sendMessage(event) {
    if (event) {
        event.preventDefault();
    }
    
    const name = document.getElementById("name").value;
    const email = document.getElementById("email").value;
    const message = document.getElementById("message").value;
    
    if (!name || !email || !message) {
        alert("Lütfen tüm alanları doldurun!");
        return false;
    }

    // Submit butonunu devre dışı bırak
    const submitBtn = document.querySelector('form button[type="submit"]');
    const originalText = submitBtn ? submitBtn.textContent : "Send";
    if (submitBtn) {
        submitBtn.disabled = true;
        submitBtn.textContent = "Gönderiliyor...";
    }
    
    // AJAX ile server'a gönder
    fetch('/Home/SendContactEmail', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
        },
        body: `name=${encodeURIComponent(name)}&email=${encodeURIComponent(email)}&message=${encodeURIComponent(message)}`
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            alert(`${name}, mesajınız başarıyla gönderildi! ✅`);
            // Clear form
            document.getElementById("name").value = "";
            document.getElementById("email").value = "";
            document.getElementById("message").value = "";
        } else {
            alert("Hata: " + data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        alert("Mesaj gönderilirken bir hata oluştu. Lütfen tekrar deneyin.");
    })
    .finally(() => {
        // Submit butonunu tekrar etkinleştir
        if (submitBtn) {
            submitBtn.disabled = false;
            submitBtn.textContent = originalText;
        }
    });
    
    return false;
}

