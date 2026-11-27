using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

public partial class BeyondContext : DbContext
{
    public BeyondContext()
    {
    }

    public BeyondContext(DbContextOptions<BeyondContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bookmark> Bookmarks { get; set; }

    public virtual DbSet<BookmarksSpecsByLanguage> BookmarksSpecsByLanguages { get; set; }

    public virtual DbSet<Cd> Cds { get; set; }

    public virtual DbSet<DirectoriesBookmarksTag> DirectoriesBookmarksTags { get; set; }

    public virtual DbSet<Directory> Directories { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<MoviesBookmarksTag> MoviesBookmarksTags { get; set; }

    public virtual DbSet<MoviesSpecsByLanguage> MoviesSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeries> TvSeries { get; set; }

    public virtual DbSet<TvSeriesBookmarksTag> TvSeriesBookmarksTags { get; set; }

    public virtual DbSet<TvSeriesEpisode> TvSeriesEpisodes { get; set; }

    public virtual DbSet<TvSeriesEpisodeBookmarksTag> TvSeriesEpisodeBookmarksTags { get; set; }

    public virtual DbSet<TvSeriesEpisodeSpecsByLanguage> TvSeriesEpisodeSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeriesSeason> TvSeriesSeasons { get; set; }

    public virtual DbSet<TvSeriesSeasonBookmarksTag> TvSeriesSeasonBookmarksTags { get; set; }

    public virtual DbSet<TvSeriesSeasonSpecsByLanguage> TvSeriesSeasonSpecsByLanguages { get; set; }

    public virtual DbSet<TvSeriesSpecsByLanguage> TvSeriesSpecsByLanguages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookmarksSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdBookmarkNavigation).WithMany(p => p.BookmarksSpecsByLanguages).HasConstraintName("FK_BookmarksSpecsByLanguage_Bookmarks");
        });

        modelBuilder.Entity<Cd>(entity =>
        {
            entity.Property(e => e.Letter).IsFixedLength();
        });

        modelBuilder.Entity<DirectoriesBookmarksTag>(entity =>
        {
            entity.HasOne(d => d.IdBookmarkNavigation).WithMany(p => p.DirectoriesBookmarksTags).HasConstraintName("FK_DirectoriesBookmarksTag_Bookmarks");

            entity.HasOne(d => d.IdDirectoryNavigation).WithMany(p => p.DirectoriesBookmarksTags).HasConstraintName("FK_DirectoriesBookmarksTag_Directories");
        });

        modelBuilder.Entity<Directory>(entity =>
        {
            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_Directories_Directories");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.Property(e => e.IdMovie).ValueGeneratedNever();

            entity.HasOne(d => d.IdCdNavigation).WithMany(p => p.Movies)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Movies_CDs");

            entity.HasOne(d => d.IdDirectoryNavigation).WithMany(p => p.Movies)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Movies_Directories");
        });

        modelBuilder.Entity<MoviesBookmarksTag>(entity =>
        {
            entity.HasOne(d => d.IdBookmarkNavigation).WithMany(p => p.MoviesBookmarksTags).HasConstraintName("FK_MoviesBookmarksTag_Bookmarks");

            entity.HasOne(d => d.IdMovieNavigation).WithMany(p => p.MoviesBookmarksTags).HasConstraintName("FK_MoviesBookmarksTag_Movies");
        });

        modelBuilder.Entity<MoviesSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdMovieNavigation).WithMany(p => p.MoviesSpecsByLanguages).HasConstraintName("FK_MoviesSpecsByLanguage_Movies");
        });

        modelBuilder.Entity<TvSeries>(entity =>
        {
            entity.Property(e => e.IdTvSerie).ValueGeneratedNever();

            entity.HasOne(d => d.IdCdNavigation).WithMany(p => p.TvSeries)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TvSeries_CDs");

            entity.HasOne(d => d.IdDirectoryNavigation).WithMany(p => p.TvSeries)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TvSeries_Directories");
        });

        modelBuilder.Entity<TvSeriesBookmarksTag>(entity =>
        {
            entity.HasKey(e => e.IdBookmarkTag).HasName("PK_TvSeriesBookmarkTag");

            entity.HasOne(d => d.IdBookmarkNavigation).WithMany(p => p.TvSeriesBookmarksTags).HasConstraintName("FK_TvSeriesBookmarksTag_Bookmarks");

            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.TvSeriesBookmarksTags).HasConstraintName("FK_TvSeriesBookmarksTag_TvSeries");
        });

        modelBuilder.Entity<TvSeriesEpisode>(entity =>
        {
            entity.Property(e => e.IdTvSerieEpisode).ValueGeneratedNever();

            entity.HasOne(d => d.IdCdNavigation).WithMany(p => p.TvSeriesEpisodes)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TvSeriesEpisode_CDs");

            entity.HasOne(d => d.IdDirectoryNavigation).WithMany(p => p.TvSeriesEpisodes)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TvSeriesEpisode_Directories");
        });

        modelBuilder.Entity<TvSeriesEpisodeBookmarksTag>(entity =>
        {
            entity.HasOne(d => d.IdBookmarkNavigation).WithMany(p => p.TvSeriesEpisodeBookmarksTags).HasConstraintName("FK_TvSeriesEpisodeBookmarksTag_Bookmarks");

            entity.HasOne(d => d.IdTvSerieEpisodeNavigation).WithMany(p => p.TvSeriesEpisodeBookmarksTags).HasConstraintName("FK_TvSeriesEpisodeBookmarksTag_TvSeriesEpisode");
        });

        modelBuilder.Entity<TvSeriesEpisodeSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdTvSerieEpisodeNavigation).WithMany(p => p.TvSeriesEpisodeSpecsByLanguages).HasConstraintName("FK_TvSeriesEpisodeSpecsByLanguage_TvSeriesEpisode");
        });

        modelBuilder.Entity<TvSeriesSeason>(entity =>
        {
            entity.Property(e => e.IdTvSerieSeason).ValueGeneratedNever();

            entity.HasOne(d => d.IdCdNavigation).WithMany(p => p.TvSeriesSeasons)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TvSeriesSeason_CDs");

            entity.HasOne(d => d.IdDirectoryNavigation).WithMany(p => p.TvSeriesSeasons)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TvSeriesSeason_Directories");
        });

        modelBuilder.Entity<TvSeriesSeasonBookmarksTag>(entity =>
        {
            entity.HasOne(d => d.IdBookmarkNavigation).WithMany(p => p.TvSeriesSeasonBookmarksTags).HasConstraintName("FK_TvSeriesSeasonBookmarksTag_Bookmarks");

            entity.HasOne(d => d.IdTvSerieSeasonNavigation).WithMany(p => p.TvSeriesSeasonBookmarksTags).HasConstraintName("FK_TvSeriesSeasonBookmarksTag_TvSeriesSeason");
        });

        modelBuilder.Entity<TvSeriesSeasonSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdTvSerieSeasonNavigation).WithMany(p => p.TvSeriesSeasonSpecsByLanguages).HasConstraintName("FK_TvSeriesSeasonSpecsByLanguage_TvSeriesSeason");
        });

        modelBuilder.Entity<TvSeriesSpecsByLanguage>(entity =>
        {
            entity.HasOne(d => d.IdTvSerieNavigation).WithMany(p => p.TvSeriesSpecsByLanguages).HasConstraintName("FK_TvSeriesSpecsByLanguage_TvSeries");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
