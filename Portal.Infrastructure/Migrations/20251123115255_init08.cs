using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init08 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(1194), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(1835) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2519), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2519) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2471), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2471) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2475), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2476) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2483), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2484) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2487), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2488) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2493), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2494) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2498), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2498) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2503), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2503) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2508), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2514), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2514) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2340), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2341) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2523), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2523) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2348), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2348) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2527), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2527) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2352), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2353) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2530), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2531) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2358), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2358) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2372), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2372) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2417), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2418) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2423), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2423) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2429), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2429) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2443), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2443) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2448), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2449) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2453), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2453) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2457), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2458) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2461), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2461) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2466), new DateTime(2025, 11, 23, 11, 52, 51, 732, DateTimeKind.Utc).AddTicks(2466) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(3642), new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4154) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4666), new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4668) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4673), new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4675) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4680), new DateTime(2025, 11, 23, 11, 52, 51, 729, DateTimeKind.Utc).AddTicks(4681) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(462), new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(905) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1355), new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1356) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1358), new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1358) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1360), new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1360) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1362), new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1362) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1369), new DateTime(2025, 11, 23, 11, 52, 51, 733, DateTimeKind.Utc).AddTicks(1369) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 735, DateTimeKind.Utc).AddTicks(1234));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(1539));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6181));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6210));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6213));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6253));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6255));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6257));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 52, 51, 736, DateTimeKind.Utc).AddTicks(6258));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDtTaAglGHgWiR7IFhiDVuIhoA6DY3F7Jzy750VvzKX9TSV/VOabhMA6Svx55Emm0g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPNdXFe2234tMLUY27K2ZYn3zT4pb95fta+hhlmU+O0ESKOhDsual7e6a33nTahEeA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDtTaAglGHgWiR7IFhiDVuIhoA6DY3F7Jzy750VvzKX9TSV/VOabhMA6Svx55Emm0g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDtTaAglGHgWiR7IFhiDVuIhoA6DY3F7Jzy750VvzKX9TSV/VOabhMA6Svx55Emm0g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPNdXFe2234tMLUY27K2ZYn3zT4pb95fta+hhlmU+O0ESKOhDsual7e6a33nTahEeA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPNdXFe2234tMLUY27K2ZYn3zT4pb95fta+hhlmU+O0ESKOhDsual7e6a33nTahEeA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPNdXFe2234tMLUY27K2ZYn3zT4pb95fta+hhlmU+O0ESKOhDsual7e6a33nTahEeA==");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles",
                column: "GameHandler");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 316, DateTimeKind.Utc).AddTicks(9696), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(1571) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5341), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5342) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5281), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5281) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5288), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5289) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5302), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5303) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5309), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5309) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5314), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5314) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5319), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5319) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5323), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5323) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5334), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5334) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5337), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5338) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4825), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4829) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5345), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5346) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4837), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4837) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5348), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5349) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4840), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4841) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5352), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5352) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4846), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4846) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4874), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4874) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4926), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4926) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4932), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4932) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4940), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(4941) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5003), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5003) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5009), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5010) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5014), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5014) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5256), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5257) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5267), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5268) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5274), new DateTime(2025, 11, 23, 11, 42, 24, 317, DateTimeKind.Utc).AddTicks(5274) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(4877), new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5218) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5570), new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5571) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5572), new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5573) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5574), new DateTime(2025, 11, 23, 11, 42, 24, 312, DateTimeKind.Utc).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 318, DateTimeKind.Utc).AddTicks(9535), new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(506), new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(508) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(510), new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(510) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(512), new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(512) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(514), new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(514) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(529), new DateTime(2025, 11, 23, 11, 42, 24, 319, DateTimeKind.Utc).AddTicks(529) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(2428));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(4694));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5136));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5142));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5145));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5161));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5163));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 11, 42, 24, 321, DateTimeKind.Utc).AddTicks(5165));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJqrRSbHztcbpfI20a+6sVmm9jJA0kO2zcJR8iePdoQcMFlVQvo1AbKfIwPXZl8t1g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECXyXE/GRy5Gt9mqGbTyJJZMUbNfmYoW0UxpGqgA7ubh3bPF9Bumgw7mSS+6sVIYEQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJqrRSbHztcbpfI20a+6sVmm9jJA0kO2zcJR8iePdoQcMFlVQvo1AbKfIwPXZl8t1g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJqrRSbHztcbpfI20a+6sVmm9jJA0kO2zcJR8iePdoQcMFlVQvo1AbKfIwPXZl8t1g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECXyXE/GRy5Gt9mqGbTyJJZMUbNfmYoW0UxpGqgA7ubh3bPF9Bumgw7mSS+6sVIYEQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECXyXE/GRy5Gt9mqGbTyJJZMUbNfmYoW0UxpGqgA7ubh3bPF9Bumgw7mSS+6sVIYEQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECXyXE/GRy5Gt9mqGbTyJJZMUbNfmYoW0UxpGqgA7ubh3bPF9Bumgw7mSS+6sVIYEQ==");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles",
                column: "GameHandler",
                unique: true,
                filter: "[GameHandler] IS NOT NULL");
        }
    }
}
