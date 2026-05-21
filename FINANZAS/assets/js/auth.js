const AUTH_API = "http://localhost:5294/api/auth";

async function login(e) {
    e.preventDefault();
    const correo = document.getElementById("correo").value;
    const contrasena = document.getElementById("contrasena").value;

    let res = await fetch(`${AUTH_API}/login`, {
        method: "POST", headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ correo, contrasena })
    });
    
    let data = await res.json();
    if (data.success) {
        localStorage.setItem("usuarioId", data.usuarioId);
        window.location.href = "index.html";
    } else {
        alert("Credenciales incorrectas");
    }
}

async function registro(e) {
    e.preventDefault();
    const nombre = document.getElementById("nombre").value;
    const correo = document.getElementById("correo").value;
    const contrasena = document.getElementById("contrasena").value;

    let res = await fetch(`${AUTH_API}/registro`, {
        method: "POST", headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ nombre, correo, contrasena })
    });
    if (res.ok) window.location.href = "login.html";
}

// Simulador rápido de envío de código
function enviarCodigo() {
    const correo = document.getElementById("correoRecuperar").value;
    if(!correo) return alert("Ingresa un correo");
    sessionStorage.setItem("correoRecuperar", correo);
    alert("Simulación: Tu código de seguridad es 1234");
}

function verificarCodigo() {
    const codigo = document.getElementById("codigoIngresado").value;
    if (codigo === "1234") window.location.href = "nueva.html";
    else alert("Código incorrecto");
}

async function guardarNuevaPass() {
    const nuevaContrasena = document.getElementById("nuevaPass").value;
    const correo = sessionStorage.getItem("correoRecuperar");
    
    let res = await fetch(`${AUTH_API}/recuperar`, {
        method: "POST", headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ correo, nuevaContrasena })
    });
    if (res.ok) {
        alert("Contraseña actualizada");
        window.location.href = "login.html";
    }
}

function logout() {
    localStorage.removeItem("usuarioId");
    window.location.href = "login.html";
}