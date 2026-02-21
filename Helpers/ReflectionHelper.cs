using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace SitioUsuarios.Helpers
{
    public static class ReflectionHelper
    {
        /// <summary>
        /// Obtiene una propiedad buscando por el atributo [Column]
        /// </summary>
        public static PropertyInfo ObtenerPropiedadPorColumna(Type tipo, string nombreColumna)
        {
            var propiedades = tipo.GetProperties();

            foreach (var propiedad in propiedades)
            {
                var columnAttribute = propiedad.GetCustomAttribute<ColumnAttribute>();
                if (columnAttribute != null && columnAttribute.Name == nombreColumna)
                {
                    return propiedad;
                }
            }

            return null;
        }

        /// <summary>
        /// Obtiene el valor de una propiedad buscando por el nombre de columna
        /// </summary>
        public static object ObtenerValorPorColumna(object objeto, string nombreColumna)
        {
            if (objeto == null)
                return null;

            var propiedad = ObtenerPropiedadPorColumna(objeto.GetType(), nombreColumna);
            return propiedad?.GetValue(objeto);
        }

        /// <summary>
        /// Obtiene un valor booleano de una propiedad buscando por nombre de columna
        /// Maneja bool, bool?, int e int?
        /// </summary>
        public static bool ObtenerBoolPorColumna(object objeto, string nombreColumna)
        {
            var valor = ObtenerValorPorColumna(objeto, nombreColumna);

            if (valor == null)
                return false;

            if (valor is bool valorBool)
                return valorBool;

            if (valor is int valorInt)
                return valorInt == 1;

            return false;
        }

        /// <summary>
        /// Obtiene un valor entero de una propiedad buscando por nombre de columna
        /// Maneja int e int?
        /// </summary>
        public static int ObtenerIntPorColumna(object objeto, string nombreColumna)
        {
            var valor = ObtenerValorPorColumna(objeto, nombreColumna);

            if (valor == null)
                return 0;

            if (valor is int valorInt)
                return valorInt;

            return 0;
        }

        /// <summary>
        /// Establece un valor en una propiedad buscando por nombre de columna
        /// </summary>
        public static void EstablecerValorPorColumna(object objeto, string nombreColumna, object valor)
        {
            if (objeto == null)
                return;

            var propiedad = ObtenerPropiedadPorColumna(objeto.GetType(), nombreColumna);
            if (propiedad != null && propiedad.CanWrite)
            {
                propiedad.SetValue(objeto, valor);
            }
        }
    }
}