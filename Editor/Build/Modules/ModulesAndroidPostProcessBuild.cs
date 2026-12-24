#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using AffiseAttributionLib.Editor.Config;
using UnityEditor.Android;

namespace AffiseAttributionLib.Editor.Build
{
    internal class ModulesAndroidPostProcessBuild : IPostGenerateGradleAndroidProject
    {
        private const string GradleFile = "build.gradle";
        private const string SettingsGradleFile = "settings.gradle";
        private const string AffiseRepositoryUrl = "https://europe-west4-maven.pkg.dev/ma-sdk/sdk";
        private const string ModulesComment = "//// BUILD SETTINGS AFFISE MODULES ////";

        public int callbackOrder => 1;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            AddRepository(Path.GetFullPath(Path.Combine(path, "..")));
            var gradlePath = GetBuildPath(path, GradleFile);
            AddDependencies(gradlePath);
        }

        private string GetBuildPath(string basePath, string path) => Path.Join(basePath, path);

        private static void AddRepository(string projectPath)
        {
            var settingsPath = Path.Combine(projectPath, SettingsGradleFile);
            var settings = File.Exists(settingsPath) ? File.ReadAllText(settingsPath) : string.Empty;
            if (settings.Contains(AffiseRepositoryUrl)) return;

            var usesSettingsRepositories = Regex.IsMatch(settings, @"(?m)^\s*dependencyResolutionManagement\s*\{");
            var repositoryPath = usesSettingsRepositories ? settingsPath : Path.Combine(projectPath, GradleFile);
            if (!usesSettingsRepositories && File.ReadAllText(repositoryPath).Contains(AffiseRepositoryUrl)) return;

            var block = usesSettingsRepositories ? "dependencyResolutionManagement" : "allprojects";
            File.AppendAllText(repositoryPath, $@"
{block} {{
    repositories {{
        maven {{
            url = uri(""{AffiseRepositoryUrl}"")
            content {{ includeGroup(""com.affise"") }}
        }}
    }}
}}
");
        }

        private void AddDependencies(string gradlePath)
        {
            var result = new List<string>();

            var dependencies = AffiseEditorConfig.GetDependencies().Item1;
            var allModulesNames = AffiseEditorConfig.GetAllModulesNames().Item1;

            var gradleContent = File.ReadAllText(gradlePath);
            var textLines = gradleContent
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Split(new[] { '\n' });

            var inDependencies = false;
            var updated = false;

            foreach (var line in textLines) //line loop
            {
                if (line == "dependencies {")
                {
                    inDependencies = true;
                }
                else
                {
                    switch (inDependencies)
                    {
                        // add new dependencies at section end
                        case true when line == "}":
                        {
                            inDependencies = false;
                            result.Add($"    {ModulesComment}");
                            foreach (var dependency in dependencies) //dependencies loop
                            {
                                if (string.IsNullOrWhiteSpace(dependency.Module)) continue; //dependencies loop
                                // add new dependencies
                                result.Add($"    implementation '{dependency.Module}:{dependency.Version}'");
                                updated = true;
                            }
                            result.Add($"    {ModulesComment}");
                            break;
                        }
                        // remove all old dependencies
                        case true when allModulesNames.Any(name => line.Contains(name)):
                            updated = true;
                            continue; //line loop
                        case true when line.Contains(ModulesComment):
                            updated = true;
                            continue; //line loop
                    }
                }

                result.Add(line);
            }

            if (!updated) return;

            File.WriteAllText(gradlePath, string.Join("\n", result) + "\n");
        }
    }
}
