using Microsoft.AspNetCore.Mvc;

namespace LifeOs.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LifeOsController : ControllerBase
{
    [HttpGet("dashboard")]
    public ActionResult<DashboardResponse> GetDashboard()
    {
        var response = new DashboardResponse(
            Greeting: "Welcome to LifeOS",
            BalanceScore: 76,
            MustWinToday:
            [
                new QuickTask("Work", "Ship sprint API endpoint", 45),
                new QuickTask("Fitness", "20-min strength workout", 20),
                new QuickTask("Family", "No-phone dinner", 60)
            ],
            DomainStatus:
            [
                new DomainStatus("Work", 80),
                new DomainStatus("Shopping", 40),
                new DomainStatus("Cleaning", 55),
                new DomainStatus("Cooking", 60),
                new DomainStatus("Relaxing", 45),
                new DomainStatus("Family", 70),
                new DomainStatus("Learning", 50),
                new DomainStatus("Fitness", 65)
            ]
        );

        return Ok(response);
    }

    [HttpPost("check-in")]
    public ActionResult<CheckInResponse> CheckIn(CheckInRequest request)
    {
        var quickWin = request.EnergyLevel <= 4
            ? new QuickTask("Relaxing", "10-min breath + walk break", 10)
            : new QuickTask("Learning", "15-min focused learning sprint", 15);

        var response = new CheckInResponse(
            Message: "Plan updated successfully.",
            SuggestedBlock: $"{Math.Clamp(request.AvailableMinutes / 3, 20, 90)} min deep-focus block",
            QuickWin: quickWin
        );

        return Ok(response);
    }
}

public sealed record DashboardResponse(
    string Greeting,
    int BalanceScore,
    IReadOnlyList<QuickTask> MustWinToday,
    IReadOnlyList<DomainStatus> DomainStatus);

public sealed record QuickTask(string Domain, string Title, int Minutes);

public sealed record DomainStatus(string Domain, int ProgressPercent);

public sealed record CheckInRequest(int AvailableMinutes, int EnergyLevel);

public sealed record CheckInResponse(string Message, string SuggestedBlock, QuickTask QuickWin);
