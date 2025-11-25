using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class contentLang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessDevices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeviceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BrowserOrApp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastWatchedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastWatchedProfileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DeviceIdentifier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsCurrentDevice = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessDevices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdminSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentwayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatFormNAme = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupporEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomePageVedioUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TVShowUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoviesDefualtPreviewUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GamsDefualtPreviewUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailNotifications = table.Column<bool>(type: "bit", nullable: false),
                    PushNotifications = table.Column<bool>(type: "bit", nullable: false),
                    SmsNotifications = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContentType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Curruncies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameArr = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curruncies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataUsageLookups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataUsageLookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emotion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emotion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameArr = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lookups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileDownloadDevices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileDownloadDevices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "paymentWays",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameArr = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paymentWays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfileTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromoCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Todos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Todos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BannerUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AgeRating = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Content", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Content_ContentType_ContentTypeId",
                        column: x => x.ContentTypeId,
                        principalTable: "ContentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MobileDownloads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MobileDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DownloadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileDownloads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MobileDownloads_MobileDownloadDevices_MobileDeviceId",
                        column: x => x.MobileDeviceId,
                        principalTable: "MobileDownloadDevices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionPlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MonthlyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "EGP"),
                    Resolution = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VideoQuality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HasHDR = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    HasSpatialAudio = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    MaxConcurrentStreams = table.Column<int>(type: "int", nullable: false),
                    MaxDownloadDevices = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionPlans_PlanTypes_PlanTypeId",
                        column: x => x.PlanTypeId,
                        principalTable: "PlanTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserPromoCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PromoCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RedeemedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPromoCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPromoCodes_PromoCodes_PromoCodeId",
                        column: x => x.PromoCodeId,
                        principalTable: "PromoCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContentCategory",
                columns: table => new
                {
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentCategory", x => new { x.ContentId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_ContentCategory_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContentCategory_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContentLanguages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentLanguages_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContentLanguages_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContentView",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WatchedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WatchDuration = table.Column<int>(type: "int", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentView", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentView_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Episode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Season = table.Column<int>(type: "int", nullable: false),
                    EpisodeNumber = table.Column<int>(type: "int", nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Episode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Episode_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MinimumPurchaseAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    MaxUsageCount = table.Column<int>(type: "int", nullable: true),
                    CurrentUsageCount = table.Column<int>(type: "int", nullable: false),
                    MaxUsagePerUser = table.Column<int>(type: "int", nullable: true),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offers_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    phoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HasCompletedOnboarding = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    HasCompletedPayment = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CurrentSubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PaymentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Users_SubscriptionPlans_CurrentSubscriptionPlanId",
                        column: x => x.CurrentSubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OTPs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OTPs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OTPs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProfileTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    GameHandler = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    DisplayLanguage = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    AudioLanguage = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PinCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Profiles_ProfileTypes_ProfileTypeId",
                        column: x => x.ProfileTypeId,
                        principalTable: "ProfileTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Profiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserActivationTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TokenType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivationTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserActivationTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserCards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CardHolderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Last4Digits = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiryMonth = table.Column<int>(type: "int", nullable: false),
                    ExpiryYear = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentGateway = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BillingAddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BillingAddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCards_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRegistrationProgress",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentStep = table.Column<int>(type: "int", nullable: false),
                    EmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    EmailVerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordSet = table.Column<bool>(type: "bit", nullable: false),
                    PasswordSetAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlanChosen = table.Column<bool>(type: "bit", nullable: false),
                    PlanChosenAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChosenPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PaymentCompleted = table.Column<bool>(type: "bit", nullable: false),
                    PaymentCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentTransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationCompleted = table.Column<bool>(type: "bit", nullable: false),
                    RegistrationCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRegistrationProgress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRegistrationProgress_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserSubscriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Active"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSubscriptions_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserSubscriptions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContentUserReaction",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmotionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReactedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentUserReaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentUserReaction_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContentUserReaction_Emotion_EmotionId",
                        column: x => x.EmotionId,
                        principalTable: "Emotion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContentUserReaction_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlaybackSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AutoPlayNextEpisode = table.Column<bool>(type: "bit", nullable: false),
                    AutoPlayPreviews = table.Column<bool>(type: "bit", nullable: false),
                    DataUsageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaybackSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlaybackSettings_DataUsageLookups_DataUsageId",
                        column: x => x.DataUsageId,
                        principalTable: "DataUsageLookups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlaybackSettings_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProfileActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ViewDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileActivities_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfileActivities_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProfileParentControls",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChosenProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgeRate = table.Column<int>(type: "int", nullable: false),
                    Restriction = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileParentControls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileParentControls_Profiles_ChosenProfileId",
                        column: x => x.ChosenProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProfileParentControls_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProfileSavedContent",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileSavedContent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileSavedContent_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfileSavedContent_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubtitleAppearances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FontId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TextSizeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShadowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BackgroundId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WindowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubtitleAppearances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubtitleAppearances_Profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserCardId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OfferId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentGateway = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MetaData = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_PaymentTypes_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payments_UserCards_UserCardId",
                        column: x => x.UserCardId,
                        principalTable: "UserCards",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PaymentGateway = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SessionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OfferId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MetaData = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentLogs_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PaymentLogs_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PaymentLogs_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PaymentLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WalletPayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WalletProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransactionReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MetaData = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletPayments_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WalletPayments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("0961443d-4179-45ab-a9f3-f6eaf14fb086"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "ContentTypeId", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(7739), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8360) },
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9089), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9090) },
                    { new Guid("11000000-0000-0000-0000-000000000011"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9054), "أعمال هوليوود", "Hollywood movies and shows", "هوليوود", "Hollywood", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9054) },
                    { new Guid("12000000-0000-0000-0000-000000000012"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9058), "أفلام مستقلة", "Independent films", "مستقل", "Independent", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9058) },
                    { new Guid("13000000-0000-0000-0000-000000000013"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9063), "أعمال للأطفال والعائلة", "Content for kids and families", "أطفال وعائلة", "Kids & Family", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9063) },
                    { new Guid("14000000-0000-0000-0000-000000000014"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9066), "أفلام ومسلسلات موسيقية", "Musical movies and shows", "موسيقى واستعراضات", "Music & Musicals", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9067) },
                    { new Guid("15000000-0000-0000-0000-000000000015"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9070), "أعمال قصيرة", "Short films and episodes", "أفلام قصيرة", "Shorts", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9070) },
                    { new Guid("16000000-0000-0000-0000-000000000016"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9073), "أعمال رياضية", "Sports related content", "رياضة", "Sports", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9073) },
                    { new Guid("17000000-0000-0000-0000-000000000017"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9076), "عروض كوميديا ارتجالية", "Stand-up comedy specials", "كوميديا ارتجالية", "Stand-Up Comedy", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9076) },
                    { new Guid("18000000-0000-0000-0000-000000000018"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9080), "أعمال غموض وإثارة", "Mystery and suspense content", "من هو الوحش الحقيقي؟", "Who's the Real Monster?", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9080) },
                    { new Guid("19000000-0000-0000-0000-000000000019"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9084), "أعمال مخصصة حسب الأبراج", "Content curated by zodiac sign", "قائمة مراقبتك حسب برجك", "Your Zodiac Watchlist", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9084) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8894), "أعمال درامية", "Drama content", "دراما", "Dramas", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8895) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9092), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9093) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8899), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedies", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8900) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9096), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9096) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8903), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8903) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9100), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9101) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8907), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8907) },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8921), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8922) },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8924), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8925) },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8928), "أنيمي", "Anime shows and movies", "أنيمي", "Anime", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8928) },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8931), "أعمال حائزة على جوائز", "Award-winning content", "حائز على جوائز", "Award-Winning", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8931) },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8973), "أعمال كلاسيكية", "Classic movies and shows", "كلاسيكيات", "Classics", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8974) },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8977), "أعمال جريمة", "Crime movies and shows", "جريمة", "Crime", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8978) },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8981), "أفلام ومسلسلات وثائقية", "Documentary films and series", "وثائقيات", "Documentaries", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(8981) },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9043), "أفلام ومسلسلات مصرية", "Egyptian movies and shows", "أفلام مصرية", "Egyptian Movies", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9044) },
                    { new Guid("e0000000-0000-0000-0000-00000000000e"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9047), "أعمال خيال", "Fantasy movies and shows", "خيال", "Fantasy", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9048) },
                    { new Guid("f0000000-0000-0000-0000-00000000000f"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9051), "أعمال خاصة بالعطلات", "Holiday themed content", "سحر العطلات", "Holiday Magic", new DateTime(2025, 11, 25, 19, 35, 9, 698, DateTimeKind.Utc).AddTicks(9051) }
