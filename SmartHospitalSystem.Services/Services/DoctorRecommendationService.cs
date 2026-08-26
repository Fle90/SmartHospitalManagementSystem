using Microsoft.Extensions.Configuration;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class DoctorRecommendationService : IDoctorRecommendationService
{
    private readonly HttpClient _httpClient;
    private readonly IRepository<Specialization> _dbContext;
    private readonly string _apiKey;
    private const string _apiUrl = "https://api.groq.com/openai/v1/chat/completions";
    //private const string _model = "llama-3.3-70b-versatile";
    private const string _model = "openai/gpt-oss-120b";

    public DoctorRecommendationService(
        HttpClient httpClient,
        IRepository<Specialization> dbContext,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
        _apiKey = configuration["AiSettings:GroqApiKey"];
    }

    public async Task<AiRecommendationResponseDto> GetRecommendedDoctorAsync(string userInput)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new Exception("لم يتم العثور على GroqApiKey في appsettings.json.");

        var specializationsResult = await _dbContext.GetAllAsync();
        var specializationEntities = specializationsResult?.Data?.ToList() ?? new List<Specialization>();

        var allowedSpecializationNames = specializationEntities
            .Select(s => s.Name == null ? null : s.Name.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (allowedSpecializationNames.Count == 0)
        {
            return new AiRecommendationResponseDto
            {
                IsValidMedicalInput = false,
                Message = "لا توجد تخصصات متاحة حاليًا داخل النظام."
            };
        }
        if (!allowedSpecializationNames.Contains("General Medicine", StringComparer.OrdinalIgnoreCase))
        {
            allowedSpecializationNames.Add("General Medicine");
        }
        string systemPrompt =
            "أنت مساعد فرز طبي داخل مستشفى.\n" +
            "مهمتك الوحيدة: تحليل نص المستخدم وتحديد هل هو شكوى طبية أم لا.\n" +
            "إذا كان النص لا يحتوي على أعراض أو شكوى طبية واضحة، أو كان كلامًا عامًا أو دردشة أو سبابًا، فأعد:\n" +
            "- IsValidMedicalInput = false\n" +
            "- Specialization = \"General Medicine\"\n" +
            "- Message = \"الرجاء كتابة الأعراض الطبية فقط حتى أتمكن من مساعدتك في اختيار الطبيب المناسب.\"\n" +
            "- Reason = \"النص غير طبي أو غير واضح\"\n\n" +
            "إذا كانت الأعراض الطبية لا تطابق تخصصًا دقيقًا من القائمة، اختر \"General Medicine\".\n" +
            "إذا كانت الأعراض واضحة، اختر التخصص الأنسب فقط من القائمة المسموح بها.\n" +
            "ممنوع اختراع تخصص غير موجود أو كتابة اسم طبيب أو تشخيص نهائي أو أي نص خارج JSON.";

        string userPrompt =
            $"نص المستخدم:\n\"{userInput}\"\n\n" +
            $"التخصصات المسموح بها فقط:\n{JsonSerializer.Serialize(allowedSpecializationNames)}\n\n" +
            "اختر تخصصًا واحدًا فقط من هذه القائمة، والتزم بالقائمة حرفيًا." +
    "اختر تخصصًا واحدًا فقط من القائمة. إذا لم يكن الكلام طبيًا أو لم يوجد تطابق دقيق، استخدم General Medicine.";

        var requestBody = new
        {
            model = _model,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.0,
            top_p = 1,
            response_format = new
            {
                type = "json_schema",
                json_schema = new
                {
                    name = "doctor_specialization_recommendation",
                    strict = true,
                    schema = new
                    {
                        type = "object",
                        additionalProperties = false,
                        properties = new
                        {
                            IsValidMedicalInput = new
                            {
                                type = "boolean"
                            },
                            Specialization = new
                            {
                                type = "string",
                                @enum = allowedSpecializationNames.ToArray(),
                                description = "يجب أن تكون قيمة واحدة فقط من التخصصات المسموح بها"
                            },
                            Message = new
                            {
                                type = "string"
                            },
                            Reason = new
                            {
                                type = "string"
                            }
                        },
                        required = new[] { "IsValidMedicalInput", "Specialization", "Message", "Reason" }
                    }
                }
            }
        };

        var jsonBody = JsonSerializer.Serialize(requestBody);

        using var request = new HttpRequestMessage(HttpMethod.Post, _apiUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        var responseString = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            return new AiRecommendationResponseDto
            {
                IsValidMedicalInput = false,
                Message = "الخدمة وصلت للحد الحالي. حاول مرة أخرى بعد قليل."
            };
        }

        if (!response.IsSuccessStatusCode)
            throw new Exception($"فشل الاتصال بـ Groq! رمز الحالة: {response.StatusCode}، التفاصيل: {responseString}");

        using var doc = JsonDocument.Parse(responseString);

        var generatedText = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(generatedText))
            throw new Exception("Groq رجع رد فارغ.");

        generatedText = generatedText.Replace("```json", "").Replace("```", "").Trim();

        var aiResult = JsonSerializer.Deserialize<AiRecommendationResponseDto>(
            generatedText,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (aiResult == null)
            throw new Exception("فشل تحويل رد Groq إلى DTO.");

        if (string.IsNullOrWhiteSpace(aiResult.Specialization))
        {
            aiResult.IsValidMedicalInput = false;
            aiResult.Message = "لم يتمكن النظام من تحديد تخصص مناسب.";
            aiResult.Reason = "التخصص فارغ من رد النموذج.";
            return aiResult;
        }

        if (!allowedSpecializationNames.Contains(aiResult.Specialization.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            aiResult.IsValidMedicalInput = false;
            aiResult.Message = "لم أتمكن من مطابقة الأعراض مع تخصص موجود داخل النظام.";
            aiResult.Specialization = string.Empty;
            aiResult.Reason = "التخصص الذي رجع من الموديل غير موجود في قائمة النظام.";
        }

        return aiResult;
    }
}