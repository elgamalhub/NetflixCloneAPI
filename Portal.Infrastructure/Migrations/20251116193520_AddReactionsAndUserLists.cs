using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReactionsAndUserLists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 896, DateTimeKind.Utc).AddTicks(9320), new DateTime(2025, 11, 16, 19, 35, 14, 896, DateTimeKind.Utc).AddTicks(9762) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(377), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(377) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(337), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(338) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(342), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(342) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(348), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(348) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(352), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(353) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(356), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(357) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(360), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(361) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(364), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(365) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(368), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(369) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(373), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(373) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(202), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(203) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(380), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(381) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(207), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(208) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(384), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(385) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(212), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(213) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(388), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(389) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(217), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(218) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(234), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(234) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(238), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(242), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(243) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(247), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(247) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(253), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(253) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(257), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(258) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(264), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(265) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(324), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(324) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(329), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(330) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(333), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(334) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5081), new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5506) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5938), new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5940) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5943), new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5944) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5946), new DateTime(2025, 11, 16, 19, 35, 14, 894, DateTimeKind.Utc).AddTicks(5947) });

            migrationBuilder.InsertData(
                table: "Emotion",
                columns: new[] { "Id", "CreatedAt", "DisplayOrder", "Icon", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("e0000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(7535), 1, "❤️", "حب", "Love", new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(7958) },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8502), 2, "👍", "إعجاب", "Like", new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8503) },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8506), 3, "😂", "ضحك", "Haha", new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8506) },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8508), 4, "😮", "واو", "Wow", new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8509) },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8510), 5, "😢", "حزين", "Sad", new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8511) },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8519), 6, "😠", "غاضب", "Angry", new DateTime(2025, 11, 16, 19, 35, 14, 897, DateTimeKind.Utc).AddTicks(8520) }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 16, 19, 35, 14, 634, DateTimeKind.Utc).AddTicks(8386));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 16, 19, 35, 14, 634, DateTimeKind.Utc).AddTicks(8766));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 16, 19, 35, 14, 893, DateTimeKind.Utc).AddTicks(1032));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 16, 19, 35, 14, 893, DateTimeKind.Utc).AddTicks(1532));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 892, DateTimeKind.Utc).AddTicks(5371), "AQAAAAIAAYagAAAAELY+pVcE696U1tjg2ub4vlsotQxvq5Tb5h2xamujpzkYToKocMQMcmq5eFgfnofVwQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 16, 19, 35, 14, 892, DateTimeKind.Utc).AddTicks(5407), "AQAAAAIAAYagAAAAEHFZPfJNwm4+1l2ivHa96pStLc2znh/TnZl6QS22pEhEHfoJWVwx9u1LYP4rptWrzg==" });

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
                name: "IX_Emotion_DisplayOrder",
                table: "Emotion",
                column: "DisplayOrder");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentUserReaction");

            migrationBuilder.DropTable(
                name: "UserListItem");

            migrationBuilder.DropTable(
                name: "Emotion");

            migrationBuilder.DropTable(
                name: "UserList");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(5497), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(5829) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6330), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6331) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6301), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6301) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6304), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6304) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6308), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6309) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6311), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6312) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6314), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6317), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6317) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6321), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6321) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6324), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6324) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6327), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6327) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6182), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6183) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6333), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6334) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6188), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6188) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6336), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6337) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6235), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6339), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6340) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6238), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6254), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6254) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6257), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6257) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6260), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6260) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6263), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6263) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6267), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6267) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6270), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6270) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6273), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6273) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6276), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6276) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6279), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6279) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6297), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6298) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7200), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7529) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7848), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7849) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7851), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7851) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7853), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7854) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 58, 886, DateTimeKind.Utc).AddTicks(3155));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 58, 886, DateTimeKind.Utc).AddTicks(3516));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(6641));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(6996));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(1725), "AQAAAAIAAYagAAAAEG72vhol7LlQBhuECYW3tKusUEQZxxuTayU4SC8b4Ul3+nQdP7hvTgSwf3ec5xMspQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(1756), "AQAAAAIAAYagAAAAEENOveliRooD5GIqPz6QjpV+6aSjyHk4GwOVjSKTvV6s7IZ6+KCpdczEN7P682QbLA==" });
        }
    }
}
