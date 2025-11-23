using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    DiscountPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinimumPurchaseAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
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
                    CurrentSubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                table: "Category",
                columns: new[] { "Id", "ContentTypeId", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(1341), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(1695) },
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2289), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2290) },
                    { new Guid("11000000-0000-0000-0000-000000000011"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2259), "أعمال هوليوود", "Hollywood movies and shows", "هوليوود", "Hollywood", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2260) },
                    { new Guid("12000000-0000-0000-0000-000000000012"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2263), "أفلام مستقلة", "Independent films", "مستقل", "Independent", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2263) },
                    { new Guid("13000000-0000-0000-0000-000000000013"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2267), "أعمال للأطفال والعائلة", "Content for kids and families", "أطفال وعائلة", "Kids & Family", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2267) },
                    { new Guid("14000000-0000-0000-0000-000000000014"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2270), "أفلام ومسلسلات موسيقية", "Musical movies and shows", "موسيقى واستعراضات", "Music & Musicals", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2271) },
                    { new Guid("15000000-0000-0000-0000-000000000015"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2273), "أعمال قصيرة", "Short films and episodes", "أفلام قصيرة", "Shorts", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2274) },
                    { new Guid("16000000-0000-0000-0000-000000000016"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2277), "أعمال رياضية", "Sports related content", "رياضة", "Sports", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2277) },
                    { new Guid("17000000-0000-0000-0000-000000000017"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2280), "عروض كوميديا ارتجالية", "Stand-up comedy specials", "كوميديا ارتجالية", "Stand-Up Comedy", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2280) },
                    { new Guid("18000000-0000-0000-0000-000000000018"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2283), "أعمال غموض وإثارة", "Mystery and suspense content", "من هو الوحش الحقيقي؟", "Who's the Real Monster?", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2283) },
                    { new Guid("19000000-0000-0000-0000-000000000019"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2286), "أعمال مخصصة حسب الأبراج", "Content curated by zodiac sign", "قائمة مراقبتك حسب برجك", "Your Zodiac Watchlist", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2287) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2021), "أعمال درامية", "Drama content", "دراما", "Dramas", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2022) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2293), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2294) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2027), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedies", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2036) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2296), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2297) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2041), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2041) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2300), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2300) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2193), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2194) },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2200), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2200) },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2203), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2204) },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2207), "أنيمي", "Anime shows and movies", "أنيمي", "Anime", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2207) },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2210), "أعمال حائزة على جوائز", "Award-winning content", "حائز على جوائز", "Award-Winning", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2211) },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2239), "أعمال كلاسيكية", "Classic movies and shows", "كلاسيكيات", "Classics", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2240) },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2243), "أعمال جريمة", "Crime movies and shows", "جريمة", "Crime", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2243) },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2246), "أفلام ومسلسلات وثائقية", "Documentary films and series", "وثائقيات", "Documentaries", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2246) },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2250), "أفلام ومسلسلات مصرية", "Egyptian movies and shows", "أفلام مصرية", "Egyptian Movies", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2250) },
                    { new Guid("e0000000-0000-0000-0000-00000000000e"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2253), "أعمال خيال", "Fantasy movies and shows", "خيال", "Fantasy", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2253) },
                    { new Guid("f0000000-0000-0000-0000-00000000000f"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2256), "أعمال خاصة بالعطلات", "Holiday themed content", "سحر العطلات", "Holiday Magic", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(2257) }
