using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;

/// <summary>
/// Controller responsible for handling AI-based medical symptom analysis
/// and recommending the most appropriate medical specialization.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly IDoctorRecommendationService _aiService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChatbotController"/> class.
    /// </summary>
    /// <param name="aiService">
    /// Service used to analyze patient symptoms and recommend the appropriate medical specialization.
    /// </param>
    public ChatbotController(IDoctorRecommendationService aiService)
    {
        _aiService = aiService;
    }

    /// <summary>
    /// Analyzes the symptoms provided by the authenticated patient and returns
    /// the most suitable medical specialization recommendation.
    /// </summary>
    /// <param name="request">
    /// Contains the symptoms or medical complaint entered by the patient.
    /// </param>
    /// <returns>
    /// Returns a recommendation result containing the suggested specialization
    /// when the input is valid medical information. Otherwise, returns a message
    /// asking the user to provide valid symptoms.
    /// </returns>
    /// <response code="200">
    /// Returns the AI recommendation result or a validation message if the input is not medical.
    /// </response>
    /// <response code="400">
    /// Returned when the request is null or the symptoms field is empty.
    /// </response>
    /// <response code="401">
    /// Returned when the user is not authenticated.
    /// </response>
    /// <response code="403">
    /// Returned when the authenticated user is not assigned the Patient role.
    /// </response>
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