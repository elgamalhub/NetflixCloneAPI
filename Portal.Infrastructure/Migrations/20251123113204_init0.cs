using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"));

            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"));

            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(3510), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(3843) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4286), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4287) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4260), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4260) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4263), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4263) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4268), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4268) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4270), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4270) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4273), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4273) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4275), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4275) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4278), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4278) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4281), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4281) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4283), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4284) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4184), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4185) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4289), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4188), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4188) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4291), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4292) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4190), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4191) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4294), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4193), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4193) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4200), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4202), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4205), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4205) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4207), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4208) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4212), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4212) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4215), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4215) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4217), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4218) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4251), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4252) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4254), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4255) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4257), new DateTime(2025, 11, 23, 11, 32, 1, 151, DateTimeKind.Utc).AddTicks(4257) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(2410), new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(3067), new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(3069) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(3071), new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(3071) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(3072), new DateTime(2025, 11, 23, 11, 32, 1, 149, DateTimeKind.Utc).AddTicks(3073) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(196), new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(521) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(844), new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(846) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(847), new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(848) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(849), new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(849) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(850), new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(850) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(855), new DateTime(2025, 11, 23, 11, 32, 1, 152, DateTimeKind.Utc).AddTicks(855) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "Email", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(6811), null, "Adult Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/adult-2.png", new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9132), "Adult Profile 2" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9508), "Kid Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/adult-1.png", new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9513), "Adult Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/kid-1.png", new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9523), "Kid Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedAt", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9524), "Adult Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/adult-2.png", new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9525), "Adult Profile 2" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "CreatedAt", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9526), "Kid Profile" });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[] { new Guid("a3333333-3333-3333-3333-333333333334"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 11, 32, 1, 153, DateTimeKind.Utc).AddTicks(9515), null, null, null, true, null, "Adult Profile 2", null, new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE2qD6S9eHyeoPTxOr331I/UDOWWC+HVa4EUNNiSN0UOb4dOd1LeVcWC2bz6YLxMRQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGk8DP0b3peKdUXDyDXpMy6XLN1bhOBcw7hxZwvt99HCFNumgBkQ3eChlGzVJtZ9Qw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE2qD6S9eHyeoPTxOr331I/UDOWWC+HVa4EUNNiSN0UOb4dOd1LeVcWC2bz6YLxMRQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE2qD6S9eHyeoPTxOr331I/UDOWWC+HVa4EUNNiSN0UOb4dOd1LeVcWC2bz6YLxMRQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGk8DP0b3peKdUXDyDXpMy6XLN1bhOBcw7hxZwvt99HCFNumgBkQ3eChlGzVJtZ9Qw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGk8DP0b3peKdUXDyDXpMy6XLN1bhOBcw7hxZwvt99HCFNumgBkQ3eChlGzVJtZ9Qw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGk8DP0b3peKdUXDyDXpMy6XLN1bhOBcw7hxZwvt99HCFNumgBkQ3eChlGzVJtZ9Qw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(379), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(669) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1061), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1061) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1035), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1035) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1037), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1038) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1041), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1042) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1044), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1044) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1047), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1047) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1049), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1049) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1052), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1052) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1054), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1055) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1058), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1058) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(953), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(954) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1063), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1064) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(957), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(957) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1066), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1066) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(959), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(960) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1069), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1069) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(962), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(963) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(974), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(974) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(976), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(977) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(979), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(979) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(982), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(982) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(986), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(986) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(989), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(989) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(993), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(993) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1025), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1025) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1028), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1028) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1031), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(1032) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(3637), new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(3921) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(4195), new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(4198), new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(4198) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(4200), new DateTime(2025, 11, 23, 10, 48, 30, 503, DateTimeKind.Utc).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(5824), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6096) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6369), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6370) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6372), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6372) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6373), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6373) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6374), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6375) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6379), new DateTime(2025, 11, 23, 10, 48, 30, 505, DateTimeKind.Utc).AddTicks(6380) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "Email", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(8409), "ahmedrooshdi@gmail.com", "Main Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/adult-1.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9667), "Secondary Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9670), "Kids" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/adult-2.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9673), "Ahmed's Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/kid-2.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9679), "Kids Corner" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedAt", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9681), "Main Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AvatarUrl", "CreatedAt", "Name" },
                values: new object[] { "/avatars/adult-1.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9683), "Secondary Profile" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "CreatedAt", "Name" },
                values: new object[] { new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9684), "Kids" });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[,]
                {
                    { new Guid("a2222222-2222-2222-2222-222222222223"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9671), null, "ahmedrooshdi@gmail.com", null, true, true, null, "Kids2", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2222222-2222-2222-2222-222222222227"), null, "/avatars/kid-1.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9688), null, null, null, true, true, null, "Kids2", null, new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
                });

            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "AudioLanguage", "AvatarUrl", "CreatedAt", "DisplayLanguage", "Email", "GameHandler", "IsActive", "IsLocked", "IsPrimary", "ModifiedAt", "Name", "PinCode", "ProfileTypeId", "UserId" },
                values: new object[] { new Guid("a3333333-3333-3333-3333-333333333339"), null, "/avatars/adult-2.png", new DateTime(2025, 11, 23, 10, 48, 30, 506, DateTimeKind.Utc).AddTicks(9689), null, null, null, true, true, true, null, "Ahmed's Profile", "123456", new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMNHf8u8DDQf+TtWeUsFHr6NSlMi7veI6Pwl/TU9fu8If2aEewcvrYWEfmGsUB1VSA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJlUTGj3oH01XrKx5+jVlPfAR2oPKcsYD92HM71Oq0xij8KN1lJrtKnUSxXIPWLSAQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMNHf8u8DDQf+TtWeUsFHr6NSlMi7veI6Pwl/TU9fu8If2aEewcvrYWEfmGsUB1VSA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMNHf8u8DDQf+TtWeUsFHr6NSlMi7veI6Pwl/TU9fu8If2aEewcvrYWEfmGsUB1VSA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJlUTGj3oH01XrKx5+jVlPfAR2oPKcsYD92HM71Oq0xij8KN1lJrtKnUSxXIPWLSAQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJlUTGj3oH01XrKx5+jVlPfAR2oPKcsYD92HM71Oq0xij8KN1lJrtKnUSxXIPWLSAQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJlUTGj3oH01XrKx5+jVlPfAR2oPKcsYD92HM71Oq0xij8KN1lJrtKnUSxXIPWLSAQ==");
        }
    }
}
