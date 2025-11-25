using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1okj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                values: new object[] { new Guid("bc35b248-59ba-4afa-a653-64f45d167739"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(449), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(807) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1290), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1291) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1260), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1260) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1263), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1263) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1268), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1268) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1271), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1271) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1274), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1275) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1277), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1278) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1280), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1281) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1284), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1284) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1287), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1288) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1157), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1158) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1294), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1294) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1162), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1162) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1297), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1297) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1165), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1165) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1300), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1301) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1168), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1169) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1178), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1178) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1181), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1182) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1228), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1228) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1232), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1232) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1238), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1239) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1243), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1243) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1246), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1246) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1250), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1250) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1253), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1253) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1256), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(1257) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 416, DateTimeKind.Utc).AddTicks(9846), new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(169) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(497), new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(497) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(532), new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(533) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(534), new DateTime(2025, 11, 25, 0, 20, 4, 417, DateTimeKind.Utc).AddTicks(534) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(7438), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(7771) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8099), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8100), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8101) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8102), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8102) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8103), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8104) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8110), new DateTime(2025, 11, 25, 0, 20, 4, 419, DateTimeKind.Utc).AddTicks(8110) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("0b80c352-b3b3-4ed9-a200-88adbae784d5"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("30a5e1e7-3307-40e1-aaf5-d6e0ae5ce64b"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("4d83ffed-c01b-4aeb-bb28-bd0f18fa6d6f"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("4e2f34e2-2710-4787-9dd5-707aab395063"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("7557a889-6fce-4c8d-a780-caa935ba5681"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("941364ad-17a5-424e-b112-f12a8134a897"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("942b5ada-742d-48f7-a9f9-976ad135e356"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a931df64-4c20-4b51-a8a7-a8a248cd5096"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("b40f5bad-395b-4bc2-829a-93b90a63b1fb"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("e30cf956-3d48-4595-97f9-dc901258f0e8"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("e3fc1fa4-13b3-4fec-a2f8-35411227153b"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("f0c075ac-0489-4835-bd0c-226609d4acd5"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("f13598db-bf14-4a3a-ba95-1f618408bc08"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("feb47c21-6e23-4149-b1cc-3fb1c791caf8"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(4859));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7913));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7916));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7919));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7928));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7930));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7931));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7932));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 0, 20, 4, 162, DateTimeKind.Utc).AddTicks(7847));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 0, 20, 4, 162, DateTimeKind.Utc).AddTicks(8509));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 0, 20, 4, 162, DateTimeKind.Utc).AddTicks(8517));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAjSu3Y9obzaYs2OE2i93YBDmX2zkDhjYShj88xSQbKjsGn4o4INnlTrQ7IYTMBw7w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPxsGMKwdUmc1QBK/9+c6Ueq4gacr3k7sBBlRwJ9hwbKpbyVW4bN1zfjeBafCf4ElQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAjSu3Y9obzaYs2OE2i93YBDmX2zkDhjYShj88xSQbKjsGn4o4INnlTrQ7IYTMBw7w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAjSu3Y9obzaYs2OE2i93YBDmX2zkDhjYShj88xSQbKjsGn4o4INnlTrQ7IYTMBw7w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPxsGMKwdUmc1QBK/9+c6Ueq4gacr3k7sBBlRwJ9hwbKpbyVW4bN1zfjeBafCf4ElQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPxsGMKwdUmc1QBK/9+c6Ueq4gacr3k7sBBlRwJ9hwbKpbyVW4bN1zfjeBafCf4ElQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPxsGMKwdUmc1QBK/9+c6Ueq4gacr3k7sBBlRwJ9hwbKpbyVW4bN1zfjeBafCf4ElQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("bc35b248-59ba-4afa-a653-64f45d167739"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("0b80c352-b3b3-4ed9-a200-88adbae784d5"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("30a5e1e7-3307-40e1-aaf5-d6e0ae5ce64b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4d83ffed-c01b-4aeb-bb28-bd0f18fa6d6f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4e2f34e2-2710-4787-9dd5-707aab395063"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7557a889-6fce-4c8d-a780-caa935ba5681"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("941364ad-17a5-424e-b112-f12a8134a897"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("942b5ada-742d-48f7-a9f9-976ad135e356"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a931df64-4c20-4b51-a8a7-a8a248cd5096"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b40f5bad-395b-4bc2-829a-93b90a63b1fb"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e30cf956-3d48-4595-97f9-dc901258f0e8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e3fc1fa4-13b3-4fec-a2f8-35411227153b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f0c075ac-0489-4835-bd0c-226609d4acd5"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f13598db-bf14-4a3a-ba95-1f618408bc08"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("feb47c21-6e23-4149-b1cc-3fb1c791caf8"));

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
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(4556));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(6838));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7201));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7206));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7208));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7218));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7219));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7220));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 0, 15, 54, 420, DateTimeKind.Utc).AddTicks(7221));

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
    }
}
