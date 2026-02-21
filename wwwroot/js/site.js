
// Inicializar todos los componentes de Materialize
document.addEventListener('DOMContentLoaded', function() {
    M.AutoInit();
    
    let sidenavElems = document.querySelectorAll('.sidenav');
    let sidenavInstances = M.Sidenav.init(sidenavElems);
    
    let dropdownElems = document.querySelectorAll('.dropdown-trigger');
    let dropdownInstances = M.Dropdown.init(dropdownElems, {
        coverTrigger: false,
        constrainWidth: false
    });
    
    let selectElems = document.querySelectorAll('select');
    let selectInstances = M.FormSelect.init(selectElems);
    
    let modalElems = document.querySelectorAll('.modal');
    let modalInstances = M.Modal.init(modalElems);
    
    let tooltipElems = document.querySelectorAll('.tooltipped');
    let tooltipInstances = M.Tooltip.init(tooltipElems);
    
    let collapsibleElems = document.querySelectorAll('.collapsible');
    let collapsibleInstances = M.Collapsible.init(collapsibleElems);
});

// Notificaciones Toast con Materialize
function mostrarToast(mensaje, tipo = 'info') {
    let classes = '';
    let icono = '';
    
    switch(tipo) {
        case 'success':
            classes = 'green darken-2';
            icono = 'check_circle';
            break;
        case 'error':
            classes = 'red darken-2';
            icono = 'error';
            break;
        case 'warning':
            classes = 'amber darken-2';
            icono = 'warning';
            break;
        case 'info':
            classes = 'blue darken-2';
            icono = 'info';
            break;
        default:
            classes = 'blue darken-2';
            icono = 'info';
    }
    
    M.toast({
        html: `<i class="material-icons left">${icono}</i>${mensaje}`,
        classes: classes,
        displayLength: 5000
    });
}

function verificarSesion() {    
    // redirección del servidor si la sesión expiró
    return true;
}

// Validación de email
function validarEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

// Mensaje para confirmación de operación
function confirmarAccion(mensaje) {
    return confirm(mensaje);
}

// Deshabilitar botón
function deshabilitarBoton(botonId, deshabilitar = true) {
    const boton = document.getElementById(botonId);
    if (boton) {
        boton.disabled = deshabilitar;
        if (deshabilitar) {
            boton.classList.add('disabled');
        } else {
            boton.classList.remove('disabled');
        }
    }
}

// Limpiar formulario
function limpiarFormulario(formId) {
    const form = document.getElementById(formId);
    if (form) {
        form.reset();        
        M.updateTextFields();
        let selectElems = form.querySelectorAll('select');
        M.FormSelect.init(selectElems);
    }
}

// Manejo de errores de fetch
function manejarErrorFetch(error) {    
    M.toast({
        html: '<i class="material-icons left">error</i>Ha ocurrido un error. Por favor, intente nuevamente.',
        classes: 'red darken-2'
    });
}

// Formatear fecha
function formatearFecha(fecha) {
    const d = new Date(fecha);
    const dia = String(d.getDate()).padStart(2, '0');
    const mes = String(d.getMonth() + 1).padStart(2, '0');
    const anio = d.getFullYear();
    return `${dia}/${mes}/${anio}`;
}

// Validar campos requeridos
function validarCamposRequeridos(formId) {
    const form = document.getElementById(formId);
    if (!form) return false;
    
    const camposRequeridos = form.querySelectorAll('[required]');
    let valido = true;
    
    camposRequeridos.forEach(campo => {
        if (!campo.value.trim()) {
            campo.classList.add('invalid');
            valido = false;
        } else {
            campo.classList.remove('invalid');
            campo.classList.add('valid');
        }
    });
    
    if (!valido) {
        M.toast({
            html: '<i class="material-icons left">warning</i>Por favor, complete todos los campos requeridos.',
            classes: 'orange darken-2'
        });
    }
    
    return valido;
}

function resetearValidacion(formId) {
    const form = document.getElementById(formId);
    if (!form) return;
    
    const campos = form.querySelectorAll('input, select, textarea');
    campos.forEach(campo => {
        campo.classList.remove('invalid');
        campo.classList.remove('valid');
    });
}

function mostrarLoader() {
    const loader = document.createElement('div');
    loader.id = 'custom-loader';
    loader.className = 'custom-loader';
    loader.innerHTML = `
        <div class="preloader-wrapper big active">
            <div class="spinner-layer spinner-blue-only">
                <div class="circle-clipper left">
                    <div class="circle"></div>
                </div>
                <div class="gap-patch">
                    <div class="circle"></div>
                </div>
                <div class="circle-clipper right">
                    <div class="circle"></div>
                </div>
            </div>
        </div>
    `;
    document.body.appendChild(loader);
}

function ocultarLoader() {
    const loader = document.getElementById('custom-loader');
    if (loader) {
        loader.remove();
    }
}

// Validar antes de enviar
function validarFormulario(formId) {
    return validarCamposRequeridos(formId);
}

// Confirmar navegación si hay cambios sin guardar
let cambiosSinGuardar = false;

function marcarCambios() {
    cambiosSinGuardar = true;
}

function limpiarMarcaCambios() {
    cambiosSinGuardar = false;
}

window.addEventListener('beforeunload', function (e) {
    if (cambiosSinGuardar) {
        e.preventDefault();
        e.returnValue = '';
        return '';
    }
});

// Detectar cambios en formularios
document.addEventListener('DOMContentLoaded', function() {
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        const inputs = form.querySelectorAll('input, select, textarea');
        inputs.forEach(input => {
            input.addEventListener('change', marcarCambios);
        });
        
        form.addEventListener('submit', limpiarMarcaCambios);
    });
});

// Capitalizar texto
function capitalizar(texto) {
    return texto.charAt(0).toUpperCase() + texto.slice(1).toLowerCase();
}

function sanitizarInput(input) {
    return input.replace(/[<>]/g, '');
}

// Copiar al portapapeles
function copiarAlPortapapeles(texto) {
    navigator.clipboard.writeText(texto).then(function() {
        M.toast({
            html: '<i class="material-icons left">content_copy</i>Copiado al portapapeles.',
            classes: 'blue darken-2'
        });
    }, function(err) {
        M.toast({
            html: '<i class="material-icons left">error</i>Error al copiar.',
            classes: 'red darken-2'
        });
    });
}

function scrollSuave(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        element.scrollIntoView({ behavior: 'smooth' });
    }
}

function esNumero(valor) {
    return !isNaN(parseFloat(valor)) && isFinite(valor);
}

function formatearNumero(numero) {
    return numero.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ".");
}

// Búsquedas
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

//Scroll events
function throttle(func, limit) {
    let inThrottle;
    return function() {
        const args = arguments;
        const context = this;
        if (!inThrottle) {
            func.apply(context, args);
            inThrottle = true;
            setTimeout(() => inThrottle = false, limit);
        }
    };
}
