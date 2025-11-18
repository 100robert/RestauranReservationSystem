using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Web.DTOs;

namespace RestaurantReservationSystem.Web.Controllers
{
    [Authorize(Roles = "Administrador,Mesero")]
    public class ReportesController : Controller
    {
        private readonly ILogger<ReportesController> _logger;
   private readonly IUnitOfWork _unitOfWork;

        public ReportesController(
            ILogger<ReportesController> logger,
       IUnitOfWork unitOfWork)
        {
    _logger = logger;
            _unitOfWork = unitOfWork;
        }

// GET: Reportes/ReporteMes
  public async Task<IActionResult> ReporteMes(int? mes, int? anio, string? export)
        {
            try
            {
            var mesSel = mes ?? DateTime.Now.Month;
          var anioSel = anio ?? DateTime.Now.Year;

             // Validar mes y año
       if (mesSel < 1 || mesSel > 12 || anioSel < 2000 || anioSel > 2100)
    {
    TempData["error"] = "Mes o año inválido";
          mesSel = DateTime.Now.Month;
        anioSel = DateTime.Now.Year;
       }

    var primerDia = new DateTime(anioSel, mesSel, 1);
       var ultimoDia = primerDia.AddMonths(1).AddDays(-1);

        // Obtener todas las reservas del mes
       var todasReservas = await _unitOfWork.Reservas.GetAllAsync();
      var reservasMes = todasReservas
        .Where(r => r.FechaReserva >= primerDia && r.FechaReserva <= ultimoDia)
           .ToList();

       // 1. Reservas por día
           var days = DateTime.DaysInMonth(anioSel, mesSel);
      var reservasPorDia = new List<int>();
    var detallePorDia = new Dictionary<int, IEnumerable<ReservaDto>>();

        for (int d = 1; d <= days; d++)
         {
        var fecha = new DateTime(anioSel, mesSel, d);
  var reservasDia = reservasMes.Where(r => r.FechaReserva.Date == fecha.Date).ToList();
          reservasPorDia.Add(reservasDia.Count);

     // Detalle para la tabla expandible
       detallePorDia[d] = reservasDia.Select(r => new ReservaDto
 {
         Id = r.Id,
ClienteNombre = r.Cliente?.Nombre ?? "Sin nombre",
MesaNumero = r.Mesa?.Numero ?? 0,
NumeroPersonas = r.NumeroPersonas,
           HoraReserva = r.HoraReserva,
               Estado = r.Estado
 }).ToList();
 }

      ViewBag.ReservasPorDia = reservasPorDia;
                ViewBag.DetallePorDia = detallePorDia;

            // 2. Ocupación por zona
         var ocupacionZona = reservasMes
         .Where(r => r.Mesa != null)
       .GroupBy(r => r.Mesa!.Zona)
          .ToDictionary(
         g => g.Key ?? "Sin zona",
  g => (double)g.Count()
      );

       ViewBag.OcupacionZona = ocupacionZona;

       // 3. Personas por mesa (promedio)
    var personasPorMesa = reservasMes
      .Where(r => r.Mesa != null)
        .GroupBy(r => r.Mesa!.Numero)
 .Select(g => new
    {
        MesaNumero = g.Key,
      Promedio = g.Average(r => r.NumeroPersonas)
})
       .OrderBy(x => x.MesaNumero)
         .ToList();

    ViewBag.PersonasPorMesa = personasPorMesa;

                // 4. Mesas más usadas
          var mesasMasUsadas = reservasMes
  .Where(r => r.Mesa != null)
    .GroupBy(r => r.Mesa!.Numero)
  .Select(g => new
    {
              MesaNumero = g.Key,
Usos = g.Count()
  })
           .OrderByDescending(x => x.Usos)
          .Take(5)
  .ToList();

    ViewBag.MesasMasUsadas = mesasMasUsadas;

       // 5. Resumen
         var totalReservas = reservasMes.Count;
             var personasPromedio = totalReservas > 0 ? reservasMes.Average(r => r.NumeroPersonas) : 0;
           var mesaTop = mesasMasUsadas.FirstOrDefault();
   var horasMasComunes = reservasMes
      .GroupBy(r => r.HoraReserva.Hours)
    .OrderByDescending(g => g.Count())
          .FirstOrDefault();
  var diaTop = reservasPorDia.Select((count, index) => new { Dia = index + 1, Count = count })
       .OrderByDescending(x => x.Count)
         .FirstOrDefault();

    var resumen = new Dictionary<string, object>
{
             { "TotalReservas", totalReservas },
         { "PersonasPromedio", Math.Round(personasPromedio, 1) },
                { "MesaTop", mesaTop != null ? $"Mesa {mesaTop.MesaNumero} ({mesaTop.Usos} usos)" : "N/A" },
   { "HoraTop", horasMasComunes != null ? $"{horasMasComunes.Key:00}:00" : "N/A" },
            { "DiaTop", diaTop != null ? $"{diaTop.Dia}/{mesSel}" : "N/A" },
     { "IngresosEstimados", $"S/ {totalReservas * 50:N2}" } // Estimado ficticio
  };

     ViewBag.Resumen = resumen;

       // Si se solicita exportación
 if (!string.IsNullOrEmpty(export))
       {
                    if (export.Equals("pdf", StringComparison.OrdinalIgnoreCase))
          {
   return await GenerarPdf(mesSel, anioSel, resumen, reservasMes);
   }
     else if (export.Equals("excel", StringComparison.OrdinalIgnoreCase))
 {
     return GenerarExcel(mesSel, anioSel, resumen, reservasMes);
       }
            }

     return View();
}
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar reporte mensual");
                TempData["error"] = "Error al generar el reporte";
         return View();
            }
    }

