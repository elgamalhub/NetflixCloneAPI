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
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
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
                    CategoryId = table.Column<int>(type: "int", nullable: false),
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
                    { 1, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6182), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Action", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6450) },
                    { 2, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6693), "أعمال درامية", "Drama content", "دراما", "Drama", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6693) },
                    { 3, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6695), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Comedy", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6695) },
                    { 4, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6696), "أعمال إثارة", "Thriller titles", "إثارة", "Thriller", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6696) },
                    { 5, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6697), "أعمال رومانسية", "Romantic content", "رومانسي", "Romance", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6697) },
                    { 6, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6710), "خيال علمي", "Science fiction content", "خيال علمي", "Sci-Fi", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6710) },
                    { 7, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6711), "أعمال رعب", "Horror content", "رعب", "Horror", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6711) },
                    { 8, new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6712), "مغامرات", "Adventure movies & shows", "مغامرة", "Adventure", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(6712) }
                });

            migrationBuilder.InsertData(
                table: "ContentType",
                columns: new[] { "Id", "CreatedAt", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("80c96a93-49c5-4d38-ab03-8a74ba0bf79c"), new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(975), "فيلم", "Movie", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1234) },
                    { new Guid("af8f856f-a67b-456c-887a-551a0190d014"), new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1487), "انمى", "Anime", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1488) },
                    { new Guid("b71ed823-fcf2-45ef-b43f-0931e17b0881"), new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1485), "مسلسل", "Show", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1485) },
                    { new Guid("dddae233-a626-4d16-8941-375bad5698cf"), new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1489), "ألعاب", "Games", new DateTime(2025, 11, 15, 9, 11, 10, 199, DateTimeKind.Utc).AddTicks(1490) }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 9, 11, 10, 10, DateTimeKind.Utc).AddTicks(6611));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 9, 11, 10, 10, DateTimeKind.Utc).AddTicks(6870));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 15, 9, 11, 10, 198, DateTimeKind.Utc).AddTicks(2277));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 15, 9, 11, 10, 198, DateTimeKind.Utc).AddTicks(2575));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 15, 9, 11, 10, 197, DateTimeKind.Utc).AddTicks(8178), "AQAAAAIAAYagAAAAEEJ7u0DKZi+awdoAHDsX8DB3BepHTudlFmHmrxy/fvYqEzTUTIBfxSAc7LbKQa4L/w==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 15, 9, 11, 10, 197, DateTimeKind.Utc).AddTicks(8367), "AQAAAAIAAYagAAAAEH+DhXuLI74OFTOAJ/1Ck02dfQkyO+4z94Drmm1KEbEUY4mAJ6UJpqRrD30s9ZD4zA==" });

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
