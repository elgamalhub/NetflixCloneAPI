using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupAndMobileDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("023f3491-5656-4992-a540-0d9e9d5afd2a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("0fd29c5c-93ca-44d5-ad76-6d8ed49b389d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("39e887e3-1eb7-41b7-817d-488a787071c7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6157524e-e14e-42c4-85ac-f7389efb2d92"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("753f724c-9b46-4dae-a295-03d6a515c63a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7c95268d-c9df-4fb9-94f3-02465ce14a0c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("80c4abb7-214f-4e10-8409-7f3b9795e948"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9cf3e6f2-1240-4910-b88d-16c5935369b6"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a15a29fe-fe36-4793-b4bb-3d69649ed27a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b27e25fe-fbef-4972-a6f4-8fc6b599015e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c0977187-1e41-4c46-9d33-d0c08bfa3d45"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c9d92b09-7315-47f2-9142-f4d0972ed2e7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("cfb1b1dd-6de3-44c9-806c-26b272d649c3"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ee15cf01-be55-4e6c-bb1d-a942ded55c32"));

            migrationBuilder.CreateTable(
                name: "Lookups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lookups", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(6693), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7022) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7691), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7691) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7640), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7640) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7643), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7643) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7648), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7648) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7651), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7652) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7655), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7655) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7657), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7658) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7660), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7661) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7663), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7664) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7666), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7667) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7520), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7521) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7694), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7694) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7525), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7525) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7697), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7697) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7528), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7528) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7700), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7700) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7532), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7532) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7540), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7543), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7543) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7546), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7546) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7549), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7549) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7620), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7621) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7624), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7624) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7627), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7627) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7630), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7631) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7634), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7634) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7637), new DateTime(2025, 11, 24, 20, 45, 24, 646, DateTimeKind.Utc).AddTicks(7637) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(7679), new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8066) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8739), new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8740) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8742), new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8742) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8744), new DateTime(2025, 11, 24, 20, 45, 24, 644, DateTimeKind.Utc).AddTicks(8744) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(3630), new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(3958) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4291), new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4292) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4293), new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4293) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4294), new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4295) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4295), new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4296) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4301), new DateTime(2025, 11, 24, 20, 45, 24, 647, DateTimeKind.Utc).AddTicks(4301) });

            migrationBuilder.InsertData(
                table: "Lookups",
                columns: new[] { "Id", "NameAr", "NameEn", "Type" },
                values: new object[,]
                {
                    { new Guid("a0000000-1111-0000-0000-000000000001"), "العربية", "Arabic", "Lang" },
                    { new Guid("a0000000-1111-0000-0000-000000000002"), "الإنجليزية", "English", "Lang" },
                    { new Guid("b0000000-2222-0000-0000-000000000001"), "Paybal", "Paybal", "PaymentWay" },
                    { new Guid("b0000000-2222-0000-0000-000000000002"), "Paymob", "Paymob", "PaymentWay" },
                    { new Guid("c0000000-0000-0000-0000-000000000001"), "دولار", "US Dollar", "Currency" },
                    { new Guid("c0000000-0000-0000-0000-000000000002"), "جنيه", "Egyptian Pound", "Currency" }
                });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("26365250-28c8-448c-a889-fe5a1652b6d8"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("369be699-8411-4426-a096-ff98da619ab4"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("40587057-3c8a-4cdf-a104-378a34c392d0"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("6cf2846e-454d-4a03-baf3-f6d43c59f29c"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("7599c489-c041-4f83-ab1a-b6fdd90c71b9"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("8739d1f3-2fef-4967-ac8f-1a88e4f4999a"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("89d1e6a4-26b6-467b-bcac-c658b1163fe7"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("9c9d4cb7-e12f-4666-b51a-526b89a9819d"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2e1a911-84be-4f4b-a628-0a395863e5fd"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("c61de774-569f-42d4-8fb6-eee28062ceb8"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("dccd212a-d2c6-4617-9ef3-5295c1f2b43c"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("dfb17ca1-e830-4165-bc39-834319202cc8"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("ed7a9006-af9d-47ce-baa6-7a15a9057a77"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("fc5cec1f-a0fb-4af1-8529-36c5740d03dd"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 648, DateTimeKind.Utc).AddTicks(9456));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1518));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1888));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1892));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1894));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1902));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1904));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1905));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 20, 45, 24, 649, DateTimeKind.Utc).AddTicks(1906));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 20, 45, 24, 434, DateTimeKind.Utc).AddTicks(5852));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 20, 45, 24, 434, DateTimeKind.Utc).AddTicks(6431));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 20, 45, 24, 434, DateTimeKind.Utc).AddTicks(6438));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKVG+HLBSHCiZpxaB3UBMXHP2b8MZB5sdGInePiT05CegvlmBhWkxNFDSy3LNUJcxQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFyn+RMx+h9edpgg5j+m5ZFw6chhDpyUORnpNn4yWmlssPQ/5axxhz5JG++8uRo44w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKVG+HLBSHCiZpxaB3UBMXHP2b8MZB5sdGInePiT05CegvlmBhWkxNFDSy3LNUJcxQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKVG+HLBSHCiZpxaB3UBMXHP2b8MZB5sdGInePiT05CegvlmBhWkxNFDSy3LNUJcxQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFyn+RMx+h9edpgg5j+m5ZFw6chhDpyUORnpNn4yWmlssPQ/5axxhz5JG++8uRo44w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFyn+RMx+h9edpgg5j+m5ZFw6chhDpyUORnpNn4yWmlssPQ/5axxhz5JG++8uRo44w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFyn+RMx+h9edpgg5j+m5ZFw6chhDpyUORnpNn4yWmlssPQ/5axxhz5JG++8uRo44w==");

            migrationBuilder.CreateIndex(
                name: "IX_Lookups_Type",
                table: "Lookups",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lookups");

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("26365250-28c8-448c-a889-fe5a1652b6d8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("369be699-8411-4426-a096-ff98da619ab4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("40587057-3c8a-4cdf-a104-378a34c392d0"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6cf2846e-454d-4a03-baf3-f6d43c59f29c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7599c489-c041-4f83-ab1a-b6fdd90c71b9"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8739d1f3-2fef-4967-ac8f-1a88e4f4999a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("89d1e6a4-26b6-467b-bcac-c658b1163fe7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9c9d4cb7-e12f-4666-b51a-526b89a9819d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a2e1a911-84be-4f4b-a628-0a395863e5fd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c61de774-569f-42d4-8fb6-eee28062ceb8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("dccd212a-d2c6-4617-9ef3-5295c1f2b43c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("dfb17ca1-e830-4165-bc39-834319202cc8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ed7a9006-af9d-47ce-baa6-7a15a9057a77"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("fc5cec1f-a0fb-4af1-8529-36c5740d03dd"));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(509), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(849) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1301), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1301) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1274), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1275) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1277), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1277) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1281), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1282) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1284), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1284) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1287), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1287) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1290), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1290) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1292), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1293) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1295), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1295) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1298), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1298) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1190), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1191) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1304), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1304) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1194), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1194) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1307), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1307) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1197), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1198) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1310), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1310) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1200), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1201) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1208), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1208) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1211), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1212) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1214), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1214) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1217), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1217) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1256), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1256) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1259), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1259) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1262), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1262) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1265), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1265) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1268), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1268) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1271), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(1271) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(3768), new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4102) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4435), new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4436) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4438), new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4438) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4440), new DateTime(2025, 11, 24, 19, 15, 21, 856, DateTimeKind.Utc).AddTicks(4440) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(6515), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(6837) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7166), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7167) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7168), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7169) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7170), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7170) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7171), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7171) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7176), new DateTime(2025, 11, 24, 19, 15, 21, 858, DateTimeKind.Utc).AddTicks(7177) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("023f3491-5656-4992-a540-0d9e9d5afd2a"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("0fd29c5c-93ca-44d5-ad76-6d8ed49b389d"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("39e887e3-1eb7-41b7-817d-488a787071c7"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("6157524e-e14e-42c4-85ac-f7389efb2d92"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("753f724c-9b46-4dae-a295-03d6a515c63a"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("7c95268d-c9df-4fb9-94f3-02465ce14a0c"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("80c4abb7-214f-4e10-8409-7f3b9795e948"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("9cf3e6f2-1240-4910-b88d-16c5935369b6"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("a15a29fe-fe36-4793-b4bb-3d69649ed27a"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b27e25fe-fbef-4972-a6f4-8fc6b599015e"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("c0977187-1e41-4c46-9d33-d0c08bfa3d45"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("c9d92b09-7315-47f2-9142-f4d0972ed2e7"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("cfb1b1dd-6de3-44c9-806c-26b272d649c3"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("ee15cf01-be55-4e6c-bb1d-a942ded55c32"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(1445));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3691));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3695));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3697));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3705));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3706));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3707));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 19, 15, 21, 860, DateTimeKind.Utc).AddTicks(3725));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 19, 15, 21, 673, DateTimeKind.Utc).AddTicks(659));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 19, 15, 21, 673, DateTimeKind.Utc).AddTicks(1204));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 19, 15, 21, 673, DateTimeKind.Utc).AddTicks(1210));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENeM3FPJo/hbsDgPxMMueu/4N915VKCwNSyBZLXJ4wvbWljRGpaj0ou1hWuyN13xLA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDxwasZi7ps5/rLhfvdxu9JBBgEsGHwsALeMXId18LH8y5p95WBkCqJNwYejU9VcfQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENeM3FPJo/hbsDgPxMMueu/4N915VKCwNSyBZLXJ4wvbWljRGpaj0ou1hWuyN13xLA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENeM3FPJo/hbsDgPxMMueu/4N915VKCwNSyBZLXJ4wvbWljRGpaj0ou1hWuyN13xLA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDxwasZi7ps5/rLhfvdxu9JBBgEsGHwsALeMXId18LH8y5p95WBkCqJNwYejU9VcfQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDxwasZi7ps5/rLhfvdxu9JBBgEsGHwsALeMXId18LH8y5p95WBkCqJNwYejU9VcfQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDxwasZi7ps5/rLhfvdxu9JBBgEsGHwsALeMXId18LH8y5p95WBkCqJNwYejU9VcfQ==");
        }
    }
}
