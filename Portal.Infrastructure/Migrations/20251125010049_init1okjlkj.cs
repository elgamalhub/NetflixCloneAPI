using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1okjlkj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("cf6dd09d-5d30-4eb6-a244-e6ee6043aadf"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("11168e00-bfe5-457a-a306-08322c1133c4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("1781d281-ab61-4583-b52a-ee322870b231"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("259639cd-3c8b-4c29-b0ba-6ec0a3881ec9"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4c7f0108-4ee2-46d3-ba00-e9faed7d2de7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("661232da-7377-4bbc-85e0-181eef9d8476"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("85f08bf4-9a7d-4707-812a-db5d5737852c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8fa2c063-fb06-47d1-b6a1-21938fcae67a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("998f1195-bf76-4bd2-87e2-9214b6140b47"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a1039ebf-a887-4890-8684-aca7a8efb39c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a2cec355-8c07-4171-a1bb-eda769b9a666"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a4e2f4e1-7db2-40a3-adbc-448e46d2db10"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a9266772-5525-4a1d-8ea9-ec767aeffbbe"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bfbc3572-3519-49e2-b182-9478f6e1289f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e2040922-0ce2-4b23-8182-b5c1797c73c6"));

            migrationBuilder.DropColumn(
                name: "AudioLanguageId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "DisplayLanguageId",
                table: "Profiles");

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

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("83b15a99-59ba-451a-8e6e-df00f623e7b8"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(4830), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5145) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5583), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5583) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5551), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5551) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5554), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5554) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5559), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5559) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5562), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5563) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5565), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5566) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5568), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5569) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5571), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5572) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5577), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5577) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5580), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5580) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5463), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5464) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5586), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5586) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5467), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5468) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5589), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5590) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5471), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5471) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5592), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5592) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5474), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5475) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5483), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5483) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5486), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5486) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5489), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5489) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5492), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5493) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5498), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5498) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5501), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5501) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5538), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5538) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5541), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5541) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5544), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5545) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5548), new DateTime(2025, 11, 25, 1, 0, 48, 335, DateTimeKind.Utc).AddTicks(5548) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6284), new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6632) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6949), new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6950) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6952), new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6953) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6955), new DateTime(2025, 11, 25, 1, 0, 48, 333, DateTimeKind.Utc).AddTicks(6956) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(1962), new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2311) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2646), new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2647) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2648), new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2649) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2650), new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2650) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2651), new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2652) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2657), new DateTime(2025, 11, 25, 1, 0, 48, 336, DateTimeKind.Utc).AddTicks(2658) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("176d405c-131d-48c5-95a9-ac529e19b04a"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("2ae87933-5851-4f80-a09a-baa0bb7c18c4"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("370a8adc-c9f8-4ea7-83d4-bc26cd997e89"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("42c6097d-d732-440b-8a2d-de49ad7ca05e"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("4727cec9-3a4d-462d-b9e0-b7c301e2091d"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("7751ed8b-e6de-4c95-85d9-3bd631aa2ab7"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("8a3bc23e-14ff-4bcb-9d4f-0988d9712409"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("90a58217-ad11-4973-8c20-4bb876e3aa3f"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("a2e396be-ce72-4796-a15c-51c381d4e27c"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("a7a16528-5f93-4a51-bd62-23dbb6ba9fcd"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("c21d2985-c0f6-40ca-a713-33cf41fcf249"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("d726e984-dd4b-4983-967e-10c25af3a8b1"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("d7531cbf-479a-4bb6-852d-91402b22f03d"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("f5d138e7-4786-4b0e-b392-abbb672e7764"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 337, DateTimeKind.Utc).AddTicks(8445), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(965), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1509), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1513), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1516), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1527), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1528), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1530), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 25, 1, 0, 48, 338, DateTimeKind.Utc).AddTicks(1531), null });

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 1, 0, 48, 92, DateTimeKind.Utc).AddTicks(2998));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 1, 0, 48, 92, DateTimeKind.Utc).AddTicks(3653));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 1, 0, 48, 92, DateTimeKind.Utc).AddTicks(3661));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAZoM0c8dNmeLUxmUckNr85xiyNxfS3OhEr3GcPN//k/vmiiR724liv97JBom8L50A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJKVKnNU636NI4krNZMv/Oxt+2nOH+V9i6jrmsGa6UtCvCKAc0jwBJfv1NS9RSTs3Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAZoM0c8dNmeLUxmUckNr85xiyNxfS3OhEr3GcPN//k/vmiiR724liv97JBom8L50A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAZoM0c8dNmeLUxmUckNr85xiyNxfS3OhEr3GcPN//k/vmiiR724liv97JBom8L50A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJKVKnNU636NI4krNZMv/Oxt+2nOH+V9i6jrmsGa6UtCvCKAc0jwBJfv1NS9RSTs3Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJKVKnNU636NI4krNZMv/Oxt+2nOH+V9i6jrmsGa6UtCvCKAc0jwBJfv1NS9RSTs3Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJKVKnNU636NI4krNZMv/Oxt+2nOH+V9i6jrmsGa6UtCvCKAc0jwBJfv1NS9RSTs3Q==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("83b15a99-59ba-451a-8e6e-df00f623e7b8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("176d405c-131d-48c5-95a9-ac529e19b04a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2ae87933-5851-4f80-a09a-baa0bb7c18c4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("370a8adc-c9f8-4ea7-83d4-bc26cd997e89"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("42c6097d-d732-440b-8a2d-de49ad7ca05e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4727cec9-3a4d-462d-b9e0-b7c301e2091d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7751ed8b-e6de-4c95-85d9-3bd631aa2ab7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8a3bc23e-14ff-4bcb-9d4f-0988d9712409"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("90a58217-ad11-4973-8c20-4bb876e3aa3f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a2e396be-ce72-4796-a15c-51c381d4e27c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a7a16528-5f93-4a51-bd62-23dbb6ba9fcd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c21d2985-c0f6-40ca-a713-33cf41fcf249"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d726e984-dd4b-4983-967e-10c25af3a8b1"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d7531cbf-479a-4bb6-852d-91402b22f03d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f5d138e7-4786-4b0e-b392-abbb672e7764"));

            migrationBuilder.DropColumn(
                name: "AudioLanguage",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "DisplayLanguage",
                table: "Profiles");

            migrationBuilder.AddColumn<Guid>(
                name: "AudioLanguageId",
                table: "Profiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DisplayLanguageId",
                table: "Profiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("cf6dd09d-5d30-4eb6-a244-e6ee6043aadf"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(3397), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4326), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4326) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4284), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4285) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4289), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4290) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4296), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4296) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4300), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4300) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4304), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4305) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4308), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4309) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4313), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4313) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4317), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4318) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4321), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4322) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4171), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4171) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4356), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4357) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4175), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4361), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4361) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4180), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4181) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4365), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4365) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4184), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4185) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4195), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4199), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4203), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4204) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4208), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4208) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4215), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4215) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4219), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4220) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4268), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4268) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4272), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4272) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4276), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4276) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4280), new DateTime(2025, 11, 25, 0, 54, 20, 877, DateTimeKind.Utc).AddTicks(4280) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(7327), new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(7975) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(8448), new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(8449) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(8451), new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(8452) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(8454), new DateTime(2025, 11, 25, 0, 54, 20, 874, DateTimeKind.Utc).AddTicks(8455) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(1695), new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2083) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2459), new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2460) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2462), new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2462) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2463), new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2464) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2465), new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2465) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2471), new DateTime(2025, 11, 25, 0, 54, 20, 878, DateTimeKind.Utc).AddTicks(2472) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("11168e00-bfe5-457a-a306-08322c1133c4"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("1781d281-ab61-4583-b52a-ee322870b231"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("259639cd-3c8b-4c29-b0ba-6ec0a3881ec9"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("4c7f0108-4ee2-46d3-ba00-e9faed7d2de7"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("661232da-7377-4bbc-85e0-181eef9d8476"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("85f08bf4-9a7d-4707-812a-db5d5737852c"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("8fa2c063-fb06-47d1-b6a1-21938fcae67a"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("998f1195-bf76-4bd2-87e2-9214b6140b47"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("a1039ebf-a887-4890-8684-aca7a8efb39c"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("a2cec355-8c07-4171-a1bb-eda769b9a666"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("a4e2f4e1-7db2-40a3-adbc-448e46d2db10"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a9266772-5525-4a1d-8ea9-ec767aeffbbe"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("bfbc3572-3519-49e2-b182-9478f6e1289f"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("e2040922-0ce2-4b23-8182-b5c1797c73c6"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000002"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(2963), new Guid("a0000000-1111-0000-0000-000000000002") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000001"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6391), new Guid("a0000000-1111-0000-0000-000000000001") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000002"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6885), new Guid("a0000000-1111-0000-0000-000000000002") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000002"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6891), new Guid("a0000000-1111-0000-0000-000000000002") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000001"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6894), new Guid("a0000000-1111-0000-0000-000000000001") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000002"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6906), new Guid("a0000000-1111-0000-0000-000000000002") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000002"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6908), new Guid("a0000000-1111-0000-0000-000000000002") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000001"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6910), new Guid("a0000000-1111-0000-0000-000000000001") });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "AudioLanguageId", "CreatedAt", "DisplayLanguageId" },
                values: new object[] { new Guid("a0000000-1111-0000-0000-000000000002"), new DateTime(2025, 11, 25, 0, 54, 20, 880, DateTimeKind.Utc).AddTicks(6912), new Guid("a0000000-1111-0000-0000-000000000002") });

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 0, 54, 20, 622, DateTimeKind.Utc).AddTicks(2788));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 0, 54, 20, 622, DateTimeKind.Utc).AddTicks(3420));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 0, 54, 20, 622, DateTimeKind.Utc).AddTicks(3428));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJTyGWKO1spdgQtz5Mn2XUWbvwEObZUWwOM1m8yiZod8WPbIKgotZrmGWdN5x1ShDg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIZN4PjjIWmxGhB6lZEu3fZpeWIy17YPeMOL3TIUGVVt3+cSLUbqo5nCNYK+vDYU4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJTyGWKO1spdgQtz5Mn2XUWbvwEObZUWwOM1m8yiZod8WPbIKgotZrmGWdN5x1ShDg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJTyGWKO1spdgQtz5Mn2XUWbvwEObZUWwOM1m8yiZod8WPbIKgotZrmGWdN5x1ShDg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIZN4PjjIWmxGhB6lZEu3fZpeWIy17YPeMOL3TIUGVVt3+cSLUbqo5nCNYK+vDYU4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIZN4PjjIWmxGhB6lZEu3fZpeWIy17YPeMOL3TIUGVVt3+cSLUbqo5nCNYK+vDYU4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIZN4PjjIWmxGhB6lZEu3fZpeWIy17YPeMOL3TIUGVVt3+cSLUbqo5nCNYK+vDYU4g==");
        }
    }
}
