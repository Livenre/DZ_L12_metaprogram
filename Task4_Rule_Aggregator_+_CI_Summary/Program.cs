using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

Console.OutputEncoding = System.Text.Encoding.UTF8;

List<string> allFindings = new List<string>
{
    "SEC101 | ERROR | course_enrollment.cs | Sensitive field 'studentId' logged.",
    "CON201 | WARNING | course_enrollment.cs | Extra state 'Suspended' found in enum.",
    "CON201 | WARNING | course_enrollment.cs | Extra state 'Auditing' found in enum.",
    "GEN310 | ERROR | course_enrollment.cs | Manual hotfix detected in generated code.",
    "SEC101 | ERROR | course_enrollment.cs | Sensitive field 'studentId' logged."
};

int totalFindings = allFindings.Count;

int errorCount = allFindings.Count(f => f.Contains("| ERROR |"));
int warningCount = allFindings.Count(f => f.Contains("| WARNING |"));
int infoCount = allFindings.Count(f => f.Contains("| INFO |"));

var top3Messages = allFindings
    .Select(f => f.Split('|')[3].Trim())
    .GroupBy(message => message)
    .OrderByDescending(group => group.Count())
    .Take(3)
    .Select(group => $"{group.Key} (Кількість: {group.Count()})")
    .ToList();

string decision;
string reason;

if (errorCount > 0)
{
    decision = "FAIL";
    reason = $"Знайдено {errorCount} ERROR.";
}
else if (warningCount > 0)
{
    decision = "WARN";
    reason = $"Є {warningCount} WARNING, але немає ERROR.";
}
else
{
    decision = "PASS";
    reason = "Жодних проблем не знайдено. Код чистий.";
}

List<string> summaryReport =
[
    "-_-_- REPORT -_-_-\n",
    $"Total: {totalFindings}",
    $"Errors: {errorCount}",
    $"Warnings: {warningCount}",
    $"Infos: {infoCount}",
    "\n-_-_- Top 3 Messages -_-_-\n",
];

int i = 0;
foreach (var msg in top3Messages)
{
    i += 1;
    summaryReport.Add($"{i}) " + msg);
}

summaryReport.Add("\n-_-_-_-_-_-_-_-_-_-_-_-_-\n");
summaryReport.Add($"{decision} - {reason}");

foreach (var line in summaryReport)
{
    Console.WriteLine(line);
}

File.WriteAllLines("../../../output.txt", summaryReport);
Console.WriteLine("\nАналіз завершено. Результати збережені в output.txt");