using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CodeValues",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeValue = table.Column<int>(type: "int", nullable: false),
                    CodeSet = table.Column<int>(type: "int", nullable: false),
                    CodeValueDisplay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeValueDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdtUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdtDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveInd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeValues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Directors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DirectorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdtUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdtDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveInd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Directors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GenreName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreateUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdtUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdtDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveInd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EffectiveDttm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDttm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserAccountStatusCv = table.Column<int>(type: "int", nullable: false),
                    UserAccountStatusCodeValueId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    LastLoginDttm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginIp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_CodeValues_UserAccountStatusCodeValueId",
                        column: x => x.UserAccountStatusCodeValueId,
                        principalTable: "CodeValues",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MovieTitle = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ImdbId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DirectorId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenreId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Overview = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PosterPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsAdult = table.Column<bool>(type: "bit", nullable: false),
                    Popularity = table.Column<double>(type: "float", nullable: false),
                    CreateUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdtUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdtDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveInd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastActive = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdtUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdtDtTm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveInd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_Users_Id",
                        column: x => x.Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberLikes",
                columns: table => new
                {
                    SourceMemberId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TargetMovieId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberLikes", x => new { x.SourceMemberId, x.TargetMovieId });
                    table.ForeignKey(
                        name: "FK_MemberLikes_Members_SourceMemberId",
                        column: x => x.SourceMemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberLikes_Movies_TargetMovieId",
                        column: x => x.TargetMovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Genres_GenreName",
                table: "Genres",
                column: "GenreName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberLikes_TargetMovieId",
                table: "MemberLikes",
                column: "TargetMovieId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_MovieTitle",
                table: "Movies",
                column: "MovieTitle",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserAccountStatusCodeValueId",
                table: "Users",
                column: "UserAccountStatusCodeValueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Directors");

            migrationBuilder.DropTable(
                name: "MemberLikes");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "CodeValues");
        }
    }
}
