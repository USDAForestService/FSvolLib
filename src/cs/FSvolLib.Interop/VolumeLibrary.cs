using FSvolLib.Interop.Native;
using FSvolLib.Interop.Native.CModels;
using System.Runtime.InteropServices;

namespace FSvolLib.Interop;


public static class VolumeLibrary
{
    private static readonly Lazy<IVolumeLibraryInstance> _lazyInstance = new Lazy<IVolumeLibraryInstance>(() => new CachingVolumeLibraryInstance());

    public static IVolumeLibraryInstance Instance => _lazyInstance.Value;

    public static string GetVersion() => Instance.GetVersion();

    public static string GetVolumeEquationNumber(VolumeCalculationOptions options)
        => Instance.GetVolumeEquationNumber(options);

    public static double GetHeightAtDiameter(string volEqNumber, TreeMeasurment tree, double diameter)
        => Instance.GetDiameterAtHeight(volEqNumber, tree, diameter);

    public static double GetDiameterAtHeight(string volEqNumber, TreeMeasurment tree, double height)
        => Instance.GetDiameterAtHeight(volEqNumber, tree, height);

    public static int GetNumberOfLogs(VolumeCalculationOptions options, TreeMeasurment tree)
        => Instance.GetNumberOfLogs(options, tree);

    public static FsvolResult CalculateVolume(VolumeCalculationOptions options, TreeMeasurment treeMeasurment)
        => Instance.CalculateVolume(options, treeMeasurment);

}