========
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(976), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1282) },
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1669), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1669) },
                    { new Guid("11000000-0000-0000-0000-000000000011"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1644), "أعمال هوليوود", "Hollywood movies and shows", "هوليوود", "Hollywood", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1644) },
                    { new Guid("12000000-0000-0000-0000-000000000012"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1646), "أفلام مستقلة", "Independent films", "مستقل", "Independent", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1647) },
                    { new Guid("13000000-0000-0000-0000-000000000013"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1650), "أعمال للأطفال والعائلة", "Content for kids and families", "أطفال وعائلة", "Kids & Family", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1651) },
                    { new Guid("14000000-0000-0000-0000-000000000014"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1653), "أفلام ومسلسلات موسيقية", "Musical movies and shows", "موسيقى واستعراضات", "Music & Musicals", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1653) },
                    { new Guid("15000000-0000-0000-0000-000000000015"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1655), "أعمال قصيرة", "Short films and episodes", "أفلام قصيرة", "Shorts", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1656) },
                    { new Guid("16000000-0000-0000-0000-000000000016"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1658), "أعمال رياضية", "Sports related content", "رياضة", "Sports", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1658) },
                    { new Guid("17000000-0000-0000-0000-000000000017"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1660), "عروض كوميديا ارتجالية", "Stand-up comedy specials", "كوميديا ارتجالية", "Stand-Up Comedy", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1661) },
                    { new Guid("18000000-0000-0000-0000-000000000018"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1663), "أعمال غموض وإثارة", "Mystery and suspense content", "من هو الوحش الحقيقي؟", "Who's the Real Monster?", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1663) },
                    { new Guid("19000000-0000-0000-0000-000000000019"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1666), "أعمال مخصصة حسب الأبراج", "Content curated by zodiac sign", "قائمة مراقبتك حسب برجك", "Your Zodiac Watchlist", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1666) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1572), "أعمال درامية", "Drama content", "دراما", "Dramas", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1573) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1672), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1672) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1576), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedies", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1576) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1674), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1675) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1578), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1579) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1677), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1677) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1581), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1581) },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1587), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1587) },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1589), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1589) },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1592), "أنيمي", "Anime shows and movies", "أنيمي", "Anime", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1592) },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1594), "أعمال حائزة على جوائز", "Award-winning content", "حائز على جوائز", "Award-Winning", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1594) },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1598), "أعمال كلاسيكية", "Classic movies and shows", "كلاسيكيات", "Classics", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1598) },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1601), "أعمال جريمة", "Crime movies and shows", "جريمة", "Crime", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1601) },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1603), "أفلام ومسلسلات وثائقية", "Documentary films and series", "وثائقيات", "Documentaries", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1604) },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1636), "أفلام ومسلسلات مصرية", "Egyptian movies and shows", "أفلام مصرية", "Egyptian Movies", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1636) },
                    { new Guid("e0000000-0000-0000-0000-00000000000e"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1639), "أعمال خيال", "Fantasy movies and shows", "خيال", "Fantasy", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1639) },
                    { new Guid("f0000000-0000-0000-0000-00000000000f"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1641), "أعمال خاصة بالعطلات", "Holiday themed content", "سحر العطلات", "Holiday Magic", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1642) }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "ContentType",
                columns: new[] { "Id", "CreatedAt", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(1776), "افلام", "Movies", new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(2472) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(3264), "مسلسلات", "Shows", new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(3265) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(3272), "ألعاب", "Games", new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(3273) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(3278), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 25, 19, 35, 9, 694, DateTimeKind.Utc).AddTicks(3280) }
