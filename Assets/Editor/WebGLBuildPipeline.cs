using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Separate WebGL build entry point for browser distribution.
/// Kept separate from the existing Android BuildPipeline to avoid changing
/// or removing the current Android build behavior.
/// </summary>
public static class WebGLBuildPipeline
{
    private const string ScenePath = "Assets/_Project/Scenes/MainArena.unity";

    public static void BuildWebGL()
    {
        var output = "build/WebGL";
        Directory.CreateDirectory(output);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = output,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        var report = UnityEditor.BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception(
                $"Unity WebGL build failed: {report.summary.result}\n" +
                $"{report.summary.totalErrors} errors, {report.summary.totalWarnings} warnings");
        }

        Debug.Log($"Apex Arena WebGL build created: {output} ({report.summary.totalSize} bytes)");
    }
}
