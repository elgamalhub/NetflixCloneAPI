using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addPhoneNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "phoneNumber",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4172), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4475) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4867), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4867) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4841), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4842) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4845), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4845) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4849), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4849) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4851), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4851) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4854), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4854) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4856), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4856) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4859), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4859) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4861), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4862) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4864), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4864) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4773), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4774) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4869), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4870) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4777), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4777) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4872), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4872) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4779), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4780) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4875), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4875) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4782), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4782) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4812), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4812) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4815), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4815) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4818), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4818) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4820), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4821) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4826), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4826) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4828), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4829) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4831), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4831) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4834), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4834) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4836), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4837) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4839), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(4839) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(7509), new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(7810) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(8113), new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(8114) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(8115), new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(8116) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(8117), new DateTime(2025, 11, 23, 9, 36, 58, 589, DateTimeKind.Utc).AddTicks(8117) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(9619), new DateTime(2025, 11, 23, 9, 36, 58, 591, DateTimeKind.Utc).AddTicks(9913) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(208), new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(209) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(210), new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(210) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(211), new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(211) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(212), new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(212) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(216), new DateTime(2025, 11, 23, 9, 36, 58, 592, DateTimeKind.Utc).AddTicks(216) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2014));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2865));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2867));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2869));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2881));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2883));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2875));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2876));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2877));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 9, 36, 58, 593, DateTimeKind.Utc).AddTicks(2879));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEM+YRKLuKZFtHa9JMJ2oDBfJVKLyZwD9NaIEQf1yDt1Z9EgHo52eO1kenGoloJBIlg==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEJGUlmPHi0PNxRGkKdaX3bYvCpqcpMblEaih8skFhNzfpegDX984VHle0nxITHMllA==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEM+YRKLuKZFtHa9JMJ2oDBfJVKLyZwD9NaIEQf1yDt1Z9EgHo52eO1kenGoloJBIlg==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEM+YRKLuKZFtHa9JMJ2oDBfJVKLyZwD9NaIEQf1yDt1Z9EgHo52eO1kenGoloJBIlg==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEJGUlmPHi0PNxRGkKdaX3bYvCpqcpMblEaih8skFhNzfpegDX984VHle0nxITHMllA==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEJGUlmPHi0PNxRGkKdaX3bYvCpqcpMblEaih8skFhNzfpegDX984VHle0nxITHMllA==", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                columns: new[] { "PasswordHash", "phoneNumber" },
                values: new object[] { "AQAAAAIAAYagAAAAEJGUlmPHi0PNxRGkKdaX3bYvCpqcpMblEaih8skFhNzfpegDX984VHle0nxITHMllA==", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "phoneNumber",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(480), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(788) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1242), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1242) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1210), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1210) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1213), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1214) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1220), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1221) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1223), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1224) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1226), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1227) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1230), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1230) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1232), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1233) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1235), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1235) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1238), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1239) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1100), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1101) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1244), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1245) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1104), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1104) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1247), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1247) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1107), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1107) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1251), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1251) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1110), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1111) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1122), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1123) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1131), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1131) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1134), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1134) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1136), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1137) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1150), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1151) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1193), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1193) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1197), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1197) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1201), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1201) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1204), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1205) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1207), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(1208) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(2750), new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3049) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3352), new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3353) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3355), new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3355) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3356), new DateTime(2025, 11, 21, 3, 21, 19, 362, DateTimeKind.Utc).AddTicks(3357) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(6781), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7073) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7365), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7366) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7367), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7368) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7370), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7370) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7371), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7371) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7395), new DateTime(2025, 11, 21, 3, 21, 19, 364, DateTimeKind.Utc).AddTicks(7396) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(972));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1806));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1809));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1812));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1832));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1814));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1834));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1824));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1826));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1828));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 3, 21, 19, 366, DateTimeKind.Utc).AddTicks(1829));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGKBIGg57iAqKZnDcj5+192Zl1/3OLQanNWaf43LIG2j6nnKV4aibRfhriM/j7a9qQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF5GpM/A9loZ072nLUi7Gcf8wQ7etx/kqqQAJKtZPM0mA+JjnMeV6J+CMfOP6PIrGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGKBIGg57iAqKZnDcj5+192Zl1/3OLQanNWaf43LIG2j6nnKV4aibRfhriM/j7a9qQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGKBIGg57iAqKZnDcj5+192Zl1/3OLQanNWaf43LIG2j6nnKV4aibRfhriM/j7a9qQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF5GpM/A9loZ072nLUi7Gcf8wQ7etx/kqqQAJKtZPM0mA+JjnMeV6J+CMfOP6PIrGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF5GpM/A9loZ072nLUi7Gcf8wQ7etx/kqqQAJKtZPM0mA+JjnMeV6J+CMfOP6PIrGg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF5GpM/A9loZ072nLUi7Gcf8wQ7etx/kqqQAJKtZPM0mA+JjnMeV6J+CMfOP6PIrGg==");
        }
    }
}
