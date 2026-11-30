using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public class TecnicoCargaMasivaDTO
{
    // Datos del Excel
    public string Entidad { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string CURP { get; set; } = string.Empty;
    public string PrimerApellido { get; set; } = string.Empty;
    public string SegundoApellido { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    
    // IDs resueltos
    public int? iCveEntidadFederativa { get; set; }
    public int? iCveMunicipio { get; set; }
    
    // Estado de validación
    public bool EsValido { get; set; }
    public List<string> Errores { get; set; } = new List<string>();
    public List<string> Advertencias { get; set; } = new List<string>();
    
    // Flag para selección
    public bool Seleccionado { get; set; }
    
    // Índice de fila (para referencia)
    public int NumeroFila { get; set; }
}

public class ResultadoValidacionCargaMasivaDTO
{
    public int RegistrosValidos { get; set; }
    public int RegistrosInvalidos { get; set; }
    public List<TecnicoCargaMasivaDTO> Registros { get; set; } = new List<TecnicoCargaMasivaDTO>();
}

public class CargaMasivaRequestDTO
{
    public List<TecnicoCargaMasivaDTO> Registros { get; set; } = new List<TecnicoCargaMasivaDTO>();
    public int iCveUsuarioRegistro { get; set; }
}

public class ResultadoCargaMasivaDTO
{
    public int TotalProcesados { get; set; }
    public int Exitosos { get; set; }
    public int Fallidos { get; set; }
    public List<ResultadoCargaDetalleDTO> Detalles { get; set; } = new List<ResultadoCargaDetalleDTO>();
}

public class ResultadoCargaDetalleDTO
{
    public int NumeroFila { get; set; }
    public string CURP { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Exitoso { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public int? iCveTecnico { get; set; }
}
