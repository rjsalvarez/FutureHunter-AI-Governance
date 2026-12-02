#region Información

/*
============================================================================

Estrategia : SampleTrendStrategy

Versión    : 1.0.0

Fecha      : 01-12-2026

Autor:
Mario Rojas A. - Future Hunter Trading Lab

Generado con:
Future Hunter AI Framework

Asistente IA:
Claude / GPT / Copilot

Estado:
Development

============================================================================

Descripción

Estrategia de ejemplo para demostrar
las políticas del framework.

----------------------------------------------------------------------------

Incluye:

- Gestión de riesgo
- Stop Loss
- Versionado
- Trazabilidad

============================================================================
*/

#endregion

#region Using declarations

using System;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.Strategies;

#endregion

namespace NinjaTrader.NinjaScript.Strategies
{
    public class SampleTrendStrategy : Strategy
    {
        [NinjaScriptProperty]
        public int StopTicks
        {
            get;
            set;
        }

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Name = "SampleTrendStrategy";
                StopTicks = 20;
            }
        }

        protected override void OnBarUpdate()
        {
            if(CurrentBar < 20)
                return;

            // Ejemplo únicamente

            if(Position.MarketPosition == MarketPosition.Flat)
            {
                EnterLong();
                SetStopLoss(CalculationMode.Ticks, StopTicks);
            }
        }
    }
}
