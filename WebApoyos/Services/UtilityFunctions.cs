namespace WebApoyos.Services
{
    public static class UtilityFunctions
    {
        /* Función Nombre Completo */
        public static string NombreCompleto(string _nombreUno, string _nombreDos, string _apellidoUno, string _apellidoDos)
        {
            string nombreCompleto = null;

            if ((!String.IsNullOrEmpty(_nombreDos)) && (!String.IsNullOrEmpty(_apellidoDos)))
            {
                nombreCompleto = _nombreUno + " " + _nombreDos + " " + _apellidoUno + " " + _apellidoDos;

            }
            else if ((!String.IsNullOrEmpty(_nombreDos)) && (String.IsNullOrEmpty(_apellidoDos)))
            {
                nombreCompleto = _nombreUno + " " + _nombreDos + " " + _apellidoUno;

            }
            else if ((String.IsNullOrEmpty(_nombreDos)) && (!String.IsNullOrEmpty(_apellidoDos)))
            {
                nombreCompleto = _nombreUno + " " + _apellidoUno + " " + _apellidoDos;

            }
            else if ((String.IsNullOrEmpty(_nombreDos)) && (String.IsNullOrEmpty(_apellidoDos)))
            {
                nombreCompleto = _nombreUno + " " + _apellidoUno;
            }

            return nombreCompleto;
        }
    }
}
