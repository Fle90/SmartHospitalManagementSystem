using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Core.Models.Enums;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System.Text.Json;

namespace SmartHospital
{
    public class DbInitializer
    {
        private static readonly string[] FirstNames =
        {
            "Ahmed","Mohamed","Ali","Omar","Yasir","Khalid","Hassan",
            "Sara","Fatima","Hanan","Maha","Aisha","Reem","Noor"
        };

        private static readonly string[] LastNames =
        {
    "Ali","Osman","Hassan","Abdelrahman","Yousif","Salah","Ibrahim"
};

        private static readonly string[] Addresses =
        {
    "Khartoum","Omdurman","Bahri","Port Sudan","Medani","Atbara"
};
        private static readonly string[] AppointmentNotesSamples =
        {
    "المريض يعاني من صداع خفيف ومتابعة روتينية.",
    "تحسن ملحوظ في الحالة العامة بعد العلاج السابق.",
    "تم فحص المريض ولا توجد مضاعفات، ينصح بالمتابعة بعد شهر.",
    "الحالة مستقرة، تم تعديل الجرعة الدوائية.",
    "يشتكي المريض من آلام في المفاصل، تم طلب فحوصات إضافية.",
    "فحص دوري، جميع المؤشرات ضمن المعدل الطبيعي."
};

        private static readonly string[] PrescriptionInstructionsSamples =
        {
    "قرص مرتين يومياً بعد الأكل",
    "قرص واحد صباحاً على الريق",
    "كبسولة كل 8 ساعات لمدة 5 أيام",
    "ملعقة صغيرة 3 مرات يومياً",
    "قرص عند اللزوم لتخفيف الألم"
};

        private static readonly string[] TextResultSamples =
        {
    "النتيجة ضمن المعدل الطبيعي",
    "نتيجة غير طبيعية، يوصى بالمتابعة",
    "لا توجد ملاحظات إضافية",
    "يستدعي إعادة الفحص بعد أسبوعين"
};

        private static readonly string[] NumericUnitsSamples =
        {
    "mg/dL", "g/dL", "mmol/L", "IU/L", "%"
};

        private static readonly string[] DoctorFirstNames =
{
    "Ahmed","Mohamed","Ali","Omar","Yasir","Khalid",
    "Sara","Fatima","Maha","Hanan","Aisha","Noor"
};

        private static readonly string[] DoctorLastNames =
        {
    "Hassan","Osman","Ibrahim","Abdelrahman","Yousif","Salah"
};

        // Demo accounts are only created when SeedSettings:Password is configured.
        private static string? GetSeedPassword(IServiceProvider serviceProvider)
        {
            var password = serviceProvider.GetRequiredService<IConfiguration>()["SeedSettings:Password"];
            return string.IsNullOrWhiteSpace(password) ? null : password;
        }

        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "Doctor", "Patient", "Pharmacist", "LabTechnician", "Manager" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminEmail = "admin@hospital.com"; 
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            var seedPassword = GetSeedPassword(serviceProvider);
            if (adminUser == null && seedPassword != null)
            {
                var superAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true 
                };

