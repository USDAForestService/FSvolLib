using System;
using ExcelDna.Integration; // Assuming Excel-DNA for your add-in
using FSvolLib.Interop;     // Points to your interop DLL
using System.Collections.Generic;
using System.Text;


namespace FSvolLib.Xl;

public static class TreeLogFunctions
{

    [ExcelFunction(Description = "Get Log Small End Diameter Scaled")]
    public static double LogSmallEndDiameterScaled(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber, 
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.SmallEndDiameterScaled);
    }

    [ExcelFunction(Description = "Get Log Large End Diameter Scaled")]
    public static double LogLargeEndDiameterScaled(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.LargeEndDiameterScaled);
    }

    [ExcelFunction(Description = "Get Log Length")]
    public static double LogLength(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.Length);
    }

    [ExcelFunction(Description = "Get Log Height To Large End Diameter")]
    public static double LogHeightToLargeEndDiameter(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.HeightToLargeEndDiameter);
    }

    [ExcelFunction(Description = "Get Log Gross Board Foot Volume")]
    public static double LogGrossBoardFoot(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.GrossBoardFoot);
    }

    [ExcelFunction(Description = "Get Log Gross Cubic Foot Volume")]
    public static double LogGrossCubicFoot(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.GrossCubicFoot);
    }

    [ExcelFunction(Description = "Get Log International Board Foot Volume")]
    public static double LogInternationalBoardFoot(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.InternationalBoardFoot);
    }

    [ExcelFunction(Description = "Get Log Green Weight")]
    public static double LogGreenWeight(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.GreenWeight);
    }

    [ExcelFunction(Description = "Get Log Dry Weight")]
    public static double LogDryWeight(int region, int forest, int fiaSpeciesCode, double dbh, double totalHeight, int logNumber,
        int product = 1, int district = 1, string volumeEquationOverride = "")
    {
        //if (ExcelDnaUtil.IsInFunctionWizard())
        //{
        //    return 0.0;
        //}
        var measurement = new TreeMeasurment { TotalHeight = totalHeight, Dbh = dbh };
        var options = TreeFunctions.CreateOptions(region, forest, district, fiaSpeciesCode, product, volumeEquationOverride);
        return TreeFunctions.ExecuteAndExtractLog(options, measurement, logNumber, l => l.DryWeight);
    }
}