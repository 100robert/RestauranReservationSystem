// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// ========================================
// Restaurant Reservations - Custom JavaScript
// ========================================

// ========== Document Ready ==========
$(document).ready(function() {
    // Inicializar tooltips de Bootstrap
    initializeTooltips();
  
    // Inicializar popovers de Bootstrap
    initializePopovers();
    
    // Auto-dismiss alerts después de 5 segundos
    autoDismissAlerts();
    
 // Confirmación de eliminación
    setupDeleteConfirmation();
    
 // Validaciones personalizadas de fechas
    setupDateValidations();
    
    // Validaciones de horarios
    setupTimeValidations();
    
    // Animaciones de fade-in
    fadeInElements();
});

// ========== Tooltips ==========
function initializeTooltips() {
  var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

// ========== Popovers ==========
function initializePopovers() {
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });
}

// ========== Auto-dismiss Alerts ==========
function autoDismissAlerts() {
  $('.alert:not(.alert-permanent)').each(function() {
      var alert = $(this);
        setTimeout(function() {
  alert.fadeOut('slow', function() {
                $(this).remove();
      });
        }, 5000); // 5 segundos
    });
}

// ========== Delete Confirmation ==========
function setupDeleteConfirmation() {
    // Confirmación con modal de Bootstrap
  $('a[href*="Delete"], button[formaction*="Delete"]').on('click', function(e) {
        var element = $(this);
        
    // Si ya tiene data-confirm-skip, no mostrar confirmación
   if (element.data('confirm-skip')) {
     return true;
        }
        
        e.preventDefault();
 
        var entityName = element.data('entity-name') || 'este registro';
        var entityId = element.data('entity-id') || '';
        
    showDeleteModal(entityName, entityId, function() {
            // Si es un link
            if (element.is('a')) {
         window.location.href = element.attr('href');
       }
       // Si es un botón de form
        else if (element.is('button')) {
        element.closest('form').submit();
         }
   });
  });
}

function showDeleteModal(entityName, entityId, onConfirm) {
    var modalHtml = `
        <div class="modal fade" id="deleteConfirmModal" tabindex="-1">
       <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
      <div class="modal-header bg-danger text-white">
       <h5 class="modal-title">
    <i class="fas fa-exclamation-triangle"></i> Confirmar Eliminación
     </h5>
         <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
     </div>
          <div class="modal-body">
        <p class="mb-0">
     ¿Está seguro que desea eliminar <strong>${entityName}</strong>
                    ${entityId ? `(ID: ${entityId})` : ''}?
      </p>
            <p class="text-danger small mt-2 mb-0">
     <i class="fas fa-info-circle"></i> Esta acción no se puede deshacer.
       </p>
  </div>
        <div class="modal-footer">
         <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
  <i class="fas fa-times"></i> Cancelar
  </button>
<button type="button" class="btn btn-danger" id="confirmDeleteBtn">
 <i class="fas fa-trash"></i> Eliminar
     </button>
       </div>
                </div>
        </div>
        </div>
    `;
    
    // Remover modal anterior si existe
  $('#deleteConfirmModal').remove();
  
    // Agregar modal al body
    $('body').append(modalHtml);
    
    // Mostrar modal
    var modal = new bootstrap.Modal(document.getElementById('deleteConfirmModal'));
    modal.show();
    
    // Manejar confirmación
    $('#confirmDeleteBtn').on('click', function() {
    modal.hide();
        onConfirm();
    });
    
    // Limpiar modal después de cerrarlo
    $('#deleteConfirmModal').on('hidden.bs.modal', function() {
$(this).remove();
    });
}

// ========== Date Validations ==========
function setupDateValidations() {
    // Validar que fecha de reserva no sea en el pasado
    $('input[type="date"][name*="Fecha"]').on('change', function() {
        var selectedDate = new Date($(this).val());
     var today = new Date();
        today.setHours(0, 0, 0, 0);
        
        if (selectedDate < today) {
       showValidationError($(this), 'La fecha no puede ser anterior a hoy');
        $(this).val('');
    } else {
 clearValidationError($(this));
        }
    });
    
    // Establecer fecha mínima como hoy
$('input[type="date"][name*="Fecha"]').attr('min', getTodayDate());
}

function getTodayDate() {
    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
  var mm = String(today.getMonth() + 1).padStart(2, '0');
    var yyyy = today.getFullYear();
    return yyyy + '-' + mm + '-' + dd;
}

// ========== Time Validations ==========
function setupTimeValidations() {
    // Validar horario de reserva (12:00 - 23:00)
    $('input[type="time"][name*="Hora"]').on('change', function() {
     var timeValue = $(this).val();
        var hour = parseInt(timeValue.split(':')[0]);
        
if (hour < 12 || hour >= 23) {
            showValidationError($(this), 'El horario debe estar entre 12:00 y 23:00');
      $(this).val('19:00'); // Valor por defecto
        } else {
       clearValidationError($(this));
        }
    });
}