========
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4134), "افلام", "Movies", new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4431) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4711), "مسلسلات", "Shows", new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4711) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4713), "ألعاب", "Games", new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4713) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4799), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4799) }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "DataUsageLookups",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "Auto" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Low" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "Medium" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "High" }
                });

            migrationBuilder.InsertData(
                table: "Emotion",
                columns: new[] { "Id", "CreatedAt", "DisplayOrder", "Icon", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("e0000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(6289), 1, "❤️", "حب", "Love", new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(6685) },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7785), 2, "👍", "إعجاب", "Like", new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7787) },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7789), 3, "😂", "ضحك", "Haha", new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7790) },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7792), 4, "😮", "واو", "Wow", new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7792) },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7794), 5, "😢", "حزين", "Sad", new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7795) },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7805), 6, "😠", "غاضب", "Angry", new DateTime(2025, 11, 25, 19, 35, 9, 699, DateTimeKind.Utc).AddTicks(7806) }
========
                    { new Guid("e0000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(6536), 1, "❤️", "حب", "Love", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(6824) },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7094), 2, "👍", "إعجاب", "Like", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7094) },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7096), 3, "😂", "ضحك", "Haha", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7096) },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7097), 4, "😮", "واو", "Wow", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7097) },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7098), 5, "😢", "حزين", "Sad", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7099) },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7101), 6, "😠", "غاضب", "Angry", new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7102) }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "Lookups",
                columns: new[] { "Id", "NameAr", "NameEn", "Type" },
                values: new object[,]
                {
                    { new Guid("a0000000-1111-0000-0000-000000000001"), "العربية", "Arabic", "Lang" },
                    { new Guid("a0000000-1111-0000-0000-000000000002"), "الإنجليزية", "English", "Lang" },
                    { new Guid("b0000000-2222-0000-0000-000000000001"), "Paybal", "Paybal", "PaymentWay" },
                    { new Guid("b0000000-2222-0000-0000-000000000002"), "Paymob", "Paymob", "PaymentWay" },
                    { new Guid("c0000000-0000-0000-0000-000000000001"), "دولار", "US Dollar", "Currency" },
                    { new Guid("c0000000-0000-0000-0000-000000000002"), "جنيه", "Egyptian Pound", "Currency" }
                });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("01bcba64-07e1-4635-8fff-dbb95eb56a7b"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("1113faa0-6615-493e-890c-623fec13ae9f"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("1b9c1678-a7f4-4c20-a1eb-0b82e008607f"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("32ba1005-cb83-4108-b27c-7fae33ccf0ba"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("3cea90b0-ccf1-4746-a7f5-612f99893bf8"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("4e83691b-4439-4bf5-8e40-2476cf105423"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("596281e6-ebc2-4b5e-a23b-94ea184a68ff"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("838490dd-c27e-4d89-ac7d-7af6dd4e44df"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("84345082-50b3-40a9-9e7b-e65ab6c8d0c7"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("8b1c0bf6-8260-4781-bb78-619881a94aa8"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("8da5b8f6-b5cc-440e-8dc7-026b1a4073e1"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("926e1ab4-1425-481c-a049-1a91727e14ed"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a6efefa2-c213-428f-a5fe-fa4b1ffb640b"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("e001efcc-320a-4ef5-9663-4e1e87959b44"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") }
========
                    { new Guid("14b283e3-88d4-44ac-a9f3-df1650920f15"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("37ab7958-4fe8-40a2-8602-6ea81d8957e8"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("42cbcfb9-d443-4250-8853-ecf1b81bcaaa"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("54506361-574d-4aaf-8a5a-d231889c0ece"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("62c2cfb7-99c7-4fd3-b2c7-a5747f5204d8"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("64cfacb6-9b1e-4035-b379-21c6e37b04fd"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("6fd22344-d9eb-4bd5-b9f6-bab63470f0ac"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("7975faad-6114-4998-a8c6-af58cfe56114"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("999d4fab-8ca7-4222-b347-ecf8f3410476"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a09e14c3-9218-45b5-b744-c91701fc19fb"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("c673b83a-ba95-4b32-b3d2-9f0269d09ee8"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("d05063cd-8f1f-4c0e-bbd1-df2f6d92b9bf"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("e8b7058b-2c4c-4a21-a984-d86f9fe6b1c2"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("f14ba5da-22a2-49ff-81df-2d7bdd347bd6"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "ProfileTypes",
                columns: new[] { "Id", "CreatedAt", "Description", "DisplayName", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Profile for adult users with access to all content", "Adult", true, "Adult" },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Profile for children with age-appropriate content only", "Kids", true, "Kid" }
                });

            migrationBuilder.InsertData(
                table: "PromoCodes",
                columns: new[] { "Id", "Code", "ExpirationDate" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("11111111-1111-1111-1111-111111111111"), "WELCOME10", new DateTime(2025, 12, 25, 19, 35, 9, 413, DateTimeKind.Utc).AddTicks(9407) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "SUMMER25", new DateTime(2026, 1, 25, 19, 35, 9, 413, DateTimeKind.Utc).AddTicks(9978) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "VIP50", new DateTime(2025, 12, 5, 19, 35, 9, 413, DateTimeKind.Utc).AddTicks(9985) }
========
                    { new Guid("11111111-1111-1111-1111-111111111111"), "WELCOME10", new DateTime(2025, 12, 25, 11, 2, 22, 835, DateTimeKind.Utc).AddTicks(7368) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "SUMMER25", new DateTime(2026, 1, 25, 11, 2, 22, 836, DateTimeKind.Utc).AddTicks(6032) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "VIP50", new DateTime(2025, 12, 5, 11, 2, 22, 836, DateTimeKind.Utc).AddTicks(6043) }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Administrator with full system access", "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Subscriber who can manage products and orders", "Subscriber" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CurrentSubscriptionPlanId", "Email", "IsActive", "IsEmailVerified", "ModifiedAt", "PasswordHash", "PaymentTypeId", "RefreshToken", "RefreshTokenExpiryTime", "RoleId", "phoneNumber" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEA3yGmFVnc+ejod9vHSODA2srMgDegjgqHDvWCG4478+A4s63iiTPmmS5dxiWv7UVA==", null, null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedrooshdi@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEBv/87JQWlYuE6uA7C3UsgzlXvlsIjMcl3quxFSnXQdjpuaZOJwNlkGjojaWGtd7cw==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "khamiesm132@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEA3yGmFVnc+ejod9vHSODA2srMgDegjgqHDvWCG4478+A4s63iiTPmmS5dxiWv7UVA==", null, null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "abdoe3303@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEA3yGmFVnc+ejod9vHSODA2srMgDegjgqHDvWCG4478+A4s63iiTPmmS5dxiWv7UVA==", null, null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedtalaat20011@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEBv/87JQWlYuE6uA7C3UsgzlXvlsIjMcl3quxFSnXQdjpuaZOJwNlkGjojaWGtd7cw==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmed.elgamal.dev22@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEBv/87JQWlYuE6uA7C3UsgzlXvlsIjMcl3quxFSnXQdjpuaZOJwNlkGjojaWGtd7cw==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@outlook.com", true, true, null, "AQAAAAIAAYagAAAAEBv/87JQWlYuE6uA7C3UsgzlXvlsIjMcl3quxFSnXQdjpuaZOJwNlkGjojaWGtd7cw==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null }
========
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEANVf9LMLf3scm7yL5HdXkXEuge2/Ng33urLGCXxQEndb4kzWyCQRXFWvGcwL5s4xA==", null, null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedrooshdi@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "khamiesm132@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEANVf9LMLf3scm7yL5HdXkXEuge2/Ng33urLGCXxQEndb4kzWyCQRXFWvGcwL5s4xA==", null, null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "abdoe3303@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEANVf9LMLf3scm7yL5HdXkXEuge2/Ng33urLGCXxQEndb4kzWyCQRXFWvGcwL5s4xA==", null, null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedtalaat20011@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmed.elgamal.dev22@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@outlook.com", true, true, null, "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==", null, null, null, new Guid("22222222-2222-2222-2222-222222222222"), null }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "OTPs",
                columns: new[] { "Id", "Code", "CreatedAt", "ExpiryDate", "IsUsed", "Purpose", "UsedAt", "UserId" },
                values: new object[,]
                {
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), "123456", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2034, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Login", null, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "123456", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2034, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Login", null, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "IsPrimary", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                values: new object[] { new Guid("a1111111-1111-1111-1111-111111111111"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 25, 19, 35, 9, 702, DateTimeKind.Utc).AddTicks(9472), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") });
========
                values: new object[] { new Guid("a1111111-1111-1111-1111-111111111111"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(769), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") });
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("a1111111-1111-1111-1111-111111111112"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(2940), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3605), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
========
                    { new Guid("a1111111-1111-1111-1111-111111111112"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2472), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2803), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "IsPrimary", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                values: new object[] { new Guid("a3333333-3333-3333-3333-333333333333"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3613), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") });
========
                values: new object[] { new Guid("a3333333-3333-3333-3333-333333333333"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2806), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") });
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("a3333333-3333-3333-3333-333333333334"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3616), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3635), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
========
                    { new Guid("a3333333-3333-3333-3333-333333333334"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2808), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2812), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "IsPrimary", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                values: new object[] { new Guid("a5555555-5555-5555-5555-555555555555"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3636), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") });
========
                values: new object[] { new Guid("a5555555-5555-5555-5555-555555555555"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2813), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") });
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251125193512_contentLang.cs
                    { new Guid("a5555555-5555-5555-5555-555555555556"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3637), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("a5555555-5555-5555-5555-555555555557"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 25, 19, 35, 9, 703, DateTimeKind.Utc).AddTicks(3639), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
========
                    { new Guid("a5555555-5555-5555-5555-555555555556"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2814), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("a5555555-5555-5555-5555-555555555557"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2815), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
>>>>>>>> origin/main:Portal.Infrastructure/Migrations/20251125110226_init.cs
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId", "AssignedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessDevices_ProfileId",
                table: "AccessDevices",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessDevices_UserId",
                table: "AccessDevices",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Content_ContentTypeId",
                table: "Content",
                column: "ContentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentCategory_CategoryId",
                table: "ContentCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentLanguages_ContentId",
                table: "ContentLanguages",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentLanguages_LanguageId",
                table: "ContentLanguages",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentUserReaction_ContentId",
                table: "ContentUserReaction",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentUserReaction_ContentId_ProfileId",
                table: "ContentUserReaction",
                columns: new[] { "ContentId", "ProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContentUserReaction_EmotionId",
                table: "ContentUserReaction",
                column: "EmotionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentUserReaction_ProfileId",
                table: "ContentUserReaction",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentView_ContentId",
                table: "ContentView",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Emotion_DisplayOrder",
                table: "Emotion",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Episode_ContentId",
                table: "Episode",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Lookups_Type",
                table: "Lookups",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDownloadDevices_UserId",
                table: "MobileDownloadDevices",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDownloads_MobileDeviceId",
                table: "MobileDownloads",
                column: "MobileDeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_SubscriptionPlanId",
                table: "Offers",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_OTPs_UserId_Code",
                table: "OTPs",
                columns: new[] { "UserId", "Code" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_CreatedAt",
                table: "PaymentLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_OfferId",
                table: "PaymentLogs",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_PaymentId",
                table: "PaymentLogs",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_SessionId",
                table: "PaymentLogs",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_Status",
                table: "PaymentLogs",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_SubscriptionPlanId",
                table: "PaymentLogs",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_TransactionId",
                table: "PaymentLogs",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLogs_UserId",
                table: "PaymentLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentTypeId",
                table: "Payments",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SubscriptionPlanId",
                table: "Payments",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserCardId",
                table: "Payments",
                column: "UserCardId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId",
                table: "Payments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PlaybackSettings_DataUsageId",
                table: "PlaybackSettings",
                column: "DataUsageId");

            migrationBuilder.CreateIndex(
                name: "IX_PlaybackSettings_ProfileId",
                table: "PlaybackSettings",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileActivities_ContentId",
                table: "ProfileActivities",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileActivities_ProfileId",
                table: "ProfileActivities",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileParentControls_ChosenProfileId",
                table: "ProfileParentControls",
                column: "ChosenProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileParentControls_ProfileId",
                table: "ProfileParentControls",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileParentControls_ProfileId_ChosenProfileId",
                table: "ProfileParentControls",
                columns: new[] { "ProfileId", "ChosenProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles",
                column: "GameHandler");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_ProfileTypeId",
                table: "Profiles",
                column: "ProfileTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_UserId",
                table: "Profiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_UserId_IsActive",
                table: "Profiles",
                columns: new[] { "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileSavedContent_ContentId",
                table: "ProfileSavedContent",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileSavedContent_ProfileId",
                table: "ProfileSavedContent",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileSavedContent_ProfileId_ContentId",
                table: "ProfileSavedContent",
                columns: new[] { "ProfileId", "ContentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfileTypes_IsActive",
                table: "ProfileTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileTypes_Name",
                table: "ProfileTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_IsActive",
                table: "SubscriptionPlans",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_Name",
                table: "SubscriptionPlans",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_PlanTypeId",
                table: "SubscriptionPlans",
                column: "PlanTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SubtitleAppearances_ProfileId",
                table: "SubtitleAppearances",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivationTokens_UserId",
                table: "UserActivationTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCards_UserId",
                table: "UserCards",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPromoCodes_PromoCodeId",
                table: "UserPromoCodes",
                column: "PromoCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRegistrationProgress_UserId",
                table: "UserRegistrationProgress",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CurrentSubscriptionPlanId",
                table: "Users",
                column: "CurrentSubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscriptions_SubscriptionPlanId",
                table: "UserSubscriptions",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscriptions_UserId",
                table: "UserSubscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscriptions_UserId_IsActive",
                table: "UserSubscriptions",
                columns: new[] { "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_WalletPayments_PaymentId",
                table: "WalletPayments",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletPayments_UserId",
                table: "WalletPayments",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessDevices");

            migrationBuilder.DropTable(
                name: "AdminSettings");

            migrationBuilder.DropTable(
                name: "ContentCategory");

            migrationBuilder.DropTable(
                name: "ContentLanguages");

            migrationBuilder.DropTable(
                name: "ContentUserReaction");

            migrationBuilder.DropTable(
                name: "ContentView");

            migrationBuilder.DropTable(
                name: "Curruncies");

            migrationBuilder.DropTable(
                name: "Episode");

            migrationBuilder.DropTable(
                name: "Lookups");

            migrationBuilder.DropTable(
                name: "Lookups");

            migrationBuilder.DropTable(
                name: "MobileDownloads");

            migrationBuilder.DropTable(
                name: "OTPs");

            migrationBuilder.DropTable(
                name: "PaymentLogs");

            migrationBuilder.DropTable(
                name: "paymentWays");

            migrationBuilder.DropTable(
                name: "PlaybackSettings");

            migrationBuilder.DropTable(
                name: "ProfileActivities");

            migrationBuilder.DropTable(
                name: "ProfileParentControls");

            migrationBuilder.DropTable(
                name: "ProfileSavedContent");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "SubtitleAppearances");

            migrationBuilder.DropTable(
                name: "Todos");

            migrationBuilder.DropTable(
                name: "UserActivationTokens");

            migrationBuilder.DropTable(
                name: "UserPromoCodes");

            migrationBuilder.DropTable(
                name: "UserRegistrationProgress");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserSubscriptions");

            migrationBuilder.DropTable(
                name: "WalletPayments");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "Emotion");

            migrationBuilder.DropTable(
                name: "MobileDownloadDevices");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "DataUsageLookups");

            migrationBuilder.DropTable(
                name: "Content");

            migrationBuilder.DropTable(
                name: "Profiles");

            migrationBuilder.DropTable(
                name: "PromoCodes");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "ContentType");

            migrationBuilder.DropTable(
                name: "ProfileTypes");

            migrationBuilder.DropTable(
                name: "PaymentTypes");

            migrationBuilder.DropTable(
                name: "UserCards");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "SubscriptionPlans");

            migrationBuilder.DropTable(
                name: "PlanTypes");
        }
    }
}
