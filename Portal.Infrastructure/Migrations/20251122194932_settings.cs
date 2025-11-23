using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class settings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DataUsageLookup",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataUsageLookup", x => x.Id);
                });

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

            migrationBuilder.InsertData(
                table: "DataUsageLookup",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "Auto" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Low" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "Medium" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "High" }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataUsageLookup");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(7693), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8154) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8738), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8739) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8700), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8700) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8704), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8704) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8709), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8710) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8713), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8714) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8718), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8718) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8722), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8722) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8726), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8726) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8730), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8731) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8734), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8735) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8585), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8586) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8742), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8743) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8590), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8599) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8746), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8747) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8602), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8603) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8750), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8751) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8607), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8607) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8614), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8615) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8654), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8654) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8659), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8659) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8663), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8664) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8675), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8675) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8679), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8680) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8683), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8684) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8688), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8688) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8692), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8692) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8696), new DateTime(2025, 11, 22, 15, 54, 30, 832, DateTimeKind.Utc).AddTicks(8696) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(2735), new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3234) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3716), new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3718) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3720), new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3721) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3723), new DateTime(2025, 11, 22, 15, 54, 30, 830, DateTimeKind.Utc).AddTicks(3724) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(6147), new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(6632) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7101), new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7102) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7104), new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7105) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7106), new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7107) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7108), new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7109) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7112), new DateTime(2025, 11, 22, 15, 54, 30, 833, DateTimeKind.Utc).AddTicks(7113) });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(6705));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8264));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8269));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222223"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8271));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222227"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8288));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8274));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333339"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8290));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8278));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8280));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8282));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 15, 54, 30, 835, DateTimeKind.Utc).AddTicks(8285));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHvonGOKjvuQxP5VtI/bXew4KcgMrCtMEF+NP5ug/lQd/d0cktFqn815//uUlBnpMg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFjvWv6DWdByV3ZdvIlQClJV2eHdqDvNfF3J4hSU7E+pQ/Yg7HMqW+7XnsyRy0Ym5Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHvonGOKjvuQxP5VtI/bXew4KcgMrCtMEF+NP5ug/lQd/d0cktFqn815//uUlBnpMg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHvonGOKjvuQxP5VtI/bXew4KcgMrCtMEF+NP5ug/lQd/d0cktFqn815//uUlBnpMg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFjvWv6DWdByV3ZdvIlQClJV2eHdqDvNfF3J4hSU7E+pQ/Yg7HMqW+7XnsyRy0Ym5Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFjvWv6DWdByV3ZdvIlQClJV2eHdqDvNfF3J4hSU7E+pQ/Yg7HMqW+7XnsyRy0Ym5Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFjvWv6DWdByV3ZdvIlQClJV2eHdqDvNfF3J4hSU7E+pQ/Yg7HMqW+7XnsyRy0Ym5Q==");
        }
    }
}
