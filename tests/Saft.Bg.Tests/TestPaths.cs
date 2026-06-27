using System;
using System.IO;

namespace Saft.Bg.Tests;

/// <summary>
/// Resolves paths to the official NRA SAF-T spec artifacts under <c>spec/official-V_1.0.2</c>,
/// independent of the test runner's working directory (walks up to the repo root).
/// </summary>
internal static class TestPaths
{
    public static string RepoRoot { get; } = FindRepoRoot();

    private static string SchemaDir => Path.Combine(
        RepoRoot, "spec", "official-V_1.0.2", "SAFT_BG_Schema_V_1.0.2");

    public static string Xsd => Path.Combine(SchemaDir, "BG_SAFT_Schema_V_1.0.2.xsd");

    public static string MonthlySample => Path.Combine(SchemaDir, "VS_SAMPLE_AuditFile_Monthly_V_1.0.2.xml");
    public static string AnnualSample => Path.Combine(SchemaDir, "VS_SAMPLE_AuditFile_Annual_V_1.0.xml");
    public static string OnDemandSample => Path.Combine(SchemaDir, "VS_SAMPLE_AuditFile_OnDemand_V_1.0.xml");

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Saft.Bg.sln")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not locate repo root (Saft.Bg.sln) starting from '{AppContext.BaseDirectory}'.");
    }
}
