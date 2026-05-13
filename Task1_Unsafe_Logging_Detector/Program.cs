using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

Console.OutputEncoding = System.Text.Encoding.UTF8;

string[] filesToScan = { "safe_payment.cs", "unsafe_payment.cs" };
List<string> findings = new List<string>();

string[] mustSaveInfo = { "cardNumber", "cvv", "token" };

foreach (var file in filesToScan)
{
    if (!File.Exists(file))
    {
        Console.WriteLine($"Файл {file} не знайдено.");
        continue;
    }

    string[] lines = File.ReadAllLines(file);

    for (int i = 0; i < lines.Length; i++)
    {
        string line = lines[i];

        foreach (var info in mustSaveInfo)
        {
            string pattern = $@"Log\(.*{info}";

            if (Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase))
            {
                string message = $"Sensitive field '{info}' logged.";
                string finding = $"SEC101 | ERROR | {file} | {message}";
                findings.Add(finding);
            }
        }
    }
}

foreach (var finding in findings)
{
    Console.WriteLine(finding);
}

File.WriteAllLines("../../../output.txt", findings);

Console.WriteLine("\nАналіз завершено. Результати збережені в output.txt");