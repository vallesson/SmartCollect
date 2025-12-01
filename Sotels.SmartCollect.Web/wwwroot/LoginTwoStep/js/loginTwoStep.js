const inputs = document.querySelectorAll(".otp-input");
const validateBtn = document.getElementById("validate-btn");
const spinner = document.getElementById("spinner");


// Tabulation automatique et retour en arrière avec Backspace
inputs.forEach((input, index) => {
    input.addEventListener("input", () => {
        if (input.value.length === 1 && index < inputs.length - 1) {
            inputs[index + 1].focus();
        }
        checkIfAllFilled();
    });

    input.addEventListener("keydown", (e) => {
        if (e.key === "Backspace" && index > 0 && input.value === "") {
            inputs[index - 1].focus();
        }
    });
});

// Active le bouton si tous les champs sont remplis
function checkIfAllFilled() {
    const allFilled = Array.from(inputs).every(input => input.value.length === 1);
    if (allFilled) {
        inputs.forEach(input => input.classList.add('green-border'));
    } else {
        inputs.forEach(input => input.classList.remove('green-border'));
    }
    validateBtn.disabled = !allFilled;
}

// Action pour le bouton de validation
validateBtn.addEventListener("click", () => {
    const otpCode = Array.from(inputs).map(input => input.value).join('');

    // Afficher le spinner au clic sur le bouton
    spinner.style.display = "inline-block";

     //Simule un délai de traitement
    setTimeout(() => {
        //alert(`Votre code OTP est : ${otpCode}`);

        // Cacher le spinner après le traitement
        spinner.style.display = "none";
    }, 2000); 
});

