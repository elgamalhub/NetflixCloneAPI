using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class profileID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("9a52d91e-4b6c-4a68-aa31-39284495343f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("078f1105-4265-4188-bbc4-e16263227eb9"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("0bf53e0b-6d04-40c1-a6c5-01d36eda2f7a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("1a0d220e-44ed-483d-b40f-0f77cd0e8ed8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2e01ac6c-5655-49ad-9ba5-179904b996cd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("364cf67b-499d-4f59-9d9c-8d2f046e84ca"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("47ee47d9-4310-4f65-8f5d-9d56f8fac9a6"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("53a29aae-eeec-4224-9354-4f53c80cbe27"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("56f17b9d-1fc9-4f62-a83f-67904659e332"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("5f864f0b-7c52-4768-9edc-2457b255319a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6e18f07b-9a5d-4674-8cdd-28a395bfd60f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7ab61b01-a350-4aa8-abc1-d5cb72f734cd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8c7a4b59-0671-45c0-903c-90418692a036"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("92510b6e-3207-4a42-b836-969049f87864"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e66622d7-ac10-49b3-93f9-a809df43ee77"));

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "ContentView",
                newName: "ProfileId");

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("51ac565b-04b7-4cec-a884-310d27a68e82"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "", "", new Guid("a0000000-1111-0000-0000-000000000002"), "", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(7407), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(7743) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8090), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8090) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8091), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8091) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8094), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8094) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8095), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8095) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8097), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8098) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8099), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8100), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8100) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8102), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8102) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8103), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8103) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8033), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8034) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8036), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8037) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8038), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8038) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8040), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8040) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8049), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8049) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8050), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8051) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8052), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8052) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8076), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8077) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8079), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8079) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8080), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8081) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8082), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8082) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8083), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8084) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8085), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8085) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8087), new DateTime(2025, 11, 29, 17, 7, 6, 992, DateTimeKind.Utc).AddTicks(8088) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 991, DateTimeKind.Utc).AddTicks(8564), new DateTime(2025, 11, 29, 17, 7, 6, 991, DateTimeKind.Utc).AddTicks(8876) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 991, DateTimeKind.Utc).AddTicks(9158), new DateTime(2025, 11, 29, 17, 7, 6, 991, DateTimeKind.Utc).AddTicks(9159) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 991, DateTimeKind.Utc).AddTicks(9161), new DateTime(2025, 11, 29, 17, 7, 6, 991, DateTimeKind.Utc).AddTicks(9161) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(3410), new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(3793) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4243), new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4243) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4245), new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4246) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4246), new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4247) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4248), new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4255), new DateTime(2025, 11, 29, 17, 7, 6, 993, DateTimeKind.Utc).AddTicks(4255) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("14a67049-1403-4186-bde6-cc5ad6695ffb"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("42dc2fb6-955f-4c93-82ed-ed27469edaa4"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("6e6d6bf2-8034-405c-9734-ed5c84609821"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("884b1038-8eb5-492a-99f9-c1eabf46073d"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("8f9a3359-a9c8-47dc-b0bf-3fc7c515df0c"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("9459265d-5266-42f6-830c-a67cb1bfaadd"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("afb092eb-c209-49f2-b2c1-8696ea01a9a2"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("b98d41c5-2a86-441b-80d9-5f7402e8e102"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("bd7e2e64-1086-49f1-9ecb-319624584a53"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("bf4104db-a98a-42fe-a617-70a4a23aff27"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("c426fefd-b2a4-480d-9a7a-0ec09e4fc965"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("dcd7dcbd-0bbc-44f3-8c77-44c8edbbf038"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("f299f46e-f207-4c45-9f9c-27f889f28f43"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("f31c24b4-78e4-4382-96ba-8a97a84974d4"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 994, DateTimeKind.Utc).AddTicks(8539));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(82));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(394));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(399));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(401));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(412));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(413));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(414));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 29, 17, 7, 6, 995, DateTimeKind.Utc).AddTicks(415));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 29, 17, 7, 6, 799, DateTimeKind.Utc).AddTicks(892));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 29, 17, 7, 6, 799, DateTimeKind.Utc).AddTicks(1486));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 9, 17, 7, 6, 799, DateTimeKind.Utc).AddTicks(1491));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJbzFcKuL1EHr7K41pJmeDWLcNqYRr3gvLhD8Hz5GI4/zjsSJpbpVSSFVut0N89/4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHxY9LFfIQi0fhXw3ffkNMNfFLJtzGHHvv4HHdqN3a+eRNfJFOF5IPn8OZDcl3c+NQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJbzFcKuL1EHr7K41pJmeDWLcNqYRr3gvLhD8Hz5GI4/zjsSJpbpVSSFVut0N89/4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJbzFcKuL1EHr7K41pJmeDWLcNqYRr3gvLhD8Hz5GI4/zjsSJpbpVSSFVut0N89/4g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHxY9LFfIQi0fhXw3ffkNMNfFLJtzGHHvv4HHdqN3a+eRNfJFOF5IPn8OZDcl3c+NQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHxY9LFfIQi0fhXw3ffkNMNfFLJtzGHHvv4HHdqN3a+eRNfJFOF5IPn8OZDcl3c+NQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHxY9LFfIQi0fhXw3ffkNMNfFLJtzGHHvv4HHdqN3a+eRNfJFOF5IPn8OZDcl3c+NQ==");

            migrationBuilder.CreateIndex(
                name: "IX_ContentView_ProfileId",
                table: "ContentView",
                column: "ProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentView_Profiles_ProfileId",
                table: "ContentView",
                column: "ProfileId",
                principalTable: "Profiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContentView_Profiles_ProfileId",
                table: "ContentView");

            migrationBuilder.DropIndex(
                name: "IX_ContentView_ProfileId",
                table: "ContentView");

            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("51ac565b-04b7-4cec-a884-310d27a68e82"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("14a67049-1403-4186-bde6-cc5ad6695ffb"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("42dc2fb6-955f-4c93-82ed-ed27469edaa4"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6e6d6bf2-8034-405c-9734-ed5c84609821"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("884b1038-8eb5-492a-99f9-c1eabf46073d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8f9a3359-a9c8-47dc-b0bf-3fc7c515df0c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9459265d-5266-42f6-830c-a67cb1bfaadd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("afb092eb-c209-49f2-b2c1-8696ea01a9a2"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b98d41c5-2a86-441b-80d9-5f7402e8e102"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bd7e2e64-1086-49f1-9ecb-319624584a53"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bf4104db-a98a-42fe-a617-70a4a23aff27"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c426fefd-b2a4-480d-9a7a-0ec09e4fc965"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("dcd7dcbd-0bbc-44f3-8c77-44c8edbbf038"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f299f46e-f207-4c45-9f9c-27f889f28f43"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f31c24b4-78e4-4382-96ba-8a97a84974d4"));

            migrationBuilder.RenameColumn(
                name: "ProfileId",
                table: "ContentView",
                newName: "UserId");

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("9a52d91e-4b6c-4a68-aa31-39284495343f"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(7539), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(7806) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8112), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8112) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8113), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8113) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8116), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8116) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8117), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8118) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8119), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8119) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8120), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8120) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8122), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8122) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8123), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8124) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8125), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8125) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8073), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8074) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8076), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8076) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8078), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8078) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8079), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8079) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8090), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8090) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8091), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8091) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8093), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8093) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8095), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8095) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8099), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8099) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8101), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8101) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8102), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8103) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8107), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8107) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8109), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8109) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8110), new DateTime(2025, 11, 28, 14, 39, 32, 339, DateTimeKind.Utc).AddTicks(8110) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 338, DateTimeKind.Utc).AddTicks(7500), new DateTime(2025, 11, 28, 14, 39, 32, 338, DateTimeKind.Utc).AddTicks(7808) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 338, DateTimeKind.Utc).AddTicks(8077), new DateTime(2025, 11, 28, 14, 39, 32, 338, DateTimeKind.Utc).AddTicks(8077) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 338, DateTimeKind.Utc).AddTicks(8080), new DateTime(2025, 11, 28, 14, 39, 32, 338, DateTimeKind.Utc).AddTicks(8080) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(2590), new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(2847) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3100), new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3100) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3102), new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3102) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3103), new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3103) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3104), new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3105) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3109), new DateTime(2025, 11, 28, 14, 39, 32, 340, DateTimeKind.Utc).AddTicks(3109) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("078f1105-4265-4188-bbc4-e16263227eb9"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("0bf53e0b-6d04-40c1-a6c5-01d36eda2f7a"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("1a0d220e-44ed-483d-b40f-0f77cd0e8ed8"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("2e01ac6c-5655-49ad-9ba5-179904b996cd"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("364cf67b-499d-4f59-9d9c-8d2f046e84ca"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("47ee47d9-4310-4f65-8f5d-9d56f8fac9a6"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("53a29aae-eeec-4224-9354-4f53c80cbe27"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("56f17b9d-1fc9-4f62-a83f-67904659e332"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("5f864f0b-7c52-4768-9edc-2457b255319a"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("6e18f07b-9a5d-4674-8cdd-28a395bfd60f"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("7ab61b01-a350-4aa8-abc1-d5cb72f734cd"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("8c7a4b59-0671-45c0-903c-90418692a036"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("92510b6e-3207-4a42-b836-969049f87864"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("e66622d7-ac10-49b3-93f9-a809df43ee77"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(5652));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7217));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7522));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7527));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7529));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7536));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 14, 39, 32, 341, DateTimeKind.Utc).AddTicks(7539));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 28, 14, 39, 32, 110, DateTimeKind.Utc).AddTicks(3457));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 28, 14, 39, 32, 110, DateTimeKind.Utc).AddTicks(4552));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 8, 14, 39, 32, 110, DateTimeKind.Utc).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELwX92U2sNh0/vIqsQ7piFS7FUlg1c2xWv/yEg5KvHotFsRfAiTDnd2JgSkVbhp6KA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE3/xpjVbOuOdy9Xb3T44nu7X9x4Um9WSnWRCbZqRVisduq6+E5j5anioVLBesZI6Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELwX92U2sNh0/vIqsQ7piFS7FUlg1c2xWv/yEg5KvHotFsRfAiTDnd2JgSkVbhp6KA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELwX92U2sNh0/vIqsQ7piFS7FUlg1c2xWv/yEg5KvHotFsRfAiTDnd2JgSkVbhp6KA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE3/xpjVbOuOdy9Xb3T44nu7X9x4Um9WSnWRCbZqRVisduq6+E5j5anioVLBesZI6Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE3/xpjVbOuOdy9Xb3T44nu7X9x4Um9WSnWRCbZqRVisduq6+E5j5anioVLBesZI6Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE3/xpjVbOuOdy9Xb3T44nu7X9x4Um9WSnWRCbZqRVisduq6+E5j5anioVLBesZI6Q==");
        }
    }
}
