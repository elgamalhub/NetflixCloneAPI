using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class inters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PaymentTypeId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(3844), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5022), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5022) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4991), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4991) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4994), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4995) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4999), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4999) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5002), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5003) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5006), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5006) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5009), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5010) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5012), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5013) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5016), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5016) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5019), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5019) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4844), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4845) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5025), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5026) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4849), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4849) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5028), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5029) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4853), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4855) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5032), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(5032) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4902), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4902) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4955), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4956) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4959), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4959) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4962), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4962) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4966), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4966) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4970), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4971) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4974), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4974) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4977), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4977) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4981), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4981) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4984), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4988), new DateTime(2025, 11, 24, 12, 58, 54, 508, DateTimeKind.Utc).AddTicks(4988) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(1700), new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2098) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2505), new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2506) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2508), new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2511), new DateTime(2025, 11, 24, 12, 58, 54, 506, DateTimeKind.Utc).AddTicks(2511) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(873), new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1258) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1643), new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1644) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1645), new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1646) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1647), new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1647) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1649), new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1649) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1655), new DateTime(2025, 11, 24, 12, 58, 54, 509, DateTimeKind.Utc).AddTicks(1655) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 510, DateTimeKind.Utc).AddTicks(7683));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 510, DateTimeKind.Utc).AddTicks(9906));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(322));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(326));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(328));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(338));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(339));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(340));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 12, 58, 54, 511, DateTimeKind.Utc).AddTicks(341));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 12, 58, 54, 260, DateTimeKind.Utc).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 12, 58, 54, 260, DateTimeKind.Utc).AddTicks(5798));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 12, 58, 54, 260, DateTimeKind.Utc).AddTicks(5807));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEKzWbdpfZZlexsruxGOHnxX4ehwBcgGZrHOt642xUJeh5N1RcrSCZL8O7fXl9nMzNA==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEG20Z/ea0pCHNZ4YF6U01Q1OT+6nynyJDR1tW4YNq/6qfGwm3xxEJSoedCLCUSUKmg==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEKzWbdpfZZlexsruxGOHnxX4ehwBcgGZrHOt642xUJeh5N1RcrSCZL8O7fXl9nMzNA==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEKzWbdpfZZlexsruxGOHnxX4ehwBcgGZrHOt642xUJeh5N1RcrSCZL8O7fXl9nMzNA==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEG20Z/ea0pCHNZ4YF6U01Q1OT+6nynyJDR1tW4YNq/6qfGwm3xxEJSoedCLCUSUKmg==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEG20Z/ea0pCHNZ4YF6U01Q1OT+6nynyJDR1tW4YNq/6qfGwm3xxEJSoedCLCUSUKmg==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                columns: new[] { "PasswordHash", "PaymentTypeId" },
                values: new object[] { "AQAAAAIAAYagAAAAEG20Z/ea0pCHNZ4YF6U01Q1OT+6nynyJDR1tW4YNq/6qfGwm3xxEJSoedCLCUSUKmg==", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentTypeId",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3153), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3474) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3904), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3904) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3874), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3874) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3877), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3882), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3882) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3885), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3885) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3888), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3888) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3891), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3892) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3895), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3895) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3898), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3898) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3901), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3901) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3787), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3788) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3907), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3907) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3791), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3791) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3910), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3910) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3794), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3795) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3913), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3913) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3798), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3798) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3805), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3806) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3809), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3809) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3812), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3812) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3815), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3815) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3819), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3819) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3822), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3822) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3825), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3825) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3828), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3828) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3868), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3868) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3871), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(3871) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(4691), new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5011) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5331), new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5331) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5334), new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5334) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5335), new DateTime(2025, 11, 23, 23, 39, 14, 31, DateTimeKind.Utc).AddTicks(5336) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(9430), new DateTime(2025, 11, 23, 23, 39, 14, 33, DateTimeKind.Utc).AddTicks(9762) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(107), new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(108) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(109), new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(110) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(111), new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(111) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(112), new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(113) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(118), new DateTime(2025, 11, 23, 23, 39, 14, 34, DateTimeKind.Utc).AddTicks(118) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(5393));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7442));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7806));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7810));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7812));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7820));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7822));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7823));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 39, 14, 35, DateTimeKind.Utc).AddTicks(7824));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 23, 23, 39, 13, 835, DateTimeKind.Utc).AddTicks(667));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 23, 23, 39, 13, 835, DateTimeKind.Utc).AddTicks(1312));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 3, 23, 39, 13, 835, DateTimeKind.Utc).AddTicks(1320));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKGFCAPOJBf0fNFa1XCgKVYD0Kwzs2icRV8Na0+xd3QEGw5YyhAvB76L1J8AGfCIAA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELUvOM3y7YmhJ9mjJZWUfHgpYeKrGxboFstsGy5nTRuOv/eOcooX7sXCwEAlAxqsjw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKGFCAPOJBf0fNFa1XCgKVYD0Kwzs2icRV8Na0+xd3QEGw5YyhAvB76L1J8AGfCIAA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKGFCAPOJBf0fNFa1XCgKVYD0Kwzs2icRV8Na0+xd3QEGw5YyhAvB76L1J8AGfCIAA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELUvOM3y7YmhJ9mjJZWUfHgpYeKrGxboFstsGy5nTRuOv/eOcooX7sXCwEAlAxqsjw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELUvOM3y7YmhJ9mjJZWUfHgpYeKrGxboFstsGy5nTRuOv/eOcooX7sXCwEAlAxqsjw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELUvOM3y7YmhJ9mjJZWUfHgpYeKrGxboFstsGy5nTRuOv/eOcooX7sXCwEAlAxqsjw==");
        }
    }
}
