using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class intersup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MobileDownloadDevices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileDownloadDevices", x => x.Id);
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

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4218), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4603) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5173), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5173) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5118), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5118) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5146), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5147) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5151), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5154), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5157), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5157) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5160), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5161) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5164), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5164) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5167), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5167) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5170), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5170) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4984), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5176), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5177) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4989), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4990) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5179), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4994), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4995) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5182), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5183) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4997), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(4998) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5007), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5008) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5013), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5014) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5017), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5018) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5084), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5085) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5095), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5096) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5099), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5099) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5103), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5103) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5107), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5108) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5111), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5112) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5114), new DateTime(2025, 11, 24, 15, 23, 21, 839, DateTimeKind.Utc).AddTicks(5115) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(1293), new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(1676) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(2065), new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(2066) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(2068), new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(2069) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(2071), new DateTime(2025, 11, 24, 15, 23, 21, 837, DateTimeKind.Utc).AddTicks(2072) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(1443), new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(1765) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2085), new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2086) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2087), new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2087) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2088), new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2089) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2090), new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2095), new DateTime(2025, 11, 24, 15, 23, 21, 840, DateTimeKind.Utc).AddTicks(2096) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 841, DateTimeKind.Utc).AddTicks(7558));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 841, DateTimeKind.Utc).AddTicks(9601));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(84));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(87));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(90));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(100));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(101));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(103));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 23, 21, 842, DateTimeKind.Utc).AddTicks(104));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 15, 23, 21, 588, DateTimeKind.Utc).AddTicks(9785));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 15, 23, 21, 589, DateTimeKind.Utc).AddTicks(561));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 15, 23, 21, 589, DateTimeKind.Utc).AddTicks(569));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKAZzE3To0L+upGy02WivmszmZN1mZznFQPapc4WIzXQpapY1/ddCHKSTBcPkkDZ/A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENCLjL0DpK5a9rp2SGJtu7JetQevfzWB8Ee4pHSknhBZWN3PB3dTxj37j8jpekPOGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKAZzE3To0L+upGy02WivmszmZN1mZznFQPapc4WIzXQpapY1/ddCHKSTBcPkkDZ/A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKAZzE3To0L+upGy02WivmszmZN1mZznFQPapc4WIzXQpapY1/ddCHKSTBcPkkDZ/A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENCLjL0DpK5a9rp2SGJtu7JetQevfzWB8Ee4pHSknhBZWN3PB3dTxj37j8jpekPOGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENCLjL0DpK5a9rp2SGJtu7JetQevfzWB8Ee4pHSknhBZWN3PB3dTxj37j8jpekPOGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENCLjL0DpK5a9rp2SGJtu7JetQevfzWB8Ee4pHSknhBZWN3PB3dTxj37j8jpekPOGg==");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDownloads_MobileDeviceId",
                table: "MobileDownloads",
                column: "MobileDeviceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MobileDownloads");

            migrationBuilder.DropTable(
                name: "MobileDownloadDevices");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(7881), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8244) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8760), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8761) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8729), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8729) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8732), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8733) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8736), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8737) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8740), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8740) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8743), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8743) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8746), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8747) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8750), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8751) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8754), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8754) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8757), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8757) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8588), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8588) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8764), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8764) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8593), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8594) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8767), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8768) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8599), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8599) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8771), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8771) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8604), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8604) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8612), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8613) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8617), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8618) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8622), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8628), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8629) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8671), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8672) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8675), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8675) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8714), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8715) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8718), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8719) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8722), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8722) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8725), new DateTime(2025, 11, 24, 15, 1, 20, 137, DateTimeKind.Utc).AddTicks(8726) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7059), new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7513) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7873), new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7873) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7876), new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7877) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7879), new DateTime(2025, 11, 24, 15, 1, 20, 135, DateTimeKind.Utc).AddTicks(7880) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(4801), new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5215) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5555), new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5556) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5558), new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5558) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5559), new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5560) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5561), new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5562) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5565), new DateTime(2025, 11, 24, 15, 1, 20, 138, DateTimeKind.Utc).AddTicks(5566) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(1863));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(3968));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4425));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4428));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4433));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4434));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4435));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 1, 20, 140, DateTimeKind.Utc).AddTicks(4436));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 15, 1, 19, 924, DateTimeKind.Utc).AddTicks(859));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 15, 1, 19, 924, DateTimeKind.Utc).AddTicks(1426));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 15, 1, 19, 924, DateTimeKind.Utc).AddTicks(1433));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFdWypfw2K6iH9X+qSojLZRW3f8PVr/23gephiFzNaIXjCNyJ/WWMDJTSQIMGInwGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEH55RbdDJ2lLzzCgAzvFIfSq2SEIX6a62E9KQcn0i+8760lLM8j5f9VccKwHGbb6Vg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFdWypfw2K6iH9X+qSojLZRW3f8PVr/23gephiFzNaIXjCNyJ/WWMDJTSQIMGInwGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFdWypfw2K6iH9X+qSojLZRW3f8PVr/23gephiFzNaIXjCNyJ/WWMDJTSQIMGInwGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEH55RbdDJ2lLzzCgAzvFIfSq2SEIX6a62E9KQcn0i+8760lLM8j5f9VccKwHGbb6Vg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEH55RbdDJ2lLzzCgAzvFIfSq2SEIX6a62E9KQcn0i+8760lLM8j5f9VccKwHGbb6Vg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEH55RbdDJ2lLzzCgAzvFIfSq2SEIX6a62E9KQcn0i+8760lLM8j5f9VccKwHGbb6Vg==");
        }
    }
}
