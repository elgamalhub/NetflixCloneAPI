using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1okjl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(4859), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "Arabic", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7537), "Arabic" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7913), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7916), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "Arabic", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7919), "Arabic" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7928), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7930), "English" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "Arabic", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7931), "Arabic" });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                columns: new[] { "AudioLanguage", "CreatedAt", "DisplayLanguage" },
                values: new object[] { "English", new DateTime(2025, 11, 25, 0, 20, 4, 421, DateTimeKind.Utc).AddTicks(7932), "English" });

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
    }
}
