using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPrimaryToProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                table: "Profiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(5671), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6027) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6493), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6494) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6464), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6464) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6468), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6468) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6472), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6473) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6476), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6478), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6479) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6481), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6482) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6484), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6484) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6487), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6488) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6490), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6491) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6385), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6387) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6496), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6497) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6390), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6390) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6499), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6500) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6393), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6393) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6502), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6502) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6396), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6396) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6404), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6405) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6435), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6435) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6438), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6438) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6441), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6441) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6446), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6446) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6449), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6450) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6452), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6453) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6456), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6456) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6458), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6459) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6461), new DateTime(2025, 11, 22, 15, 43, 55, 867, DateTimeKind.Utc).AddTicks(6462) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(8603), new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(8962) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(9319), new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(9320) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(9322), new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(9322) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(9324), new DateTime(2025, 11, 22, 15, 43, 55, 865, DateTimeKind.Utc).AddTicks(9324) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(1623), new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(1966) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2311), new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2312) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2313), new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2314) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2314), new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2315) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2316), new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2316) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2321), new DateTime(2025, 11, 22, 15, 43, 55, 868, DateTimeKind.Utc).AddTicks(2321) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(6047));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7110));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7113));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7115));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7135));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7117));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7136));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7125));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7127));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7129));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 43, 55, 869, DateTimeKind.Utc).AddTicks(7131));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKmHkwHR2A8N9ojZzSVRiOhM0rwJZH304Cz3J8MHKdGKToI4gOyLNP9L3GAnxaOfMg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJUqGLhXavBdkI1Wsw85qCmbqda6F96czR+vm6tMqSeb7BW/tOsdn5UN0vu/UN+OZw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKmHkwHR2A8N9ojZzSVRiOhM0rwJZH304Cz3J8MHKdGKToI4gOyLNP9L3GAnxaOfMg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKmHkwHR2A8N9ojZzSVRiOhM0rwJZH304Cz3J8MHKdGKToI4gOyLNP9L3GAnxaOfMg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJUqGLhXavBdkI1Wsw85qCmbqda6F96czR+vm6tMqSeb7BW/tOsdn5UN0vu/UN+OZw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJUqGLhXavBdkI1Wsw85qCmbqda6F96czR+vm6tMqSeb7BW/tOsdn5UN0vu/UN+OZw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJUqGLhXavBdkI1Wsw85qCmbqda6F96czR+vm6tMqSeb7BW/tOsdn5UN0vu/UN+OZw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPrimary",
                table: "Profiles");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(8757), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9115) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9608), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9609) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9577), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9578) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9580), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9581) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9586), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9586) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9589), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9589) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9593), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9593) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9596), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9596) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9599), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9599) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9602), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9602) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9605), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9605) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9508), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9509) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9611), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9611) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9513), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9513) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9614), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9614) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9516), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9517) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9617), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9617) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9520), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9520) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9530), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9530) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9533), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9533) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9536), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9537) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9539), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9540) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9544), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9544) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9547), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9547) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9550), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9550) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9553), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9554) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9557), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9557) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9574), new DateTime(2025, 11, 22, 14, 39, 21, 117, DateTimeKind.Utc).AddTicks(9574) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(1297), new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(1671) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(2042), new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(2042) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(2044), new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(2045) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(2046), new DateTime(2025, 11, 22, 14, 39, 21, 116, DateTimeKind.Utc).AddTicks(2047) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(4669), new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5001) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5337), new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5338) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5339), new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5340) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5341), new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5341) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5342), new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5343) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5348), new DateTime(2025, 11, 22, 14, 39, 21, 118, DateTimeKind.Utc).AddTicks(5348) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(8020));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9110));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9112));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9114));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9132));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9116));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9133));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9123));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9125));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9126));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9128));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPr0wO74kI8UURrCj0bZtFq/bv4foNbuv7ckuuapLom7eNajwj4bFnZ/wHbgetf+Uw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBhdtWQV0cMvSvbTI2pjl3Rp1Q5IJIxbx9brnVMf0F0TNHR7uBpZn9DTe2OvKjaYWw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPr0wO74kI8UURrCj0bZtFq/bv4foNbuv7ckuuapLom7eNajwj4bFnZ/wHbgetf+Uw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPr0wO74kI8UURrCj0bZtFq/bv4foNbuv7ckuuapLom7eNajwj4bFnZ/wHbgetf+Uw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBhdtWQV0cMvSvbTI2pjl3Rp1Q5IJIxbx9brnVMf0F0TNHR7uBpZn9DTe2OvKjaYWw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBhdtWQV0cMvSvbTI2pjl3Rp1Q5IJIxbx9brnVMf0F0TNHR7uBpZn9DTe2OvKjaYWw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBhdtWQV0cMvSvbTI2pjl3Rp1Q5IJIxbx9brnVMf0F0TNHR7uBpZn9DTe2OvKjaYWw==");
        }
    }
}
