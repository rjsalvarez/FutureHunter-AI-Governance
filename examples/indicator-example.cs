#region Información

/*
============================================================================

Indicador : SampleMovingAverage

Versión   : 1.0.0

Fecha     : 01-12-2026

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

Ejemplo de indicador compatible con el estándar
Future Hunter Trading Lab.

----------------------------------------------------------------------------

Historial

v1.0.0
- Creación inicial.

============================================================================
*/

#endregion

#region Using declarations

using System;
using NinjaTrader.NinjaScript;
using NinjaTrader.Data;
using NinjaTrader.Gui.Tools;

#endregion

namespace NinjaTrader.NinjaScript.Indicators
{
    public class SampleMovingAverage : Indicator
    {
        private SMA sma;

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "Sample indicator.";
                Name = "SampleMovingAverage";
                IsOverlay = true;
                Calculate = Calculate.OnBarClose;
            }
            else if (State == State.DataLoaded)
            {
                sma = SMA(20);
            }
        }

        protected override void OnBarUpdate()
        {
            if(CurrentBar < 20)
                return;

            Value[0] = sma[0];
        }
    }
}
