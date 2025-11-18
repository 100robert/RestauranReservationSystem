using System.Resources;

namespace RestaurantReservationSystem.Web.Resources
{
    /// <summary>
  /// Helper para acceder a los mensajes de validación desde recursos
    /// </summary>
    public static class ValidationMessages
    {
    private static readonly ResourceManager _resourceManager = 
    new ResourceManager("RestaurantReservationSystem.Web.Resources.ValidationMessages", 
            typeof(ValidationMessages).Assembly);

        // ============================================
        // CLIENTES
        // ============================================
        
        public static string ClienteNombreRequired => GetString("ClienteNombreRequired");
        public static string ClienteNombreLength => GetString("ClienteNombreLength");
        public static string ClienteEmailRequired => GetString("ClienteEmailRequired");
        public static string ClienteEmailFormat => GetString("ClienteEmailFormat");
  public static string ClienteEmailDuplicado => GetString("ClienteEmailDuplicado");
  public static string ClienteTelefonoRequired => GetString("ClienteTelefonoRequired");
        public static string ClienteTelefonoFormat => GetString("ClienteTelefonoFormat");
    public static string ClienteTelefonoDuplicado => GetString("ClienteTelefonoDuplicado");

// ============================================
        // MESAS
      // ============================================
        
        public static string MesaNumeroRequired => GetString("MesaNumeroRequired");
        public static string MesaNumeroMinimo => GetString("MesaNumeroMinimo");
  public static string MesaNumeroDuplicado => GetString("MesaNumeroDuplicado");
        public static string MesaCapacidadRequired => GetString("MesaCapacidadRequired");
        public static string MesaCapacidadRango => GetString("MesaCapacidadRango");
        public static string MesaZonaRequired => GetString("MesaZonaRequired");
        public static string MesaEstadoRequired => GetString("MesaEstadoRequired");
        public static string MesaNoDisponible => GetString("MesaNoDisponible");

        // ============================================
        // RESERVAS
        // ============================================
        
        public static string ReservaClienteRequired => GetString("ReservaClienteRequired");
        public static string ReservaMesaRequired => GetString("ReservaMesaRequired");
  public static string ReservaFechaRequired => GetString("ReservaFechaRequired");
     public static string ReservaFechaFutura => GetString("ReservaFechaFutura");
 public static string ReservaFechaMaxima => GetString("ReservaFechaMaxima");
        public static string ReservaHoraRequired => GetString("ReservaHoraRequired");
   public static string ReservaHoraRango => GetString("ReservaHoraRango");
        public static string ReservaNumeroPersonasRequired => GetString("ReservaNumeroPersonasRequired");
        public static string ReservaNumeroPersonasInvalido => GetString("ReservaNumeroPersonasInvalido");
        public static string ReservaConflictoHorario => GetString("ReservaConflictoHorario");
        public static string ReservaCapacidadInsuficiente => GetString("ReservaCapacidadInsuficiente");

    // ============================================
        // HORARIOS
        // ============================================
   
public static string HorarioDiaRequired => GetString("HorarioDiaRequired");
      public static string HorarioAperturaRequired => GetString("HorarioAperturaRequired");
        public static string HorarioCierreRequired => GetString("HorarioCierreRequired");
        public static string HorarioCierreInvalido => GetString("HorarioCierreInvalido");
   public static string HorarioCapacidadRequired => GetString("HorarioCapacidadRequired");

    // ============================================
        // MENSAJES DE ÉXITO
        // ============================================
        
        public static string ClienteCreadoExito => GetString("ClienteCreadoExito");
        public static string ClienteActualizadoExito => GetString("ClienteActualizadoExito");
        public static string ClienteEliminadoExito => GetString("ClienteEliminadoExito");
        public static string MesaCreadaExito => GetString("MesaCreadaExito");
        public static string MesaActualizadaExito => GetString("MesaActualizadaExito");
    public static string MesaEliminadaExito => GetString("MesaEliminadaExito");
        public static string MesaEstadoCambiado => GetString("MesaEstadoCambiado");
        public static string ReservaCreadaExito => GetString("ReservaCreadaExito");
  public static string ReservaActualizadaExito => GetString("ReservaActualizadaExito");
  public static string ReservaCanceladaExito => GetString("ReservaCanceladaExito");
   public static string ReservaEliminadaExito => GetString("ReservaEliminadaExito");

  // ============================================
        // ERRORES GENERALES
        // ============================================
        
        public static string ErrorGeneral => GetString("ErrorGeneral");
        public static string ErrorCargaDatos => GetString("ErrorCargaDatos");
        public static string ErrorGuardarDatos => GetString("ErrorGuardarDatos");
public static string ErrorEliminarDatos => GetString("ErrorEliminarDatos");
        public static string RegistroNoEncontrado => GetString("RegistroNoEncontrado");
     public static string OperacionCancelada => GetString("OperacionCancelada");

      // ============================================
        // HELPER METHODS
      // ============================================
        
    private static string GetString(string name)
        {
        try
            {
       return _resourceManager.GetString(name) ?? $"[{name}]";
      }
 catch
            {
                return $"[{name}]";
            }
        }

        /// <summary>
  /// Obtiene un mensaje de recurso con parámetros
        /// </summary>
        public static string GetMessage(string key, params object[] args)
  {
            var message = GetString(key);
          return args != null && args.Length > 0 
        ? string.Format(message, args) 
            : message;
  }
    }
}