                var createPowerUser = await userManager.CreateAsync(superAdmin, seedPassword);
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, "Admin");
                }
            }
        }
        public static async Task SeedStaffUsersAsync(IServiceProvider serviceProvider)
        {
            var seedPassword = GetSeedPassword(serviceProvider);
            if (seedPassword == null) return;

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var staffAccounts = new[]
            {
        new { Email = "pharmacist@hospital.com", Role = "Pharmacist" },
        new { Email = "labtech@hospital.com",     Role = "LabTechnician" },
        new { Email = "manager@hospital.com",     Role = "Manager" },
    };

            foreach (var acc in staffAccounts)
            {
                var existing = await userManager.FindByEmailAsync(acc.Email);
                if (existing != null) continue;

                var user = new ApplicationUser
                {
                    UserName = acc.Email,
                    Email = acc.Email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, seedPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, acc.Role);
                }
            }
        }
        public static async Task SeedMassivePatientsAsync(IServiceProvider serviceProvider,int numberOfPatients = 500)
        {
            var seedPassword = GetSeedPassword(serviceProvider);
            if (seedPassword == null) return;

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (context.Patients.Count() >= numberOfPatients)
                return;

            var random = new Random();
            var insurancePlanIds = context.InsurancePlans
                                          .Select(p => p.Id)
                                          .ToList();

            for (int i = 1; i <= numberOfPatients; i++)
            {
                var firstName = FirstNames[random.Next(FirstNames.Length)];
                var lastName = LastNames[random.Next(LastNames.Length)];

                var email = $"patient{i}@hospital.com";

                if (await userManager.FindByEmailAsync(email) != null)
                    continue;

                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var userResult = await userManager.CreateAsync(user, seedPassword);
                if (!userResult.Succeeded)
                    continue;

                await userManager.AddToRoleAsync(user, "Patient");

                var patient = new Patient
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Gender = random.Next(0, 2) == 0 ? Gender.Male : Gender.Female,
                    DateOfBirth = DateTime.UtcNow.AddYears(-random.Next(18, 70)),
                    Address = Addresses[random.Next(Addresses.Length)],
                    PhoneNumber = "09" + random.Next(10000000, 99999999),
                    UserId = user.Id
                };

                context.Patients.Add(patient);
                await context.SaveChangesAsync();

                var insurance = new PatientInsurance
                {
                    PatientId = patient.Id,
                    InsurancePlanId = insurancePlanIds[random.Next(insurancePlanIds.Count)],
                    StartDate = DateTime.UtcNow.AddMonths(-random.Next(1, 6)),
                    EndDate = DateTime.UtcNow.AddYears(1)
                };

                context.PatientInsurances.Add(insurance);
                await context.SaveChangesAsync();
            }
        }
        public static async Task SeedSpecializationsAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            

            var specializations = new List<Specialization>
        {
            new Specialization { Name = "Cardiology" },
            new Specialization { Name = "Dermatology" },
            new Specialization { Name = "Pediatrics" },
            new Specialization { Name = "Obstetrics and Gynecology" },
            new Specialization { Name = "Orthopedics" },
            new Specialization { Name = "Ophthalmology" },
            new Specialization { Name = "Neurology" },
            new Specialization { Name = "Psychiatry" },
            new Specialization { Name = "General Surgery" },
            new Specialization { Name = "Internal Medicine" },
            new Specialization { Name = "Urology" },
            new Specialization { Name = "Otolaryngology" },
            new Specialization { Name = "Endocrinology" },
            new Specialization { Name = "Radiology" },
            new Specialization { Name = "Anesthesiology" },
            new Specialization { Name = "Oncology" },
            new Specialization { Name = "Dentistry" },
            new Specialization { Name = "General Medicine" },
            new Specialization { Name = "Nutrition" }
        };

            foreach (var spec in specializations)
            {
                if (!context.Specializations.Any(s => s.Name == spec.Name))
                {
                    context.Specializations.Add(spec);
                }
            }

            await context.SaveChangesAsync();
        }
        public static async Task SeedDoctorsAsync(IServiceProvider serviceProvider)
        {
            var seedPassword = GetSeedPassword(serviceProvider);
            if (seedPassword == null) return;

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            

            var random = new Random();
            var specializations = context.Specializations.ToList();

            foreach (var spec in specializations)
            {
                // ================= MORNING DOCTOR =================
                await CreateDoctorAsync(
                    userManager,
                    context,
                    spec.Id,
                    spec.Name,
                    "morning",
                    new[] {
                    DayOfWeek.Saturday,
                    DayOfWeek.Sunday,
                    DayOfWeek.Monday,
                    DayOfWeek.Tuesday,
                    DayOfWeek.Wednesday
                    },
                    new TimeSpan(8, 0, 0),
                    new TimeSpan(14, 0, 0),
                    random, seedPassword
                );

                // ================= EVENING DOCTOR =================
                await CreateDoctorAsync(
                    userManager,
                    context,
                    spec.Id,
                    spec.Name,
                    "evening",
                    new[] {
                    DayOfWeek.Sunday,
                    DayOfWeek.Monday,
                    DayOfWeek.Tuesday,
                    DayOfWeek.Wednesday,
                    DayOfWeek.Thursday
                    },
                    new TimeSpan(14, 0, 0),
                    new TimeSpan(20, 0, 0),
                    random, seedPassword
                );
            }
        }

        private static async Task CreateDoctorAsync(
        UserManager<ApplicationUser> userManager,
        HospitalDbContext context,
        int specializationId,
        string specializationName,
        string shift,
        DayOfWeek[] workingDays,
        TimeSpan startTime,
        TimeSpan endTime,
        Random random,
        string password)
        {
            string[] DoctorFirstNames = { "Ahmed", "Mohamed", "Fatima", "Mona", "Omer", "Sara" };
            string[] DoctorLastNames = { "Ali", "Osman", "Hassan", "Ibrahim", "Abbas" };

            var firstName = DoctorFirstNames[random.Next(DoctorFirstNames.Length)];
            var lastName = DoctorLastNames[random.Next(DoctorLastNames.Length)];

            var cleanSpecializationName = specializationName.Replace(" ", "").ToLower();
            var email = $"dr.{cleanSpecializationName}.{shift}@hospital.com";

            if (await userManager.FindByEmailAsync(email) != null)
                return;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return;

            
            await userManager.AddToRoleAsync(user, "Doctor");

            var doctor = new Doctor
            {
                FirstName = firstName,
                LastName = lastName,
                Gender = random.Next(0, 2) == 0 ? Gender.Male : Gender.Female,
                Address = "Hospital Staff Housing",
                PhoneNumber = "09" + random.Next(10000000, 99999999),
                UserId = user.Id,
                SpecializationId = specializationId
            };

            context.Doctors.Add(doctor);
            await context.SaveChangesAsync();

            foreach (var day in workingDays)
            {
                context.DoctorSchedules.Add(new DoctorSchedule
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = day,
                    StartTime = startTime,
                    EndTime = endTime
                });
            }

            await context.SaveChangesAsync();
        }

        // ---------------------------
        // BANK PROVIDERS
        // ---------------------------
        public static async Task SeedBankProvidersAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.BankProviders.AnyAsync())
                return;

            var providers = new List<BankProvider>
        {
            new BankProvider { Name = "Bank of Khartoum" },
            new BankProvider { Name = "Faisal Islamic Bank" },
            new BankProvider { Name = "Omdurman National Bank" }
        };

            context.BankProviders.AddRange(providers);
            await context.SaveChangesAsync();
        }

        // ---------------------------
        // BANK CARDS
        // ---------------------------
        public static async Task SeedBankCardsAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.BankCards.AnyAsync())
                return;

            var providerIds = await context.BankProviders
                .Select(p => p.Id)
                .ToListAsync();

            if (!providerIds.Any())
                throw new Exception("No BankProviders found. SeedBankProvidersAsync must run first.");

            var cards = new List<BankCard>
        {
            new BankCard
            {
                CardNumber = "9999000011112222",
                HolderName = "HOSPITAL_MAIN_ACCOUNT",
                ExpiryDate = DateTime.Parse("2035-12-31"),
                CVV = 999,
                Balance = 500120000.00m,
                BankProviderId = 1,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "4111111111111001",
                HolderName = "Ahmed Ali",
                ExpiryDate = DateTime.Parse("2027-12-31"),
                CVV = 123,
                Balance = 138000.00m,
                BankProviderId = 1,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "4111111111111002",
                HolderName = "Mohamed Hassan",
                ExpiryDate = DateTime.Parse("2026-11-30"),
                CVV = 234,
                Balance = 90000.00m,
                BankProviderId = 1,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "4111111111111003",
                HolderName = "Sara Osman",
                ExpiryDate = DateTime.Parse("2028-05-31"),
                CVV = 345,
                Balance = 30000.00m,
                BankProviderId = 1,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "5222222222222001",
                HolderName = "Yasir Ahmed",
                ExpiryDate = DateTime.Parse("2027-08-31"),
                CVV = 456,
                Balance = 202000.00m,
                BankProviderId = 2,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "5222222222222002",
                HolderName = "Fatima Abdelrahman",
                ExpiryDate = DateTime.Parse("2026-03-31"),
                CVV = 567,
                Balance = 60000.00m,
                BankProviderId = 2,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "5222222222222003",
                HolderName = "Hanan Ibrahim",
                ExpiryDate = DateTime.Parse("2028-09-30"),
                CVV = 678,
                Balance = 120000.00m,
                BankProviderId = 2,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "6333333333333001",
                HolderName = "Omar Salah",
                ExpiryDate = DateTime.Parse("2027-07-31"),
                CVV = 789,
                Balance = 45000.00m,
                BankProviderId = 3,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "6333333333333002",
                HolderName = "Khalid Musa",
                ExpiryDate = DateTime.Parse("2026-12-31"),
                CVV = 321,
                Balance = 80000.00m,
                BankProviderId = 3,
                IsActive = true
            },
            new BankCard
            {
                CardNumber = "6333333333333003",
                HolderName = "Maha Yousif",
                ExpiryDate = DateTime.Parse("2029-01-31"),
                CVV = 432,
                Balance = 140000.00m,
                BankProviderId = 3,
                IsActive = true
            }
        };

            context.BankCards.AddRange(cards);
            await context.SaveChangesAsync();
        }
        // ---------------------------
        // DRUG CATALOG
        // ---------------------------
        public static async Task SeedDrugCatalogAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.DrugCatalogs.AnyAsync())
                return;

            var drugs = new List<DrugCatalog>
        {
            new DrugCatalog { TradeName="Concor", GenericName="Bisoprolol", Description="Hypertension and heart failure", Manufacturer="Merck", StockQuantity=500, ExpiryDate=DateTime.Parse("2027-12-31"), Price=8500.00m },
            new DrugCatalog { TradeName="Norvasc", GenericName="Amlodipine", Description="Hypertension and angina", Manufacturer="Pfizer", StockQuantity=700, ExpiryDate=DateTime.Parse("2028-06-30"), Price=9000.00m },
            new DrugCatalog { TradeName="Plavix", GenericName="Clopidogrel", Description="Prevention of blood clots", Manufacturer="Sanofi", StockQuantity=400, ExpiryDate=DateTime.Parse("2027-10-31"), Price=15000.00m },
            new DrugCatalog { TradeName="Aspirin Cardio", GenericName="Acetylsalicylic Acid", Description="Antiplatelet therapy", Manufacturer="Bayer", StockQuantity=1000, ExpiryDate=DateTime.Parse("2029-01-31"), Price=4000.00m },
            new DrugCatalog { TradeName="Dermovate", GenericName="Clobetasol", Description="Severe skin inflammation", Manufacturer="GSK", StockQuantity=300, ExpiryDate=DateTime.Parse("2026-11-30"), Price=7000.00m },
            new DrugCatalog { TradeName="Fucidin", GenericName="Fusidic Acid", Description="Skin bacterial infections", Manufacturer="Leo Pharma", StockQuantity=600, ExpiryDate=DateTime.Parse("2027-08-31"), Price=6500.00m },
            new DrugCatalog { TradeName="Canesten", GenericName="Clotrimazole", Description="Fungal skin infections", Manufacturer="Bayer", StockQuantity=800, ExpiryDate=DateTime.Parse("2028-05-31"), Price=5000.00m },
            new DrugCatalog { TradeName="Augmentin Syrup", GenericName="Amoxicillin/Clavulanate", Description="Pediatric bacterial infections", Manufacturer="GSK", StockQuantity=900, ExpiryDate=DateTime.Parse("2027-09-30"), Price=12000.00m },
            new DrugCatalog { TradeName="Panadol Syrup", GenericName="Paracetamol", Description="Fever and pain relief for children", Manufacturer="GSK", StockQuantity=1200, ExpiryDate=DateTime.Parse("2028-12-31"), Price=3500.00m },
            new DrugCatalog { TradeName="Zyrtec Syrup", GenericName="Cetirizine", Description="Allergic conditions", Manufacturer="UCB", StockQuantity=800, ExpiryDate=DateTime.Parse("2027-07-31"), Price=6000.00m },
            new DrugCatalog { TradeName="Duphaston", GenericName="Dydrogesterone", Description="Hormonal support", Manufacturer="Abbott", StockQuantity=400, ExpiryDate=DateTime.Parse("2027-05-31"), Price=18000.00m },
            new DrugCatalog { TradeName="Primolut N", GenericName="Norethisterone", Description="Menstrual disorders", Manufacturer="Bayer", StockQuantity=350, ExpiryDate=DateTime.Parse("2026-10-31"), Price=16000.00m },
            new DrugCatalog { TradeName="Folic Acid", GenericName="Folic Acid", Description="Pregnancy supplement", Manufacturer="Generic", StockQuantity=2000, ExpiryDate=DateTime.Parse("2029-03-31"), Price=2000.00m },
            new DrugCatalog { TradeName="Voltaren", GenericName="Diclofenac", Description="Muscle and joint pain", Manufacturer="Novartis", StockQuantity=1000, ExpiryDate=DateTime.Parse("2027-12-31"), Price=6000.00m },
            new DrugCatalog { TradeName="Celebrex", GenericName="Celecoxib", Description="Inflammatory pain", Manufacturer="Pfizer", StockQuantity=500, ExpiryDate=DateTime.Parse("2028-01-31"), Price=14000.00m },
            new DrugCatalog { TradeName="Myolgin", GenericName="Orphenadrine + Paracetamol", Description="Muscle spasm relief", Manufacturer="Sanofi", StockQuantity=600, ExpiryDate=DateTime.Parse("2027-06-30"), Price=9000.00m },
            new DrugCatalog { TradeName="Tegretol", GenericName="Carbamazepine", Description="Epilepsy treatment", Manufacturer="Novartis", StockQuantity=400, ExpiryDate=DateTime.Parse("2027-09-30"), Price=20000.00m },
            new DrugCatalog { TradeName="Lyrica", GenericName="Pregabalin", Description="Neuropathic pain", Manufacturer="Pfizer", StockQuantity=350, ExpiryDate=DateTime.Parse("2028-04-30"), Price=25000.00m },
            new DrugCatalog { TradeName="Sinemet", GenericName="Levodopa/Carbidopa", Description="Parkinson’s disease", Manufacturer="Merck", StockQuantity=200, ExpiryDate=DateTime.Parse("2027-11-30"), Price=30000.00m },
            new DrugCatalog { TradeName="Zoloft", GenericName="Sertraline", Description="Depression and anxiety", Manufacturer="Pfizer", StockQuantity=600, ExpiryDate=DateTime.Parse("2028-08-31"), Price=22000.00m },
            new DrugCatalog { TradeName="Remeron", GenericName="Mirtazapine", Description="Major depressive disorder", Manufacturer="Organon", StockQuantity=450, ExpiryDate=DateTime.Parse("2027-12-31"), Price=24000.00m },
            new DrugCatalog { TradeName="Xanax", GenericName="Alprazolam", Description="Anxiety disorders", Manufacturer="Pfizer", StockQuantity=300, ExpiryDate=DateTime.Parse("2026-09-30"), Price=18000.00m },
            new DrugCatalog { TradeName="Glucophage", GenericName="Metformin", Description="Type 2 diabetes", Manufacturer="Merck", StockQuantity=1200, ExpiryDate=DateTime.Parse("2028-10-31"), Price=5000.00m },
            new DrugCatalog { TradeName="Lasix", GenericName="Furosemide", Description="Fluid retention", Manufacturer="Sanofi", StockQuantity=700, ExpiryDate=DateTime.Parse("2027-03-31"), Price=6000.00m },
            new DrugCatalog { TradeName="Omeprazole", GenericName="Omeprazole", Description="Gastric acid reduction", Manufacturer="AstraZeneca", StockQuantity=1500, ExpiryDate=DateTime.Parse("2029-02-28"), Price=4500.00m },
            new DrugCatalog { TradeName="Euthyrox", GenericName="Levothyroxine", Description="Hypothyroidism", Manufacturer="Merck", StockQuantity=900, ExpiryDate=DateTime.Parse("2028-07-31"), Price=8000.00m },
            new DrugCatalog { TradeName="Novorapid", GenericName="Insulin Aspart", Description="Diabetes management", Manufacturer="Novo Nordisk", StockQuantity=300, ExpiryDate=DateTime.Parse("2027-05-31"), Price=35000.00m },
            new DrugCatalog { TradeName="Zytiga", GenericName="Abiraterone", Description="Prostate cancer", Manufacturer="Janssen", StockQuantity=100, ExpiryDate=DateTime.Parse("2026-12-31"), Price=250000.00m },
            new DrugCatalog { TradeName="Tamoxifen", GenericName="Tamoxifen", Description="Breast cancer therapy", Manufacturer="AstraZeneca", StockQuantity=500, ExpiryDate=DateTime.Parse("2028-01-31"), Price=15000.00m },
            new DrugCatalog { TradeName="Amoxil", GenericName="Amoxicillin", Description="Dental infections", Manufacturer="GSK", StockQuantity=800, ExpiryDate=DateTime.Parse("2027-04-30"), Price=7000.00m },
            new DrugCatalog { TradeName="Metrogyl", GenericName="Metronidazole", Description="Gum infections", Manufacturer="Abbott", StockQuantity=600, ExpiryDate=DateTime.Parse("2027-06-30"), Price=6000.00m },
            new DrugCatalog { TradeName="Ensure", GenericName="Multinutrient Formula", Description="Nutritional supplement", Manufacturer="Abbott", StockQuantity=400, ExpiryDate=DateTime.Parse("2027-08-31"), Price=30000.00m },
            new DrugCatalog { TradeName="Vitamin D3", GenericName="Cholecalciferol", Description="Vitamin D deficiency", Manufacturer="Nature Made", StockQuantity=1000, ExpiryDate=DateTime.Parse("2029-01-31"), Price=9000.00m }
        };

            context.DrugCatalogs.AddRange(drugs);
            await context.SaveChangesAsync();
        }

        // ---------------------------
        // INSURANCE COMPANIES
        // ---------------------------
        public static async Task SeedInsuranceCompaniesAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.InsuranceCompanies.AnyAsync())
                return;

            var companies = new List<InsuranceCompany>
        {
            new InsuranceCompany { Name = "National Health Insurance" },
            new InsuranceCompany { Name = "Salama Insurance" },
            new InsuranceCompany { Name = "Blue Shield Sudan" }
        };

            context.InsuranceCompanies.AddRange(companies);
            await context.SaveChangesAsync();
        }

        // ---------------------------
        // INSURANCE PLANS
        // ---------------------------
        public static async Task SeedInsurancePlansAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.InsurancePlans.AnyAsync())
                return;

            var plans = new List<InsurancePlan>
        {
            new InsurancePlan
            {
                Name = "NHIF Gold",
                InsuranceCompanyId = 1,
                CoverageRulesJson = @"{
                    ""appointment"": { ""coveragePercent"": 0.80 },
                    ""labTests"": { ""coveragePercent"": 0.70 },
                    ""medication"": { ""coveragePercent"": 0.60 }
                }"
            },
            new InsurancePlan
            {
                Name = "NHIF Silver",
                InsuranceCompanyId = 1,
                CoverageRulesJson = @"{
                    ""appointment"": { ""coveragePercent"": 0.60 },
                    ""labTests"": { ""coveragePercent"": 0.50 },
                    ""medication"": { ""coveragePercent"": 0.40 }
                }"
            },
            new InsurancePlan
            {
                Name = "Salama Premium",
                InsuranceCompanyId = 2,
                CoverageRulesJson = @"{
                    ""appointment"": { ""coveragePercent"": 0.90 },
                    ""labTests"": { ""coveragePercent"": 0.85 },
                    ""medication"": { ""coveragePercent"": 0.75 }
                }"
            },
            new InsurancePlan
            {
                Name = "Blue Basic",
                InsuranceCompanyId = 3,
                CoverageRulesJson = @"{
                    ""appointment"": { ""coveragePercent"": 0.50 },
                    ""labTests"": { ""coveragePercent"": 0.40 },
                    ""medication"": { ""coveragePercent"": 0.30 }
                }"
            }
        };

            context.InsurancePlans.AddRange(plans);
            await context.SaveChangesAsync();
        }

        // ---------------------------
        // TEST CATEGORIES
        // ---------------------------
        public static async Task SeedTestCategoriesAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.TestCategories.AnyAsync())
                return;

            var categories = new List<TestCategory>
        {
            new TestCategory { Name = "Hematology" },
            new TestCategory { Name = "Biochemistry" },
            new TestCategory { Name = "Immunology" },
            new TestCategory { Name = "Microbiology" },
            new TestCategory { Name = "Hormones" },
            new TestCategory { Name = "Radiology" },
            new TestCategory { Name = "Cardiology Tests" },
            new TestCategory { Name = "Neurology Tests" },
            new TestCategory { Name = "Urine & Stool" },
            new TestCategory { Name = "Oncology Tests" },
            new TestCategory { Name = "Test1" }
        };

            context.TestCategories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        // ---------------------------
        // TEST CATALOG
        // ---------------------------
        public static async Task SeedTestCatalogAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<HospitalDbContext>();

            if (await context.TestCatalogs.AnyAsync())
                return;

            var tests = new List<TestCatalog>
        {
            new TestCatalog { Name="Complete Blood Count (CBC)", Description="Blood cell analysis", Duration=TimeSpan.Parse("00:30:00"), Price=8000.00m, TestCategoryId=1 },
            new TestCatalog { Name="Hemoglobin (Hb)", Description="Hemoglobin level", Duration=TimeSpan.Parse("00:15:00"), Price=5000.00m, TestCategoryId=1 },
            new TestCatalog { Name="Platelet Count", Description="Platelets evaluation", Duration=TimeSpan.Parse("00:20:00"), Price=6000.00m, TestCategoryId=1 },
            new TestCatalog { Name="ESR", Description="Inflammation indicator", Duration=TimeSpan.Parse("00:30:00"), Price=4000.00m, TestCategoryId=1 },

            new TestCatalog { Name="Blood Glucose (Fasting)", Description="Diabetes test", Duration=TimeSpan.Parse("00:20:00"), Price=5000.00m, TestCategoryId=2 },
            new TestCatalog { Name="HbA1c", Description="Average blood sugar", Duration=TimeSpan.Parse("00:30:00"), Price=12000.00m, TestCategoryId=2 },
            new TestCatalog { Name="Urea", Description="Kidney function", Duration=TimeSpan.Parse("00:20:00"), Price=6000.00m, TestCategoryId=2 },
            new TestCatalog { Name="Creatinine", Description="Kidney function", Duration=TimeSpan.Parse("00:20:00"), Price=6000.00m, TestCategoryId=2 },
            new TestCatalog { Name="Lipid Profile", Description="Cholesterol test", Duration=TimeSpan.Parse("00:45:00"), Price=15000.00m, TestCategoryId=2 },

            new TestCatalog { Name="CRP", Description="Inflammation marker", Duration=TimeSpan.Parse("00:30:00"), Price=9000.00m, TestCategoryId=3 },
            new TestCatalog { Name="RF Test", Description="Rheumatoid arthritis", Duration=TimeSpan.Parse("00:30:00"), Price=10000.00m, TestCategoryId=3 },
            new TestCatalog { Name="ASO Titer", Description="Streptococcal infection", Duration=TimeSpan.Parse("00:30:00"), Price=8000.00m, TestCategoryId=3 },

            new TestCatalog { Name="Blood Culture", Description="Bacterial infection", Duration=TimeSpan.Parse("23:59:00"), Price=25000.00m, TestCategoryId=4 },
            new TestCatalog { Name="Urine Culture", Description="UTI detection", Duration=TimeSpan.Parse("23:59:00"), Price=20000.00m, TestCategoryId=4 },
            new TestCatalog { Name="Stool Culture", Description="GI infections", Duration=TimeSpan.Parse("23:59:00"), Price=22000.00m, TestCategoryId=4 },

            new TestCatalog { Name="TSH", Description="Thyroid test", Duration=TimeSpan.Parse("00:30:00"), Price=12000.00m, TestCategoryId=5 },
            new TestCatalog { Name="T3", Description="Thyroid hormone", Duration=TimeSpan.Parse("00:30:00"), Price=10000.00m, TestCategoryId=5 },
            new TestCatalog { Name="T4", Description="Thyroid hormone", Duration=TimeSpan.Parse("00:30:00"), Price=10000.00m, TestCategoryId=5 },
            new TestCatalog { Name="Insulin", Description="Diabetes hormone", Duration=TimeSpan.Parse("00:30:00"), Price=15000.00m, TestCategoryId=5 },
            new TestCatalog { Name="Prolactin", Description="Fertility test", Duration=TimeSpan.Parse("00:30:00"), Price=14000.00m, TestCategoryId=5 },

            new TestCatalog { Name="X-Ray Chest", Description="Chest imaging", Duration=TimeSpan.Parse("00:20:00"), Price=20000.00m, TestCategoryId=6 },
            new TestCatalog { Name="X-Ray Spine", Description="Spine imaging", Duration=TimeSpan.Parse("00:30:00"), Price=25000.00m, TestCategoryId=6 },
            new TestCatalog { Name="CT Scan Brain", Description="Brain imaging", Duration=TimeSpan.Parse("01:00:00"), Price=60000.00m, TestCategoryId=6 },
            new TestCatalog { Name="MRI Knee", Description="Orthopedic imaging", Duration=TimeSpan.Parse("01:30:00"), Price=90000.00m, TestCategoryId=6 },

            new TestCatalog { Name="ECG", Description="Heart electrical activity", Duration=TimeSpan.Parse("00:15:00"), Price=15000.00m, TestCategoryId=7 },
            new TestCatalog { Name="Echocardiography", Description="Heart ultrasound", Duration=TimeSpan.Parse("01:00:00"), Price=70000.00m, TestCategoryId=7 },
            new TestCatalog { Name="Treadmill Test", Description="Stress test", Duration=TimeSpan.Parse("01:00:00"), Price=65000.00m, TestCategoryId=7 },

            new TestCatalog { Name="EEG", Description="Brain electrical activity", Duration=TimeSpan.Parse("01:00:00"), Price=55000.00m, TestCategoryId=8 },
            new TestCatalog { Name="EMG", Description="Nerve conduction", Duration=TimeSpan.Parse("01:00:00"), Price=60000.00m, TestCategoryId=8 },

            new TestCatalog { Name="Urine Analysis", Description="General urine test", Duration=TimeSpan.Parse("00:15:00"), Price=4000.00m, TestCategoryId=9 },
            new TestCatalog { Name="Stool Analysis", Description="Parasites detection", Duration=TimeSpan.Parse("00:20:00"), Price=5000.00m, TestCategoryId=9 },

            new TestCatalog { Name="PSA", Description="Prostate cancer marker", Duration=TimeSpan.Parse("00:30:00"), Price=25000.00m, TestCategoryId=10 },
            new TestCatalog { Name="CEA", Description="Colon cancer marker", Duration=TimeSpan.Parse("00:30:00"), Price=28000.00m, TestCategoryId=10 },
            new TestCatalog { Name="AFP", Description="Liver cancer marker", Duration=TimeSpan.Parse("00:30:00"), Price=26000.00m, TestCategoryId=10 },

            new TestCatalog { Name="test2", Description="testw", Duration=TimeSpan.Parse("00:20:00"), Price=1000000.00m, TestCategoryId=11 }
        };

            context.TestCatalogs.AddRange(tests);
            await context.SaveChangesAsync();
        }
        // ---------------------------
        // APPOINTMENTS + FULL MEDICAL/FINANCIAL DATA
        // ---------------------------
        public static async Task SeedAppointmentsWithFullDataAsync(IServiceProvider serviceProvider, int numberOfAppointments = 300)
        {
            if (GetSeedPassword(serviceProvider) == null) return;

            var context = serviceProvider.GetRequiredService<HospitalDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            if (await context.Appointments.AnyAsync())
                return;

            var random = new Random();

            var patients = await context.Patients.ToListAsync();
            var doctors = await context.Doctors.ToListAsync();
            var testCatalog = await context.TestCatalogs.ToListAsync();
            var drugCatalog = await context.DrugCatalogs.ToListAsync();
            var bankCards = await context.BankCards.Where(c => c.Id != 1).ToListAsync();

            if (patients.Count == 0 || doctors.Count == 0)
                throw new Exception("يجب تنفيذ SeedMassivePatientsAsync و SeedDoctorsAsync قبل هذه الدالة.");

            var allSchedules = await context.DoctorSchedules.ToListAsync();
            var schedulesByDoctor = allSchedules
                .GroupBy(s => s.DoctorId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var allPatientInsurances = await context.PatientInsurances.ToListAsync();
            var insuranceByPatient = allPatientInsurances
                .Where(pi => pi.EndDate >= DateTime.UtcNow)
                .GroupBy(pi => pi.PatientId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(pi => pi.StartDate).First());

            var plans = await context.InsurancePlans.ToListAsync();
            var planById = plans.ToDictionary(p => p.Id);

            var labTechUser = await userManager.FindByEmailAsync("labtech@hospital.com");
            var labTechId = labTechUser?.Id ?? "system";

            for (int i = 0; i < numberOfAppointments; i++)
            {
                try
                {
                    var patient = patients[random.Next(patients.Count)];
                    var doctor = doctors[random.Next(doctors.Count)];

                    var statusRoll = random.Next(1, 101);
                    AppoinmentStatus status =
                        statusRoll <= 60 ? AppoinmentStatus.Completed :
                        statusRoll <= 75 ? AppoinmentStatus.Scheduled :
                        statusRoll <= 90 ? AppoinmentStatus.Pending :
                                           AppoinmentStatus.Cancelled;

                    schedulesByDoctor.TryGetValue(doctor.Id, out var doctorSchedules);

                    var appointmentDateTime = (status == AppoinmentStatus.Completed || status == AppoinmentStatus.Cancelled)
                        ? BuildAppointmentDateTime(DateTime.UtcNow.AddDays(-random.Next(1, 181)), doctorSchedules, random)
                        : BuildAppointmentDateTime(DateTime.UtcNow.AddDays(random.Next(1, 31)), doctorSchedules, random);

                    
                    var appointment = new Appointment
                    {
                        PatientId = patient.Id,
                        DoctorId = doctor.Id,
                        AppointmentDateTime = appointmentDateTime,
                        Status = status,
                        Price = 30_000.00m,
                        Notes = status == AppoinmentStatus.Completed
                            ? AppointmentNotesSamples[random.Next(AppointmentNotesSamples.Length)]
                            : null
                    };

                    context.Appointments.Add(appointment);

                   
                    await context.SaveChangesAsync();

                   
                    if (status != AppoinmentStatus.Completed)
                        continue;

                   
                    var testCount = random.Next(0, 4);
                    var pickedTests = testCatalog.OrderBy(_ => random.Next()).Take(testCount).ToList();
                    var testOrders = pickedTests.Select(test => new TestOrder
                    {
                        TestCatalogId = test.Id,
                        Status = TestOrderStatus.Completed,
                        DoctorId = doctor.Id,
                        PatientId = patient.Id,
                        AppointmentId = appointment.Id,
                        OrderedOn = appointmentDateTime
                    }).ToList();

                    if (testOrders.Count > 0)
                        context.TestOrders.AddRange(testOrders);

                    // الروشتة
                    Prescription? prescription = null;
                    var drugCount = random.Next(1, 4);
                    var pickedDrugs = drugCatalog.OrderBy(_ => random.Next()).Take(drugCount).ToList();

                    if (drugCatalog.Count > 0 && pickedDrugs.Count > 0)
                    {
                        prescription = new Prescription
                        {
                            DateIssued = appointmentDateTime,
                            Status = PrescriptionStatus.Dispensed,
                            DoctorId = doctor.Id,
                            PatientId = patient.Id,
                            AppointmentId = appointment.Id
                        };
                        context.Prescriptions.Add(prescription);
                    }

                    var appointmentCoverage = GetCoveragePercentForPatient(patient.Id, "appointment", insuranceByPatient, planById);
                    var invoice = new Invoice
                    {
                        PatientId = patient.Id,
                        AppointmentId = appointment.Id,
                        InvoiceStatus = InvoiceStatus.Draft 
                    };
                    context.Invoices.Add(invoice);

                    await context.SaveChangesAsync();



                    var invoiceItems = new List<InvoiceItem>();

                    invoiceItems.Add(BuildInvoiceItem(InvoiceItemType.Appointment, "كشف طبي", appointment.Price, 1, appointmentCoverage, null));

                    if (testOrders.Count > 0)
                    {
                        var results = testOrders.Select(t => BuildTestResult(t.Id, labTechId, random)).ToList();
                        context.TestResults.AddRange(results);

                        var labCoverage = GetCoveragePercentForPatient(patient.Id, "labTests", insuranceByPatient, planById);
                        foreach (var t in testOrders)
                        {
                            var catalogEntry = testCatalog.First(tc => tc.Id == t.TestCatalogId);
                            invoiceItems.Add(BuildInvoiceItem(InvoiceItemType.LabTest, catalogEntry.Name, catalogEntry.Price, 1, labCoverage, t.Id));
                        }
                    }

                    if (prescription != null && pickedDrugs.Count > 0)
                    {
                        var prescriptionItems = pickedDrugs.Select(d => new PrescriptionItem
                        {
                            DrugCatalogId = d.Id,
                            PrescriptionId = prescription.Id, 
                            Quantity = random.Next(1, 31),
                            Instructions = PrescriptionInstructionsSamples[random.Next(PrescriptionInstructionsSamples.Length)]
                        }).ToList();
                        context.PrescriptionItems.AddRange(prescriptionItems);

                        var drugCoverage = GetCoveragePercentForPatient(patient.Id, "medication", insuranceByPatient, planById);
                        foreach (var item in prescriptionItems)
                        {
                            var drug = drugCatalog.First(d => d.Id == item.DrugCatalogId);
                            invoiceItems.Add(BuildInvoiceItem(InvoiceItemType.Drug, drug.TradeName, drug.Price, item.Quantity, drugCoverage, null));
                        }
                    }

                    var totalAmount = invoiceItems.Sum(x => x.Subtotal);
                    var insuranceCovered = invoiceItems.Sum(x => x.InsuranceAmount);
                    var amountToPay = totalAmount - insuranceCovered;

                    invoice.TotalAmount = totalAmount;
                    invoice.InsuranceCoveredAmount = insuranceCovered;
                    invoice.AmountToPay = amountToPay;

                    foreach (var item in invoiceItems)
                        item.InvoiceId = invoice.Id; 

                    context.InvoiceItems.AddRange(invoiceItems);

                    var paymentRoll = random.Next(1, 101);
                    if (paymentRoll <= 85)
                    {
                        var method = random.Next(0, 2) == 0 ? PaymentMethod.Cash : PaymentMethod.CreditCard;
                        var card = method == PaymentMethod.CreditCard && bankCards.Count > 0
                            ? bankCards[random.Next(bankCards.Count)]
                            : null;

                        context.Payments.Add(new Payment
                        {
                            InvoiceId = invoice.Id,
                            PaidAmount = amountToPay,
                            RemainingAmount = 0,
                            PaymentDate = appointmentDateTime,
                            PaymentMethod = method,
                            PaymentStatus = PaymentStatus.Success,
                            TransactionNumber = "TXN-" + Guid.NewGuid().ToString("N")[..12].ToUpper(),
                            BankCardId = card?.Id,
                            Notes = string.Empty
                        });

                        invoice.InvoiceStatus = InvoiceStatus.Paid;
                    }

                   
                    await context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[خطأ في الموعد رقم {i}]: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"[التفاصيل]: {ex.InnerException.Message}");
                    }
                }
            }
        }

        // ---------------------------
        // HELPERS
        // ---------------------------
        private static DateTime BuildAppointmentDateTime(DateTime baseDate, List<DoctorSchedule>? schedules, Random random)
        {
            var start = new TimeSpan(8, 0, 0);
            var end = new TimeSpan(20, 0, 0);

            if (schedules != null && schedules.Count > 0)
            {
                var matching = schedules.FirstOrDefault(s => s.DayOfWeek == baseDate.DayOfWeek);
                if (matching != null)
                {
                    start = matching.StartTime;
                    end = matching.EndTime;
                }
                else
                {
                    var pick = schedules[random.Next(schedules.Count)];
                    start = pick.StartTime;
                    end = pick.EndTime;
                    var diff = ((int)pick.DayOfWeek - (int)baseDate.DayOfWeek + 7) % 7;
                    baseDate = baseDate.AddDays(diff);
                }
            }

            var totalMinutes = Math.Max((int)(end - start).TotalMinutes, 60);
            var randomMinutes = random.Next(0, totalMinutes / 15) * 15;
            var time = start.Add(TimeSpan.FromMinutes(randomMinutes));

            return baseDate.Date.Add(time);
        }

        private static TestResult BuildTestResult(int testOrderId, string uploadedById, Random random)
        {
            var roll = random.Next(1, 101);
            var type = roll <= 55 ? TestResultType.Numeric
                     : roll <= 80 ? TestResultType.Text
                     : roll <= 90 ? TestResultType.Image
                                   : TestResultType.File;

            var result = new TestResult
            {
                ResultType = type,
                UploadedAt = DateTime.UtcNow,
                UploadedById = uploadedById,
                TestOrderId = testOrderId
            };

            switch (type)
            {
                case TestResultType.Numeric:
                    result.NumericValue = Math.Round((decimal)(random.NextDouble() * 180 + 10), 2);
                    result.Unit = NumericUnitsSamples[random.Next(NumericUnitsSamples.Length)];
                    break;
                case TestResultType.Text:
                    result.TextValue = TextResultSamples[random.Next(TextResultSamples.Length)];
                    break;
                case TestResultType.Image:
                    result.FileUrl = $"/test-results/{Guid.NewGuid()}.jpg"; 
                    break;
                case TestResultType.File:
                    result.FileUrl = $"/test-results/{Guid.NewGuid()}.pdf"; 
                    break;
            }

            return result;
        }

        private static InvoiceItem BuildInvoiceItem(
            InvoiceItemType type, string name, decimal unitPrice, int quantity, decimal coveragePercent, int? testOrderId)
        {
            var subtotal = unitPrice * quantity;
            var insuranceAmount = Math.Round(subtotal * coveragePercent, 2);

            return new InvoiceItem
            {
                ItemType = type,
                ItemName = name,
                UnitPrice = unitPrice,
                Quantity = quantity,
                Subtotal = subtotal,
                InsurancePercentage = coveragePercent,
                InsuranceAmount = insuranceAmount,
                PatientAmount = subtotal - insuranceAmount,
                TestOrderId = testOrderId
            };
        }

        private static decimal GetCoveragePercentForPatient(
            int patientId,
            string key,
            Dictionary<int, PatientInsurance> insuranceByPatient,
            Dictionary<int, InsurancePlan> planById)
        {
            if (!insuranceByPatient.TryGetValue(patientId, out var insurance)) return 0m;
            if (!planById.TryGetValue(insurance.InsurancePlanId, out var plan)) return 0m;
            if (string.IsNullOrWhiteSpace(plan.CoverageRulesJson)) return 0m;

            try
            {
                using var doc = JsonDocument.Parse(plan.CoverageRulesJson);
                if (doc.RootElement.TryGetProperty(key, out var section) &&
                    section.TryGetProperty("coveragePercent", out var percentEl))
                {
                    return percentEl.GetDecimal();
                }
            }
            catch { /* تجاهل أخطاء التحليل، الافتراضي 0 */ }

            return 0m;
        }

    }
}
