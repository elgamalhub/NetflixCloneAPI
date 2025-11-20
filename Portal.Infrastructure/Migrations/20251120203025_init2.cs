using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(1054), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(2051) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3610), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3610) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3397), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3398) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3402), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3403) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3409), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3410) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3414), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3415) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3419), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3424), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3424) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3428), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3433), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3433) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3437), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3438) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3263), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3266) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3614), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3614) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3273), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3273) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3617), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3618) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3278), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3278) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3622), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3622) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3283), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3283) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3297), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3297) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3304), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3305) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3309), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3310) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3314), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3320), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3321) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3325), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3325) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3330), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3330) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3334), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3334) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3387), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3388) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3393), new DateTime(2025, 11, 20, 20, 30, 21, 148, DateTimeKind.Utc).AddTicks(3393) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(3297), new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(3653) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(3997), new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(3998) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(4000), new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(4000) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(4003), new DateTime(2025, 11, 20, 20, 30, 21, 144, DateTimeKind.Utc).AddTicks(4003) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(4901), new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(5447) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6052), new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6053) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6055), new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6056) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6057), new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6058) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6059), new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6059) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6070), new DateTime(2025, 11, 20, 20, 30, 21, 149, DateTimeKind.Utc).AddTicks(6070) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(3159), "ahmedrooshdi@gmail.com" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7871), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7884), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7888), "ahmedrooshdi@gmail.com" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7921), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7892), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(8004), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7909), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7912), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7914), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "CreatedAt", "Email" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 30, 21, 155, DateTimeKind.Utc).AddTicks(7916), null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELqS4PoXpE6V67vcPmRXefuIjD4paX20AtcP7WXujPHz75beVK9+kF++Rj8Hx2UHew==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK0U9i6jz3KStWJttFtZZoUJcAHBy8vQfotI+C1VM92W3IJVrEaPWxRj9j3fUfNXww==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELqS4PoXpE6V67vcPmRXefuIjD4paX20AtcP7WXujPHz75beVK9+kF++Rj8Hx2UHew==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELqS4PoXpE6V67vcPmRXefuIjD4paX20AtcP7WXujPHz75beVK9+kF++Rj8Hx2UHew==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK0U9i6jz3KStWJttFtZZoUJcAHBy8vQfotI+C1VM92W3IJVrEaPWxRj9j3fUfNXww==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK0U9i6jz3KStWJttFtZZoUJcAHBy8vQfotI+C1VM92W3IJVrEaPWxRj9j3fUfNXww==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK0U9i6jz3KStWJttFtZZoUJcAHBy8vQfotI+C1VM92W3IJVrEaPWxRj9j3fUfNXww==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Profiles");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5027), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5392) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5924), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5925) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5891), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5891) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5893), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5894) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5898), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5898) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5901), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5901) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5904), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5905) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5911), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5911) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5915), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5915) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5918), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5921), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5922) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5768), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5768) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5927), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5927) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5772), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5772) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5930), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5930) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5775), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5775) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5933), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5933) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5778), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5779) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5789), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5789) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5792), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5792) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5796), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5796) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5799), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5799) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5804), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5804) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5806), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5814) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5866), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5866) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5870), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5873), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5873) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5881), new DateTime(2025, 11, 20, 20, 13, 8, 119, DateTimeKind.Utc).AddTicks(5882) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(808), new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(2473) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(3645), new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(3647) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(3651), new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(3651) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(3654), new DateTime(2025, 11, 20, 20, 13, 8, 110, DateTimeKind.Utc).AddTicks(3654) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(2648), new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(2997) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3377), new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3378) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3379), new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3380) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3381), new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3381) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3382), new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3383) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3388), new DateTime(2025, 11, 20, 20, 13, 8, 120, DateTimeKind.Utc).AddTicks(3389) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(8774));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9363));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9365));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9368));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9387));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9370));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9389));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9378));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9381));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9382));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 20, 13, 8, 121, DateTimeKind.Utc).AddTicks(9384));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEG5jSQSAYk/yB49/cg73bQhkR08m4PZO1kYym6Hem9Kt/RpEPy+hm2iUr1PbI+bk9g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKOele4tzbbZOT17RPhbqjgvcqfo2VTKWydAus/VUWOxgpmmZeO2OWB3WMTd1Z1E8Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEG5jSQSAYk/yB49/cg73bQhkR08m4PZO1kYym6Hem9Kt/RpEPy+hm2iUr1PbI+bk9g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEG5jSQSAYk/yB49/cg73bQhkR08m4PZO1kYym6Hem9Kt/RpEPy+hm2iUr1PbI+bk9g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKOele4tzbbZOT17RPhbqjgvcqfo2VTKWydAus/VUWOxgpmmZeO2OWB3WMTd1Z1E8Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKOele4tzbbZOT17RPhbqjgvcqfo2VTKWydAus/VUWOxgpmmZeO2OWB3WMTd1Z1E8Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKOele4tzbbZOT17RPhbqjgvcqfo2VTKWydAus/VUWOxgpmmZeO2OWB3WMTd1Z1E8Q==");
        }
    }
}
