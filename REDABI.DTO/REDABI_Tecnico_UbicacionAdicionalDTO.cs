using System;
using System.Text.Json.Serialization;

namespace REDABI.DTO;

public class REDABI_Tecnico_UbicacionAdicionalDTO
{
    [JsonPropertyName("iCveTecnicoUbicacion")]
    public int iCveTecnicoUbicacion { get; set; }

    [JsonPropertyName("iCveTecnico")]
    public int iCveTecnico { get; set; }

    [JsonPropertyName("iCveEntidadFederativa")]
    public int iCveEntidadFederativa { get; set; }

    [JsonPropertyName("cDescEntidadFederativa")]
    public string? cDescEntidadFederativa { get; set; }

    [JsonPropertyName("iCveMunicipio")]
    public int iCveMunicipio { get; set; }

    [JsonPropertyName("cDescMunicipio")]
    public string? cDescMunicipio { get; set; }

    [JsonPropertyName("cLocalidad")]
    public string? cLocalidad { get; set; }

    [JsonPropertyName("cNombreComunidadMilpera")]
    public string? cNombreComunidadMilpera { get; set; }

    [JsonPropertyName("iNumeroProductores")]
    public int? iNumeroProductores { get; set; }

    [JsonPropertyName("iCveUsuario")]
    public int? iCveUsuario { get; set; }

    [JsonPropertyName("bActivo")]
    public bool bActivo { get; set; }
}
