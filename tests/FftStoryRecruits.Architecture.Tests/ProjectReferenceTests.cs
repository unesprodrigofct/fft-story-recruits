using System.Xml.Linq;
using Xunit;

namespace FftStoryRecruits.Architecture.Tests;

public sealed class ProjectReferenceTests
{
    [Fact]
    public void Core_has_no_production_project_references()
    {
        var references = ReadProjectReferences(
            "src/core/FftStoryRecruits.Core/FftStoryRecruits.Core.csproj");

        Assert.True(
            references.Count == 0,
            $"Core must not reference production projects. Found: {string.Join(", ", references)}");
    }

    [Fact]
    public void Application_references_only_Core()
    {
        var references = ReadProjectReferences(
            "src/application/FftStoryRecruits.Application/FftStoryRecruits.Application.csproj");

        var expected = new[] { "src/core/FftStoryRecruits.Core/FftStoryRecruits.Core.csproj" };
        var unexpected = references.Except(expected, StringComparer.Ordinal).ToArray();
        var missing = expected.Except(references, StringComparer.Ordinal).ToArray();

        Assert.True(
            unexpected.Length == 0 && missing.Length == 0,
            $"Application project references mismatch. Unexpected: {string.Join(", ", unexpected)}. " +
            $"Missing: {string.Join(", ", missing)}.");
    }

    private static IReadOnlyList<string> ReadProjectReferences(string projectRelativePath)
    {
        var repositoryRoot = FindRepositoryRoot();
        var projectPath = Path.Combine(
            repositoryRoot,
            projectRelativePath.Replace('/', Path.DirectorySeparatorChar));
        var projectDirectory = Path.GetDirectoryName(projectPath)!;
        var document = XDocument.Load(projectPath);

        return document
            .Descendants()
            .Where(element => element.Name.LocalName == "ProjectReference")
            .Select(element => element.Attribute("Include")?.Value
                ?? throw new InvalidDataException("ProjectReference element is missing Include."))
            .Select(include => Path.GetRelativePath(
                    repositoryRoot,
                    Path.GetFullPath(Path.Combine(projectDirectory, include)))
                .Replace('\\', '/'))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToArray();
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "FFTStoryRecruits.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not find FFTStoryRecruits.sln above '{AppContext.BaseDirectory}'.");
    }
}
