using System;
using System.Text.RegularExpressions;

namespace REDABI.Utility
{
    public class Validaciones
    {
        public static bool CurpValida(string curp)
        {
            var re = @"^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|NE)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$";
            Regex rx = new Regex(re, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            var validado = rx.IsMatch(curp);

            if (!validado)  //Coincide con el formato general?
                return false;

            //Validar que coincida el dígito verificador
            if (!curp.EndsWith(DigitoVerificador(curp.ToUpper())))
                return false;

            return true; //Validado
        }

        public static bool ValidarCURPCompleta(string curp, out string advertencia)
        {
            advertencia = null;

            if (string.IsNullOrEmpty(curp))
                throw new Exception("La CURP no puede estar vacía.");

            curp = curp.ToUpper().Trim();

            // 1. Validar por regex
            var re = @"^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|NE)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$";
            Regex rx = new Regex(re, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!rx.IsMatch(curp))
                throw new Exception("El formato de la CURP no es válido.");

            // 2. Validar dígito verificador
            if (!curp.EndsWith(DigitoVerificador(curp)))
                throw new Exception("El dígito verificador de la CURP no es correcto.");

            // 3. Obtener fecha de nacimiento y edad
            string anioDigitos = curp.Substring(4, 2);
            string mesDigitos = curp.Substring(6, 2);
            string diaDigitos = curp.Substring(8, 2);

            char penultimoChar = curp[16];
            int anioNacimiento = char.IsDigit(penultimoChar) ? 1900 + int.Parse(anioDigitos) : 2000 + int.Parse(anioDigitos);

            DateTime fechaNacimiento;
            try
            {
                fechaNacimiento = new DateTime(anioNacimiento, int.Parse(mesDigitos), int.Parse(diaDigitos));
            }
            catch
            {
                throw new Exception("La fecha de nacimiento contenida en la CURP no es válida.");
            }

            int edadPersona = edad(fechaNacimiento);

            // 4. Validar menor de edad
            if (edadPersona < 18)
                throw new Exception("La persona es menor de edad, no se permite su registro.");

            // 5. Validar mayor de 100 años
            if (edadPersona > 100)
            {
                advertencia = "Advertencia: La persona es mayor de 100 años (" + edadPersona + " años).";
            }

            return true;
        }

        public static string DigitoVerificador(string curp17)
        {
            //Fuente https://consultas.curp.gob.mx/CurpSP/
            var diccionario = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
            var suma = 0.0;
            var digito = 0.0;
            for (var i = 0; i < 17; i++)
            {
                int index = diccionario.IndexOf(curp17[i]);
                if (index < 0) index = 0;
                suma = suma + index * (18 - i);
            }
            digito = 10 - suma % 10;
            if (digito == 10) return "0";
            return digito.ToString();
        }

        public static bool CURPNino(string value)
        {
            bool resultado = false;

            string cFechaCurp = value.Substring(4, 6);
            string AnioFecha = value.Substring(4, 2);
            DateTime dFechaNacimiento;

            int iAnioFecha = Int32.Parse(AnioFecha);

            if (iAnioFecha > Int32.Parse(DateTime.Now.Year.ToString().Substring(2, 2)))
            {
                cFechaCurp = "19" + cFechaCurp;
            }
            else
            {
                cFechaCurp = "20" +
                    "" +
                    "" + cFechaCurp;
            }

            dFechaNacimiento = DateTime.Parse(cFechaCurp.Substring(0, 4) + "/" + cFechaCurp.Substring(4, 2) + "/" + cFechaCurp.Substring(6, 2));

            if (edad(dFechaNacimiento) <= 18)
            {
                resultado = true;
            }
            return resultado;
        }

        public static int edad(DateTime fch_naciminto)
        {
            int year = DateTime.Now.Year - fch_naciminto.Year;
            int month = DateTime.Now.Month - fch_naciminto.Month;
            int day = DateTime.Now.Day - fch_naciminto.Day;
            if (month < 0)
            {
                return year - 1;
            }
            else if (month == 0)
            {
                return day <= 0 ? year : year - 1;
            }
            else
            {
                return year;
            }
        }
    }
}
