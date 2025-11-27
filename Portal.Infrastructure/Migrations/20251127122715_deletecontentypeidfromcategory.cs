using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class deletecontentypeidfromcategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("9220595e-7ac9-4596-99ef-4baebe07707c"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("08935796-cab1-4568-8797-bc0899b73361"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("313dcdb8-bae4-408e-9d6e-7f31b4f4f6b6"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("35baf114-6ad3-4a8b-bed3-01f6614779d8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("54b0bf44-3d1c-4698-9595-b3d14b6de049"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("5f1d3ef5-0bc3-4a7e-bbf6-85df6b1ac2c6"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("62b2e0b4-b025-4a61-a12e-0004cff27990"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("66526cd8-9ee0-4931-9d4a-3f76be43f674"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("79ad1b49-04c3-4380-9c3e-82471053c198"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7e485640-65be-43f5-a194-f731d1839e6e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a08fe5d7-18f5-4a5a-a028-c57e2f18f9db"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d7e65417-28ea-45ff-be7c-b741f6aa7beb"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e5278230-7ada-4337-afc4-c034786220c4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ecea8de7-e44d-41dd-b186-b53e6ced3df5"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ee5322b1-dbc2-4f76-84a8-d1f4ec58630d"));

            migrationBuilder.DropColumn(
                name: "ContentTypeId",
                table: "Category");

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("01642af7-4b53-4d5b-9636-01653e77033d"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(7488), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(7986) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8710), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8710) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8716), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8716) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8720), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8720) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8722), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8722) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8724), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8725) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8727), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8727) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8729), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8729) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8731), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8731) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8734), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8734) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8614), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8615) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8617), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8617) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8620), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8620) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8622), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8684), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8684) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8686), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8686) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8688), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8689) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8691), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8691) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8695), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8696) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8698), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8698) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8700), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8700) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8702), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8703) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8705), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8705) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8708), new DateTime(2025, 11, 27, 12, 27, 13, 773, DateTimeKind.Utc).AddTicks(8708) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 771, DateTimeKind.Utc).AddTicks(8618), new DateTime(2025, 11, 27, 12, 27, 13, 771, DateTimeKind.Utc).AddTicks(9085) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 771, DateTimeKind.Utc).AddTicks(9624), new DateTime(2025, 11, 27, 12, 27, 13, 771, DateTimeKind.Utc).AddTicks(9625) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 771, DateTimeKind.Utc).AddTicks(9630), new DateTime(2025, 11, 27, 12, 27, 13, 771, DateTimeKind.Utc).AddTicks(9631) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9093), new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9393) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9679), new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9679) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9681) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9682), new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9682) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9683), new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9683) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9692), new DateTime(2025, 11, 27, 12, 27, 13, 774, DateTimeKind.Utc).AddTicks(9692) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("2aae9597-04fe-46f2-9ac1-2fae76231a1d"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("498265db-c05a-426b-ab02-b046f66a9e9f"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("4f154737-3430-4bdd-adf5-41cd0ab811ab"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("62b2fa17-688e-4724-875b-62e905036379"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("66f2e0d8-2a0e-4ef2-afa9-20610cfdd780"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("7f7a43a5-cae3-480b-abf5-4f13dbf20530"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("9587fa19-9481-4b8f-b18d-92635e5e51ec"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("9c96ee57-a027-41cb-9027-0bd99f0c7269"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("a4b33d3f-5425-44a7-a4dc-8b1d6bd810af"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("ae416011-897c-4c05-a9a1-8d67f73558f4"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("b1fb71ee-d07c-4685-abfd-dbd2b6c35a2a"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("d31225ab-23f3-4652-9289-645b45cc1073"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("e499eb59-2b33-426d-a985-b67baf8c6c5a"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("fe0fd867-433f-46d1-9051-2915d0a9cc6a"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 778, DateTimeKind.Utc).AddTicks(8096));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2260));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2267));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2269));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2298));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2299));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2300));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 27, 12, 27, 13, 779, DateTimeKind.Utc).AddTicks(2303));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 27, 12, 27, 13, 502, DateTimeKind.Utc).AddTicks(869));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 27, 12, 27, 13, 502, DateTimeKind.Utc).AddTicks(1513));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 7, 12, 27, 13, 502, DateTimeKind.Utc).AddTicks(1519));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGby8zJ4q/IGs8LNCMtBv5drRMl8zgHImTDdJ++xelZLyEestf1rMf2ecXHS/IMgFw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIA6xRh4TPv0pt51Za9+ECr2A0dr5xwGNcHhVp7e5/tEroXbtiBGi0lyN5o1r7EA2g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGby8zJ4q/IGs8LNCMtBv5drRMl8zgHImTDdJ++xelZLyEestf1rMf2ecXHS/IMgFw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGby8zJ4q/IGs8LNCMtBv5drRMl8zgHImTDdJ++xelZLyEestf1rMf2ecXHS/IMgFw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIA6xRh4TPv0pt51Za9+ECr2A0dr5xwGNcHhVp7e5/tEroXbtiBGi0lyN5o1r7EA2g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIA6xRh4TPv0pt51Za9+ECr2A0dr5xwGNcHhVp7e5/tEroXbtiBGi0lyN5o1r7EA2g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIA6xRh4TPv0pt51Za9+ECr2A0dr5xwGNcHhVp7e5/tEroXbtiBGi0lyN5o1r7EA2g==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("01642af7-4b53-4d5b-9636-01653e77033d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2aae9597-04fe-46f2-9ac1-2fae76231a1d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("498265db-c05a-426b-ab02-b046f66a9e9f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4f154737-3430-4bdd-adf5-41cd0ab811ab"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("62b2fa17-688e-4724-875b-62e905036379"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("66f2e0d8-2a0e-4ef2-afa9-20610cfdd780"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7f7a43a5-cae3-480b-abf5-4f13dbf20530"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9587fa19-9481-4b8f-b18d-92635e5e51ec"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9c96ee57-a027-41cb-9027-0bd99f0c7269"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a4b33d3f-5425-44a7-a4dc-8b1d6bd810af"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ae416011-897c-4c05-a9a1-8d67f73558f4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b1fb71ee-d07c-4685-abfd-dbd2b6c35a2a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d31225ab-23f3-4652-9289-645b45cc1073"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e499eb59-2b33-426d-a985-b67baf8c6c5a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("fe0fd867-433f-46d1-9051-2915d0a9cc6a"));

            migrationBuilder.AddColumn<Guid>(
                name: "ContentTypeId",
                table: "Category",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("9220595e-7ac9-4596-99ef-4baebe07707c"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(8593), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(8918) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9396), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9396) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9398), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9398) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9401), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9402) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9432), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9433) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9435), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9435) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9437), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9437) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9439), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9439) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9442), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9442) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9445), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9445) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9282), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9283) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9286), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9286) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9289), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9290) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9292), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9293) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9308), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9309) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9312), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9312) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9315), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9317), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9317) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9321), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9322) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9382), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9383) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9386), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9386) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9389), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9389) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9391), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9391) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9394), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9394) });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "ContentTypeId", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9448), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9448) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9450), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9450) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9452), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9453) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9454), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 25, 21, 29, 19, 469, DateTimeKind.Utc).AddTicks(9455) }
                });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(8198), new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(8619) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(9073), new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(9074) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(9077), new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(9078) });

            migrationBuilder.InsertData(
                table: "ContentType",
                columns: new[] { "Id", "CreatedAt", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[] { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(9081), "الجديد والشائع", "New & Popular", new DateTime(2025, 11, 25, 21, 29, 19, 466, DateTimeKind.Utc).AddTicks(9081) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(5696), new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(5982) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6399), new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6400) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6402), new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6403) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6404), new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6404) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6405), new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6406) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6416), new DateTime(2025, 11, 25, 21, 29, 19, 470, DateTimeKind.Utc).AddTicks(6416) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("08935796-cab1-4568-8797-bc0899b73361"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("313dcdb8-bae4-408e-9d6e-7f31b4f4f6b6"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("35baf114-6ad3-4a8b-bed3-01f6614779d8"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("54b0bf44-3d1c-4698-9595-b3d14b6de049"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("5f1d3ef5-0bc3-4a7e-bbf6-85df6b1ac2c6"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("62b2e0b4-b025-4a61-a12e-0004cff27990"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("66526cd8-9ee0-4931-9d4a-3f76be43f674"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("79ad1b49-04c3-4380-9c3e-82471053c198"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("7e485640-65be-43f5-a194-f731d1839e6e"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("a08fe5d7-18f5-4a5a-a028-c57e2f18f9db"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("d7e65417-28ea-45ff-be7c-b741f6aa7beb"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("e5278230-7ada-4337-afc4-c034786220c4"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("ecea8de7-e44d-41dd-b186-b53e6ced3df5"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("ee5322b1-dbc2-4f76-84a8-d1f4ec58630d"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(502));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(1997));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2305));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2310));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2312));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2321));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2322));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2322));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 21, 29, 19, 472, DateTimeKind.Utc).AddTicks(2324));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 21, 29, 19, 257, DateTimeKind.Utc).AddTicks(9406));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 21, 29, 19, 257, DateTimeKind.Utc).AddTicks(9928));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 21, 29, 19, 257, DateTimeKind.Utc).AddTicks(9933));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHMk3AstTPUg9j+yIG+qpPL9uMrOUNOzFGUi5xLatbhenbRxiafGR0WfFaYnxlIZbw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBUHrVwvB6xmxw182IHWp+IW4UTHYCq6RPjY56vZu3ATxMHdzVK4l2R/fVQnU4AJGQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHMk3AstTPUg9j+yIG+qpPL9uMrOUNOzFGUi5xLatbhenbRxiafGR0WfFaYnxlIZbw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHMk3AstTPUg9j+yIG+qpPL9uMrOUNOzFGUi5xLatbhenbRxiafGR0WfFaYnxlIZbw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBUHrVwvB6xmxw182IHWp+IW4UTHYCq6RPjY56vZu3ATxMHdzVK4l2R/fVQnU4AJGQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBUHrVwvB6xmxw182IHWp+IW4UTHYCq6RPjY56vZu3ATxMHdzVK4l2R/fVQnU4AJGQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBUHrVwvB6xmxw182IHWp+IW4UTHYCq6RPjY56vZu3ATxMHdzVK4l2R/fVQnU4AJGQ==");
        }
    }
}
