// script.js : external JavaScript file for Rent Saned
function showNext() {
    document.getElementById("equip").src = "/images/walker.png";
    document.getElementById("equipName").innerHTML = "Walker";
}

function showFirst() {
    document.getElementById("equip").src = "/images/wheelchair.png";
    document.getElementById("equipName").innerHTML = "Wheelchair";
}
function validateLoginForm() {
    var emailField = document.getElementById("userEmail");
    var passField = document.getElementById("userPassword");
    var feedback = document.getElementById("loginFeedback");

    feedback.innerHTML = "";
    feedback.style.color = "red";

    if (emailField.value == "") {
        feedback.innerHTML = "Error: Please enter your email address.";
        emailField.style.borderColor = "red";
        return false;
    }
    else {
        emailField.style.borderColor = "seagreen";
    }

    if (passField.value == "") {
        feedback.innerHTML = "Error: Please enter your password.";
        passField.style.borderColor = "red";
        return false;
    }
    else {
        passField.style.borderColor = "seagreen";
    }

    // the server (ASP.NET) checks the email and the password
    feedback.style.color = "lightgreen";
    feedback.innerHTML = "Checking your account...";
    return true;
}
function validateSignUpForm() {
    var nameField = document.getElementById("fullName");
    var emailField = document.getElementById("userEmail");
    var phoneField = document.getElementById("userPhone");
    var passField = document.getElementById("userPassword");
    var feedback = document.getElementById("formFeedback");
    var dateField = document.getElementById("birthDate");
    var cityField = document.getElementById("citySelect");
    var districField = document.getElementById("districtChoice");

    feedback.innerHTML = "";
    feedback.style.color = "red";

    if (nameField.value == "") {
        feedback.innerHTML = "Error: Please enter your full name.";
        nameField.style.borderColor = "red";
        return false;
    }
    else {
        nameField.style.borderColor = "seagreen";
    }

    if (emailField.value == "") {
        feedback.innerHTML = "Error: Please enter your email address.";
        emailField.style.borderColor = "red";
        return false;
    }
    else {
        emailField.style.borderColor = "seagreen";
    }

    if (phoneField.value == "") {
        feedback.innerHTML = "Error: Please enter your phone number.";
        phoneField.style.borderColor = "red";
        return false;
    }
    else {
        phoneField.style.borderColor = "seagreen";
    }

    if (passField.value == "") {
        feedback.innerHTML = "Error: Please create a password.";
        passField.style.borderColor = "red";
        return false;
    }
    else {
        passField.style.borderColor = "seagreen";
    }
    if (dateField.value == "") {
        feedback.innerHTML = "Error: Please enter your date of birth.";
        dateField.style.borderColor = "red";
        return false;
    }
    else {
        dateField.style.borderColor = "seagreen";
    }

    if (cityField.value == "") {
        feedback.innerHTML = "Error: Please choose your city.";
        cityField.style.borderColor = "red";
        return false;
    }
    else {
        cityField.style.borderColor = "seagreen";
    }
    if (districField.value == "") {
        feedback.innerHTML = "Error: Please choose your district.";
        districField.style.borderColor = "red";
        return false;
    }
    else {
        districField.style.borderColor = "seagreen";
    }

    // the server (ASP.NET) saves the new account in the database
    feedback.style.color = "lightgreen";
    feedback.innerHTML = "Creating your account...";
    return true;
}
function toggleInfo(id) {
    var item = document.getElementById(id);

    if (item.style.display == "none") {
        item.style.display = "block";
        item.style.color = "SeaGreen";
    }
    else {
        item.style.display = "none";
    }
}