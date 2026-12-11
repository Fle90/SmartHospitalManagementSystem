using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;

/// <summary>
/// Controller responsible for handling AI-based medical symptom analysis and recommending the most appropriate medical specialization.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly IDoctorRecommendationService _aiService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChatbotController"/> class.
    /// </summary>
    public ChatbotController(IDoctorRecommendationService aiService)
    {
        _aiService = aiService;
    }

    /// <summary>
    /// Analyzes the symptoms provided by the authenticated patient and returns the most suitable medical specialization recommendation.
    /// </summary>
    [HttpPost("AskAi")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> AskAiRecommendation([FromBody] AiChatRequestDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Symptoms))
        {
            return BadRequest(new { message = "الرجاء كتابة الأعراض أولاً." });
        }

        var aiResult = await _aiService.GetRecommendedDoctorAsync(request.Symptoms);

        if (!aiResult.IsValidMedicalInput)
        {
            return Ok(new
            {
                success = false,
                message = aiResult.Message
            });
        }

        return Ok(new
        {
            success = true,
            doctorRecommendation = aiResult
        });
    }
}