using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class ProceduraSkladowanaJakoMigracja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        CREATE OR REPLACE FUNCTION get_song_by_id(p_id INT)
        RETURNS TABLE (
            Id INT,
            Title TEXT,
            Artist TEXT,
            Language TEXT,
            BPM DOUBLE PRECISION,
            GAP DOUBLE PRECISION,
            TxtPath TEXT,
            AudioPath TEXT,
            VideoPath TEXT,
            CoverPath TEXT,
            FolderName TEXT
        )
        LANGUAGE sql
        AS $$
            SELECT
                s.Id,
                s.Title,
                s.Artist,
                s.Language,
                s.BPM,
                s.GAP,
                s.TxtPath,
                s.AudioPath,
                s.VideoPath,
                s.CoverPath,
                s.FolderName
            FROM Song s
            WHERE s.Id = p_id;
        $$;

        ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP FUNCTION IF EXISTS get_song_by_id(INT);");
        }


    }
}
