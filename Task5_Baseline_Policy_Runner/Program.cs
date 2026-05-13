using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

List<string> currentFindings =
[
    "SEC101 | ERROR | identity.cs | Sensitive field 'studentId' logged.",
    "CON201 | WARNING | identity.cs | Extra state 'Suspended' found in enum.",
    "CON201 | WARNING | identity.cs | Extra state 'Auditing' found in enum.",
    "GEN310 | ERROR | identity.cs | Manual hotfix detected in generated code.",
];

string baselineFile = "../../../baseline.txt";
if (!File.Exists(baselineFile))
{
    File.WriteAllLines(baselineFile, [
        "SEC101 | ERROR | identity.cs | Sensitive field 'studentId' logged.",
        "CON201 | WARNING | identity.cs | Extra state 'Suspended' found in enum."
    ]);
}

string runMode = "scan --full";
//string runMode = "scan --baseline baseline.txt";

List<string> newFindings = new List<string>();
List<string> baselineFindings = new List<string>();

if (runMode == "scan --full")
{
    newFindings = currentFindings;
}
else if (runMode.StartsWith("scan --baseline"))
{
    baselineFindings = File.ReadAllLines(baselineFile).ToList();
    newFindings = currentFindings.Except(baselineFindings).ToList();
}

int newErrors = newFindings.Count(f => f.Contains("| ERROR |"));
int newWarnings = newFindings.Count(f => f.Contains("| WARNING |"));

string decision;
string reason;

if (newErrors > 0)
{
    decision = "FAIL";
    reason = $"Знайдено {newErrors} НОВИХ ERROR.";
}
else if (newWarnings > 0)
{
    decision = "WARN";
    reason = $"Знайдено {newWarnings} нових WARNING, але немає нових ERROR.";
}
else
{
    decision = "PASS";
    reason = "Нових порушень немає. Старий борг ігнорується.";
}

List<string> summaryReport =
[
    "-_-_- BASELINE POLICY REPORT -_-_-\n",
    $"Run Mode: {runMode}",
    $"Total Findings in Code: {currentFindings.Count}",
    $"Findings in Baseline: {baselineFindings.Count}",
    $"NEW Findings to review: {newFindings.Count}",
    "\n-_-_- New Findings List -_-_-\n"
];

if (newFindings.Count == 0)
{
    summaryReport.Add("No new findings! Good job.");
}
else
{
    int i = 0;
    foreach (var finding in newFindings)
    {
        i++;
        summaryReport.Add($"{i}) " + finding);
    }
}

summaryReport.Add("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
summaryReport.Add($"{decision} - {reason}");

foreach (var line in summaryReport)
{
    Console.WriteLine(line);
}

File.WriteAllLines("../../../output.txt", summaryReport);
Console.WriteLine("\nАналіз завершено. Результати збережені в output.txt");