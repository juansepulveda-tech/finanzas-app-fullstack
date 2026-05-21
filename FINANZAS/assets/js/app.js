const API_URL = "http://localhost:5294/api/movimientos";

// Función auxiliar para verificar la sesión
function getUsuarioId() {
  const usuarioId = localStorage.getItem("usuarioId");
  if (!usuarioId) {
    window.location.href = "login.html"; // Si no hay sesión, al login
    return null;
  }
  return parseInt(usuarioId);
}

async function agregar() {
  const usuarioId = getUsuarioId();
  if (!usuarioId) return;

  let monto = document.getElementById("monto").value;
  let tipo = document.getElementById("tipo").value;
  let categoria = document.getElementById("categoria").value;

  if (!monto) return alert("Ingresa un monto");

  let res = await fetch(API_URL, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      usuarioId: usuarioId, // Pasamos el ID del usuario actual
      monto: parseFloat(monto),
      tipo: tipo,
      categoria: categoria,
    }),
  });

  if (res.ok) {
    document.getElementById("monto").value = "";
    mostrar();
  } else {
    alert("Error al guardar el movimiento");
  }
}

async function mostrar() {
  const usuarioId = getUsuarioId();
  if (!usuarioId) return;

  const lista = document.getElementById("lista");
  if (!lista) return;

  // GET con el ID del usuario en la URL
  let res = await fetch(`${API_URL}/${usuarioId}`);
  if (!res.ok) {
    console.error("Error al cargar los datos de la API");
    return;
  }
  let movimientos = await res.json();

  lista.innerHTML = "";
  let balance = 0;

  movimientos.forEach((m) => {
    let li = document.createElement("li");
    li.innerHTML = `${m.categoria} - ${m.tipo}: $${m.monto} <button onclick="eliminar(${m.id})">X</button>`;
    lista.appendChild(li);

    balance +=
      m.tipo === "ingreso" ? parseFloat(m.monto) : -parseFloat(m.monto);
  });

  document.getElementById("balance").textContent = balance.toFixed(2);
}

async function eliminar(id) {
  const usuarioId = getUsuarioId();
  if (!usuarioId) return;

  // DELETE con el ID del movimiento y el ID del usuario
  await fetch(`${API_URL}/${id}/${usuarioId}`, {
    method: "DELETE",
  });
  mostrar();
}

function logout() {
  // 1. Borramos el rastro del usuario en el navegador
  localStorage.removeItem("usuarioId");
  sessionStorage.clear(); // Por si quedó el correo de recuperación

  // 2. Lo pateamos de vuelta al login
  window.location.href = "login.html";
}

// Cargar al inicio
document.addEventListener("DOMContentLoaded", mostrar);
