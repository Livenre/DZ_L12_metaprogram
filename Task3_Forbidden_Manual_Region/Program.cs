using System;
using System.Collections.Generic;
using System.IO;

Console.OutputEncoding = System.Text.Encoding.UTF8;

string cleanFile = "clean_ticket.cs";
string modifiedFile = "modified_ticket.cs";
List<string> findings = new List<string>();

if (!File.Exists(cleanFile) || !File.Exists(modifiedFile))
{
    Console.WriteLine("Файли, або один з них, не знайдено.");
    return;
}

string WhatsIntoAutoSync(string content)
{
    string startMarker = "// <auto-sync-start>";
    string endMarker = "// <auto-sync-end>";

    int startIndex = content.IndexOf(startMarker);
    int endIndex = content.IndexOf(endMarker);

    int contentStart = startIndex + startMarker.Length;
    return content.Substring(contentStart, endIndex - contentStart).Trim();
}

string cleanContent = File.ReadAllText(cleanFile);
string modifiedContent = File.ReadAllText(modifiedFile);

string clean_InsideAutoSync = WhatsIntoAutoSync(cleanContent);
string modified_InsideAutoSync = WhatsIntoAutoSync(modifiedContent);

if (clean_InsideAutoSync != modified_InsideAutoSync)
{
    string message = "Custom logic should be placed in a handwritten extension file, not inside the auto-sync region.";
    findings.Add($"GEN310 | ERROR | {modifiedFile} | {message}");
}

foreach (var finding in findings)
{
    Console.WriteLine(finding);
}

File.WriteAllLines("../../../output.txt", findings);
Console.WriteLine("\nАналіз завершено. Результати збережені в output.txt");