// ========== Validation Helpers ==========
function showValidationError(element, message) {
    element.addClass('is-invalid');
    
// Remover mensaje anterior si existe
    element.siblings('.invalid-feedback').remove();
    
    // Agregar nuevo mensaje
    element.after(`<div class="invalid-feedback d-block">${message}</div>`);
}

function clearValidationError(element) {
    element.removeClass('is-invalid');
    element.siblings('.invalid-feedback').remove();
}

// ========== Fade In Elements ==========
function fadeInElements() {
    $('.fade-in').each(function(index) {
        var element = $(this);
        setTimeout(function() {
     element.css('opacity', '0').animate({ opacity: 1 }, 600);
        }, index * 100);
    });
}

// ========== Loading Overlay ==========
function showLoadingOverlay(message) {
    message = message || 'Cargando...';
    
    var overlayHtml = `
        <div id="loadingOverlay" style="
      position: fixed;
            top: 0;
 left: 0;
        width: 100%;
     height: 100%;
            background: rgba(0, 0, 0, 0.7);
       z-index: 9999;
            display: flex;
          justify-content: center;
        align-items: center;
">
            <div class="text-center text-white">
      <div class="spinner-border mb-3" role="status">
       <span class="visually-hidden">Cargando...</span>
        </div>
     <p class="h5">${message}</p>
            </div>
        </div>
    `;
  
  $('body').append(overlayHtml);
}

function hideLoadingOverlay() {
    $('#loadingOverlay').fadeOut(function() {
        $(this).remove();
 });
}

// ========== Toast Notifications ==========
function showToast(message, type) {
    type = type || 'info'; // info, success, warning, danger
    
    var iconClass = {
        'info': 'fa-info-circle',
      'success': 'fa-check-circle',
        'warning': 'fa-exclamation-triangle',
        'danger': 'fa-times-circle'
    }[type];
    
    var toastHtml = `
   <div class="toast align-items-center text-white bg-${type} border-0 position-fixed top-0 end-0 m-3" 
   role="alert" style="z-index: 9999;">
            <div class="d-flex">
        <div class="toast-body">
   <i class="fas ${iconClass}"></i> ${message}
       </div>
              <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
          </div>
     </div>
    `;
    
    var toastElement = $(toastHtml);
    $('body').append(toastElement);
    
    var toast = new bootstrap.Toast(toastElement[0], { delay: 3000 });
toast.show();
    
 toastElement.on('hidden.bs.toast', function() {
        $(this).remove();
    });
}

// ========== Number Format ==========
function formatNumber(number) {
    return new Intl.NumberFormat('es-PE').format(number);
}

function formatCurrency(amount) {
    return 'S/ ' + formatNumber(amount.toFixed(2));
}

// ========== Date Format ==========
function formatDate(dateString) {
    var date = new Date(dateString);
    var options = { year: 'numeric', month: 'long', day: 'numeric' };
    return date.toLocaleDateString('es-PE', options);
}

function formatDateTime(dateString) {
    var date = new Date(dateString);
    var options = { 
        year: 'numeric', 
        month: 'long', 
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    };
    return date.toLocaleDateString('es-PE', options);
}

// ========== Phone Format ==========
function formatPhone(phone) {
    // Formato: +51 987 654 321
    if (phone.startsWith('+51')) {
      return phone.replace(/(\+51)(\d{3})(\d{3})(\d{3})/, '$1 $2 $3 $4');
    }
    return phone;
}

// ========== Confirm Navigation ==========
function confirmNavigation(message) {
    message = message || '¿Está seguro que desea salir? Los cambios no guardados se perderán.';
    return confirm(message);
}

// ========== Disable Double Submit ==========
$('form').on('submit', function() {
    var form = $(this);
    
// Deshabilitar botón submit
    form.find('button[type="submit"]').prop('disabled', true).html(
        '<i class="fas fa-spinner fa-spin"></i> Guardando...'
    );
    
    // Re-habilitar después de 3 segundos (por si hay errores de validación)
  setTimeout(function() {
        form.find('button[type="submit"]').prop('disabled', false).html(
            '<i class="fas fa-save"></i> Guardar'
        );
    }, 3000);
});

// ========== Global Error Handler ==========
$(document).ajaxError(function(event, jqxhr, settings, thrownError) {
    console.error('AJAX Error:', thrownError);
    showToast('Error al procesar la solicitud. Por favor, intente nuevamente.', 'danger');
  hideLoadingOverlay();
});

// ========== Export Functions ==========
window.RestaurantApp = {
    showLoadingOverlay: showLoadingOverlay,
    hideLoadingOverlay: hideLoadingOverlay,
    showToast: showToast,
    showDeleteModal: showDeleteModal,
    formatNumber: formatNumber,
    formatCurrency: formatCurrency,
    formatDate: formatDate,
    formatDateTime: formatDateTime,
    formatPhone: formatPhone,
    confirmNavigation: confirmNavigation
};
