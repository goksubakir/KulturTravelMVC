/* CONTACT FORM */
function sendMessage() {
    const name = document.getElementById("name").value;
    const email = document.getElementById("email").value;
    const message = document.getElementById("message").value;
    
    if (!name || !email || !message) {
        alert("Please fill in all fields!");
        return false;
    }
    
    alert(`${name}, your message has been sent successfully ✅`);
    
    // Clear form
    document.getElementById("name").value = "";
    document.getElementById("email").value = "";
    document.getElementById("message").value = "";
    
    return false;
}

