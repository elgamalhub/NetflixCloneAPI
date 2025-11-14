using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updaterole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OTPs",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"));

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") });

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 539, DateTimeKind.Utc).AddTicks(5951));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2025, 11, 14, 17, 27, 34, 539, DateTimeKind.Utc).AddTicks(6332), "Subscriber who can manage products and orders", "Subscriber" });

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 737, DateTimeKind.Utc).AddTicks(247));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 14, 17, 27, 34, 737, DateTimeKind.Utc).AddTicks(606));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 14, 17, 27, 34, 736, DateTimeKind.Utc).AddTicks(5993), "AQAAAAIAAYagAAAAEEvzzN3aL3Kw4aZjA3ZZnGs9TzREqoK++FiUDGtkVvjxmtIi/CK3bjSYmPdJ1xUtDg==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "Address", "CreatedAt", "Email", "FullName", "PasswordHash" },
                values: new object[] { "456 Subscriber Avenue, Subscriber City", new DateTime(2025, 11, 14, 17, 27, 34, 736, DateTimeKind.Utc).AddTicks(6017), "subscriber@mail.com", "Subscriber User", "AQAAAAIAAYagAAAAEJJ4vWZtJoyQqRldIrRh9yFWDUwcVtlaR5fp1BowQaknyvuYxDJKfL9q27MesiUpCg==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 17, 22, 8, 538, DateTimeKind.Utc).AddTicks(5782));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "Description", "Name" },
                values: new object[] { new DateTime(2025, 11, 14, 17, 22, 8, 538, DateTimeKind.Utc).AddTicks(6157), "Seller who can manage products and orders", "Seller" });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 11, 14, 17, 22, 8, 538, DateTimeKind.Utc).AddTicks(6159), "Customer who can browse and purchase products", "Customer" });

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 14, 17, 22, 8, 829, DateTimeKind.Utc).AddTicks(3637));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 14, 17, 22, 8, 829, DateTimeKind.Utc).AddTicks(4000));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 14, 17, 22, 8, 828, DateTimeKind.Utc).AddTicks(9444), "AQAAAAIAAYagAAAAEKj+5S0q1OZ4tlh1e3InARB/x/Ialh9LOpSVDQU4HbxIeQywx2TWVofGw7+XAUtCZw==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "Address", "CreatedAt", "Email", "FullName", "PasswordHash" },
                values: new object[] { "456 Seller Avenue, Seller City", new DateTime(2025, 11, 14, 17, 22, 8, 828, DateTimeKind.Utc).AddTicks(9473), "seller@mail.com", "Seller User", "AQAAAAIAAYagAAAAELWfagRotCSnkP9umr9Tm5S0KeKShrlKqIpcvjLjp4BLCVXWIK/xJ7Xa1pMhGpu7SQ==" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "FullName", "IsActive", "IsEmailVerified", "ModifiedAt", "PasswordHash", "PhoneNumber" },
                values: new object[] { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "789 Customer Road, Customer City", new DateTime(2025, 11, 14, 17, 22, 8, 828, DateTimeKind.Utc).AddTicks(9476), "customer@mail.com", "Customer User", true, true, null, "AQAAAAIAAYagAAAAEOT7yoH8Hsny0puB9Jkv0UAXK5xtyCB6Zow28jGOhKK81dC38eiFVsv3lwJQO6D9wg==", "+1234567892" });

            migrationBuilder.InsertData(
                table: "OTPs",
                columns: new[] { "Id", "Code", "CreatedAt", "ExpiryDate", "IsUsed", "UsedAt", "UserId" },
                values: new object[] { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), "123456", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2034, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId", "AssignedAt" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2025, 11, 14, 17, 22, 8, 829, DateTimeKind.Utc).AddTicks(4001) });
        }
    }
}
