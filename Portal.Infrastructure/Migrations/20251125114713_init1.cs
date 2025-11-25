using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminSettings",
                keyColumn: "Id",
                keyValue: new Guid("0961443d-4179-45ab-a9f3-f6eaf14fb086"));

            migrationBuilder.DeleteData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-1111-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-1111-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-2222-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-2222-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("14b283e3-88d4-44ac-a9f3-df1650920f15"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("37ab7958-4fe8-40a2-8602-6ea81d8957e8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("42cbcfb9-d443-4250-8853-ecf1b81bcaaa"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("54506361-574d-4aaf-8a5a-d231889c0ece"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("62c2cfb7-99c7-4fd3-b2c7-a5747f5204d8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("64cfacb6-9b1e-4035-b379-21c6e37b04fd"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("6fd22344-d9eb-4bd5-b9f6-bab63470f0ac"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7975faad-6114-4998-a8c6-af58cfe56114"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("999d4fab-8ca7-4222-b347-ecf8f3410476"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("a09e14c3-9218-45b5-b744-c91701fc19fb"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("c673b83a-ba95-4b32-b3d2-9f0269d09ee8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("d05063cd-8f1f-4c0e-bbd1-df2f6d92b9bf"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("e8b7058b-2c4c-4a21-a984-d86f9fe6b1c2"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f14ba5da-22a2-49ff-81df-2d7bdd347bd6"));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                values: new object[] { new Guid("0961443d-4179-45ab-a9f3-f6eaf14fb086"), new Guid("c0000000-0000-0000-0000-000000000002"), true, "https://example.com/videos/games.mp4", "https://example.com/videos/home.mp4", new Guid("a0000000-1111-0000-0000-000000000002"), "https://example.com/videos/movies.mp4", new Guid("b0000000-2222-0000-0000-000000000002"), "Netflix Clone", true, false, "support@netflixclone.com", "https://example.com/videos/tvshows.mp4" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(976), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1282) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1669), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1669) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1644), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1644) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1646), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1647) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1650), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1653), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1653) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1655), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1658), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1658) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1660), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1661) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1663), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1663) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1666), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1666) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1572), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1573) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1672), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1672) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1576), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1576) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1674), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1675) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1578), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1579) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1677), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1677) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1581), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1581) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1587), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1587) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1589), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1589) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1592), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1592) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1594), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1594) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1598), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1598) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1601), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1601) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1603), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1604) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1636), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1636) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1639), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1639) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1641), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(1642) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4134), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4431) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4711), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4711) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4713), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4713) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4799), new DateTime(2025, 11, 25, 11, 2, 23, 91, DateTimeKind.Utc).AddTicks(4799) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(6536), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(6824) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7094), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7094) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7096), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7096) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7097), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7097) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7098), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7099) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7101), new DateTime(2025, 11, 25, 11, 2, 23, 93, DateTimeKind.Utc).AddTicks(7102) });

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
                    { new Guid("14b283e3-88d4-44ac-a9f3-df1650920f15"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("37ab7958-4fe8-40a2-8602-6ea81d8957e8"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("42cbcfb9-d443-4250-8853-ecf1b81bcaaa"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("54506361-574d-4aaf-8a5a-d231889c0ece"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("62c2cfb7-99c7-4fd3-b2c7-a5747f5204d8"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("64cfacb6-9b1e-4035-b379-21c6e37b04fd"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("6fd22344-d9eb-4bd5-b9f6-bab63470f0ac"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("7975faad-6114-4998-a8c6-af58cfe56114"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("999d4fab-8ca7-4222-b347-ecf8f3410476"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("a09e14c3-9218-45b5-b744-c91701fc19fb"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("c673b83a-ba95-4b32-b3d2-9f0269d09ee8"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("d05063cd-8f1f-4c0e-bbd1-df2f6d92b9bf"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("e8b7058b-2c4c-4a21-a984-d86f9fe6b1c2"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("f14ba5da-22a2-49ff-81df-2d7bdd347bd6"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(769));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2472));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2803));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2806));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2808));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2812));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2813));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2814));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 25, 11, 2, 23, 95, DateTimeKind.Utc).AddTicks(2815));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 25, 11, 2, 22, 835, DateTimeKind.Utc).AddTicks(7368));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 25, 11, 2, 22, 836, DateTimeKind.Utc).AddTicks(6032));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 5, 11, 2, 22, 836, DateTimeKind.Utc).AddTicks(6043));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEANVf9LMLf3scm7yL5HdXkXEuge2/Ng33urLGCXxQEndb4kzWyCQRXFWvGcwL5s4xA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEANVf9LMLf3scm7yL5HdXkXEuge2/Ng33urLGCXxQEndb4kzWyCQRXFWvGcwL5s4xA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEANVf9LMLf3scm7yL5HdXkXEuge2/Ng33urLGCXxQEndb4kzWyCQRXFWvGcwL5s4xA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFteUFog6tqtQ7aUD3k8wU9Fd0hQUDpzadG6tBAui2mzE8jU6ogFROMNy7HP/8l0/Q==");
        }
    }
}
