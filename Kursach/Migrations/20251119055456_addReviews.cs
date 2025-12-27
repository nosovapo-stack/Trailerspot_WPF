using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kursach.Migrations
{
    /// <inheritdoc />
    public partial class addReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "categories",
            //    columns: table => new
            //    {
            //        id = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        name = table.Column<string>(type: "TEXT", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_categories", x => x.id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "directors",
            //    columns: table => new
            //    {
            //        id = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        name = table.Column<string>(type: "TEXT", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_directors", x => x.id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "roles",
            //    columns: table => new
            //    {
            //        id = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        name = table.Column<string>(type: "TEXT", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_roles", x => x.id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "films",
            //    columns: table => new
            //    {
            //        id = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        title = table.Column<string>(type: "TEXT", nullable: false),
            //        trailer_blob = table.Column<byte[]>(type: "BLOB", nullable: true),
            //        poster_blob = table.Column<byte[]>(type: "BLOB", nullable: true),
            //        release_date = table.Column<string>(type: "TEXT", nullable: true),
            //        category_id = table.Column<int>(type: "INTEGER", nullable: false),
            //        director_id = table.Column<int>(type: "INTEGER", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_films", x => x.id);
            //        table.ForeignKey(
            //            name: "FK_films_categories_category_id",
            //            column: x => x.category_id,
            //            principalTable: "categories",
            //            principalColumn: "id",
            //            onDelete: ReferentialAction.Restrict);
            //        table.ForeignKey(
            //            name: "FK_films_directors_director_id",
            //            column: x => x.director_id,
            //            principalTable: "directors",
            //            principalColumn: "id",
            //            onDelete: ReferentialAction.SetNull);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "users",
            //    columns: table => new
            //    {
            //        id = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        username = table.Column<string>(type: "TEXT", nullable: false),
            //        password = table.Column<string>(type: "TEXT", nullable: false),
            //        role_id = table.Column<int>(type: "INTEGER", nullable: false),
            //        created_at = table.Column<string>(type: "TEXT", nullable: true, defaultValueSql: "datetime('now')")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_users", x => x.id);
            //        table.ForeignKey(
            //            name: "FK_users_roles_role_id",
            //            column: x => x.role_id,
            //            principalTable: "roles",
            //            principalColumn: "id",
            //            onDelete: ReferentialAction.Restrict);
            //    });

            migrationBuilder.CreateTable(
                name: "reviews",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    film_id = table.Column<int>(type: "INTEGER", nullable: false),
                    user_id = table.Column<int>(type: "INTEGER", nullable: false),
                    text = table.Column<string>(type: "TEXT", nullable: false),
                    score = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reviews", x => x.id);
                    table.ForeignKey(
                        name: "FK_reviews_films_film_id",
                        column: x => x.film_id,
                        principalTable: "films",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reviews_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_categories_name",
            //    table: "categories",
            //    column: "name",
            //    unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "idx_films_category_id",
            //    table: "films",
            //    column: "category_id");

            //migrationBuilder.CreateIndex(
            //    name: "idx_films_director_id",
            //    table: "films",
            //    column: "director_id");

            migrationBuilder.CreateIndex(
                name: "idx_reviews_film_id",
                table: "reviews",
                column: "film_id");

            migrationBuilder.CreateIndex(
                name: "idx_reviews_user_id",
                table: "reviews",
                column: "user_id");

            //migrationBuilder.CreateIndex(
            //    name: "IX_roles_name",
            //    table: "roles",
            //    column: "name",
            //    unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "idx_users_role_id",
            //    table: "users",
            //    column: "role_id");

            //migrationBuilder.CreateIndex(
            //    name: "IX_users_username",
            //    table: "users",
            //    column: "username",
            //    unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reviews");

            migrationBuilder.DropTable(
                name: "films");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "directors");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
