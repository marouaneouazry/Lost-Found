using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projet_dotnet.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "LostItems",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "LostItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TrainId",
                table: "LostItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "LostItems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "FoundItems",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrainId",
                table: "FoundItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "FoundItems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FoundItemID = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_FoundItems_FoundItemID",
                        column: x => x.FoundItemID,
                        principalTable: "FoundItems",
                        principalColumn: "FoundItemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemImages",
                columns: table => new
                {
                    ItemImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LostItemID = table.Column<int>(type: "int", nullable: true),
                    FoundItemID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemImages", x => x.ItemImageId);
                    table.ForeignKey(
                        name: "FK_ItemImages_FoundItems_FoundItemID",
                        column: x => x.FoundItemID,
                        principalTable: "FoundItems",
                        principalColumn: "FoundItemID");
                    table.ForeignKey(
                        name: "FK_ItemImages_LostItems_LostItemID",
                        column: x => x.LostItemID,
                        principalTable: "LostItems",
                        principalColumn: "LostItemID");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trains",
                columns: table => new
                {
                    TrainId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartureCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ArrivalCity = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trains", x => x.TrainId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LostItems_ApplicationUserId",
                table: "LostItems",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LostItems_TrainId",
                table: "LostItems",
                column: "TrainId");

            migrationBuilder.CreateIndex(
                name: "IX_LostItems_UserId",
                table: "LostItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FoundItems_ApplicationUserId",
                table: "FoundItems",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FoundItems_TrainId",
                table: "FoundItems",
                column: "TrainId");

            migrationBuilder.CreateIndex(
                name: "IX_FoundItems_UserId",
                table: "FoundItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_FoundItemID",
                table: "Bookings",
                column: "FoundItemID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemImages_FoundItemID",
                table: "ItemImages",
                column: "FoundItemID");

            migrationBuilder.CreateIndex(
                name: "IX_ItemImages_LostItemID",
                table: "ItemImages",
                column: "LostItemID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FoundItems_AspNetUsers_ApplicationUserId",
                table: "FoundItems",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FoundItems_AspNetUsers_UserId",
                table: "FoundItems",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FoundItems_Trains_TrainId",
                table: "FoundItems",
                column: "TrainId",
                principalTable: "Trains",
                principalColumn: "TrainId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LostItems_AspNetUsers_ApplicationUserId",
                table: "LostItems",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LostItems_AspNetUsers_UserId",
                table: "LostItems",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LostItems_Trains_TrainId",
                table: "LostItems",
                column: "TrainId",
                principalTable: "Trains",
                principalColumn: "TrainId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoundItems_AspNetUsers_ApplicationUserId",
                table: "FoundItems");

            migrationBuilder.DropForeignKey(
                name: "FK_FoundItems_AspNetUsers_UserId",
                table: "FoundItems");

            migrationBuilder.DropForeignKey(
                name: "FK_FoundItems_Trains_TrainId",
                table: "FoundItems");

            migrationBuilder.DropForeignKey(
                name: "FK_LostItems_AspNetUsers_ApplicationUserId",
                table: "LostItems");

            migrationBuilder.DropForeignKey(
                name: "FK_LostItems_AspNetUsers_UserId",
                table: "LostItems");

            migrationBuilder.DropForeignKey(
                name: "FK_LostItems_Trains_TrainId",
                table: "LostItems");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "ItemImages");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Trains");

            migrationBuilder.DropIndex(
                name: "IX_LostItems_ApplicationUserId",
                table: "LostItems");

            migrationBuilder.DropIndex(
                name: "IX_LostItems_TrainId",
                table: "LostItems");

            migrationBuilder.DropIndex(
                name: "IX_LostItems_UserId",
                table: "LostItems");

            migrationBuilder.DropIndex(
                name: "IX_FoundItems_ApplicationUserId",
                table: "FoundItems");

            migrationBuilder.DropIndex(
                name: "IX_FoundItems_TrainId",
                table: "FoundItems");

            migrationBuilder.DropIndex(
                name: "IX_FoundItems_UserId",
                table: "FoundItems");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "LostItems");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "LostItems");

            migrationBuilder.DropColumn(
                name: "TrainId",
                table: "LostItems");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "LostItems");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "FoundItems");

            migrationBuilder.DropColumn(
                name: "TrainId",
                table: "FoundItems");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "FoundItems");
        }
    }
}
