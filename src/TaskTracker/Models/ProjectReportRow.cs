namespace TaskTracker.Models;

public record ProjectReportRow(
string ProjectName,
int TotalTasks,
int DoneTasks,
double UsedHours,
double BudgetHours
);