using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1o : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("d1880e49-d1f5-4dcf-8f28-c2b450fc9f25"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("16508bdf-c739-4ca0-872c-ca6e94b5544e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("1acdd4b9-e700-46b6-a104-2bef3c615b13"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("271e5f14-e266-4ff1-8e5c-3e196e414816"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("452852f0-1c27-4c9b-95ca-b61ea88788a3"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4e6ffe0b-c7bd-4f67-a84a-e59af07b8e6b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("74fcf3f2-3604-4d19-944c-06f7449e268b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8165afc8-27a8-496a-96bb-61cb825043ab"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8b6a0848-9838-4e8e-867a-8f9f48a3bb4a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9b68bb88-6308-48af-9a2e-216f4f7e63be"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("afebf0cf-0e91-4a2e-b209-68915e9e17c0"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b9b2ee4e-9720-422e-955c-7aafb03411cf"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c748a9b7-602b-49b0-9b3e-c08b5cb41238"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("fadbf872-7bd9-4bf3-bb35-3ed3a79df449"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("fe3bff11-f243-40a3-a7c9-c0def4be5081"));

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("4c3dff81-346c-4d3e-bc86-2d691514aba7"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(3858), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4172) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4597), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4597) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4567), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4567) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4570), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4570) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4575), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4576) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4578), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4579) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4581), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4582) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4584), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4585) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4587), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4588) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4590), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4590) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4594), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4594) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4482), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4483) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4600), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4600) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4486), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4487) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4603), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4603) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4490), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4490) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4606), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4606) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4493), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4493) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4503), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4503) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4506), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4506) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4509), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4509) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4512), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4517), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4517) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4520), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4521) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4554), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4554) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4557), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4558) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4561), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4561) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4564), new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(4564) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6037), new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6378) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6693), new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6694) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6696), new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6696) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6698), new DateTime(2025, 11, 25, 0, 15, 54, 416, DateTimeKind.Utc).AddTicks(6698) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 418, DateTimeKind.Utc).AddTicks(9744), new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(50) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(349), new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(351), new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(351) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(352), new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(353) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(353), new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(354) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(360), new DateTime(2025, 11, 25, 0, 15, 54, 419, DateTimeKind.Utc).AddTicks(360) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("2a3c8408-865a-4087-87e1-17596c4b4253"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("4837f5c8-657a-4282-99a6-48ff09cc66de"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("533e82bc-8033-4132-acc0-822d0fd4a021"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("6bf0f108-0868-453d-8dbe-9cb9eb7d5cab"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("78e5c5d7-d6d0-48b2-81fd-3e8c902d1040"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a3656e90-6825-43a4-9d2c-f7c7784f7966"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("a6f5d727-b30d-4f43-846a-44360d6cd8fb"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("b8bb04c3-25ce-4b88-b069-6a3fcfea718a"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("bc432a78-416b-419d-9d07-08a3f011f0e7"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("c6142432-d9bb-4ecf-97f2-2ac30be3a340"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("e9fb5b6c-35e2-45b6-977f-7d62da9a42d1"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("ed2ebd7f-946e-440a-a42d-4136033ef0cb"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("f6c27434-c962-4604-b731-ac3981228f04"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("fc04bb7d-e4cc-417d-821e-c558233a6ede"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(4556), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "Arabic", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(6838), "Arabic" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7201), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7206), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "Arabic", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7208), "Arabic" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7218), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7219), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "Arabic", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7220), "Arabic" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7221), "English" });

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 0, 15, 54, 218, DateTimeKind.Utc).AddTicks(9700));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 0, 15, 54, 219, DateTimeKind.Utc).AddTicks(239));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 0, 15, 54, 219, DateTimeKind.Utc).AddTicks(246));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHNIbQ/JKqI+Hp/bLib3AOPOgX+rkxSQm8By6jwuqzg3MdGt0alfgXQYZdDL4blMSg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJPeqakf3SRgsjt6vyUyOus0LPA8JWoPj8YZa02Utx7XqOrMrP04IDRFFeCg4siPbA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHNIbQ/JKqI+Hp/bLib3AOPOgX+rkxSQm8By6jwuqzg3MdGt0alfgXQYZdDL4blMSg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHNIbQ/JKqI+Hp/bLib3AOPOgX+rkxSQm8By6jwuqzg3MdGt0alfgXQYZdDL4blMSg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJPeqakf3SRgsjt6vyUyOus0LPA8JWoPj8YZa02Utx7XqOrMrP04IDRFFeCg4siPbA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJPeqakf3SRgsjt6vyUyOus0LPA8JWoPj8YZa02Utx7XqOrMrP04IDRFFeCg4siPbA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJPeqakf3SRgsjt6vyUyOus0LPA8JWoPj8YZa02Utx7XqOrMrP04IDRFFeCg4siPbA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("4c3dff81-346c-4d3e-bc86-2d691514aba7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2a3c8408-865a-4087-87e1-17596c4b4253"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4837f5c8-657a-4282-99a6-48ff09cc66de"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("533e82bc-8033-4132-acc0-822d0fd4a021"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6bf0f108-0868-453d-8dbe-9cb9eb7d5cab"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("78e5c5d7-d6d0-48b2-81fd-3e8c902d1040"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a3656e90-6825-43a4-9d2c-f7c7784f7966"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a6f5d727-b30d-4f43-846a-44360d6cd8fb"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b8bb04c3-25ce-4b88-b069-6a3fcfea718a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bc432a78-416b-419d-9d07-08a3f011f0e7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c6142432-d9bb-4ecf-97f2-2ac30be3a340"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e9fb5b6c-35e2-45b6-977f-7d62da9a42d1"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ed2ebd7f-946e-440a-a42d-4136033ef0cb"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f6c27434-c962-4604-b731-ac3981228f04"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("fc04bb7d-e4cc-417d-821e-c558233a6ede"));

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("d1880e49-d1f5-4dcf-8f28-c2b450fc9f25"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6288), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6628) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7080), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7080) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7050), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7051) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7054), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7054) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7058), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7058) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7061), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7061) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7064), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7064) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7067), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7068) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7070), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7071) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7074), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7074) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7077), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7077) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6946), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6947) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7083), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7083) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6986), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6987) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7086), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7087) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6990), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6991) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7090), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7090) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6994), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(6994) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7000), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7001) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7004), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7005) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7008), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7008) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7011), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7011) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7015), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7016) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7019), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7019) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7022), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7022) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7025), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7025) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7028), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7029) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7031), new DateTime(2025, 11, 24, 23, 41, 54, 298, DateTimeKind.Utc).AddTicks(7032) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(5736), new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6082) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6410), new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6412) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6414), new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6414) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6416), new DateTime(2025, 11, 24, 23, 41, 54, 296, DateTimeKind.Utc).AddTicks(6416) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(3542), new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(3915) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4293), new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4296), new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4296) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4297), new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4297) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4298), new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4299) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4302), new DateTime(2025, 11, 24, 23, 41, 54, 299, DateTimeKind.Utc).AddTicks(4303) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("16508bdf-c739-4ca0-872c-ca6e94b5544e"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("1acdd4b9-e700-46b6-a104-2bef3c615b13"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("271e5f14-e266-4ff1-8e5c-3e196e414816"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("452852f0-1c27-4c9b-95ca-b61ea88788a3"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("4e6ffe0b-c7bd-4f67-a84a-e59af07b8e6b"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("74fcf3f2-3604-4d19-944c-06f7449e268b"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("8165afc8-27a8-496a-96bb-61cb825043ab"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("8b6a0848-9838-4e8e-867a-8f9f48a3bb4a"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("9b68bb88-6308-48af-9a2e-216f4f7e63be"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("afebf0cf-0e91-4a2e-b209-68915e9e17c0"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b9b2ee4e-9720-422e-955c-7aafb03411cf"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("c748a9b7-602b-49b0-9b3e-c08b5cb41238"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("fadbf872-7bd9-4bf3-bb35-3ed3a79df449"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("fe3bff11-f243-40a3-a7c9-c0def4be5081"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(1898), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(3776), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4162), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4166), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4168), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4174), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4175), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4176), null });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { null, new DateTime(2025, 11, 24, 23, 41, 54, 301, DateTimeKind.Utc).AddTicks(4177), null });

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 23, 41, 54, 86, DateTimeKind.Utc).AddTicks(6202));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 23, 41, 54, 86, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 23, 41, 54, 86, DateTimeKind.Utc).AddTicks(6898));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK2vQzgrCx42eyf0H7KS8sT9d2WkIBwYkyg8C17xUrT7xv1mlbDzghy70eEPc0l/5g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF7d6NgQstSCSNZaiJlM+TwvbvUJ+N/YlIZQYeW7VgaCfHMgqSlBpYmczH16AQIv7Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK2vQzgrCx42eyf0H7KS8sT9d2WkIBwYkyg8C17xUrT7xv1mlbDzghy70eEPc0l/5g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK2vQzgrCx42eyf0H7KS8sT9d2WkIBwYkyg8C17xUrT7xv1mlbDzghy70eEPc0l/5g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF7d6NgQstSCSNZaiJlM+TwvbvUJ+N/YlIZQYeW7VgaCfHMgqSlBpYmczH16AQIv7Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF7d6NgQstSCSNZaiJlM+TwvbvUJ+N/YlIZQYeW7VgaCfHMgqSlBpYmczH16AQIv7Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF7d6NgQstSCSNZaiJlM+TwvbvUJ+N/YlIZQYeW7VgaCfHMgqSlBpYmczH16AQIv7Q==");
        }
    }
}
