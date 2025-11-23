using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DataUsageLookup",
                table: "DataUsageLookup");

            migrationBuilder.RenameTable(
                name: "DataUsageLookup",
                newName: "DataUsageLookups");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataUsageLookups",
                table: "DataUsageLookups",
                column: "Id");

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

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(5314), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(5677) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6238), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6209), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6209) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6212), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6212) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6216), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6217) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6219), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6220) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6222), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6223) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6225), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6226) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6229), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6229) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6232), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6232) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6235), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6035), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6036) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6241), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6242) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6040), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6040) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6244), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6245) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6044), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6045) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6247), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6248) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6048), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6049) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6153), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6153) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6157), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6157) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6160), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6160) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6163), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6163) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6168), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6168) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6193), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6193) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6196), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6197) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6199), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6200) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6202), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6203) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6206), new DateTime(2025, 11, 22, 19, 56, 34, 94, DateTimeKind.Utc).AddTicks(6206) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(5871), new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6266) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6657), new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6658) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6660), new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6661) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6663), new DateTime(2025, 11, 22, 19, 56, 34, 92, DateTimeKind.Utc).AddTicks(6664) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(1624), new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(1973) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2332), new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2332) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2334), new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2334) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2335), new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2336) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2336), new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2337) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2343), new DateTime(2025, 11, 22, 19, 56, 34, 95, DateTimeKind.Utc).AddTicks(2343) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(6208));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7475));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7478));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7480));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7497));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7482));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7499));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7488));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7490));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7492));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 56, 34, 96, DateTimeKind.Utc).AddTicks(7494));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMJOd/Z86JKYSxmSTviHM49DsD8Z+5zBcUIXckQjhyHrleCmhUQ2Ub7L+t+wbIiYhg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMHHj4IDnN3daHqplcO8OYyBzXJLKJT36RiLr9ixEYKk9wjXWszOw4fdsH52E1S84Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMJOd/Z86JKYSxmSTviHM49DsD8Z+5zBcUIXckQjhyHrleCmhUQ2Ub7L+t+wbIiYhg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMJOd/Z86JKYSxmSTviHM49DsD8Z+5zBcUIXckQjhyHrleCmhUQ2Ub7L+t+wbIiYhg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMHHj4IDnN3daHqplcO8OYyBzXJLKJT36RiLr9ixEYKk9wjXWszOw4fdsH52E1S84Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMHHj4IDnN3daHqplcO8OYyBzXJLKJT36RiLr9ixEYKk9wjXWszOw4fdsH52E1S84Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMHHj4IDnN3daHqplcO8OYyBzXJLKJT36RiLr9ixEYKk9wjXWszOw4fdsH52E1S84Q==");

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
                name: "IX_SubtitleAppearances_ProfileId",
                table: "SubtitleAppearances",
                column: "ProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlaybackSettings");

            migrationBuilder.DropTable(
                name: "ProfileActivities");

            migrationBuilder.DropTable(
                name: "SubtitleAppearances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DataUsageLookups",
                table: "DataUsageLookups");

            migrationBuilder.RenameTable(
                name: "DataUsageLookups",
                newName: "DataUsageLookup");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataUsageLookup",
                table: "DataUsageLookup",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(4217), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(4749) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5368), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5368) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5336), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5337) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5340), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5340) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5344), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5345) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5348), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5348) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5351), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5351) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5354), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5355) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5358), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5358) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5361), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5361) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5364), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5365) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5144), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5145) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5371), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5371) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5150), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5374), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5375) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5155), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5378), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5378) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5192), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5194) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5300), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5301) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5305), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5306) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5309), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5309) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5312), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5313) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5317), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5318) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5321), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5321) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5324), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5324) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5327), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5327) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5330), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5331) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5333), new DateTime(2025, 11, 22, 19, 49, 29, 336, DateTimeKind.Utc).AddTicks(5334) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(3482), new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(3911) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(4497), new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(4498) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(4500), new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(4501) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(4502), new DateTime(2025, 11, 22, 19, 49, 29, 334, DateTimeKind.Utc).AddTicks(4503) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(1378), new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(1800) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2235), new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2236) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2238), new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2238) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2239), new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2240) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2241), new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2241) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2247), new DateTime(2025, 11, 22, 19, 49, 29, 337, DateTimeKind.Utc).AddTicks(2248) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 338, DateTimeKind.Utc).AddTicks(8789));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(488));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(491));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(493));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(512));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(495));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(513));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(502));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(504));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(506));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 19, 49, 29, 339, DateTimeKind.Utc).AddTicks(508));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDeYLDwDXRheCexzS+NVeW80Qy95Eo7dK5vT3aiiUGXAheK6obcfNERHQvziyEgJ3g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMY4sYg+lf/rvGo3+Z4FE9l2add48e5fGLvUxiNAxqnpEIlMqUiSPoTxEmPE1tBdHg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDeYLDwDXRheCexzS+NVeW80Qy95Eo7dK5vT3aiiUGXAheK6obcfNERHQvziyEgJ3g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDeYLDwDXRheCexzS+NVeW80Qy95Eo7dK5vT3aiiUGXAheK6obcfNERHQvziyEgJ3g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMY4sYg+lf/rvGo3+Z4FE9l2add48e5fGLvUxiNAxqnpEIlMqUiSPoTxEmPE1tBdHg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMY4sYg+lf/rvGo3+Z4FE9l2add48e5fGLvUxiNAxqnpEIlMqUiSPoTxEmPE1tBdHg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMY4sYg+lf/rvGo3+Z4FE9l2add48e5fGLvUxiNAxqnpEIlMqUiSPoTxEmPE1tBdHg==");
        }
    }
}
