const API_URL = "http://localhost:5294/api/movimientos";

function getUsuarioId() {
  const usuarioId = localStorage.getItem("usuarioId");
  if (!usuarioId) {
    window.location.href = "login.html";
    return null;
  }
  return parseInt(usuarioId);
}

document.addEventListener("DOMContentLoaded", cargarGraficos);

async function cargarGraficos() {
  const usuarioId = getUsuarioId();
  if (!usuarioId) return;

  // 1. Llamamos a la API de C# con el usuario logueado
  let res = await fetch(`${API_URL}/${usuarioId}`);
  if (!res.ok) return;

  let movimientos = await res.json();

  let ingresos = 0;
  let gastos = 0;
  let datosMes = {};

  // 2. Procesamos los datos
  movimientos.forEach((m) => {
    let monto = parseFloat(m.monto);

    // Sumas totales
    if (m.tipo === "ingreso") {
      ingresos += monto;
    } else {
      gastos += monto;
    }

    // C# devuelve la fecha en formato ISO (ej. 2026-05-20T00:00:00)
    let soloFecha = m.fecha.split("T")[0];
    let partesFecha = soloFecha.split("-");
    let anio = partesFecha[0];
    let mes = parseInt(partesFecha[1]);
    let clave = mes + "-" + anio;

    if (!datosMes[clave]) {
      datosMes[clave] = { ingresos: 0, gastos: 0 };
    }

    if (m.tipo === "ingreso") {
      datosMes[clave].ingresos += monto;
    } else {
      datosMes[clave].gastos += monto;
    }
  });

  // ===== GRÁFICO DONA =====
  let canvas1 = document.getElementById("grafico");
  if (canvas1) {
    new Chart(canvas1, {
      type: "doughnut",
      data: {
        labels: ["Ingresos", "Gastos"],
        datasets: [
          {
            data: [ingresos, gastos],
            backgroundColor: ["green", "red"],
          },
        ],
      },
    });
  }

  // ===== GRÁFICO POR MES =====
  let labelsMes = [];
  let ingresosData = [];
  let gastosData = [];

  for (let clave in datosMes) {
    labelsMes.push(clave);
    ingresosData.push(datosMes[clave].ingresos);
    gastosData.push(datosMes[clave].gastos);
  }

  let canvas2 = document.getElementById("graficoMes");
  if (canvas2) {
    new Chart(canvas2, {
      type: "bar",
      data: {
        labels: labelsMes,
        datasets: [
          {
            label: "Ingresos",
            data: ingresosData,
            backgroundColor: "green",
          },
          {
            label: "Gastos",
            data: gastosData,
            backgroundColor: "red",
          },
        ],
      },
    });
  }

  // ===== RECOMENDACIONES GENERALES =====
  let texto = "";

  if (ingresos === 0 && gastos === 0) {
    texto = "Aún no tienes movimientos registrados.";
  } else if (gastos > ingresos) {
    texto = "⚠ Estás gastando más de lo que ganas. Deberías reducir gastos.";
  } else if (gastos === ingresos) {
    texto = "Estás en equilibrio. Intenta ahorrar un poco.";
  } else if (gastos > ingresos * 0.7) {
    texto =
      "💡 Estás gastando gran parte de tus ingresos. Podrías ahorrar más.";
  } else {
    texto = "✔ Tienes un buen control financiero. Sigue así.";
  }

  let rec = document.getElementById("textoRecomendacion");
  if (rec) {
    rec.textContent = texto;
  }
}