        // GET: Reportes/ReservasDelDia
        public async Task<IActionResult> ReservasDelDia(DateTime? fecha)
        {
        try
       {
             var fechaSel = fecha ?? DateTime.Today;
      var reservas = await _unitOfWork.Reservas.GetReservasConfirmadasAsync(fechaSel);
                var todasReservas = reservas.ToList();

        ViewBag.Fecha = fechaSel;
    
         // Convertir a DTOs para la vista
            var reservasDto = todasReservas.Select(r => new ReservaDto
    {
         Id = r.Id,
      ClienteNombre = r.Cliente?.Nombre ?? "Sin nombre",
          MesaNumero = r.Mesa?.Numero ?? 0,
   NumeroPersonas = r.NumeroPersonas,
         HoraReserva = r.HoraReserva,
   Estado = r.Estado,
Observaciones = r.Observaciones
   }).ToList();

                // Estadísticas
       ViewBag.Confirmadas = todasReservas.Count(r => r.Estado == "Confirmada");
 ViewBag.Personas = todasReservas.Sum(r => r.NumeroPersonas);
 ViewBag.MesasEnUso = todasReservas.Select(r => r.MesaId).Distinct().Count();
 
       // Calcular ocupación
     var totalMesas = await _unitOfWork.Mesas.CountAsync();
    ViewBag.Ocupacion = totalMesas > 0 ? (int)((todasReservas.Select(r => r.MesaId).Distinct().Count() * 100.0) / totalMesas) : 0;

return View(reservasDto);
}
    catch (Exception ex)
 {
    _logger.LogError(ex, "Error al cargar reservas del día");
   TempData["error"] = "Error al cargar las reservas";
    return View(new List<ReservaDto>());
      }
        }

