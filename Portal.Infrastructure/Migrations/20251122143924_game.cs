using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class game : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsLocked",
                table: "Profiles",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Profiles",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AudioLanguage",
                table: "Profiles",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayLanguage",
                table: "Profiles",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GameHandler",
                table: "Profiles",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);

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
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(8020), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9110), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9112), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9114), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9132), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9116), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9133), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9123), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9125), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9126), null, null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage", "GameHandler" },
                values: new object[] { null, new DateTime(2025, 11, 22, 14, 39, 21, 119, DateTimeKind.Utc).AddTicks(9128), null, null });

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

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles",
                column: "GameHandler",
                unique: true,
                filter: "[GameHandler] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_GameHandler",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "AudioLanguage",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "DisplayLanguage",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "GameHandler",
                table: "Profiles");

            migrationBuilder.AlterColumn<bool>(
                name: "IsLocked",
                table: "Profiles",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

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
