using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;
string jsonFile = "delivery_model.json";
string csFile = "delivery_states_enum.cs";
List<string> findings = new List<string>();

if (!File.Exists(jsonFile) || !File.Exists(csFile))
{
    Console.WriteLine("Файли, або один з них, не знайдено.");
    return;
}

string jsonContent = File.ReadAllText(jsonFile);
List<string> jsonStates = JsonSerializer.Deserialize<List<string>>(jsonContent) ?? new List<string>();

List<string> csStates = new List<string>();
string[] csLines = File.ReadAllLines(csFile);

bool insideEnum = false;
foreach (var line in csLines)
{
    string currentLine = line.Trim();

    if (currentLine.StartsWith("public enum")) 
    { 
        insideEnum = true; 
        continue; 
    }
    if (insideEnum && currentLine == "}") 
    { 
        break; 
    }
    if (currentLine == "{") 
    { 
        continue; 
    }

    if (insideEnum && !string.IsNullOrEmpty(currentLine))
    {
        string stateName = currentLine.TrimEnd(',');
        csStates.Add(stateName);
    }
}

List<string> missingStates = new List<string>();
foreach (var state in jsonStates)
{
    if (!csStates.Contains(state))
    {
        missingStates.Add(state);
    }
}
foreach (var state in missingStates)
{
    string message = $"State '{state}' missing in enum.";
    findings.Add($"CON201 | ERROR | {csFile} | {message}");
}

List<string> extraStates = new List<string>();
foreach (var state in csStates)
{
    if (!jsonStates.Contains(state))
    {
        extraStates.Add(state);
    }
}
foreach (var state in extraStates)
{
    string message = $"Extra state '{state}' found in enum.";
    findings.Add($"CON201 | WARNING | {csFile} | {message}");
}


foreach (var finding in findings)
{
    Console.WriteLine(finding);
}

File.WriteAllLines("../../../output.txt", findings);
Console.WriteLine("\nАналіз завершено. Результати збережені в output.txt");