  // GET: Reportes/CapacidadDisponible
        public async Task<IActionResult> CapacidadDisponible(int? mes, int? anio)
        {
try
            {
   var mesSel = mes ?? DateTime.Now.Month;
  var anioSel = anio ?? DateTime.Now.Year;

      // Validar mes y año
       if (mesSel < 1 || mesSel > 12 || anioSel < 2000 || anioSel > 2100)
       {
       TempData["error"] = "Mes o año inválido";
         mesSel = DateTime.Now.Month;
     anioSel = DateTime.Now.Year;
       }

       var primerDia = new DateTime(anioSel, mesSel, 1);
          var ultimoDia = primerDia.AddMonths(1).AddDays(-1);
var days = DateTime.DaysInMonth(anioSel, mesSel);

         // Obtener todas las reservas del mes
         var todasReservas = await _unitOfWork.Reservas.GetAllAsync();
       var reservasMes = todasReservas
     .Where(r => r.FechaReserva >= primerDia && r.FechaReserva <= ultimoDia)
 .ToList();

  // Obtener todas las mesas
   var mesas = await _unitOfWork.Mesas.GetAllAsync();
   var totalMesas = mesas.Count();

 // Calcular ocupación por día
       var ocupaciones = new Dictionary<int, int>();
       for (int d = 1; d <= days; d++)
    {
     var fecha = new DateTime(anioSel, mesSel, d);
       var reservasDia = reservasMes.Where(r => r.FechaReserva.Date == fecha.Date).ToList();
        var mesasUsadas = reservasDia.Select(r => r.MesaId).Distinct().Count();
     var porcentaje = totalMesas > 0 ? (int)((mesasUsadas * 100.0) / totalMesas) : 0;
       ocupaciones[d] = porcentaje;
    }

ViewBag.Ocupaciones = ocupaciones;

            return View();
}
  catch (Exception ex)
         {
   _logger.LogError(ex, "Error al calcular capacidad disponible");
    TempData["error"] = "Error al calcular la capacidad";
     return View();
  }
}

 // Método auxiliar para generar PDF
        private async Task<IActionResult> GenerarPdf(int mes, int anio, Dictionary<string, object> resumen, List<Domain.Entities.Reserva> reservas)
        {
        try
            {
                // Aquí deberías implementar la generación de PDF usando una librería como iTextSharp, QuestPDF, etc.
                // Por ahora, retornamos un simple texto de ejemplo
      var contenido = new System.Text.StringBuilder();
      contenido.AppendLine($"REPORTE MENSUAL - {mes}/{anio}");
              contenido.AppendLine("==================================");
       contenido.AppendLine();
        contenido.AppendLine("RESUMEN:");
     foreach (var item in resumen)
                {
 contenido.AppendLine($"{item.Key}: {item.Value}");
        }
     contenido.AppendLine();
        contenido.AppendLine("DETALLE DE RESERVAS:");
             foreach (var r in reservas.OrderBy(x => x.FechaReserva).ThenBy(x => x.HoraReserva))
{
        contenido.AppendLine($"{r.FechaReserva:dd/MM/yyyy} {r.HoraReserva} - {r.Cliente?.Nombre} - Mesa {r.Mesa?.Numero} - {r.NumeroPersonas} personas");
     }

 var bytes = System.Text.Encoding.UTF8.GetBytes(contenido.ToString());
                return File(bytes, "application/pdf", $"reporte_{mes}_{anio}.txt");
            }
     catch (Exception ex)
    {
      _logger.LogError(ex, "Error al generar PDF");
   TempData["error"] = "Error al generar el PDF";
   return RedirectToAction(nameof(ReporteMes));
        }
        }

        // Método auxiliar para generar Excel
        private IActionResult GenerarExcel(int mes, int anio, Dictionary<string, object> resumen, List<Domain.Entities.Reserva> reservas)
        {
       try
       {
                // Aquí deberías implementar la generación de Excel usando EPPlus, ClosedXML, etc.
                // Por ahora, generamos un CSV simple
  var csv = new System.Text.StringBuilder();
    csv.AppendLine($"REPORTE MENSUAL,{mes}/{anio}");
   csv.AppendLine();
        csv.AppendLine("RESUMEN");
      foreach (var item in resumen)
            {
               csv.AppendLine($"{item.Key},{item.Value}");
    }
          csv.AppendLine();
    csv.AppendLine("Fecha,Hora,Cliente,Mesa,Personas,Estado");
     foreach (var r in reservas.OrderBy(x => x.FechaReserva).ThenBy(x => x.HoraReserva))
      {
              csv.AppendLine($"{r.FechaReserva:dd/MM/yyyy},{r.HoraReserva},{r.Cliente?.Nombre},{r.Mesa?.Numero},{r.NumeroPersonas},{r.Estado}");
        }

                var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
       return File(bytes, "text/csv", $"reporte_{mes}_{anio}.csv");
  }
        catch (Exception ex)
      {
       _logger.LogError(ex, "Error al generar Excel");
TempData["error"] = "Error al generar el Excel";
       return RedirectToAction(nameof(ReporteMes));
            }
        }
    }
}
