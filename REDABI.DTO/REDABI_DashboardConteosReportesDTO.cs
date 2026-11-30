namespace REDABI.DTO
{
    /// <summary>
    /// Cifras de las tarjetas de descarga del inicio. Mismas reglas que los reportes que bajan:
    /// "listas" son las que cumplen REDABI_fn_PrimeraRevision_Requisitos o ya se enviaron a
    /// revisión; un comité está completo cuando presidente y tesorero titulares están listos
    /// para tarjeta y sin asignar cuando no tiene ninguno de los dos.
    /// </summary>
    public class REDABI_DashboardConteosReportesDTO
    {
        public int iTarjetasListas { get; set; }
        public int iTarjetasPendientes { get; set; }
        public int iComitesCompletos { get; set; }
        public int iComitesIncompletos { get; set; }
        public int iComitesSinAsignar { get; set; }
        public int iMenosDe10 { get; set; }
    }
}