========
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(8521), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(8811) },
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9274), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9274) },
                    { new Guid("11000000-0000-0000-0000-000000000011"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9246), "أعمال هوليوود", "Hollywood movies and shows", "هوليوود", "Hollywood", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9247) },
                    { new Guid("12000000-0000-0000-0000-000000000012"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9249), "أفلام مستقلة", "Independent films", "مستقل", "Independent", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9249) },
                    { new Guid("13000000-0000-0000-0000-000000000013"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9254), "أعمال للأطفال والعائلة", "Content for kids and families", "أطفال وعائلة", "Kids & Family", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9254) },
                    { new Guid("14000000-0000-0000-0000-000000000014"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9257), "أفلام ومسلسلات موسيقية", "Musical movies and shows", "موسيقى واستعراضات", "Music & Musicals", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9257) },
                    { new Guid("15000000-0000-0000-0000-000000000015"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9260), "أعمال قصيرة", "Short films and episodes", "أفلام قصيرة", "Shorts", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9260) },
                    { new Guid("16000000-0000-0000-0000-000000000016"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9262), "أعمال رياضية", "Sports related content", "رياضة", "Sports", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9262) },
                    { new Guid("17000000-0000-0000-0000-000000000017"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9264), "عروض كوميديا ارتجالية", "Stand-up comedy specials", "كوميديا ارتجالية", "Stand-Up Comedy", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9265) },
                    { new Guid("18000000-0000-0000-0000-000000000018"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9268), "أعمال غموض وإثارة", "Mystery and suspense content", "من هو الوحش الحقيقي؟", "Who's the Real Monster?", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9268) },
                    { new Guid("19000000-0000-0000-0000-000000000019"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9271), "أعمال مخصصة حسب الأبراج", "Content curated by zodiac sign", "قائمة مراقبتك حسب برجك", "Your Zodiac Watchlist", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9271) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9094), "أعمال درامية", "Drama content", "دراما", "Dramas", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9095) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9277), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9277) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9098), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedies", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9098) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9279), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9280) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9101), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9101) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9282), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9282) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9103), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9104) },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9113), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9113) },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9193), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9194) },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9196), "أنيمي", "Anime shows and movies", "أنيمي", "Anime", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9197) },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9199), "أعمال حائزة على جوائز", "Award-winning content", "حائز على جوائز", "Award-Winning", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9200) },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9204), "أعمال كلاسيكية", "Classic movies and shows", "كلاسيكيات", "Classics", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9204) },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9207), "أعمال جريمة", "Crime movies and shows", "جريمة", "Crime", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9207) },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9209), "أفلام ومسلسلات وثائقية", "Documentary films and series", "وثائقيات", "Documentaries", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9210) },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9237), "أفلام ومسلسلات مصرية", "Egyptian movies and shows", "أفلام مصرية", "Egyptian Movies", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9238) },
                    { new Guid("e0000000-0000-0000-0000-00000000000e"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9241), "أعمال خيال", "Fantasy movies and shows", "خيال", "Fantasy", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9241) },
                    { new Guid("f0000000-0000-0000-0000-00000000000f"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9243), "أعمال خاصة بالعطلات", "Holiday themed content", "سحر العطلات", "Holiday Magic", new DateTime(2025, 11, 23, 13, 32, 24, 16, DateTimeKind.Utc).AddTicks(9244) }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
                });

            migrationBuilder.InsertData(
                table: "ContentType",
                columns: new[] { "Id", "CreatedAt", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1193), "افلام", "Movies", new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1549) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1888), "مسلسلات", "Shows", new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1889) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1892), "ألعاب", "Games", new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1895) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1896), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 23, 20, 26, 25, 54, DateTimeKind.Utc).AddTicks(1898) }
