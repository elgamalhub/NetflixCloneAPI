using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 22, 8, 15, 293, DateTimeKind.Utc).AddTicks(1342));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 22, 8, 15, 293, DateTimeKind.Utc).AddTicks(1930));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 22, 8, 15, 293, DateTimeKind.Utc).AddTicks(1932));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 12, 22, 8, 15, 582, DateTimeKind.Utc).AddTicks(7274));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 12, 22, 8, 15, 582, DateTimeKind.Utc).AddTicks(7692));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 12, 22, 8, 15, 582, DateTimeKind.Utc).AddTicks(7695));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 12, 22, 8, 15, 582, DateTimeKind.Utc).AddTicks(642), "AQAAAAIAAYagAAAAECKitR6LyKlutxbBkuyo7sfpus+eA4m1nhZZDsFbdnxA1M5o/n8o6dPMsFelLRhZpw==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 12, 22, 8, 15, 582, DateTimeKind.Utc).AddTicks(680), "AQAAAAIAAYagAAAAEFq6tSubWwZxo+DcGIylU7N3ik1y5ADMI9y696IE/vO5FCi2J9Pro3ip68exTLtDEg==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 12, 22, 8, 15, 582, DateTimeKind.Utc).AddTicks(683), "AQAAAAIAAYagAAAAEJtKDYH+EEJ66yNDH4rEIZNZf09Gi+RQTFMp02fV990ya1dy9UC2QdX7Aq/Y1ull8w==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 21, 59, 12, 690, DateTimeKind.Utc).AddTicks(4573));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 21, 59, 12, 690, DateTimeKind.Utc).AddTicks(4956));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 12, 21, 59, 12, 690, DateTimeKind.Utc).AddTicks(4958));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 12, 21, 59, 12, 960, DateTimeKind.Utc).AddTicks(2484));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 12, 21, 59, 12, 960, DateTimeKind.Utc).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                column: "AssignedAt",
                value: new DateTime(2025, 11, 12, 21, 59, 12, 960, DateTimeKind.Utc).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 12, 21, 59, 12, 959, DateTimeKind.Utc).AddTicks(9008), "AQAAAAIAAYagAAAAEHXRPzD9vnfPzz/nKgBktwsBFDMEyZtoXKJnTFESAolMWpxUhJbnIkRMMnCH8ATCbw==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 12, 21, 59, 12, 959, DateTimeKind.Utc).AddTicks(9020), "AQAAAAIAAYagAAAAEOvLth82xDyL96EBtauHUlbnNXJKjvI3h5OgyO7lUU7SfOVibNAF9CTJsgAygphz3A==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 12, 21, 59, 12, 959, DateTimeKind.Utc).AddTicks(9022), "AQAAAAIAAYagAAAAENAcHIKZkI/Tx+QMEXiHUA1C2jk+W27s9fk+BVjV0sPUTh1Vi7+qIqCQleasOx1ZSQ==" });
        }
    }
}
