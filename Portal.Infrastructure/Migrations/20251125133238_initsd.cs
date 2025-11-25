using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initsd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("676cc0d3-9f0e-446b-bf9e-c91554dad9f0"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("20cc873b-36d0-4f1e-b0d0-c2d4d82953be"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("38753559-d9aa-4c4c-87f3-3f4b7184ec0d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("467e30fa-b459-44d3-938e-84cce052feaa"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("69347dbc-76ff-420e-a8cd-47c04b8bafc4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6ef5ab0c-caf3-4774-96aa-576c60702dd5"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8a4aa761-8330-46fa-9d96-a6343f057582"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9c3f13d1-3e07-448e-9aff-021f151bf508"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a7693cec-6e18-4e84-9cb9-a245158b061e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bab11169-db56-4614-bb7d-80b1de3e8428"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bf274cf8-0951-4420-9ced-9f41e034b3ed"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c0d9e17c-d901-40ad-9ce3-d5609d12865d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c3be5cb8-f091-4efc-b44d-62d520dfa972"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("cf8116ec-8f41-4ebc-9cf8-b00abfbcb22e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("df5fc2ea-2d72-4ff0-98ab-c19af476684a"));

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("14369de8-e0ed-4548-865a-ebe7b6264420"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 80, DateTimeKind.Utc).AddTicks(9246), new DateTime(2025, 11, 25, 13, 32, 35, 80, DateTimeKind.Utc).AddTicks(9700) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(324), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(324) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(283), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(283) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(287), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(287) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(294), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(294) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(298), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(298) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(302), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(303) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(306), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(306) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(310), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(311) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(315), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(319), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(319) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(163), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(164) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(327), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(328) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(168), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(169) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(331), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(331) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(173), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(173) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(335), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(335) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(177), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(177) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(195), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(195) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(199), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(200) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(203), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(203) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(207), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(207) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(213), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(213) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(216), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(217) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(220), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(220) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(270), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(270) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(275), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(275) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(279), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(279) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(187), new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(636) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(1139), new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(1141) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(1144), new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(1144) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(1147), new DateTime(2025, 11, 25, 13, 32, 35, 78, DateTimeKind.Utc).AddTicks(1147) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(8246), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(8672) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9308), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9309) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9389), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9390) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9394), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9395) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9399), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9401) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9409), new DateTime(2025, 11, 25, 13, 32, 35, 81, DateTimeKind.Utc).AddTicks(9410) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("00e09b14-8c0f-420a-bd93-f37df96652c9"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("05f508c4-53ea-4688-824b-a72e6a3178dd"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("121109a6-ac77-4d0a-8468-51a397200659"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("304ad7b6-0476-48d3-8560-45fd9d1eb565"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("69585607-0225-4a3f-89c7-e24fd9cefc63"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("7c888c4f-7ca2-4bd3-bbea-eeffdf105026"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("82da589a-e4bd-4d08-8f92-773c0b4ec973"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("9e2e0c3b-12b8-4d32-8ae8-58b9839ab921"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("a786d976-db23-4155-9ddf-172105dfaf4c"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("d1297ecf-ff82-4d4f-8396-73c87f550d92"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("de2e76a5-373c-4281-9649-96cf57d8f7d7"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("e333dcb3-4fc8-4667-b794-e1b59c2ac7f6"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("f7a0d2f6-73f6-4bf5-8f72-6d568f25d7b3"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("fe70d0ae-02eb-499a-90f7-f804f2128084"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 83, DateTimeKind.Utc).AddTicks(9682));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2193));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2686));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2693));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2696));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2708));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2710));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2711));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 13, 32, 35, 84, DateTimeKind.Utc).AddTicks(2713));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 13, 32, 34, 821, DateTimeKind.Utc).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 13, 32, 34, 821, DateTimeKind.Utc).AddTicks(7745));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 13, 32, 34, 821, DateTimeKind.Utc).AddTicks(7754));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFejRKbF4n56mxgyxEb9shW4HpoXEW8mGxUgBuMvcxXX6+G8T8knG2INtK1GTFIo4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPChqql6U0viqpIdwQC7EoWMR3gRcjy4xr3+YGvX8lmo7AuhunU7cYXdt8LjNimYxw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFejRKbF4n56mxgyxEb9shW4HpoXEW8mGxUgBuMvcxXX6+G8T8knG2INtK1GTFIo4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFejRKbF4n56mxgyxEb9shW4HpoXEW8mGxUgBuMvcxXX6+G8T8knG2INtK1GTFIo4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPChqql6U0viqpIdwQC7EoWMR3gRcjy4xr3+YGvX8lmo7AuhunU7cYXdt8LjNimYxw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPChqql6U0viqpIdwQC7EoWMR3gRcjy4xr3+YGvX8lmo7AuhunU7cYXdt8LjNimYxw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPChqql6U0viqpIdwQC7EoWMR3gRcjy4xr3+YGvX8lmo7AuhunU7cYXdt8LjNimYxw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("14369de8-e0ed-4548-865a-ebe7b6264420"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("00e09b14-8c0f-420a-bd93-f37df96652c9"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("05f508c4-53ea-4688-824b-a72e6a3178dd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("121109a6-ac77-4d0a-8468-51a397200659"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("304ad7b6-0476-48d3-8560-45fd9d1eb565"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("69585607-0225-4a3f-89c7-e24fd9cefc63"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7c888c4f-7ca2-4bd3-bbea-eeffdf105026"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("82da589a-e4bd-4d08-8f92-773c0b4ec973"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9e2e0c3b-12b8-4d32-8ae8-58b9839ab921"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a786d976-db23-4155-9ddf-172105dfaf4c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d1297ecf-ff82-4d4f-8396-73c87f550d92"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("de2e76a5-373c-4281-9649-96cf57d8f7d7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e333dcb3-4fc8-4667-b794-e1b59c2ac7f6"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f7a0d2f6-73f6-4bf5-8f72-6d568f25d7b3"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("fe70d0ae-02eb-499a-90f7-f804f2128084"));

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("676cc0d3-9f0e-446b-bf9e-c91554dad9f0"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2027), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2478) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3215), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3216) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3080), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3081) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3085), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3086) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3181), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3182) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3186), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3186) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3190), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3191) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3195), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3196) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3201), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3202) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3206), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3206) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3211), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3211) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2938), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2939) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3219), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3220) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2944), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2944) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3224), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3224) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2948), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2948) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3228), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3228) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2954), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2954) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2972), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2972) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2985), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2985) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2989), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2990) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2993), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(2994) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3054), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3055) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3059), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3060) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3063), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3064) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3068), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3068) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3072), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3072) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3076), new DateTime(2025, 11, 25, 11, 51, 27, 314, DateTimeKind.Utc).AddTicks(3077) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(1252), new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(1834) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(2731), new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(2732) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(2735), new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(2736) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(2738), new DateTime(2025, 11, 25, 11, 51, 27, 310, DateTimeKind.Utc).AddTicks(2739) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(1685), new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2125) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2560), new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2561) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2563), new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2563) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2565), new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2565) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2567), new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2574), new DateTime(2025, 11, 25, 11, 51, 27, 315, DateTimeKind.Utc).AddTicks(2575) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("20cc873b-36d0-4f1e-b0d0-c2d4d82953be"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("38753559-d9aa-4c4c-87f3-3f4b7184ec0d"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("467e30fa-b459-44d3-938e-84cce052feaa"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("69347dbc-76ff-420e-a8cd-47c04b8bafc4"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("6ef5ab0c-caf3-4774-96aa-576c60702dd5"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("8a4aa761-8330-46fa-9d96-a6343f057582"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("9c3f13d1-3e07-448e-9aff-021f151bf508"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("a7693cec-6e18-4e84-9cb9-a245158b061e"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("bab11169-db56-4614-bb7d-80b1de3e8428"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("bf274cf8-0951-4420-9ced-9f41e034b3ed"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("c0d9e17c-d901-40ad-9ce3-d5609d12865d"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("c3be5cb8-f091-4efc-b44d-62d520dfa972"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("cf8116ec-8f41-4ebc-9cf8-b00abfbcb22e"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("df5fc2ea-2d72-4ff0-98ab-c19af476684a"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(4030));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(6587));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7079));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7083));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7086));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7095));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7097));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7099));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 51, 27, 317, DateTimeKind.Utc).AddTicks(7100));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 11, 51, 26, 955, DateTimeKind.Utc).AddTicks(6896));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 11, 51, 26, 955, DateTimeKind.Utc).AddTicks(7610));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 11, 51, 26, 955, DateTimeKind.Utc).AddTicks(7619));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEITZnaf3tbcKHEvEQ/nBNg2xA5cpIMsfyamVW19oqP+mZ/+veksPZHxERSsrPqzAQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKDMZjAO6X66UAZRI0cKsJLnCb/HWOcv4YpZOgG83Px6jItezHC3NNQF+VEOkO2pug==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEITZnaf3tbcKHEvEQ/nBNg2xA5cpIMsfyamVW19oqP+mZ/+veksPZHxERSsrPqzAQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEITZnaf3tbcKHEvEQ/nBNg2xA5cpIMsfyamVW19oqP+mZ/+veksPZHxERSsrPqzAQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKDMZjAO6X66UAZRI0cKsJLnCb/HWOcv4YpZOgG83Px6jItezHC3NNQF+VEOkO2pug==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKDMZjAO6X66UAZRI0cKsJLnCb/HWOcv4YpZOgG83Px6jItezHC3NNQF+VEOkO2pug==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKDMZjAO6X66UAZRI0cKsJLnCb/HWOcv4YpZOgG83Px6jItezHC3NNQF+VEOkO2pug==");
        }
    }
}
