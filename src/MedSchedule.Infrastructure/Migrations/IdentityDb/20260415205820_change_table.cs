using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedSchedule.Infrastructure.Migrations.IdentityDb
{
    /// <inheritdoc />
    public partial class change_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fK_AspNetRoleClaims_AspNetRoles_roleId",
                schema: "identity",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "fK_AspNetUserClaims_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "fK_AspNetUserLogins_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "fK_AspNetUserRoles_AspNetRoles_roleId",
                schema: "identity",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "fK_AspNetUserRoles_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "fK_AspNetUserTokens_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "pK_refreshTokens",
                schema: "identity",
                table: "refreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetUserTokens",
                schema: "identity",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetUsers",
                schema: "identity",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetUserRoles",
                schema: "identity",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetUserLogins",
                schema: "identity",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetUserClaims",
                schema: "identity",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetRoles",
                schema: "identity",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "pK_AspNetRoleClaims",
                schema: "identity",
                table: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "refreshTokens",
                schema: "identity",
                newName: "RefreshTokens",
                newSchema: "identity");

            migrationBuilder.RenameColumn(
                name: "userId",
                schema: "identity",
                table: "RefreshTokens",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "token",
                schema: "identity",
                table: "RefreshTokens",
                newName: "Token");

            migrationBuilder.RenameColumn(
                name: "revoked",
                schema: "identity",
                table: "RefreshTokens",
                newName: "Revoked");

            migrationBuilder.RenameColumn(
                name: "expiration",
                schema: "identity",
                table: "RefreshTokens",
                newName: "Expiration");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "identity",
                table: "RefreshTokens",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "value",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "name",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "loginProvider",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "LoginProvider");

            migrationBuilder.RenameColumn(
                name: "userId",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "userName",
                schema: "identity",
                table: "AspNetUsers",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "twoFactorEnabled",
                schema: "identity",
                table: "AspNetUsers",
                newName: "TwoFactorEnabled");

            migrationBuilder.RenameColumn(
                name: "securityStamp",
                schema: "identity",
                table: "AspNetUsers",
                newName: "SecurityStamp");

            migrationBuilder.RenameColumn(
                name: "phoneNumberConfirmed",
                schema: "identity",
                table: "AspNetUsers",
                newName: "PhoneNumberConfirmed");

            migrationBuilder.RenameColumn(
                name: "phoneNumber",
                schema: "identity",
                table: "AspNetUsers",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "passwordHash",
                schema: "identity",
                table: "AspNetUsers",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "normalizedUserName",
                schema: "identity",
                table: "AspNetUsers",
                newName: "NormalizedUserName");

            migrationBuilder.RenameColumn(
                name: "normalizedEmail",
                schema: "identity",
                table: "AspNetUsers",
                newName: "NormalizedEmail");

            migrationBuilder.RenameColumn(
                name: "lockoutEnd",
                schema: "identity",
                table: "AspNetUsers",
                newName: "LockoutEnd");

            migrationBuilder.RenameColumn(
                name: "lockoutEnabled",
                schema: "identity",
                table: "AspNetUsers",
                newName: "LockoutEnabled");

            migrationBuilder.RenameColumn(
                name: "fullName",
                schema: "identity",
                table: "AspNetUsers",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "emailConfirmed",
                schema: "identity",
                table: "AspNetUsers",
                newName: "EmailConfirmed");

            migrationBuilder.RenameColumn(
                name: "email",
                schema: "identity",
                table: "AspNetUsers",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "concurrencyStamp",
                schema: "identity",
                table: "AspNetUsers",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "accessFailedCount",
                schema: "identity",
                table: "AspNetUsers",
                newName: "AccessFailedCount");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "identity",
                table: "AspNetUsers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "roleId",
                schema: "identity",
                table: "AspNetUserRoles",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "userId",
                schema: "identity",
                table: "AspNetUserRoles",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "iX_AspNetUserRoles_roleId",
                schema: "identity",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameColumn(
                name: "userId",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "providerDisplayName",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "ProviderDisplayName");

            migrationBuilder.RenameColumn(
                name: "providerKey",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "ProviderKey");

            migrationBuilder.RenameColumn(
                name: "loginProvider",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "LoginProvider");

            migrationBuilder.RenameIndex(
                name: "iX_AspNetUserLogins_userId",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameColumn(
                name: "userId",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "claimValue",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "ClaimValue");

            migrationBuilder.RenameColumn(
                name: "claimType",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "ClaimType");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "iX_AspNetUserClaims_userId",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameColumn(
                name: "normalizedName",
                schema: "identity",
                table: "AspNetRoles",
                newName: "NormalizedName");

            migrationBuilder.RenameColumn(
                name: "name",
                schema: "identity",
                table: "AspNetRoles",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "concurrencyStamp",
                schema: "identity",
                table: "AspNetRoles",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "identity",
                table: "AspNetRoles",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "roleId",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "claimValue",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "ClaimValue");

            migrationBuilder.RenameColumn(
                name: "claimType",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "ClaimType");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "iX_AspNetRoleClaims_roleId",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RefreshTokens",
                schema: "identity",
                table: "RefreshTokens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                schema: "identity",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "identity",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                schema: "identity",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                schema: "identity",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                schema: "identity",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                schema: "identity",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                schema: "identity",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                schema: "identity",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalSchema: "identity",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserClaims",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserLogins",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                schema: "identity",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalSchema: "identity",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserRoles",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserTokens",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                schema: "identity",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                schema: "identity",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RefreshTokens",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                schema: "identity",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "identity",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                schema: "identity",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                schema: "identity",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                schema: "identity",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                schema: "identity",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                schema: "identity",
                table: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "RefreshTokens",
                schema: "identity",
                newName: "refreshTokens",
                newSchema: "identity");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "identity",
                table: "refreshTokens",
                newName: "userId");

            migrationBuilder.RenameColumn(
                name: "Token",
                schema: "identity",
                table: "refreshTokens",
                newName: "token");

            migrationBuilder.RenameColumn(
                name: "Revoked",
                schema: "identity",
                table: "refreshTokens",
                newName: "revoked");

            migrationBuilder.RenameColumn(
                name: "Expiration",
                schema: "identity",
                table: "refreshTokens",
                newName: "expiration");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "identity",
                table: "refreshTokens",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Value",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "value");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "LoginProvider",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "loginProvider");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "identity",
                table: "AspNetUserTokens",
                newName: "userId");

            migrationBuilder.RenameColumn(
                name: "UserName",
                schema: "identity",
                table: "AspNetUsers",
                newName: "userName");

            migrationBuilder.RenameColumn(
                name: "TwoFactorEnabled",
                schema: "identity",
                table: "AspNetUsers",
                newName: "twoFactorEnabled");

            migrationBuilder.RenameColumn(
                name: "SecurityStamp",
                schema: "identity",
                table: "AspNetUsers",
                newName: "securityStamp");

            migrationBuilder.RenameColumn(
                name: "PhoneNumberConfirmed",
                schema: "identity",
                table: "AspNetUsers",
                newName: "phoneNumberConfirmed");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                schema: "identity",
                table: "AspNetUsers",
                newName: "phoneNumber");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                schema: "identity",
                table: "AspNetUsers",
                newName: "passwordHash");

            migrationBuilder.RenameColumn(
                name: "NormalizedUserName",
                schema: "identity",
                table: "AspNetUsers",
                newName: "normalizedUserName");

            migrationBuilder.RenameColumn(
                name: "NormalizedEmail",
                schema: "identity",
                table: "AspNetUsers",
                newName: "normalizedEmail");

            migrationBuilder.RenameColumn(
                name: "LockoutEnd",
                schema: "identity",
                table: "AspNetUsers",
                newName: "lockoutEnd");

            migrationBuilder.RenameColumn(
                name: "LockoutEnabled",
                schema: "identity",
                table: "AspNetUsers",
                newName: "lockoutEnabled");

            migrationBuilder.RenameColumn(
                name: "FullName",
                schema: "identity",
                table: "AspNetUsers",
                newName: "fullName");

            migrationBuilder.RenameColumn(
                name: "EmailConfirmed",
                schema: "identity",
                table: "AspNetUsers",
                newName: "emailConfirmed");

            migrationBuilder.RenameColumn(
                name: "Email",
                schema: "identity",
                table: "AspNetUsers",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                schema: "identity",
                table: "AspNetUsers",
                newName: "concurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "AccessFailedCount",
                schema: "identity",
                table: "AspNetUsers",
                newName: "accessFailedCount");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "identity",
                table: "AspNetUsers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                schema: "identity",
                table: "AspNetUserRoles",
                newName: "roleId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "identity",
                table: "AspNetUserRoles",
                newName: "userId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "identity",
                table: "AspNetUserRoles",
                newName: "iX_AspNetUserRoles_roleId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "userId");

            migrationBuilder.RenameColumn(
                name: "ProviderDisplayName",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "providerDisplayName");

            migrationBuilder.RenameColumn(
                name: "ProviderKey",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "providerKey");

            migrationBuilder.RenameColumn(
                name: "LoginProvider",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "loginProvider");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "identity",
                table: "AspNetUserLogins",
                newName: "iX_AspNetUserLogins_userId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "userId");

            migrationBuilder.RenameColumn(
                name: "ClaimValue",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "claimValue");

            migrationBuilder.RenameColumn(
                name: "ClaimType",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "claimType");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "identity",
                table: "AspNetUserClaims",
                newName: "iX_AspNetUserClaims_userId");

            migrationBuilder.RenameColumn(
                name: "NormalizedName",
                schema: "identity",
                table: "AspNetRoles",
                newName: "normalizedName");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "identity",
                table: "AspNetRoles",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                schema: "identity",
                table: "AspNetRoles",
                newName: "concurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "identity",
                table: "AspNetRoles",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "roleId");

            migrationBuilder.RenameColumn(
                name: "ClaimValue",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "claimValue");

            migrationBuilder.RenameColumn(
                name: "ClaimType",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "claimType");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "identity",
                table: "AspNetRoleClaims",
                newName: "iX_AspNetRoleClaims_roleId");

            migrationBuilder.AddPrimaryKey(
                name: "pK_refreshTokens",
                schema: "identity",
                table: "refreshTokens",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetUserTokens",
                schema: "identity",
                table: "AspNetUserTokens",
                columns: new[] { "userId", "loginProvider", "name" });

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetUsers",
                schema: "identity",
                table: "AspNetUsers",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetUserRoles",
                schema: "identity",
                table: "AspNetUserRoles",
                columns: new[] { "userId", "roleId" });

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetUserLogins",
                schema: "identity",
                table: "AspNetUserLogins",
                columns: new[] { "loginProvider", "providerKey" });

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetUserClaims",
                schema: "identity",
                table: "AspNetUserClaims",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetRoles",
                schema: "identity",
                table: "AspNetRoles",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pK_AspNetRoleClaims",
                schema: "identity",
                table: "AspNetRoleClaims",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fK_AspNetRoleClaims_AspNetRoles_roleId",
                schema: "identity",
                table: "AspNetRoleClaims",
                column: "roleId",
                principalSchema: "identity",
                principalTable: "AspNetRoles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fK_AspNetUserClaims_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserClaims",
                column: "userId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fK_AspNetUserLogins_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserLogins",
                column: "userId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fK_AspNetUserRoles_AspNetRoles_roleId",
                schema: "identity",
                table: "AspNetUserRoles",
                column: "roleId",
                principalSchema: "identity",
                principalTable: "AspNetRoles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fK_AspNetUserRoles_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserRoles",
                column: "userId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fK_AspNetUserTokens_AspNetUsers_userId",
                schema: "identity",
                table: "AspNetUserTokens",
                column: "userId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
