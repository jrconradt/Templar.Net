using System;
using System.IO;

namespace Templar.Generators;

internal static class TemplateLocation
{
    private const string Folder = "Templates";
    private const string Extension = ".tpl";

    public static string Project(string projectDir)
    {
        var full = Path.GetFullPath(projectDir);
        var last = full[full.Length - 1];
        if (last == Path.DirectorySeparatorChar || last == Path.AltDirectorySeparatorChar)
        {
            return full;
        }

        return full + Path.DirectorySeparatorChar;
    }

    public static string? NameOf(string absolutePath, string projectDir)
    {
        var full = Path.GetFullPath(absolutePath);
        var project = Project(projectDir);
        if (!full.StartsWith(project, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var rel = full.Substring(project.Length);
        var noExt = rel.Substring(0, rel.Length - Extension.Length);
        var parts = noExt.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
        var folder = FolderIn(parts);
        if (folder < 0)
        {
            return null;
        }

        var named = new string[parts.Length - 1];
        Array.Copy(parts, 0, named, 0, folder);
        Array.Copy(parts, folder + 1, named, folder, parts.Length - folder - 1);
        return string.Join("/", named);
    }

    private static int FolderIn(string[] parts)
    {
        for (var i = 0; i < parts.Length - 1; ++i)
        {
            if (string.Equals(parts[i], Folder, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }
}
