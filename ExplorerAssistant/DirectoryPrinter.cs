using System;
using System.IO;
using System.Text;
using System.Windows.Controls;

public static class DirectoryPrinter
{
    // For GUI, we return a formatted string
    public static string GetDirectoryString(string path, string indent = "")
    {
        StringBuilder sb = new StringBuilder();

        try
        {
            foreach (string dir in Directory.GetDirectories(path))
            {
                sb.AppendLine($"{indent}[📁] {Path.GetFileName(dir)}");
                sb.Append(GetDirectoryString(dir, indent + "   "));
            }

            foreach (string file in Directory.GetFiles(path))
            {
                sb.AppendLine($"{indent}- {Path.GetFileName(file)}");
            }
        }
        catch { sb.AppendLine($"{indent}[Access Denied]"); }

        return sb.ToString();
    }
}
