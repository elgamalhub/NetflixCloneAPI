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
            migrationBuilder.DropTable(
                name: "Curruncies");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "paymentWays");

            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("7ee21026-cf50-4094-abea-e260007e4229"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("0f898561-723a-46c0-9873-1eeb2c62e829"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4e794f37-7a81-494f-9582-7d5863855a18"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("5843dbcb-0bd1-4045-a468-e7a155c72e6b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("68960732-aca3-4db8-b422-17fe910a3bf8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7e9853c0-3b02-4c72-b4c4-eaa2cd271a7e"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("85b552db-1ca5-44c3-8b93-724c2fee08cf"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("94897e2b-0258-4804-910e-1f9bc4450c14"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("996bcad0-f59e-435b-8b18-a644fe691e77"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ad1936bd-7e99-4bb1-91d1-4a958833c1b3"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b418d369-6359-42c5-86a8-83a03adfba79"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c9fa414b-f4e1-42b0-be96-048219565e48"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d6c82d21-ba73-4c95-a1c3-9528faf16488"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e0f2f000-0150-45a7-af7c-765fa3135e9f"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f599030a-3047-470c-b4a1-ffe00688040e"));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "Curruncies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameArr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curruncies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameArr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "paymentWays",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameArr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paymentWays", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AdminSettings",
                columns: new[] { "Id", "CurrId", "EmailNotifications", "GamsDefualtPreviewUrl", "HomePageVedioUrl", "LangId", "MoviesDefualtPreviewUrl", "PaymentwayId", "PlatFormNAme", "PushNotifications", "SmsNotifications", "SupporEmail", "TVShowUrl" },
                values: new object[] { new Guid("7ee21026-cf50-4094-abea-e260007e4229"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(2579), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3102) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3907), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3908) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3860), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3861) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3866), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3866) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3873), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3873) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3878), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3878) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3884), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3884) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3889), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3889) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3894), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3894) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3898), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3899) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3903), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3903) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3692), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3693) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3911), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3912) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3703), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3703) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3915), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3915) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3707), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3707) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3919), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3919) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3711), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3712) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3726), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3726) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3741), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3741) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3745), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3745) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3750), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3750) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3830), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3830) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3836), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3837) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3841), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3841) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3844), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3845) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3848), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3848) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3853), new DateTime(2025, 11, 25, 11, 47, 4, 20, DateTimeKind.Utc).AddTicks(3853) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(3982), new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(4464) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(5070), new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(5071) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(5075), new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(5078), new DateTime(2025, 11, 25, 11, 47, 4, 17, DateTimeKind.Utc).AddTicks(5079) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(5479), new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(5990) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6517), new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6518) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6522), new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6523) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6529), new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6530) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6532), new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6532) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6544), new DateTime(2025, 11, 25, 11, 47, 4, 21, DateTimeKind.Utc).AddTicks(6544) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("0f898561-723a-46c0-9873-1eeb2c62e829"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("4e794f37-7a81-494f-9582-7d5863855a18"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("5843dbcb-0bd1-4045-a468-e7a155c72e6b"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("68960732-aca3-4db8-b422-17fe910a3bf8"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("7e9853c0-3b02-4c72-b4c4-eaa2cd271a7e"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("85b552db-1ca5-44c3-8b93-724c2fee08cf"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("94897e2b-0258-4804-910e-1f9bc4450c14"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("996bcad0-f59e-435b-8b18-a644fe691e77"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("ad1936bd-7e99-4bb1-91d1-4a958833c1b3"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("b418d369-6359-42c5-86a8-83a03adfba79"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("c9fa414b-f4e1-42b0-be96-048219565e48"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("d6c82d21-ba73-4c95-a1c3-9528faf16488"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("e0f2f000-0150-45a7-af7c-765fa3135e9f"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("f599030a-3047-470c-b4a1-ffe00688040e"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 24, DateTimeKind.Utc).AddTicks(7919));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(1797));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(2971));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(2988));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(2991));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(3013));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(3014));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(3016));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 47, 4, 25, DateTimeKind.Utc).AddTicks(3017));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 11, 47, 3, 670, DateTimeKind.Utc).AddTicks(5814));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 11, 47, 3, 670, DateTimeKind.Utc).AddTicks(6551));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 11, 47, 3, 670, DateTimeKind.Utc).AddTicks(6561));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOxaqjYF3UoAWhmZhn97HUYok88S4tHQZVBQbR6Sd/8GdzWE/vKXFV2xJ3MK33AE6A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFLlbi82r/xgwzVGNfcm1f+fXKiXdOypsKbiGpPuAlrCccorBqE7L+sM6Ll0wsKd+Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOxaqjYF3UoAWhmZhn97HUYok88S4tHQZVBQbR6Sd/8GdzWE/vKXFV2xJ3MK33AE6A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOxaqjYF3UoAWhmZhn97HUYok88S4tHQZVBQbR6Sd/8GdzWE/vKXFV2xJ3MK33AE6A==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFLlbi82r/xgwzVGNfcm1f+fXKiXdOypsKbiGpPuAlrCccorBqE7L+sM6Ll0wsKd+Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFLlbi82r/xgwzVGNfcm1f+fXKiXdOypsKbiGpPuAlrCccorBqE7L+sM6Ll0wsKd+Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFLlbi82r/xgwzVGNfcm1f+fXKiXdOypsKbiGpPuAlrCccorBqE7L+sM6Ll0wsKd+Q==");
        }
    }
}
