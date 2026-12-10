using ExcelDna.Integration;
using FSvolLib.Interop;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSvolLib.Xl
{
    public static partial class Functions
    {
        [ExcelFunction(Description = "Gets the volume library version")]
        public static string GetVersion()
        {
            return VolumeLibrary.GetVersion();
        }

        [ExcelFunction(Description = "Get volume equation number")]
        public static string? GetVolumeEquationNumber(int region, int forest, int district, int fiaSpeciesCode, int product = 1)
        { 
            var options = new VolumeCalculationOptions()
            {
                Region = region,
                Forest = forest,
                District = district,
                FiaCode = fiaSpeciesCode,
                PrimaryProduct = product,
                SecondaryProduct = 2,
            };

            return VolumeLibrary.GetVolumeEquationNumber(options);
        }

    }
}
