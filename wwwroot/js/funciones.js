
/* ============================================
    Utilidad general
 ============================================*/

let Utils = {    
    toast: function (mensaje, tipo) {
        let iconos = {
            success: 'check_circle',
            error: 'error',
            warning: 'warning',
            info: 'info'
        };

        let clases = {
            success: 'green darken-2',
            error: 'red darken-2',
            warning: 'orange darken-2',
            info: 'blue darken-2'
        };

        M.toast({
            html: '<i class="material-icons left">' + iconos[tipo] + '</i>' + mensaje,
            classes: clases[tipo],
            displayLength: 3000
        });
    },

    // Inicializar selects de Materialize
    initSelects: function () {
        let selects = document.querySelectorAll('select');
        M.FormSelect.init(selects);
    },

    // POST con JSON
    postJson: function (url, data) {
        return fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        })
            .then(function (response) {
                return response.json();
            });
    },

    // POST con form data
    postForm: function (url, data) {
        return fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: data
        })
            .then(function (response) {
                return response.json();
            });
    },

    // Confirmarcion
    confirmar: function (mensaje) {
        return confirm(mensaje);
    },

    // Validar nombre de usuario
    validarUsuario: function (usuario) {
        if (!usuario || usuario.trim().length < 3) {
            Utils.toast('El usuario debe tener al menos 3 caracteres.', 'warning');
            return false;
        }
        if (usuario.length > 20) {
            Utils.toast('El usuario no puede superar los 20 caracteres.', 'warning');
            return false;
        }
        if (!/^[a-zA-Z0-9_]+$/.test(usuario)) {
            Utils.toast('El usuario solo puede contener letras, números y guiones bajos.', 'warning');
            return false;
        }
        return true;
    },

    // Validar nombre completo
    validarNombreCompleto: function (nombre) {
        if (!nombre || nombre.trim().length < 5) {
            Utils.toast('El nombre debe tener al menos 5 caracteres.', 'warning');
            return false;
        }
        if (nombre.length > 100) {
            Utils.toast('El nombre no puede superar los 100 caracteres.', 'warning');
            return false;
        }
        if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$/.test(nombre)) {
            Utils.toast('El nombre solo puede contener letras y espacios.', 'warning');
            return false;
        }
        return true;
    },

    // Validar email
    validarEmail: function (email) {
        if (!email || email.trim() === '') {
            return true; // El email es opcional
        }
        var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!regex.test(email)) {
            Utils.toast('El formato del email no es válido.', 'warning');
            return false;
        }
        if (email.length > 100) {
            Utils.toast('El email no puede superar los 100 caracteres.', 'warning');
            return false;
        }
        return true;
    }
};

/* ============================================
    Funciones principales
 ============================================*/

//#region Usuarios

let Usuarios = {
    // Verificar disponibilidad de usuario
    verificarDisponibilidad: function (login, callback) {
        if (!Utils.validarUsuario(login)) {
            callback(false);
            return;
        }

        Utils.postForm('/Usuarios/VerificarUsuario', 'usuario=' + encodeURIComponent(login))
            .then(function (data) {
                if (data.existe) {
                    Utils.toast('Ya existe ese nombre de usuario.', 'warning');
                    callback(false);
                } else {
                    Utils.toast('Usuario disponible.', 'success');
                    callback(true);
                }
            })
            .catch(function (error) {                
                Utils.toast('Error al verificar usuario.', 'error');
                callback(false);
            });
    },

    crear: function (datos, onSuccess) {
        // Validaciones del lado del cliente
        if (!Utils.validarUsuario(datos.UsuarioLogin)) return;
        if (!Utils.validarNombreCompleto(datos.UsuarioNombre)) return;
        if (!Utils.validarEmail(datos.UsuarioMail)) return;

        Utils.postJson('/Usuarios/CrearUsuario', datos)
            .then(function (data) {
                if (data.success) {
                    Utils.toast('Usuario creado correctamente.', 'success');
                    if (onSuccess) onSuccess();
                } else if (data.errores) {
                    // errores de validación del servidor
                    data.errores.forEach(function (err) {
                        Utils.toast(err, 'error');
                    });
                    } else {
                        Utils.toast('Error al crear el usuario.', 'error');
                    }
            })
            .catch(function (error) {                
                Utils.toast('Ocurrió un error.', 'error');
            });
    },
    
    obtener: function (login, onSuccess) {
        fetch('/Usuarios/ObtenerUsuario?login=' + encodeURIComponent(login))
            .then(function (response) { return response.json(); })
            .then(function (data) {
                if (data.success) {
                    if (onSuccess) onSuccess(data);
                } else {
                    Utils.toast('Error al cargar usuario.', 'error');
                }
            })
            .catch(function (error) {                
                Utils.toast('Error al cargar usuario.', 'error');
            });
    },

    actualizar: function (datos, onSuccess) {
        if (!Utils.validarNombreCompleto(datos.UsuarioNombre)) return;
        if (!Utils.validarEmail(datos.UsuarioMail)) return;

        Utils.postJson('/Usuarios/ActualizarUsuario', datos)
            .then(function (data) {
                if (data.success) {
                    Utils.toast('Usuario actualizado.', 'success');
                    if (onSuccess) onSuccess();
                } else if (data.errores) {
                    data.errores.forEach(function (err) {
                        Utils.toast(err, 'error');
                        });
                    } else {
                        Utils.toast('Error al actualizar.', 'error');
                    }
            })
            .catch(function (error) {                
                Utils.toast('Error al guardar', 'error');
            });
    },

    darDeBaja: function (login, onSuccess) {
        if (!Utils.confirmar('¿Está seguro que desea dar de baja al usuario ' + login + '?')) {
            return;
        }
        Utils.postForm('/Usuarios/EliminarUsuario', 'login=' + encodeURIComponent(login))
            .then(function (data) {
                if (data.success) {
                    Utils.toast('Usuario dado de baja.', 'success');
                    if (onSuccess) onSuccess();
                } else {
                    Utils.toast('Error al dar de baja.', 'error');
                }
            })
            .catch(function (error) {                
                Utils.toast('Error', 'error');
            });
    },

    blanquearClave: function (login, onSuccess) {
        if (!Utils.confirmar('¿Está seguro que desea blanquear la contraseña del usuario ' + login + '?')) {
            return;
        }
        Utils.postForm('/Usuarios/ResetearClave', 'login=' + encodeURIComponent(login))
            .then(function (data) {
                if (data.success) {
                    Utils.toast('Contraseña blanqueada.', 'success');
                    if (onSuccess) onSuccess();
                } else {
                    Utils.toast('Error al blanquear contraseña.', 'error');
                }
            })
            .catch(function (error) {                
                Utils.toast('Error', 'error');
            });
    },

    recolectarAccesos: function () {
        let accesos = [];
        let checks = document.querySelectorAll('.acceso-checkbox');

        for (let i = 0; i < checks.length; i++) {
            let check = checks[i];
            let colHab = check.getAttribute('data-columna-habilitado');
            let colGrp = check.getAttribute('data-columna-grupo');
            let idSelect = check.getAttribute('data-grupo-select');
            let selectGrp = document.getElementById(idSelect);

            accesos.push({
                ColumnaHabilitado: colHab,
                ColumnaGrupo: colGrp,
                Valor: check.checked,
                Grupo: parseInt(selectGrp.value) || 0
            });
        }
        return accesos;
    }
//#endregion Usuarios
};