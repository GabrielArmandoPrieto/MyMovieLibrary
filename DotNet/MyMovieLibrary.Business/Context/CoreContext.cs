using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class CoreContext : DbContext
{
    public CoreContext(DbContextOptions<CoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bookmark> Bookmarks { get; set; }

    public virtual DbSet<BookmarksTag> BookmarksTags { get; set; }

    public virtual DbSet<CastAndCrew> CastAndCrews { get; set; }

    public virtual DbSet<CastAndCrewSpecsByLanguage> CastAndCrewSpecsByLanguages { get; set; }

    public virtual DbSet<CountriesSpecsByLanguage> CountriesSpecsByLanguages { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<GendersSpecsByLanguage> GendersSpecsByLanguages { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<GenresSpecsByLanguage> GenresSpecsByLanguages { get; set; }

    public virtual DbSet<JobsDudoso> JobsDudosos { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<MediaType> MediaTypes { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<MoviesCast> MoviesCasts { get; set; }

    public virtual DbSet<MoviesCrew> MoviesCrews { get; set; }

    public virtual DbSet<MoviesSpecsByLanguage> MoviesSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeries> TvSeries { get; set; }

    public virtual DbSet<TvSeriesCast> TvSeriesCasts { get; set; }

    public virtual DbSet<TvSeriesCrew> TvSeriesCrews { get; set; }

    public virtual DbSet<TvSeriesEpisode> TvSeriesEpisodes { get; set; }

    public virtual DbSet<TvSeriesEpisodeSpecsByLanguage> TvSeriesEpisodeSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeriesSeason> TvSeriesSeasons { get; set; }

    public virtual DbSet<TvSeriesSeasonSpecsByLanguage> TvSeriesSeasonSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeriesSpecsByLanguage> TvSeriesSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeriesStatus> TvSeriesStatuses { get; set; }

    public virtual DbSet<TvSeriesStatusSpecsByLanguage> TvSeriesStatusSpecsByLanguages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasOne(d => d.IdBookmarkTagNavigation).WithMany(p => p.Bookmarks).HasConstraintName("FK_Bookmarks_BookmarksTag");

            entity.HasOne(d => d.IdCastAndCrewNavigation).WithMany(p => p.Bookmarks).HasConstraintName("FK_Bookmarks_CastAndCrew");

            entity.HasOne(d => d.IdMovieNavigation).WithMany(p => p.Bookmarks).HasConstraintName("FK_Bookmarks_Movies");

            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.Bookmarks).HasConstraintName("FK_Bookmarks_TvSeries");

            entity.HasOne(d => d.IdTvSerieEpisodeNavigation).WithMany(p => p.Bookmarks).HasConstraintName("FK_Bookmarks_TvSeriesEpisode");

            entity.HasOne(d => d.IdTvSerieSeasonNavigation).WithMany(p => p.Bookmarks).HasConstraintName("FK_Bookmarks_TvSeriesSeason");
        });

        modelBuilder.Entity<CastAndCrew>(entity =>
        {
            entity.HasOne(d => d.IdGenderNavigation).WithMany(p => p.CastAndCrews)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CastAndCrew_Genders");
        });

        modelBuilder.Entity<CastAndCrewSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdCastAndCrewNavigation).WithMany(p => p.CastAndCrewSpecsByLanguages).HasConstraintName("FK_CastAndCrewSpecsByLanguage_CastAndCrew");

            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.CastAndCrewSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CastAndCrewSpecsByLanguage_Languages");
        });

        modelBuilder.Entity<CountriesSpecsByLanguage>(entity =>
        {
            entity.HasKey(e => new { e.IdCountry, e.IdLanguage }).HasName("PK_Countries");

            entity.HasOne(d => d.IdCountryNavigation).WithMany(p => p.CountriesSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CountriesSpecsByLanguage_Countries");

            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.CountriesSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Countries_Languages");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.IdCountry).HasName("PK_Countries_1");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(e => e.IdDepartment).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.HasKey(e => e.IdGender).HasName("PK_Genders_1");
        });

        modelBuilder.Entity<GendersSpecsByLanguage>(entity =>
        {
            entity.HasKey(e => new { e.IdGender, e.IdLanguage }).HasName("PK_Genders");

            entity.HasOne(d => d.IdGenderNavigation).WithMany(p => p.GendersSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GendersSpecsByLanguage_Genders");

            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.GendersSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Genders_Languages");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.IdGenre).HasName("PK_GenresUS");
        });

        modelBuilder.Entity<GenresSpecsByLanguage>(entity =>
        {
            entity.HasKey(e => new { e.IdGenre, e.IdLanguage }).HasName("PK_Genres");

            entity.HasOne(d => d.IdGenreNavigation).WithMany(p => p.GenresSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GenresSpecsByLanguage_Genres");

            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.GenresSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Genres_Genres");
        });

        modelBuilder.Entity<JobsDudoso>(entity =>
        {
            entity.HasKey(e => e.IdJob).HasName("PK_Jobs");
        });

        modelBuilder.Entity<MediaType>(entity =>
        {
            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.MediaTypes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MediaTypes_Languages");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasMany(d => d.IdCountries).WithMany(p => p.IdMovies)
                .UsingEntity<Dictionary<string, object>>(
                    "MoviesCountry",
                    r => r.HasOne<Country>().WithMany()
                        .HasForeignKey("IdCountry")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MoviesCountry_Countries"),
                    l => l.HasOne<Movie>().WithMany()
                        .HasForeignKey("IdMovie")
                        .HasConstraintName("FK_MoviesCountries_Movies"),
                    j =>
                    {
                        j.HasKey("IdMovie", "IdCountry").HasName("PK_MoviesCountries");
                        j.ToTable("MoviesCountry");
                    });

            entity.HasMany(d => d.IdGenres).WithMany(p => p.IdMovies)
                .UsingEntity<Dictionary<string, object>>(
                    "MoviesGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("IdGenre")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MoviesGenre_GenresUS"),
                    l => l.HasOne<Movie>().WithMany()
                        .HasForeignKey("IdMovie")
                        .HasConstraintName("FK_MoviesGenre_Movies"),
                    j =>
                    {
                        j.HasKey("IdMovie", "IdGenre");
                        j.ToTable("MoviesGenre");
                    });
        });

        modelBuilder.Entity<MoviesCast>(entity =>
        {
            entity.HasOne(d => d.IdCastAndCrewNavigation).WithMany(p => p.MoviesCasts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MoviesCast_CastAndCrew");

            entity.HasOne(d => d.IdMovieNavigation).WithMany(p => p.MoviesCasts).HasConstraintName("FK_MoviesCast_Movies");
        });

        modelBuilder.Entity<MoviesCrew>(entity =>
        {
            entity.HasOne(d => d.IdCastAndCrewNavigation).WithMany(p => p.MoviesCrews)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MoviesCrew_CastAndCrew");

            entity.HasOne(d => d.IdDepartmentNavigation).WithMany(p => p.MoviesCrews)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MoviesCrew_Departments");

            entity.HasOne(d => d.IdMovieNavigation).WithMany(p => p.MoviesCrews).HasConstraintName("FK_MoviesCrew_Movies");
        });

        modelBuilder.Entity<MoviesSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.MoviesSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MoviesSpecsByLanguage_Languages");

            entity.HasOne(d => d.IdMovieNavigation).WithMany(p => p.MoviesSpecsByLanguages).HasConstraintName("FK_MoviesSpecsByLanguage_Movies");
        });

        modelBuilder.Entity<TvSeries>(entity =>
        {
            entity.HasOne(d => d.IdTvSerieStatusNavigation).WithMany(p => p.TvSeries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeries_TvSeriesStatus");

            entity.HasMany(d => d.IdGenres).WithMany(p => p.IdTvSeries)
                .UsingEntity<Dictionary<string, object>>(
                    "TvSeriesGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("IdGenre")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TvSeriesGenre_Genres"),
                    l => l.HasOne<TvSeries>().WithMany()
                        .HasForeignKey("IdTvSerie")
                        .HasConstraintName("FK_TvSeriesGenre_TvSeries"),
                    j =>
                    {
                        j.HasKey("IdTvSerie", "IdGenre");
                        j.ToTable("TvSeriesGenre");
                    });
        });

        modelBuilder.Entity<TvSeriesCast>(entity =>
        {
            entity.HasOne(d => d.IdCastAndCrewNavigation).WithMany(p => p.TvSeriesCasts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesCast_CastAndCrew");

            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.TvSeriesCasts).HasConstraintName("FK_TvSeriesCast_TvSeries");
        });

        modelBuilder.Entity<TvSeriesCrew>(entity =>
        {
            entity.HasOne(d => d.IdCastAndCrewNavigation).WithMany(p => p.TvSeriesCrews)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesCrew_CastAndCrew1");

            entity.HasOne(d => d.IdDepartmentNavigation).WithMany(p => p.TvSeriesCrews)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesCrew_CastAndCrew");

            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.TvSeriesCrews).HasConstraintName("FK_TvSeriesCrew_TvSeries");
        });

        modelBuilder.Entity<TvSeriesEpisode>(entity =>
        {
            entity.HasOne(d => d.IdTvSerieSeasonNavigation).WithMany(p => p.TvSeriesEpisodes).HasConstraintName("FK_TvSeriesEpisode_TvSeriesSeason");

            entity.HasMany(d => d.IdTvSerieCrews).WithMany(p => p.IdTvSerieEpisodes)
                .UsingEntity<Dictionary<string, object>>(
                    "TvSeriesEpisodeCrew",
                    r => r.HasOne<TvSeriesCrew>().WithMany()
                        .HasForeignKey("IdTvSerieCrew")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TvSeriesEpisodeCrew_TvSeriesCrew"),
                    l => l.HasOne<TvSeriesEpisode>().WithMany()
                        .HasForeignKey("IdTvSerieEpisode")
                        .HasConstraintName("FK_TvSeriesEpisodeCrew_TvSeriesEpisode"),
                    j =>
                    {
                        j.HasKey("IdTvSerieEpisode", "IdTvSerieCrew");
                        j.ToTable("TvSeriesEpisodeCrew");
                        j.HasIndex(new[] { "IdTvSerieCrew" }, "IX_TvSeriesEpisodeCrew_IdTvSerieCrew");
                    });

            entity.HasMany(d => d.IdTvSeriesCasts).WithMany(p => p.IdTvSerieEpisodes)
                .UsingEntity<Dictionary<string, object>>(
                    "TvSeriesEpisodeCast",
                    r => r.HasOne<TvSeriesCast>().WithMany()
                        .HasForeignKey("IdTvSeriesCast")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TvSeriesEpisodeCast_TvSeriesCast"),
                    l => l.HasOne<TvSeriesEpisode>().WithMany()
                        .HasForeignKey("IdTvSerieEpisode")
                        .HasConstraintName("FK_TvSeriesEpisodeCast_TvSeriesEpisode"),
                    j =>
                    {
                        j.HasKey("IdTvSerieEpisode", "IdTvSeriesCast");
                        j.ToTable("TvSeriesEpisodeCast");
                        j.HasIndex(new[] { "IdTvSeriesCast" }, "IX_TvSeriesEpisodeCast_IdTvSeriesCast");
                    });

            entity.HasMany(d => d.IdTvSeriesCastsNavigation).WithMany(p => p.IdTvSerieEpisodesNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "TvSeriesEpisodeGuestStar",
                    r => r.HasOne<TvSeriesCast>().WithMany()
                        .HasForeignKey("IdTvSeriesCast")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TvSeriesGuestStar_TvSeriesCast"),
                    l => l.HasOne<TvSeriesEpisode>().WithMany()
                        .HasForeignKey("IdTvSerieEpisode")
                        .HasConstraintName("FK_TvSeriesGuestStar_TvSeriesEpisode"),
                    j =>
                    {
                        j.HasKey("IdTvSerieEpisode", "IdTvSeriesCast").HasName("PK_TvSeriesGuestStar");
                        j.ToTable("TvSeriesEpisodeGuestStar");
                    });
        });

        modelBuilder.Entity<TvSeriesEpisodeSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.TvSeriesEpisodeSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesEpisodeSpecsByLanguage_Languages");

            entity.HasOne(d => d.IdTvSerieEpisodeNavigation).WithMany(p => p.TvSeriesEpisodeSpecsByLanguages).HasConstraintName("FK_TvSeriesEpisodeSpecsByLanguage_TvSeriesEpisode");
        });

        modelBuilder.Entity<TvSeriesSeason>(entity =>
        {
            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.TvSeriesSeasons).HasConstraintName("FK_TvSeriesSeason_TvSeries");
        });

        modelBuilder.Entity<TvSeriesSeasonSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.TvSeriesSeasonSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesSeasonSpecsByLanguage_Languages");

            entity.HasOne(d => d.IdTvSerieSeasonNavigation).WithMany(p => p.TvSeriesSeasonSpecsByLanguages).HasConstraintName("FK_TvSeriesSeasonSpecsByLanguage_TvSeriesSeason");
        });

        modelBuilder.Entity<TvSeriesSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.TvSeriesSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesSpecsByLanguage_Languages");

            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.TvSeriesSpecsByLanguages).HasConstraintName("FK_TvSeriesSpecsByLanguage_TvSeriesSpecsByLanguage");
        });

        modelBuilder.Entity<TvSeriesStatus>(entity =>
        {
            entity.HasKey(e => e.IdTvSerieStatus).HasName("PK_TvSerieStatus");
        });

        modelBuilder.Entity<TvSeriesStatusSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdLanguageNavigation).WithMany(p => p.TvSeriesStatusSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesStatusSpecsByLanguage_Languages");

            entity.HasOne(d => d.IdTvSerieStatusNavigation).WithMany(p => p.TvSeriesStatusSpecsByLanguages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TvSeriesStatusSpecsByLanguage_TvSeriesStatus");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
