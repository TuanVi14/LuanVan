using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class AnomalyDetectionController : AppControllerBase
{
    private readonly AnomalyDetectionService _anomalyDetectionService;

    public AnomalyDetectionController(AnomalyDetectionService anomalyDetectionService)
    {
        _anomalyDetectionService = anomalyDetectionService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _anomalyDetectionService.DetectAsync(GetCurrentUserId()));
    }
}