========
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2028), "افلام", "Movies", new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2309) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2584), "مسلسلات", "Shows", new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2585) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2586), "ألعاب", "Games", new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2587) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2588), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 23, 13, 32, 24, 15, DateTimeKind.Utc).AddTicks(2588) }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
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
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("e0000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(7949), 1, "❤️", "حب", "Love", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8277) },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8587), 2, "👍", "إعجاب", "Like", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8587) },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8589), 3, "😂", "ضحك", "Haha", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8590) },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8591), 4, "😮", "واو", "Wow", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8591) },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8592), 5, "😢", "حزين", "Sad", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8592) },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8596), 6, "😠", "غاضب", "Angry", new DateTime(2025, 11, 23, 20, 26, 25, 56, DateTimeKind.Utc).AddTicks(8596) }
========
                    { new Guid("e0000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(3986), 1, "❤️", "حب", "Love", new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4257) },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4531), 2, "👍", "إعجاب", "Like", new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4532) },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4533), 3, "😂", "ضحك", "Haha", new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4533) },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4534), 4, "😮", "واو", "Wow", new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4535) },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4536), 5, "😢", "حزين", "Sad", new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4537) },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4540), 6, "😠", "غاضب", "Angry", new DateTime(2025, 11, 23, 13, 32, 24, 17, DateTimeKind.Utc).AddTicks(4541) }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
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
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Administrator with full system access", "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Subscriber who can manage products and orders", "Subscriber" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CurrentSubscriptionPlanId", "Email", "IsActive", "IsEmailVerified", "ModifiedAt", "PasswordHash", "RefreshToken", "RefreshTokenExpiryTime", "RoleId", "phoneNumber" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEB6kNwM5Zju6P3Aq6ctPyflzgUIMLnFJ+cs/vVoeT1JrrKMWNwiu5j4w6i8wzOgzlA==", null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedrooshdi@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEDYSWY6i6OlRZqHxRRORYxVfsXg0AIRPR7QH+itxxa+F9tyhdDZHkeRiq1r9i1SgyQ==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "khamiesm132@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEB6kNwM5Zju6P3Aq6ctPyflzgUIMLnFJ+cs/vVoeT1JrrKMWNwiu5j4w6i8wzOgzlA==", null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "abdoe3303@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEB6kNwM5Zju6P3Aq6ctPyflzgUIMLnFJ+cs/vVoeT1JrrKMWNwiu5j4w6i8wzOgzlA==", null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedtalaat20011@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEDYSWY6i6OlRZqHxRRORYxVfsXg0AIRPR7QH+itxxa+F9tyhdDZHkeRiq1r9i1SgyQ==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmed.elgamal.dev22@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEDYSWY6i6OlRZqHxRRORYxVfsXg0AIRPR7QH+itxxa+F9tyhdDZHkeRiq1r9i1SgyQ==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@outlook.com", true, true, null, "AQAAAAIAAYagAAAAEDYSWY6i6OlRZqHxRRORYxVfsXg0AIRPR7QH+itxxa+F9tyhdDZHkeRiq1r9i1SgyQ==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null }
========
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEODJHkEdgHRT/6+LoshgSymjSI97UyvpKQI/fqRzNwKWymaWLk4jGy/0vKGhGedbBw==", null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedrooshdi@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEItf6tNp74T3I+CujQTD/GXFpctEwYfcVS8iQZUoyXGxTFs+ZKxvn5t7YA1ZWil/bg==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "khamiesm132@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEODJHkEdgHRT/6+LoshgSymjSI97UyvpKQI/fqRzNwKWymaWLk4jGy/0vKGhGedbBw==", null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "abdoe3303@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEODJHkEdgHRT/6+LoshgSymjSI97UyvpKQI/fqRzNwKWymaWLk4jGy/0vKGhGedbBw==", null, null, new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmedtalaat20011@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEItf6tNp74T3I+CujQTD/GXFpctEwYfcVS8iQZUoyXGxTFs+ZKxvn5t7YA1ZWil/bg==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ahmed.elgamal.dev22@gmail.com", true, true, null, "AQAAAAIAAYagAAAAEItf6tNp74T3I+CujQTD/GXFpctEwYfcVS8iQZUoyXGxTFs+ZKxvn5t7YA1ZWil/bg==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "azmyahmedbasuony@outlook.com", true, true, null, "AQAAAAIAAYagAAAAEItf6tNp74T3I+CujQTD/GXFpctEwYfcVS8iQZUoyXGxTFs+ZKxvn5t7YA1ZWil/bg==", null, null, new Guid("22222222-2222-2222-2222-222222222222"), null }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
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
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                values: new object[] { new Guid("a1111111-1111-1111-1111-111111111111"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(5138), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") });
========
                values: new object[] { new Guid("a1111111-1111-1111-1111-111111111111"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(3723), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") });
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("a1111111-1111-1111-1111-111111111112"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7075), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7476), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
========
                    { new Guid("a1111111-1111-1111-1111-111111111112"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(7290), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8008), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "IsPrimary", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                values: new object[] { new Guid("a3333333-3333-3333-3333-333333333333"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7480), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") });
========
                values: new object[] { new Guid("a3333333-3333-3333-3333-333333333333"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8022), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") });
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("a3333333-3333-3333-3333-333333333334"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7483), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7488), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
========
                    { new Guid("a3333333-3333-3333-3333-333333333334"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8027), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8065), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "IsPrimary", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                values: new object[] { new Guid("a5555555-5555-5555-5555-555555555555"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7489), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") });
========
                values: new object[] { new Guid("a5555555-5555-5555-5555-555555555555"), null, "/avatars/adult-1.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8067), null, null, null, true, true, true, null, "Adult Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") });
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
<<<<<<<< HEAD:Portal.Infrastructure/Migrations/20251123202627_InitialCreate.cs
                    { new Guid("a5555555-5555-5555-5555-555555555556"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7490), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("a5555555-5555-5555-5555-555555555557"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 20, 26, 25, 58, DateTimeKind.Utc).AddTicks(7491), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
========
                    { new Guid("a5555555-5555-5555-5555-555555555556"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8067), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("a5555555-5555-5555-5555-555555555557"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 13, 32, 24, 21, DateTimeKind.Utc).AddTicks(8068), null, null, null, true, null, "Kid Profile", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
>>>>>>>> 07738233a94f253cf063f9b01bf5f8c0390a01b9:Portal.Infrastructure/Migrations/20251123133229_init.cs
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
                name: "IX_Content_ContentTypeId",
                table: "Content",
                column: "ContentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentCategory_CategoryId",
                table: "ContentCategory",
                column: "CategoryId");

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
                name: "AdminSettings");

            migrationBuilder.DropTable(
                name: "ContentCategory");

            migrationBuilder.DropTable(
                name: "ContentUserReaction");

            migrationBuilder.DropTable(
                name: "ContentView");

            migrationBuilder.DropTable(
                name: "Curruncies");

            migrationBuilder.DropTable(
                name: "Episode");

            migrationBuilder.DropTable(
                name: "Languages");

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
                name: "Emotion");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "DataUsageLookups");

            migrationBuilder.DropTable(
                name: "Content");

            migrationBuilder.DropTable(
                name: "Profiles");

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
