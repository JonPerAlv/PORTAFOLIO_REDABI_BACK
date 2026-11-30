using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.Utility
{
    public static class CommonCatalogs
    {
        public const string Cliente = "Cliente";
        public const int AppId = 1;

        public enum RegimenHidrico
        {
            Temporal = 1,
            TemporalMasPuntaRiego = 2,
            TemporalMasRiegoAuxilio = 3,
            Riego = 4,
            HumedadResidual = 5
        }


        public enum Clima
        {
            CalidoHumedo = 1,
            CalidoSubhumedo = 2,
            Semisecos = 3,
            Muyseco = 4,
            TempladoHumedo = 5,
            TempladoSubhumedo = 6,
            Semifrio = 7,
            Frio = 8
        }

        public enum SueloPendiente
        {
            Moderada = 1,
            Fuerte = 2,
            Abrupta = 3
        }

        public enum TexturaSuelo
        {
            Arcilloso = 1,
            ArcillosoArenoso = 2,
            ArcillosoLimoso = 3,
            Arenoso = 4,
            Franco = 5,
            FrancoArenoso = 6,
            FrancoArenosoArcilloso = 7,
            FrancoLimoso = 8,
            FrancoLimosoArcilloso = 9,
            Limoso = 10,
        }

        public enum PeriodoCultivo
        {
            Inicio = 1,
            Durante = 2,
            Final = 2
        }

        public enum RangoPeriodoCultivo
        {
            Bueno = 1,
            Medio = 2,
            Malo = 3
        }

        public enum Desvacheo
        {
            Manual = 1,
            Mecanica = 2
        }

        public enum Traccion
        {
            Animal = 1,
            Mecanica = 2
        }

        public enum EtapaFenologica
        {
            V1= 1,
            V2 = 2,
            V3 = 3,
            V4 = 4,
            V5 = 5,
            V6 = 6,
            V7 = 7
        }
    }
}

