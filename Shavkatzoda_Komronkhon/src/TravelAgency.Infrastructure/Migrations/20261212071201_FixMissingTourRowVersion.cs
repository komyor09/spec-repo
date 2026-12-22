using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgency.Infrastructure.Migrations
{
    /// <summary>
    /// Колонка Tours.RowVersion (оптимистичная блокировка) была описана в модели, но ни одна
    /// из ранних миграций её не создавала: на чистой базе любая запись тура падала с
    /// «Invalid column name 'RowVersion'». Добавляем колонку, если её ещё нет
    /// (в базах, где её добавили вручную, миграция ничего не меняет).
    /// </summary>
    public partial class FixMissingTourRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF COL_LENGTH(N'dbo.Tours', N'RowVersion') IS NULL " +
                "ALTER TABLE [dbo].[Tours] ADD [RowVersion] rowversion NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Колонка является частью модели — откат её не удаляет.
        }
    }
}
