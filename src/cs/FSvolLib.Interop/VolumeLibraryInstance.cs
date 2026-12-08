using FSvolLib.Interop.Native;
using FSvolLib.Interop.Native.CModels;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace FSvolLib.Interop;

//[AutoInterface]
public class VolumeLibraryInstance //: IVolumeLibraryInstance
{
    INativeMethods NativeMethods { get; } = NativeMethodProvider.GetNativeMethods();

    public virtual FsvolResult CalculateVolume(VolumeCalculationOptions options, TreeMeasurment treeMeasurment)
    {
        var optionsC = new VolumeCalculationOptions_C(options);
        var treeMeasurmentC = new TreeMeasurment_C(treeMeasurment);

        return CalculateVolume(optionsC, treeMeasurmentC);
    }

    public string GetVersion()
    {
        byte[] buffer = new byte[16];
        unsafe
        {
            fixed (byte* p = buffer)
            {
                NativeMethods.GetVersion((IntPtr)p, buffer.Length);
            }
        }

        int nullIndex = Array.IndexOf(buffer, (byte)0);
        if (nullIndex < 0)
        {
            nullIndex = buffer.Length;
        }

        return Encoding.UTF8.GetString(buffer, 0, nullIndex);
    }

    public string GetVolumeEquationNumber(VolumeCalculationOptions options)
    {
        var optionsC = new VolumeCalculationOptions_C(options);

        byte[] buffer = new byte[16];

        unsafe
        {
            fixed (byte* p = buffer)
            {
                NativeMethods.GetVolumeEquationNumber(ref optionsC, (IntPtr)p, buffer.Length);
            }
        }

        int nullIndex = Array.IndexOf(buffer, (byte)0);
        if (nullIndex < 0)
        {
            nullIndex = buffer.Length;
        }

        return Encoding.UTF8.GetString(buffer, 0, nullIndex);
    }

    public double GetHeightAtDiameter(string volEqNumber, TreeMeasurment tree, double diameter)
    {
        var treeC = new TreeMeasurment_C(tree);
        return NativeMethods.GetHeightAtDiameter(volEqNumber, ref treeC, diameter);
    }

    public double GetDiameterAtHeight(string volEqNumber, TreeMeasurment tree, double height)
    {
        var treeC = new TreeMeasurment_C(tree);
        return NativeMethods.GetDiameterAtHeight(volEqNumber, ref treeC, height);
    }

    public int GetNumberOfLogs(VolumeCalculationOptions options, TreeMeasurment tree)
    {
        var optionsC = new VolumeCalculationOptions_C(options);
        var treeC = new TreeMeasurment_C(tree);

        try
        {
            return NativeMethods.GetNumberOfLogs(ref optionsC, ref treeC);
        }
        finally
        {
            if (optionsC.volumeEquationNumberOverride != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(optionsC.volumeEquationNumberOverride);
            }

            if (optionsC.ecoRegion != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(optionsC.ecoRegion);
            }
        }
    }

    private FsvolResult CalculateVolume(VolumeCalculationOptions_C options, TreeMeasurment_C tree)
    {
        var nativeOptions = options;
        var result = new FsvolResult();

        try
        {
            bool succeeded = NativeMethods.CalculateVolume(ref nativeOptions, ref tree, out IntPtr treeOutputPtr, out IntPtr errorPtr);

            if (errorPtr != IntPtr.Zero)
            {
                var error = Marshal.PtrToStructure<ErrorInfo_C>(errorPtr);
                result.ErrorMessage = error.errorMessage;

                NativeMethods.free_error_info_c(errorPtr);
            }

            if (treeOutputPtr != IntPtr.Zero)
            {
                var nativeTreeOutput = Marshal.PtrToStructure<TreeOutput_C>(treeOutputPtr);
                result.TreeOutput = new TreeOutput(nativeTreeOutput);

                NativeMethods.free_tree_output_c(treeOutputPtr);
            }

            result.Success = succeeded;
            return result;
        }
        finally
        {
            if (nativeOptions.volumeEquationNumberOverride != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(nativeOptions.volumeEquationNumberOverride);
            }

            if (nativeOptions.ecoRegion != IntPtr.Zero)
            {
                Marshal.FreeCoTaskMem(nativeOptions.ecoRegion);
            }
        }
    }


    private static VolumeCalculationOptions_C CreateVolumeCalculationOptions(int fiaCode, int region, int forest, int district, int primaryProduct, int secondaryProduct, string volumeEquationNumberOverride = "", string ecoRegion = "")
    {
        var options = new VolumeCalculationOptions_C
        {
            fiaCode = fiaCode,
            region = region,
            forest = forest,
            district = district,
            primaryProduct = primaryProduct,
            secondaryProduct = secondaryProduct,
            volumeCalculationOptions = 0,
            auxFlag = 0,
            volumeEquationNumberOverride = volumeEquationNumberOverride.MarshalString(),
            ecoRegion = ecoRegion.MarshalString(),
        };

        return options;
    }

