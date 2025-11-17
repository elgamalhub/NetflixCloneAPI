using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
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
                name: "SubscriptionPlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MonthlyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resolution = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VideoQuality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasHDR = table.Column<bool>(type: "bit", nullable: false),
                    HasSpatialAudio = table.Column<bool>(type: "bit", nullable: false),
                    MaxConcurrentStreams = table.Column<int>(type: "int", nullable: false),
                    MaxDownloadDevices = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlans", x => x.Id);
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
                name: "UserList",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsPublic = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserList", x => x.Id);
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
                name: "ContentUserReaction",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                name: "UserListItem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserListId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserListItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserListItem_Content_ContentId",
                        column: x => x.ContentId,
                        principalTable: "Content",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserListItem_UserList_UserListId",
                        column: x => x.UserListId,
                        principalTable: "UserList",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                });

            migrationBuilder.CreateTable(
                name: "UserActivationTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivationTokens", x => x.Id);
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
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HasCompletedOnboarding = table.Column<bool>(type: "bit", nullable: false),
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
                });

            migrationBuilder.CreateTable(
                name: "UserSubscriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserSubscriptions_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "ContentTypeId", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(1690), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2036) },
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2497), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2497) },
                    { new Guid("11000000-0000-0000-0000-000000000011"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2469), "أعمال هوليوود", "Hollywood movies and shows", "هوليوود", "Hollywood", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2470) },
                    { new Guid("12000000-0000-0000-0000-000000000012"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2472), "أفلام مستقلة", "Independent films", "مستقل", "Independent", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2472) },
                    { new Guid("13000000-0000-0000-0000-000000000013"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2476), "أعمال للأطفال والعائلة", "Content for kids and families", "أطفال وعائلة", "Kids & Family", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2477) },
                    { new Guid("14000000-0000-0000-0000-000000000014"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2479), "أفلام ومسلسلات موسيقية", "Musical movies and shows", "موسيقى واستعراضات", "Music & Musicals", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2479) },
                    { new Guid("15000000-0000-0000-0000-000000000015"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2482), "أعمال قصيرة", "Short films and episodes", "أفلام قصيرة", "Shorts", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2482) },
                    { new Guid("16000000-0000-0000-0000-000000000016"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2485), "أعمال رياضية", "Sports related content", "رياضة", "Sports", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2486) },
                    { new Guid("17000000-0000-0000-0000-000000000017"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2488), "عروض كوميديا ارتجالية", "Stand-up comedy specials", "كوميديا ارتجالية", "Stand-Up Comedy", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2489) },
                    { new Guid("18000000-0000-0000-0000-000000000018"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2491), "أعمال غموض وإثارة", "Mystery and suspense content", "من هو الوحش الحقيقي؟", "Who's the Real Monster?", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2492) },
                    { new Guid("19000000-0000-0000-0000-000000000019"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2494), "أعمال مخصصة حسب الأبراج", "Content curated by zodiac sign", "قائمة مراقبتك حسب برجك", "Your Zodiac Watchlist", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2494) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2365), "أعمال درامية", "Drama content", "دراما", "Dramas", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2366) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2499), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2500) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2405), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedies", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2406) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2502), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2502) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2409), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2409) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2505), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2505) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2412), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2412) },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2423), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2423) },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2426), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2426) },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2429), "أنيمي", "Anime shows and movies", "أنيمي", "Anime", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2430) },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2432), "أعمال حائزة على جوائز", "Award-winning content", "حائز على جوائز", "Award-Winning", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2433) },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2436), "أعمال كلاسيكية", "Classic movies and shows", "كلاسيكيات", "Classics", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2437) },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2440), "أعمال جريمة", "Crime movies and shows", "جريمة", "Crime", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2440) },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2442), "أفلام ومسلسلات وثائقية", "Documentary films and series", "وثائقيات", "Documentaries", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2443) },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2445), "أفلام ومسلسلات مصرية", "Egyptian movies and shows", "أفلام مصرية", "Egyptian Movies", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2446) },
                    { new Guid("e0000000-0000-0000-0000-00000000000e"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2449), "أعمال خيال", "Fantasy movies and shows", "خيال", "Fantasy", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2449) },
                    { new Guid("f0000000-0000-0000-0000-00000000000f"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2451), "أعمال خاصة بالعطلات", "Holiday themed content", "سحر العطلات", "Holiday Magic", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(2452) }
                });

            migrationBuilder.InsertData(
                table: "ContentType",
                columns: new[] { "Id", "CreatedAt", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(4977), "افلام", "Movies", new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5306) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5634), "مسلسلات", "Shows", new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5635) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5636), "ألعاب", "Games", new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5637) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5638), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 17, 15, 37, 37, 744, DateTimeKind.Utc).AddTicks(5638) }
                });

            migrationBuilder.InsertData(
                table: "Emotion",
                columns: new[] { "Id", "CreatedAt", "DisplayOrder", "Icon", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("e0000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(7584), 1, "❤️", "حب", "Love", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(7910) },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8234), 2, "👍", "إعجاب", "Like", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8235) },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8237), 3, "😂", "ضحك", "Haha", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8237) },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8238), 4, "😮", "واو", "Wow", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8238) },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8239), 5, "😢", "حزين", "Sad", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8239) },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8244), 6, "😠", "غاضب", "Angry", new DateTime(2025, 11, 17, 15, 37, 37, 746, DateTimeKind.Utc).AddTicks(8245) }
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
                columns: new[] { "Id", "CreatedAt", "CurrentSubscriptionPlanId", "Email", "HasCompletedOnboarding", "IsActive", "IsEmailVerified", "ModifiedAt", "PasswordHash", "RefreshToken", "RefreshTokenExpiryTime", "RoleId" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "admin@mail.com", false, true, true, null, "AQAAAAIAAYagAAAAEFTOpglVaVtlGuBFYdyJz90JPbiEBmIVfwDEd0jvc1dlboX1g/PI4B7NPEYxiZsgcw==", null, null, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "subscriber@mail.com", false, true, true, null, "AQAAAAIAAYagAAAAEA2V8h/elvy70DstNHHLSGSdKm7mWzT7AJb4DMS/hYb+A1TAHPJVf1mf/DZS8dsxEg==", null, null, new Guid("22222222-2222-2222-2222-222222222222") }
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
                name: "IX_ContentUserReaction_ContentId_UserId",
                table: "ContentUserReaction",
                columns: new[] { "ContentId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContentUserReaction_EmotionId",
                table: "ContentUserReaction",
                column: "EmotionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentUserReaction_UserId",
                table: "ContentUserReaction",
                column: "UserId");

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
                name: "IX_OTPs_UserId_Code",
                table: "OTPs",
                columns: new[] { "UserId", "Code" });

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
                name: "IX_UserActivationTokens_UserId",
                table: "UserActivationTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserList_UserId",
                table: "UserList",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserList_UserId_IsPublic",
                table: "UserList",
                columns: new[] { "UserId", "IsPublic" });

            migrationBuilder.CreateIndex(
                name: "IX_UserListItem_ContentId",
                table: "UserListItem",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_UserListItem_UserListId",
                table: "UserListItem",
                column: "UserListId");

            migrationBuilder.CreateIndex(
                name: "IX_UserListItem_UserListId_ContentId",
                table: "UserListItem",
                columns: new[] { "UserListId", "ContentId" },
                unique: true);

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
                column: "CurrentSubscriptionPlanId",
                unique: true,
                filter: "[CurrentSubscriptionPlanId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscriptions_SubscriptionPlanId",
                table: "UserSubscriptions",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscriptions_UserId1",
                table: "UserSubscriptions",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_OTPs_Users_UserId",
                table: "OTPs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_Users_UserId",
                table: "RefreshTokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserActivationTokens_Users_UserId",
                table: "UserActivationTokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRegistrationProgress_Users_UserId",
                table: "UserRegistrationProgress",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Users_UserId",
                table: "UserRoles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_UserSubscriptions_CurrentSubscriptionPlanId",
                table: "Users",
                column: "CurrentSubscriptionPlanId",
                principalTable: "UserSubscriptions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserSubscriptions_Users_UserId1",
                table: "UserSubscriptions");

            migrationBuilder.DropTable(
                name: "ContentCategory");

            migrationBuilder.DropTable(
                name: "ContentUserReaction");

            migrationBuilder.DropTable(
                name: "ContentView");

            migrationBuilder.DropTable(
                name: "Episode");

            migrationBuilder.DropTable(
                name: "OTPs");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Todos");

            migrationBuilder.DropTable(
                name: "UserActivationTokens");

            migrationBuilder.DropTable(
                name: "UserListItem");

            migrationBuilder.DropTable(
                name: "UserRegistrationProgress");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Emotion");

            migrationBuilder.DropTable(
                name: "Content");

            migrationBuilder.DropTable(
                name: "UserList");

            migrationBuilder.DropTable(
                name: "ContentType");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "UserSubscriptions");

            migrationBuilder.DropTable(
                name: "SubscriptionPlans");
        }
    }
}
