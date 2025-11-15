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
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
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

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(1984), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2315) },
                    { new Guid("11000000-0000-0000-0000-000000000011"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2686), "أعمال هوليوود", "Hollywood movies and shows", "هوليوود", "Hollywood", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2687) },
                    { new Guid("12000000-0000-0000-0000-000000000012"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2688), "أفلام مستقلة", "Independent films", "مستقل", "Independent", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2689) },
                    { new Guid("13000000-0000-0000-0000-000000000013"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2692), "أعمال للأطفال والعائلة", "Content for kids and families", "أطفال وعائلة", "Kids & Family", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2692) },
                    { new Guid("14000000-0000-0000-0000-000000000014"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2694), "أفلام ومسلسلات موسيقية", "Musical movies and shows", "موسيقى واستعراضات", "Music & Musicals", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2694) },
                    { new Guid("15000000-0000-0000-0000-000000000015"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2696), "أعمال قصيرة", "Short films and episodes", "أفلام قصيرة", "Shorts", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2696) },
                    { new Guid("16000000-0000-0000-0000-000000000016"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2698), "أعمال رياضية", "Sports related content", "رياضة", "Sports", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2698) },
                    { new Guid("17000000-0000-0000-0000-000000000017"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2700), "عروض كوميديا ارتجالية", "Stand-up comedy specials", "كوميديا ارتجالية", "Stand-Up Comedy", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2700) },
                    { new Guid("18000000-0000-0000-0000-000000000018"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2702), "أعمال غموض وإثارة", "Mystery and suspense content", "من هو الوحش الحقيقي؟", "Who's the Real Monster?", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2702) },
                    { new Guid("19000000-0000-0000-0000-000000000019"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2704), "أعمال مخصصة حسب الأبراج", "Content curated by zodiac sign", "قائمة مراقبتك حسب برجك", "Your Zodiac Watchlist", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2705) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2642), "أعمال درامية", "Drama content", "دراما", "Dramas", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2643) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2646), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedies", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2646) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2648), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2648) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2651), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2651) },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2664), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2664) },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2666), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2666) },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2668), "أنيمي", "Anime shows and movies", "أنيمي", "Anime", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2668) },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2670), "أعمال حائزة على جوائز", "Award-winning content", "حائز على جوائز", "Award-Winning", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2670) },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2673), "أعمال كلاسيكية", "Classic movies and shows", "كلاسيكيات", "Classics", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2674) },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2675), "أعمال جريمة", "Crime movies and shows", "جريمة", "Crime", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2676) },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2677), "أفلام ومسلسلات وثائقية", "Documentary films and series", "وثائقيات", "Documentaries", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2678) },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2680), "أفلام ومسلسلات مصرية", "Egyptian movies and shows", "أفلام مصرية", "Egyptian Movies", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2680) },
                    { new Guid("e0000000-0000-0000-0000-00000000000e"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2682), "أعمال خيال", "Fantasy movies and shows", "خيال", "Fantasy", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2682) },
                    { new Guid("f0000000-0000-0000-0000-00000000000f"), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2684), "أعمال خاصة بالعطلات", "Holiday themed content", "سحر العطلات", "Holiday Magic", new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2684) }
                });

            migrationBuilder.InsertData(
                table: "ContentType",
                columns: new[] { "Id", "CreatedAt", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(1646), "افلام", "Movies", new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(1978) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2307), "مسلسلات", "Shows", new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2308) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2310), "ألعاب", "Games", new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2310) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2312), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2312) }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 18, 867, DateTimeKind.Utc).AddTicks(5276));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 18, 867, DateTimeKind.Utc).AddTicks(5909));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 19, 187, DateTimeKind.Utc).AddTicks(1115));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 19, 187, DateTimeKind.Utc).AddTicks(1503));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 186, DateTimeKind.Utc).AddTicks(5730), "AQAAAAIAAYagAAAAECaUvsKkEWGxBENM2rYANGbXYEoiLNjewTRDz4omhwek51oDMGV0vsIKTk/Kye3u0Q==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 186, DateTimeKind.Utc).AddTicks(5757), "AQAAAAIAAYagAAAAEPJGjVTzzH+9WKXL0R6fWZ5zfc3DLwZUGC1qDf9XM4HDfPsrD9C5xMfBIgurhnyIFQ==" });

            migrationBuilder.CreateIndex(
                name: "IX_Content_ContentTypeId",
                table: "Content",
                column: "ContentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentCategory_CategoryId",
                table: "ContentCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentView_ContentId",
                table: "ContentView",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Episode_ContentId",
                table: "Episode",
                column: "ContentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentCategory");

            migrationBuilder.DropTable(
                name: "ContentView");

            migrationBuilder.DropTable(
                name: "Episode");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Content");

            migrationBuilder.DropTable(
                name: "ContentType");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 539, DateTimeKind.Utc).AddTicks(5951));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 539, DateTimeKind.Utc).AddTicks(6332));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 737, DateTimeKind.Utc).AddTicks(247));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 737, DateTimeKind.Utc).AddTicks(606));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 14, 17, 27, 34, 736, DateTimeKind.Utc).AddTicks(5993), "AQAAAAIAAYagAAAAEEvzzN3aL3Kw4aZjA3ZZnGs9TzREqoK++FiUDGtkVvjxmtIi/CK3bjSYmPdJ1xUtDg==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 14, 17, 27, 34, 736, DateTimeKind.Utc).AddTicks(6017), "AQAAAAIAAYagAAAAEJJ4vWZtJoyQqRldIrRh9yFWDUwcVtlaR5fp1BowQaknyvuYxDJKfL9q27MesiUpCg==" });
        }
    }
}