    private static TreeMeasurment_C CreateTreeMeasurement(double dbh, double totalHeight)
    {
        return new TreeMeasurment_C
        {
            dbh = dbh,
            totalHeight = totalHeight,
            merchHeightUnit = 0,
            isLive = true,
            formClass = 80,
            stems = 1,
            referenceHeight = 0.0,
            merchHeightSaw = 0.0,
            merchHeightNonsaw = 0.0
        };
    }
}

internal class CachingVolumeLibraryInstance : VolumeLibraryInstance
{
    private readonly ConcurrentDictionary<VolumeCacheKey, Lazy<FsvolResult>> _cache = new();

    public void ClearCache() => _cache.Clear();

    public override FsvolResult CalculateVolume(VolumeCalculationOptions options, TreeMeasurment treeMeasurment)
    {
        // Generate the immutable cache key
        var key = VolumeCacheKey.Create(options, treeMeasurment);

        // GetOrAdd instantly returns the Lazy object safely.
        // The actual P/Invoke only executes inside LazyThreadSafetyMode.ExecutionAndPublication
        var lazyResult = _cache.GetOrAdd(key, k => new Lazy<FsvolResult>(() =>
        {
            return base.CalculateVolume(options, treeMeasurment);
        }));

        // Evaluating .Value is completely thread-safe and blocked until the single winning thread finishes
        return lazyResult.Value;
    }

    protected readonly record struct VolumeCacheKey
    {
        // Grouping by standard primitives to match C++ inputs perfectly
        public readonly int FiaCode;
        public readonly byte AuxFlag;
        public readonly int Region;
        public readonly int Forest;
        public readonly int District;
        public readonly int PrimaryProduct;
        public readonly int SecondaryProduct;
        public readonly int VolumeCalculationType;
        public readonly string VolumeEquationNumberOverride;
        public readonly string EcoRegion;
        public readonly int BasalArea;
        public readonly int SiteIndex;

        public readonly double TotalHeight;
        public readonly double ReferenceHeight;
        public readonly double MerchHeightSaw;
        public readonly double MerchHeightNonsaw;
        public readonly int MerchHeightUnit;
        public readonly double HeightToFirstLiveLimb;
        public readonly double HeightToTopBroken;
        public readonly bool IsLive;
        public readonly double Dbh;
        public readonly double Drc;
        public readonly double ReferenceDiameter;
        public readonly double TopBrokenDiameter;
        public readonly int FormClass;
        public readonly double StumpHeightOverride;
        public readonly double MinTopDibSawOverride;
        public readonly double MinTopDibNonSawOverride;
        public readonly double Cull;
        public readonly int Decaycd;
        public readonly double CrownRatio;
        public readonly int Stems;

        public static VolumeCacheKey Create(VolumeCalculationOptions opts, TreeMeasurment meas)
        {
            return new VolumeCacheKey(opts, meas);
        }

        private VolumeCacheKey(VolumeCalculationOptions opts, TreeMeasurment meas)
        {
            FiaCode = opts.FiaCode;
            AuxFlag = (byte)opts.AuxFlag;
            Region = opts.Region;
            Forest = opts.Forest;
            District = opts.District;
            PrimaryProduct = opts.PrimaryProduct;
            SecondaryProduct = opts.SecondaryProduct;
            VolumeCalculationType = (int)opts.VolumeCalculationType;
            VolumeEquationNumberOverride = opts.VolumeEquationNumberOverride ?? string.Empty;
            EcoRegion = opts.EcoRegion ?? string.Empty;
            BasalArea = opts.BasalArea;
            SiteIndex = opts.SiteIndex;

            // Apply 1-decimal rounding safety to all double properties
            TotalHeight = Math.Round(meas.TotalHeight, 1);
            ReferenceHeight = Math.Round(meas.ReferenceHeight, 1);
            MerchHeightSaw = Math.Round(meas.MerchHeightSaw, 1);
            MerchHeightNonsaw = Math.Round(meas.MerchHeightNonsaw, 1);
            MerchHeightUnit = (int)meas.MerchHeightUnit;
            HeightToFirstLiveLimb = Math.Round(meas.HeightToFirstLiveLimb, 1);
            HeightToTopBroken = Math.Round(meas.HeightToTopBroken, 1);
            IsLive = meas.IsLive;
            Dbh = Math.Round(meas.Dbh, 1);
            Drc = Math.Round(meas.Drc, 1);
            ReferenceDiameter = Math.Round(meas.ReferenceDiameter, 1);
            TopBrokenDiameter = Math.Round(meas.TopBrokenDiameter, 1);
            FormClass = meas.FormClass;
            StumpHeightOverride = Math.Round(meas.StumpHeightOverride, 1);
            MinTopDibSawOverride = Math.Round(meas.MinTopDibSawOverride, 1);
            MinTopDibNonSawOverride = Math.Round(meas.MinTopDibNonSawOverride, 1);
            Cull = Math.Round(meas.Cull, 1);
            Decaycd = meas.Decaycd;
            CrownRatio = Math.Round(meas.CrownRatio, 1);
            Stems = meas.Stems;
        }
    }
}
