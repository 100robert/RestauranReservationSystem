// ========================================
// Restaurant Reservations - Validaciones
// ========================================

(function() {
    'use strict';

    // ========== VALIDACIÓN DE EMAIL ÚNICO ==========
    
    /**
     * Valida si un email ya existe en el sistema
     * @param {string} email - Email a validar
   * @param {number|null} clienteId - ID del cliente actual (para excluir en edición)
     * @param {function} callback - Función callback (emailExists: bool)
     */
    window.validarEmailUnico = function(email, clienteId, callback) {
        if (!email || !isValidEmail(email)) {
      callback(false);
          return;
        }

        $.ajax({
    url: '/Clientes/ValidarEmailUnico',
       type: 'GET',
      data: { 
    email: email,
      clienteId: clienteId || 0
},
    success: function(response) {
     callback(response.existe === true);
            },
 error: function() {
      callback(false);
     }
        });
  };

    /**
     * Setup automático de validación de email en formularios de clientes
     */
    function setupEmailValidation() {
   var $emailInput = $('input[name="Email"]');
     var $clienteId = $('input[name="Id"]').val() || 0;
        
        if ($emailInput.length === 0) return;

        var $feedback = $('<div class="invalid-feedback"></div>');
        $emailInput.after($feedback);

  var timeoutId;

      $emailInput.on('blur change', function() {
            clearTimeout(timeoutId);
 
    var email = $(this).val().trim();
            var $input = $(this);
        
       if (!email) {
  $input.removeClass('is-invalid is-valid');
           $feedback.hide();
       return;
        }

         // Validar formato primero
       if (!isValidEmail(email)) {
            $input.removeClass('is-valid').addClass('is-invalid');
                $feedback.text('El formato del email no es válido').show();
      return;
         }

       // Validar duplicado con debounce
        timeoutId = setTimeout(function() {
  validarEmailUnico(email, $clienteId, function(existe) {
     if (existe) {
            $input.removeClass('is-valid').addClass('is-invalid');
             $feedback.text('Ya existe un cliente con ese email').show();
        } else {
  $input.removeClass('is-invalid').addClass('is-valid');
       $feedback.hide();
    }
                });
            }, 500);
  });
    }

    // ========== VALIDACIÓN DE TELÉFONO ÚNICO ==========
    
    /**
  * Valida si un teléfono ya existe en el sistema
     * @param {string} telefono - Teléfono a validar
   * @param {number|null} clienteId - ID del cliente actual
     * @param {function} callback - Función callback (telefonoExists: bool)
     */
    window.validarTelefonoUnico = function(telefono, clienteId, callback) {
 if (!telefono || !isValidPhone(telefono)) {
    callback(false);
  return;
  }

        $.ajax({
   url: '/Clientes/ValidarTelefonoUnico',
     type: 'GET',
            data: { 
    telefono: telefono,
    clienteId: clienteId || 0
          },
   success: function(response) {
    callback(response.existe === true);
     },
     error: function() {
   callback(false);
      }
  });
  };

    /**
   * Setup automático de validación de teléfono
     */
    function setupPhoneValidation() {
        var $phoneInput = $('input[name="Telefono"]');
        var $clienteId = $('input[name="Id"]').val() || 0;
    
        if ($phoneInput.length === 0) return;

     var $feedback = $('<div class="invalid-feedback"></div>');
     $phoneInput.after($feedback);

  var timeoutId;

        $phoneInput.on('blur change', function() {
            clearTimeout(timeoutId);
        
     var telefono = $(this).val().trim();
var $input = $(this);
            
      if (!telefono) {
         $input.removeClass('is-invalid is-valid');
 $feedback.hide();
       return;
            }

    // Validar formato
        if (!isValidPhone(telefono)) {
      $input.removeClass('is-valid').addClass('is-invalid');
  $feedback.text('El formato del teléfono no es válido (ej: +51 987 654 321)').show();
     return;
        }

            // Validar duplicado con debounce
      timeoutId = setTimeout(function() {
             validarTelefonoUnico(telefono, $clienteId, function(existe) {
             if (existe) {
  $input.removeClass('is-valid').addClass('is-invalid');
   $feedback.text('Ya existe un cliente con ese teléfono').show();
     } else {
  $input.removeClass('is-invalid').addClass('is-valid');
             $feedback.hide();
       }
     });
  }, 500);
  });
    }

    // ========== VALIDACIÓN DE DISPONIBILIDAD DE MESA ==========
    
    /**
     * Valida si una mesa está disponible para una fecha/hora específica
     * @param {number} mesaId - ID de la mesa
 * @param {string} fecha - Fecha en formato YYYY-MM-DD
     * @param {string} hora - Hora en formato HH:MM
     * @param {number|null} reservaId - ID de reserva actual (para excluir en edición)
     * @param {function} callback - Función callback (disponible: bool, mensaje: string)
     */
    window.validarDisponibilidadMesa = function(mesaId, fecha, hora, reservaId, callback) {
        if (!mesaId || !fecha || !hora) {
       callback(true, '');
    return;
        }

        $.ajax({
 url: '/Reservas/ValidarDisponibilidad',
   type: 'GET',
        data: {
  mesaId: mesaId,
       fecha: fecha,
       hora: hora,
            reservaId: reservaId || 0
   },
         success: function(response) {
  callback(response.disponible === true, response.mensaje || '');
 },
            error: function() {
            callback(false, 'Error al validar disponibilidad');
     }
        });
 };

    /**
     * Setup automático de validación de disponibilidad
     */
    function setupDisponibilidadValidation() {
        var $mesaSelect = $('select[name="MesaId"]');
     var $fechaInput = $('input[name="FechaReserva"]');
        var $horaInput = $('input[name="HoraReserva"]');
        var $reservaId = $('input[name="Id"]').val() || 0;

  if ($mesaSelect.length === 0) return;

   var $mesaFeedback = $('<div class="invalid-feedback"></div>');
   $mesaSelect.after($mesaFeedback);

     function validarDisponibilidad() {
   var mesaId = $mesaSelect.val();
    var fecha = $fechaInput.val();
  var hora = $horaInput.val();

      if (!mesaId || !fecha || !hora) {
         $mesaSelect.removeClass('is-invalid is-valid');
     $mesaFeedback.hide();
   return;
 }

          // Mostrar spinner
         $mesaSelect.prop('disabled', true);
          RestaurantApp.showLoadingOverlay('Validando disponibilidad...');

            validarDisponibilidadMesa(mesaId, fecha, hora, $reservaId, function(disponible, mensaje) {
   $mesaSelect.prop('disabled', false);
       RestaurantApp.hideLoadingOverlay();

       if (disponible) {
                $mesaSelect.removeClass('is-invalid').addClass('is-valid');
      $mesaFeedback.hide();
         RestaurantApp.showToast('Mesa disponible ?', 'success');
     } else {
    $mesaSelect.removeClass('is-valid').addClass('is-invalid');
       $mesaFeedback.text(mensaje || 'La mesa no está disponible').show();
    RestaurantApp.showToast(mensaje || 'Mesa no disponible', 'warning');
     }
            });
        }

  // Validar cuando cambia mesa, fecha u hora
 $mesaSelect.on('change', validarDisponibilidad);
   $fechaInput.on('change', validarDisponibilidad);
  $horaInput.on('change', validarDisponibilidad);
    }

    // ========== VALIDACIÓN DE FECHA ==========
    
    /**
     * Valida que la fecha sea hoy o futura
     * @param {string} fecha - Fecha en formato YYYY-MM-DD
     * @returns {boolean}
     */
function isValidFutureDate(fecha) {
        if (!fecha) return false;
        
  var selectedDate = new Date(fecha + 'T00:00:00');
        var today = new Date();
     today.setHours(0, 0, 0, 0);
        
     return selectedDate >= today;
    }

    /**
 * Valida que la fecha no sea más de 60 días en el futuro
  * @param {string} fecha - Fecha en formato YYYY-MM-DD
     * @returns {boolean}
     */
 function isValidMaxDate(fecha) {
  if (!fecha) return false;
        
   var selectedDate = new Date(fecha + 'T00:00:00');
     var maxDate = new Date();
  maxDate.setDate(maxDate.getDate() + 60);
        
        return selectedDate <= maxDate;
    }

    /**
 * Setup validación de fecha de reserva
     */
    function setupFechaValidation() {
   var $fechaInput = $('input[name="FechaReserva"]');
        
        if ($fechaInput.length === 0) return;

var $feedback = $('<div class="invalid-feedback"></div>');
        $fechaInput.after($feedback);

     // Establecer fecha mínima
        var today = new Date();
        var dd = String(today.getDate()).padStart(2, '0');
        var mm = String(today.getMonth() + 1).padStart(2, '0');
        var yyyy = today.getFullYear();
        $fechaInput.attr('min', yyyy + '-' + mm + '-' + dd);

        // Establecer fecha máxima (60 días)
 var maxDate = new Date();
      maxDate.setDate(maxDate.getDate() + 60);
        dd = String(maxDate.getDate()).padStart(2, '0');
        mm = String(maxDate.getMonth() + 1).padStart(2, '0');
        yyyy = maxDate.getFullYear();
   $fechaInput.attr('max', yyyy + '-' + mm + '-' + dd);

   $fechaInput.on('change', function() {
          var fecha = $(this).val();
    var $input = $(this);
        
        if (!fecha) {
$input.removeClass('is-invalid is-valid');
                $feedback.hide();
        return;
        }

       if (!isValidFutureDate(fecha)) {
     $input.removeClass('is-valid').addClass('is-invalid');
     $feedback.text('La fecha debe ser hoy o posterior').show();
            } else if (!isValidMaxDate(fecha)) {
           $input.removeClass('is-valid').addClass('is-invalid');
                $feedback.text('No se pueden hacer reservas con más de 60 días de anticipación').show();
 } else {
        $input.removeClass('is-invalid').addClass('is-valid');
        $feedback.hide();
   }
        });
    }

    // ========== VALIDACIÓN DE HORA ==========
    
    /**
     * Valida que la hora esté entre 12:00 y 23:00
     * @param {string} hora - Hora en formato HH:MM
     * @returns {boolean}
     */
    function isValidHour(hora) {
     if (!hora) return false;
        
     var parts = hora.split(':');
  var hour = parseInt(parts[0]);
   
        return hour >= 12 && hour < 23;
    }

    /**
     * Setup validación de hora de reserva
     */
    function setupHoraValidation() {
        var $horaInput = $('input[name="HoraReserva"]');
        
  if ($horaInput.length === 0) return;

    var $feedback = $('<div class="invalid-feedback"></div>');
        $horaInput.after($feedback);

        $horaInput.on('change', function() {
            var hora = $(this).val();
    var $input = $(this);
            
            if (!hora) {
          $input.removeClass('is-invalid is-valid');
         $feedback.hide();
  return;
       }

            if (!isValidHour(hora)) {
          $input.removeClass('is-valid').addClass('is-invalid');
      $feedback.text('El horario debe estar entre 12:00 y 23:00').show();
     $(this).val('19:00'); // Valor por defecto
    } else {
$input.removeClass('is-invalid').addClass('is-valid');
            $feedback.hide();
      }
        });
  }

    // ========== VALIDACIÓN DE NÚMERO DE PERSONAS ==========
    
    /**
  * Setup validación de número de personas
     */
    function setupNumeroPersonasValidation() {
     var $personasInput = $('input[name="NumeroPersonas"]');
        
        if ($personasInput.length === 0) return;

   var $feedback = $('<div class="invalid-feedback"></div>');
        $personasInput.after($feedback);

     $personasInput.attr('min', '1');
        $personasInput.attr('max', '20');

        $personasInput.on('change blur', function() {
     var personas = parseInt($(this).val());
var $input = $(this);
     
          if (!personas) {
        $input.removeClass('is-invalid is-valid');
    $feedback.hide();
 return;
     }

            if (personas < 1 || personas > 20) {
   $input.removeClass('is-valid').addClass('is-invalid');
       $feedback.text('Mínimo 1 persona, máximo 20').show();
            } else {
       $input.removeClass('is-invalid').addClass('is-valid');
            $feedback.hide();
    }
    });
    }

 // ========== HELPERS ==========
    
    /**
     * Valida formato de email
 * @param {string} email
     * @returns {boolean}
     */
    function isValidEmail(email) {
        var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return regex.test(email);
    }

    /**
     * Valida formato de teléfono
     * @param {string} phone
     * @returns {boolean}
   */
    function isValidPhone(phone) {
    // Formatos aceptados:
        // +51 987 654 321
        // +51987654321
        // 987654321
      // 987 654 321
        var regex = /^(\+51)?[\s]?[9]\d{2}[\s]?\d{3}[\s]?\d{3}$/;
    return regex.test(phone);
    }

    // ========== INICIALIZACIÓN ==========
    
    $(document).ready(function() {
        // Setup validaciones según el formulario
  setupEmailValidation();
   setupPhoneValidation();
        setupFechaValidation();
  setupHoraValidation();
        setupNumeroPersonasValidation();
        setupDisponibilidadValidation();
        
        // Prevenir submit si hay errores de validación
    $('form').on('submit', function(e) {
            var $invalidInputs = $(this).find('.is-invalid');
         
            if ($invalidInputs.length > 0) {
                e.preventDefault();
         RestaurantApp.showToast('Por favor corrija los errores antes de continuar', 'danger');
           $invalidInputs.first().focus();
         return false;
  }
        });
    });

})();
