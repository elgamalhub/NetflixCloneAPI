using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addcategorytype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ContentTypeId",
                table: "Category",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(5497), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(5829) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6301), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6301) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6304), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6304) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6308), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6309) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6311), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6312) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6314), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6317), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6317) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6321), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6321) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6324), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6324) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6327), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6327) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6182), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6183) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6188), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6188) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6235), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6238), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6254), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6254) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6257), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6257) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6260), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6260) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6263), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6263) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6267), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6267) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6270), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6270) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6273), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6273) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6276), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6276) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6279), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6279) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "ContentTypeId", "CreatedAt", "UpdatedAt" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6297), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6298) });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "ContentTypeId", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000020"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6330), "أفلام ومسلسلات حركة", "Action movies & shows", "حركة", "Tv Action", new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6331) },
                    { new Guid("20000000-0000-0000-0000-000000000021"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6333), "أعمال درامية", "Drama content", "دراما", "Tv Dramas", new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6334) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6336), "أعمال كوميدية", "Comedic movies & shows", "كوميديا", "Tv Comedies", new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6337) },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6339), "أعمال إثارة", "Thriller titles", "إثارة", "Tv Thriller", new DateTime(2025, 11, 16, 13, 39, 59, 84, DateTimeKind.Utc).AddTicks(6340) }
                });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7200), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7529) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7848), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7849) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7851), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7851) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7853), new DateTime(2025, 11, 16, 13, 39, 59, 82, DateTimeKind.Utc).AddTicks(7854) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 58, 886, DateTimeKind.Utc).AddTicks(3155));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 58, 886, DateTimeKind.Utc).AddTicks(3516));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(6641));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(6996));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(1725), "AQAAAAIAAYagAAAAEG72vhol7LlQBhuECYW3tKusUEQZxxuTayU4SC8b4Ul3+nQdP7hvTgSwf3ec5xMspQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 16, 13, 39, 59, 81, DateTimeKind.Utc).AddTicks(1756), "AQAAAAIAAYagAAAAEENOveliRooD5GIqPz6QjpV+6aSjyHk4GwOVjSKTvV6s7IZ6+KCpdczEN7P682QbLA==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DropColumn(
                name: "ContentTypeId",
                table: "Category");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(1984), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2315) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2686), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2687) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("12000000-0000-0000-0000-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2688), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2689) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("13000000-0000-0000-0000-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2692), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2692) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("14000000-0000-0000-0000-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2694), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2694) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("15000000-0000-0000-0000-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2696), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2696) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("16000000-0000-0000-0000-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2698), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2698) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("17000000-0000-0000-0000-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2700), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2700) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("18000000-0000-0000-0000-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2702), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2702) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("19000000-0000-0000-0000-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2704), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2705) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2642), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2643) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2646), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2646) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2648), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2648) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2651), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2651) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2664), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2664) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2666), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2666) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2668), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2668) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2670), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2670) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2673), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2674) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2675), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2676) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2677), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2678) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2680), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2680) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-00000000000e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2682), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2682) });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-00000000000f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2684), new DateTime(2025, 11, 15, 17, 46, 19, 189, DateTimeKind.Utc).AddTicks(2684) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(1646), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(1978) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2307), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2308) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2310), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2310) });

            migrationBuilder.UpdateData(
                table: "ContentType",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2312), new DateTime(2025, 11, 15, 17, 46, 19, 188, DateTimeKind.Utc).AddTicks(2312) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 18, 867, DateTimeKind.Utc).AddTicks(5276));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 18, 867, DateTimeKind.Utc).AddTicks(5909));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 19, 187, DateTimeKind.Utc).AddTicks(1115));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 15, 17, 46, 19, 187, DateTimeKind.Utc).AddTicks(1503));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 186, DateTimeKind.Utc).AddTicks(5730), "AQAAAAIAAYagAAAAECaUvsKkEWGxBENM2rYANGbXYEoiLNjewTRDz4omhwek51oDMGV0vsIKTk/Kye3u0Q==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 15, 17, 46, 19, 186, DateTimeKind.Utc).AddTicks(5757), "AQAAAAIAAYagAAAAEPJGjVTzzH+9WKXL0R6fWZ5zfc3DLwZUGC1qDf9XM4HDfPsrD9C5xMfBIgurhnyIFQ==" });
        }
    }
}
