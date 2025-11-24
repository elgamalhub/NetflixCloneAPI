using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class intersupop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("12f004ce-64f4-4bd0-8bfa-917e7b214f5a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2d048375-ce00-4a89-881c-d82e43a48dca"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2d2a9760-8c4c-44a0-a441-c6c864fe8f1c"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2f2f305d-f638-4e7a-ad50-c96f31b69db2"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("3a3c094a-8f6f-478a-98f3-59b231d757d7"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("4d538dc1-d387-4582-b468-01dc623ba50d"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("5772b40b-cc77-4300-bb49-52cc014a9fca"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("7d513e7e-0715-4675-b6db-a2c9a2ddf881"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9dc24255-1128-43e2-824b-e65d15b0c8f0"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b59a9c9b-4364-488f-9cc5-ef13126521b1"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("bda34135-a91b-42b2-84b4-75b29311edea"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("cf0f7e0a-d154-4cd4-9b21-bd92cfdff61b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("dda5392a-eaf5-4f2f-932a-a04946673604"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ddd789dd-d7e3-444e-8418-128791c485c3"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "MobileDownloadDevices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 226, DateTimeKind.Utc).AddTicks(9381), new DateTime(2025, 11, 24, 15, 35, 59, 226, DateTimeKind.Utc).AddTicks(9697) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(116), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(116) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(87), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(88) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(91), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(91) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(96), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(96) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(98), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(99) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(101), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(102) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(104), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(105) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(107), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(108) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(110), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(111) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(113), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(113) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(7), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(8) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(119), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(119) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(11), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(122), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(122) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(14), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(15) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(124), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(125) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(18), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(18) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(25), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(59), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(59) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(62), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(62) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(65), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(66) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(70), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(70) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(73), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(73) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(76), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(76) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(79), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(79) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(81), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(82) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(85), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(85) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(1599), new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(1932) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(2258), new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(2259) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(2261), new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(2261) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(2263), new DateTime(2025, 11, 24, 15, 35, 59, 225, DateTimeKind.Utc).AddTicks(2263) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6039), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6342) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6648), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6649) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6651), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6651) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6652), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6652) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6653), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6653) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6677), new DateTime(2025, 11, 24, 15, 35, 59, 227, DateTimeKind.Utc).AddTicks(6678) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("22f1939a-fa1f-4ba2-935a-f6c636904984"), "Google Pixel 8", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("2412a2ae-1ee4-4a29-a158-96880929693a"), "OnePlus 11", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("278b54bf-38b7-44c3-84cb-1f06c5286991"), "Xiaomi 13", new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee") },
                    { new Guid("328505fb-bd5b-478a-95fb-4204cc7931a0"), "Samsung Galaxy S23", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("36002e72-ddb3-47be-ab73-8d25fca7817b"), "iPhone 14 Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("45d73e29-63f6-48fd-99a7-74001e86fdf8"), "iPad Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("74d2bb95-9669-4c3a-b295-7fa3c8155e7a"), "iPad Pro", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("8ae843e6-309d-4106-97c9-bc0437f15e26"), "OnePlus 11", new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce") },
                    { new Guid("97217d18-2f0b-4603-bd4c-cc7d798081fe"), "iPad Pro", new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff") },
                    { new Guid("9a3ee4cf-efa6-4eda-aa4c-e3e82da34236"), "iPhone 14 Pro", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("9ee9a0ec-aa34-4345-9cf6-eed12b5a6d67"), "Samsung Galaxy S23", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("b7e84481-bf8c-4483-8799-4d0a29000b55"), "Google Pixel 8", new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") },
                    { new Guid("ba98cea4-964f-4e8d-8886-a0c3578db601"), "iPhone 14 Pro", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("f855180d-03d7-4484-afc2-2ba14256c65b"), "Xiaomi 13", new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(1516));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3360));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3883));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3886));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3888));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3896));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3897));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3899));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 35, 59, 229, DateTimeKind.Utc).AddTicks(3901));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 15, 35, 59, 25, DateTimeKind.Utc).AddTicks(8172));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 15, 35, 59, 25, DateTimeKind.Utc).AddTicks(8705));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 15, 35, 59, 25, DateTimeKind.Utc).AddTicks(8712));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEP/zslPOxtAXUmNrJq5XkveSnh+ywnkr0aruaU5Noy1wlFEFkATRxDh9HzB5BPAyDA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAhNzz6i3NjXDKUU+lzI70Ejjp8sd739g6mP8bT83I/3AyzVvoU5FYnNfu8VDVngfQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEP/zslPOxtAXUmNrJq5XkveSnh+ywnkr0aruaU5Noy1wlFEFkATRxDh9HzB5BPAyDA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEP/zslPOxtAXUmNrJq5XkveSnh+ywnkr0aruaU5Noy1wlFEFkATRxDh9HzB5BPAyDA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAhNzz6i3NjXDKUU+lzI70Ejjp8sd739g6mP8bT83I/3AyzVvoU5FYnNfu8VDVngfQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAhNzz6i3NjXDKUU+lzI70Ejjp8sd739g6mP8bT83I/3AyzVvoU5FYnNfu8VDVngfQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAhNzz6i3NjXDKUU+lzI70Ejjp8sd739g6mP8bT83I/3AyzVvoU5FYnNfu8VDVngfQ==");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDownloadDevices_UserId",
                table: "MobileDownloadDevices",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MobileDownloadDevices_UserId",
                table: "MobileDownloadDevices");

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("22f1939a-fa1f-4ba2-935a-f6c636904984"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("2412a2ae-1ee4-4a29-a158-96880929693a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("278b54bf-38b7-44c3-84cb-1f06c5286991"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("328505fb-bd5b-478a-95fb-4204cc7931a0"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("36002e72-ddb3-47be-ab73-8d25fca7817b"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("45d73e29-63f6-48fd-99a7-74001e86fdf8"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("74d2bb95-9669-4c3a-b295-7fa3c8155e7a"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("8ae843e6-309d-4106-97c9-bc0437f15e26"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("97217d18-2f0b-4603-bd4c-cc7d798081fe"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9a3ee4cf-efa6-4eda-aa4c-e3e82da34236"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("9ee9a0ec-aa34-4345-9cf6-eed12b5a6d67"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("b7e84481-bf8c-4483-8799-4d0a29000b55"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("ba98cea4-964f-4e8d-8886-a0c3578db601"));

            migrationBuilder.DeleteData(
                table: "MobileDownloadDevices",
                keyColumn: "Id",
                keyValue: new Guid("f855180d-03d7-4484-afc2-2ba14256c65b"));

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MobileDownloadDevices");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(6540), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(6892) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7376), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7377) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7343), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7344) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7347), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7347) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7352), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7352) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7355), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7356) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7358), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7359) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7362), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7363) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7366), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7366) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7369), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7370) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7373), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7373) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7244), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7245) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7380), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7380) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7249), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7250) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7383), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7384) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7253), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7253) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7387), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7387) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7257), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7257) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7266), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7266) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7269), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7270) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7273), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7273) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7315), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7321), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7322) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7325), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7326) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7329), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7329) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7332), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7333) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7336), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7336) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7340), new DateTime(2025, 11, 24, 15, 30, 17, 534, DateTimeKind.Utc).AddTicks(7340) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4104), new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4494) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4891), new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4892) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4894), new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4896) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4929), new DateTime(2025, 11, 24, 15, 30, 17, 532, DateTimeKind.Utc).AddTicks(4930) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(3457), new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4118), new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4119) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4121), new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4122), new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4123) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4124), new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4124) });

            migrationBuilder.UpdateData(
                table: "Emotion",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4129), new DateTime(2025, 11, 24, 15, 30, 17, 535, DateTimeKind.Utc).AddTicks(4130) });

            migrationBuilder.InsertData(
                table: "MobileDownloadDevices",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("12f004ce-64f4-4bd0-8bfa-917e7b214f5a"), "OnePlus 11" },
                    { new Guid("2d048375-ce00-4a89-881c-d82e43a48dca"), "OnePlus 11" },
                    { new Guid("2d2a9760-8c4c-44a0-a441-c6c864fe8f1c"), "Google Pixel 8" },
                    { new Guid("2f2f305d-f638-4e7a-ad50-c96f31b69db2"), "Samsung Galaxy S23" },
                    { new Guid("3a3c094a-8f6f-478a-98f3-59b231d757d7"), "Xiaomi 13" },
                    { new Guid("4d538dc1-d387-4582-b468-01dc623ba50d"), "iPhone 14 Pro" },
                    { new Guid("5772b40b-cc77-4300-bb49-52cc014a9fca"), "Google Pixel 8" },
                    { new Guid("7d513e7e-0715-4675-b6db-a2c9a2ddf881"), "Xiaomi 13" },
                    { new Guid("9dc24255-1128-43e2-824b-e65d15b0c8f0"), "iPad Pro" },
                    { new Guid("b59a9c9b-4364-488f-9cc5-ef13126521b1"), "Samsung Galaxy S23" },
                    { new Guid("bda34135-a91b-42b2-84b4-75b29311edea"), "iPhone 14 Pro" },
                    { new Guid("cf0f7e0a-d154-4cd4-9b21-bd92cfdff61b"), "iPad Pro" },
                    { new Guid("dda5392a-eaf5-4f2f-932a-a04946673604"), "iPhone 14 Pro" },
                    { new Guid("ddd789dd-d7e3-444e-8418-128791c485c3"), "Samsung Galaxy S23" }
                });

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111112"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2486));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2946));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2949));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333334"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2952));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2963));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2964));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555556"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2965));

            migrationBuilder.UpdateData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555557"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 24, 15, 30, 17, 537, DateTimeKind.Utc).AddTicks(2967));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 24, 15, 30, 17, 324, DateTimeKind.Utc).AddTicks(6068));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ExpirationDate",
                value: new DateTime(2026, 1, 24, 15, 30, 17, 324, DateTimeKind.Utc).AddTicks(6653));

            migrationBuilder.UpdateData(
                table: "PromoCodes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "ExpirationDate",
                value: new DateTime(2025, 12, 4, 15, 30, 17, 324, DateTimeKind.Utc).AddTicks(6660));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJU6XyN5UGIqtUJEDv49pSp/3uDrK3pXl7jUD5Zic2W+885WkTT/63NRop923M10gw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEKhFra8Tqilo7edOWQcRrCVVLLG/4bOsQfr7QWDx4/83aLppBCag4oogKnQN0YiTQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJU6XyN5UGIqtUJEDv49pSp/3uDrK3pXl7jUD5Zic2W+885WkTT/63NRop923M10gw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-ccccccccccce"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJU6XyN5UGIqtUJEDv49pSp/3uDrK3pXl7jUD5Zic2W+885WkTT/63NRop923M10gw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEKhFra8Tqilo7edOWQcRrCVVLLG/4bOsQfr7QWDx4/83aLppBCag4oogKnQN0YiTQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEKhFra8Tqilo7edOWQcRrCVVLLG/4bOsQfr7QWDx4/83aLppBCag4oogKnQN0YiTQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEKhFra8Tqilo7edOWQcRrCVVLLG/4bOsQfr7QWDx4/83aLppBCag4oogKnQN0YiTQ==");
        }
    }
}
