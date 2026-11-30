using System;
using System.Linq;

namespace REDABI.Utility
{
    /// <summary>
    /// Matriz de constantes y roles centralizados del sistema REDABI.
    /// Evita cadenas mágicas y hardcoding disperso en controladores y servicios.
    /// </summary>
    public static class RolesSistema
    {
        public const string Administrador = "0";
        public const string Tecnico = "1";
        public const string CoordinacionEstatal = "2";
        public const string ValidadorCentral = "3";
        public const string ValidadorTerritorial = "4";
        public const string NCAdmin = "6";
        public const string ConsultaOperativa = "8";
        public const string NivelCentral9 = "9";
        public const string NivelCentral10 = "10";
        public const string NivelCentral11 = "11";
        public const string EspecialistaDatos = "12";
        public const string N23Estatal = "13";
        public const string SubgerenciaNC = "14";
        public const string APBDG = "19";
        public const string CoordinadorZona = "20";
        public const string N23Nacional = "21";
        public const string Consultivo = "22";
        public const string OficinasCentrales = "23";

        // Grupos de roles para autorización
        public const string GrupoRevisores = "13,14,20,21";
        public const string GrupoTodosRevision = "0,1,2,3,4,6,8,12,13,14,20,21,23";
        public const string GrupoOficinasCentrales = "Administrador,0,2,12,23";
        public const string GrupoReincorporacion = "0,6";

        private static readonly string[] RolesCentralesArray = { "0", "6", "3", "4", "9", "10", "11", "14", "19", "21" };

        /// <summary>
        /// Determina si un rol corresponde al Nivel Central o Super Admin.
        /// </summary>
        public static bool EsNivelCentral(string? rolClaim, bool esInRoleAdmin = false)
        {
            if (esInRoleAdmin) return true;
            if (string.IsNullOrEmpty(rolClaim)) return false;
            return RolesCentralesArray.Contains(rolClaim);
        }

        /// <summary>
        /// Determina si un rol tiene permisos para reactivar/reincorporar comunidades o productores.
        /// </summary>
        public static bool PuedeReincorporar(string? rolClaim, bool esInRoleAdmin = false)
        {
            if (esInRoleAdmin) return true;
            return rolClaim == Administrador || rolClaim == NCAdmin;
        }
    }
}
