/****** Object:  Table [dbo].[Bookmarks]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Bookmarks](
	[IdBookmark] [int] IDENTITY(1,1) NOT NULL,
	[Notes] [varchar](2000) NOT NULL,
	[IdBookmarkTag] [tinyint] NULL,
	[IdCastAndCrew] [int] NULL,
	[IdMovie] [int] NULL,
	[IdTvSerie] [int] NULL,
	[IdTvSerieEpisode] [int] NULL,
	[IdTvSerieSeason] [int] NULL,
 CONSTRAINT [PK_Bookmarks] PRIMARY KEY CLUSTERED 
(
	[IdBookmark] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookmarksTag]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookmarksTag](
	[IdBookmarkTag] [tinyint] NOT NULL,
	[BookmarkTag] [varchar](50) NOT NULL,
 CONSTRAINT [PK_BookmarksTag] PRIMARY KEY CLUSTERED 
(
	[IdBookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CastAndCrew]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CastAndCrew](
	[IdCastAndCrew] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](150) NOT NULL,
	[Biography] [varchar](4000) NULL,
	[Birthday] [date] NULL,
	[Deathday] [date] NULL,
	[IdGender] [tinyint] NOT NULL,
	[PlaceOfBirth] [varchar](150) NULL,
	[Popularity] [real] NULL,
	[ProfileImg] [bit] NOT NULL,
	[ImdbId] [varchar](20) NULL,
	[TMDBId] [int] NULL,
 CONSTRAINT [PK_CastAndCrew] PRIMARY KEY CLUSTERED 
(
	[IdCastAndCrew] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CastAndCrewSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CastAndCrewSpecsByLanguage](
	[IdCastAndCrew] [int] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Biography] [varchar](4000) NOT NULL,
 CONSTRAINT [PK_CastAndCrewSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdCastAndCrew] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Countries]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Countries](
	[IdCountry] [tinyint] NOT NULL,
	[Iso31661] [varchar](3) NOT NULL,
	[Country] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Countries_1] PRIMARY KEY CLUSTERED 
(
	[IdCountry] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CountriesSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CountriesSpecsByLanguage](
	[IdCountry] [tinyint] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Iso31661] [varchar](3) NOT NULL,
	[Country] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Countries] PRIMARY KEY CLUSTERED 
(
	[IdCountry] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Departments]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Departments](
	[IdDepartment] [tinyint] IDENTITY(1,1) NOT NULL,
	[Department] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Departments] PRIMARY KEY CLUSTERED 
(
	[IdDepartment] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Genders]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Genders](
	[IdGender] [tinyint] NOT NULL,
	[Gender] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Genders_1] PRIMARY KEY CLUSTERED 
(
	[IdGender] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GendersSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GendersSpecsByLanguage](
	[IdGender] [tinyint] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Gender] [varchar](50) NULL,
 CONSTRAINT [PK_Genders] PRIMARY KEY CLUSTERED 
(
	[IdGender] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Genres]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Genres](
	[IdGenre] [int] IDENTITY(1,1) NOT NULL,
	[Genre] [varchar](150) NOT NULL,
	[ImdbId] [varchar](20) NULL,
	[TMDBId] [int] NULL,
 CONSTRAINT [PK_GenresUS] PRIMARY KEY CLUSTERED 
(
	[IdGenre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GenresSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GenresSpecsByLanguage](
	[IdGenre] [int] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Genre] [varchar](150) NOT NULL,
 CONSTRAINT [PK_Genres] PRIMARY KEY CLUSTERED 
(
	[IdGenre] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Languages]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Languages](
	[IdLanguage] [tinyint] NOT NULL,
	[Language] [varchar](20) NOT NULL,
 CONSTRAINT [PK_Languages] PRIMARY KEY CLUSTERED 
(
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MediaTypes]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MediaTypes](
	[IdMediaType] [tinyint] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[MediaType] [varchar](50) NOT NULL,
 CONSTRAINT [PK_MediaTypes] PRIMARY KEY CLUSTERED 
(
	[IdMediaType] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Movies]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Movies](
	[IdMovie] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](150) NOT NULL,
	[Overview] [varchar](3000) NOT NULL,
	[BackdropImg] [bit] NOT NULL,
	[PosterImg] [bit] NOT NULL,
	[Budget] [decimal](18, 0) NULL,
	[Revenue] [decimal](18, 0) NULL,
	[Runtime] [smallint] NULL,
	[ReleaseDate] [date] NOT NULL,
	[TMDBId] [int] NULL,
	[ImdbId] [varchar](20) NULL,
 CONSTRAINT [PK_Movies] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesCast]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoviesCast](
	[IdMovie] [int] NOT NULL,
	[IdCastAndCrew] [int] NOT NULL,
	[Character] [varchar](300) NOT NULL,
 CONSTRAINT [PK_MoviesCast] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC,
	[IdCastAndCrew] ASC,
	[Character] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesCountry]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoviesCountry](
	[IdMovie] [int] NOT NULL,
	[IdCountry] [tinyint] NOT NULL,
 CONSTRAINT [PK_MoviesCountries] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC,
	[IdCountry] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesCrew]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoviesCrew](
	[IdMovie] [int] NOT NULL,
	[IdCastAndCrew] [int] NOT NULL,
	[IdDepartment] [tinyint] NOT NULL,
 CONSTRAINT [PK_MoviesCrew] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC,
	[IdCastAndCrew] ASC,
	[IdDepartment] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesGenre]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoviesGenre](
	[IdMovie] [int] NOT NULL,
	[IdGenre] [int] NOT NULL,
 CONSTRAINT [PK_MoviesGenre] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC,
	[IdGenre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoviesSpecsByLanguage](
	[IdMovie] [int] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Title] [varchar](150) NULL,
	[Overview] [varchar](3000) NULL,
 CONSTRAINT [PK_MoviesSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeries]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeries](
	[IdTvSerie] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](150) NOT NULL,
	[Overview] [varchar](4000) NOT NULL,
	[backdropImg] [bit] NOT NULL,
	[PosterImg] [bit] NOT NULL,
	[IdTvSerieStatus] [tinyint] NOT NULL,
	[NumberOfEpisodes] [smallint] NULL,
	[NumberOfSeasons] [tinyint] NULL,
	[FirstAirDate] [date] NULL,
	[LastAirDate] [date] NULL,
	[ImdbId] [varchar](20) NULL,
	[TMDBId] [int] NULL,
 CONSTRAINT [PK_TvSeries] PRIMARY KEY CLUSTERED 
(
	[IdTvSerie] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesCast]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesCast](
	[IdTvSeriesCast] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerie] [int] NOT NULL,
	[IdCastAndCrew] [int] NOT NULL,
	[Character] [varchar](300) NOT NULL,
	[MainCast] [smallint] NULL,
 CONSTRAINT [PK_TvSeriesCast] PRIMARY KEY CLUSTERED 
(
	[IdTvSeriesCast] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesCrew]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesCrew](
	[IdTvSerieCrew] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerie] [int] NOT NULL,
	[IdCastAndCrew] [int] NOT NULL,
	[IdDepartment] [tinyint] NOT NULL,
 CONSTRAINT [PK_TvSeriesCrew] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieCrew] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisode]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisode](
	[IdTvSerieEpisode] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerieSeason] [int] NOT NULL,
	[Episode] [smallint] NOT NULL,
	[Title] [varchar](150) NOT NULL,
	[Overview] [varchar](4000) NOT NULL,
	[AirDate] [date] NULL,
	[EpisodeImg] [bit] NOT NULL,
	[RunTime] [smallint] NULL,
	[ImdbId] [varchar](20) NULL,
	[TMDBId] [int] NULL,
 CONSTRAINT [PK_TvSeriesEpisode] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieEpisode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisodeCast]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisodeCast](
	[IdTvSerieEpisode] [int] NOT NULL,
	[IdTvSeriesCast] [int] NOT NULL,
 CONSTRAINT [PK_TvSeriesEpisodeCast] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieEpisode] ASC,
	[IdTvSeriesCast] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisodeCrew]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisodeCrew](
	[IdTvSerieEpisode] [int] NOT NULL,
	[IdTvSerieCrew] [int] NOT NULL,
 CONSTRAINT [PK_TvSeriesEpisodeCrew] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieEpisode] ASC,
	[IdTvSerieCrew] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisodeGuestStar]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisodeGuestStar](
	[IdTvSerieEpisode] [int] NOT NULL,
	[IdTvSeriesCast] [int] NOT NULL,
 CONSTRAINT [PK_TvSeriesGuestStar] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieEpisode] ASC,
	[IdTvSeriesCast] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisodeSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage](
	[IdTvSerieEpisode] [int] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Title] [varchar](150) NULL,
	[Overview] [varchar](4000) NULL,
 CONSTRAINT [PK_TvSeriesEpisodeSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieEpisode] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesGenre]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesGenre](
	[IdTvSerie] [int] NOT NULL,
	[IdGenre] [int] NOT NULL,
 CONSTRAINT [PK_TvSeriesGenre] PRIMARY KEY CLUSTERED 
(
	[IdTvSerie] ASC,
	[IdGenre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSeason]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesSeason](
	[IdTvSerieSeason] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerie] [int] NOT NULL,
	[Season] [tinyint] NOT NULL,
	[Title] [varchar](150) NOT NULL,
	[Overview] [varchar](4000) NOT NULL,
	[AirDate] [date] NOT NULL,
	[PosterImg] [bit] NOT NULL,
 CONSTRAINT [PK_TvSeriesSeason] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieSeason] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSeasonSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesSeasonSpecsByLanguage](
	[IdTvSerieSeason] [int] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Title] [varchar](150) NULL,
	[Overview] [varchar](4000) NULL,
 CONSTRAINT [PK_TvSeriesSeasonSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieSeason] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesSpecsByLanguage](
	[IdTvSerie] [int] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Title] [varchar](150) NULL,
	[Overview] [varchar](4000) NULL,
 CONSTRAINT [PK_TvSeriesSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdTvSerie] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesStatus]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesStatus](
	[IdTvSerieStatus] [tinyint] NOT NULL,
	[TvSerieStatus] [varchar](50) NOT NULL,
 CONSTRAINT [PK_TvSerieStatus] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesStatusSpecsByLanguage]    Script Date: 11/26/2026 4:15:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesStatusSpecsByLanguage](
	[IdTvSerieStatus] [tinyint] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[TvSerieStatus] [varchar](50) NOT NULL,
 CONSTRAINT [PK_TvSeriesStatusSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieStatus] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (1, N'AD', N'Andorra')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (2, N'AE', N'United Arab Emirates')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (3, N'AF', N'Afghanistan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (4, N'AG', N'Antigua & Barbuda')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (5, N'AI', N'Anguilla')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (6, N'AL', N'Albania')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (7, N'AM', N'Armenia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (8, N'AN', N'Netherlands Antilles')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (9, N'AO', N'Angola')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (10, N'AQ', N'Antarctica')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (11, N'AR', N'Argentina')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (12, N'AS', N'American Samoa')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (13, N'AT', N'Austria')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (14, N'AU', N'Australia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (15, N'AW', N'Aruba')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (16, N'AZ', N'Azerbaijan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (17, N'BA', N'Bosnia & Herzegovina')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (18, N'BB', N'Barbados')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (19, N'BD', N'Bangladesh')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (20, N'BE', N'Belgium')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (21, N'BF', N'Burkina Faso')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (22, N'BG', N'Bulgaria')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (23, N'BH', N'Bahrain')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (24, N'BI', N'Burundi')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (25, N'BJ', N'Benin')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (26, N'BM', N'Bermuda')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (27, N'BN', N'Brunei')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (28, N'BO', N'Bolivia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (29, N'BR', N'Brazil')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (30, N'BS', N'Bahamas')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (31, N'BT', N'Bhutan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (32, N'BU', N'Burma')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (33, N'BV', N'Bouvet Island')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (34, N'BW', N'Botswana')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (35, N'BY', N'Belarus')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (36, N'BZ', N'Belize')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (37, N'CA', N'Canada')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (38, N'CC', N'Cocos (Keeling) Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (39, N'CD', N'Democratic Republic of the Congo (Kinshasa)')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (40, N'CF', N'Central African Republic')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (41, N'CG', N'Republic of the Congo (Brazzaville)')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (42, N'CH', N'Switzerland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (43, N'CI', N'Côte d’Ivoire')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (44, N'CK', N'Cook Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (45, N'CL', N'Chile')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (46, N'CM', N'Cameroon')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (47, N'CN', N'China')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (48, N'CO', N'Colombia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (49, N'CR', N'Costa Rica')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (50, N'CS', N'Serbia and Montenegro')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (51, N'CU', N'Cuba')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (52, N'CV', N'Cape Verde')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (53, N'CX', N'Christmas Island')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (54, N'CY', N'Cyprus')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (55, N'CZ', N'Czech Republic')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (56, N'DE', N'Germany')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (57, N'DJ', N'Djibouti')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (58, N'DK', N'Denmark')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (59, N'DM', N'Dominica')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (60, N'DO', N'Dominican Republic')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (61, N'DZ', N'Algeria')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (62, N'EC', N'Ecuador')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (63, N'EE', N'Estonia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (64, N'EG', N'Egypt')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (65, N'EH', N'Western Sahara')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (66, N'ER', N'Eritrea')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (67, N'ES', N'Spain')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (68, N'ET', N'Ethiopia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (69, N'FI', N'Finland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (70, N'FJ', N'Fiji')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (71, N'FK', N'Falkland Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (72, N'FM', N'Micronesia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (73, N'FO', N'Faroe Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (74, N'FR', N'France')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (75, N'GA', N'Gabon')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (76, N'GB', N'United Kingdom')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (77, N'GD', N'Grenada')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (78, N'GE', N'Georgia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (79, N'GF', N'French Guiana')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (80, N'GH', N'Ghana')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (81, N'GI', N'Gibraltar')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (82, N'GL', N'Greenland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (83, N'GM', N'Gambia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (84, N'GN', N'Guinea')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (85, N'GP', N'Guadeloupe')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (86, N'GQ', N'Equatorial Guinea')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (87, N'GR', N'Greece')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (88, N'GS', N'South Georgia & South Sandwich Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (89, N'GT', N'Guatemala')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (90, N'GU', N'Guam')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (91, N'GW', N'Guinea-Bissau')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (92, N'GY', N'Guyana')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (93, N'HK', N'Hong Kong SAR China')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (94, N'HM', N'Heard & McDonald Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (95, N'HN', N'Honduras')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (96, N'HR', N'Croatia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (97, N'HT', N'Haiti')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (98, N'HU', N'Hungary')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (99, N'ID', N'Indonesia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (100, N'IE', N'Ireland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (101, N'IL', N'Israel')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (102, N'IN', N'India')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (103, N'IO', N'British Indian Ocean Territory')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (104, N'IQ', N'Iraq')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (105, N'IR', N'Iran')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (106, N'IS', N'Iceland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (107, N'IT', N'Italy')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (108, N'JM', N'Jamaica')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (109, N'JO', N'Jordan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (110, N'JP', N'Japan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (111, N'KE', N'Kenya')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (112, N'KG', N'Kyrgyzstan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (113, N'KH', N'Cambodia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (114, N'KI', N'Kiribati')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (115, N'KM', N'Comoros')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (116, N'KN', N'St. Kitts & Nevis')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (117, N'KP', N'North Korea')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (118, N'KR', N'South Korea')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (119, N'KW', N'Kuwait')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (120, N'KY', N'Cayman Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (121, N'KZ', N'Kazakhstan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (122, N'LA', N'Laos')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (123, N'LB', N'Lebanon')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (124, N'LC', N'St. Lucia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (125, N'LI', N'Liechtenstein')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (126, N'LK', N'Sri Lanka')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (127, N'LR', N'Liberia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (128, N'LS', N'Lesotho')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (129, N'LT', N'Lithuania')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (130, N'LU', N'Luxembourg')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (131, N'LV', N'Latvia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (132, N'LY', N'Libya')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (133, N'MA', N'Morocco')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (134, N'MC', N'Monaco')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (135, N'MD', N'Moldova')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (136, N'ME', N'Montenegro')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (137, N'MG', N'Madagascar')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (138, N'MH', N'Marshall Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (139, N'MK', N'Macedonia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (140, N'ML', N'Mali')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (141, N'MM', N'Myanmar (Burma)')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (142, N'MN', N'Mongolia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (143, N'MO', N'Macau SAR China')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (144, N'MP', N'Northern Mariana Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (145, N'MQ', N'Martinique')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (146, N'MR', N'Mauritania')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (147, N'MS', N'Montserrat')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (148, N'MT', N'Malta')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (149, N'MU', N'Mauritius')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (150, N'MV', N'Maldives')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (151, N'MW', N'Malawi')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (152, N'MX', N'Mexico')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (153, N'MY', N'Malaysia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (154, N'MZ', N'Mozambique')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (155, N'NA', N'Namibia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (156, N'NC', N'New Caledonia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (157, N'NE', N'Niger')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (158, N'NF', N'Norfolk Island')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (159, N'NG', N'Nigeria')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (160, N'NI', N'Nicaragua')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (161, N'NL', N'Netherlands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (162, N'NO', N'Norway')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (163, N'NP', N'Nepal')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (164, N'NR', N'Nauru')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (165, N'NU', N'Niue')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (166, N'NZ', N'New Zealand')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (167, N'OM', N'Oman')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (168, N'PA', N'Panama')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (169, N'PE', N'Peru')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (170, N'PF', N'French Polynesia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (171, N'PG', N'Papua New Guinea')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (172, N'PH', N'Philippines')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (173, N'PK', N'Pakistan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (174, N'PL', N'Poland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (175, N'PM', N'St. Pierre & Miquelon')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (176, N'PN', N'Pitcairn Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (177, N'PR', N'Puerto Rico')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (178, N'PS', N'Palestinian Territories')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (179, N'PT', N'Portugal')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (180, N'PW', N'Palau')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (181, N'PY', N'Paraguay')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (182, N'QA', N'Qatar')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (183, N'RE', N'Réunion')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (184, N'RO', N'Romania')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (185, N'RS', N'Serbia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (186, N'RU', N'Russia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (187, N'RW', N'Rwanda')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (188, N'SA', N'Saudi Arabia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (189, N'SB', N'Solomon Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (190, N'SC', N'Seychelles')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (191, N'SD', N'Sudan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (192, N'SE', N'Sweden')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (193, N'SG', N'Singapore')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (194, N'SH', N'St. Helena')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (195, N'SI', N'Slovenia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (196, N'SJ', N'Svalbard & Jan Mayen')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (197, N'SK', N'Slovakia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (198, N'SL', N'Sierra Leone')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (199, N'SM', N'San Marino')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (200, N'SN', N'Senegal')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (201, N'SO', N'Somalia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (202, N'SR', N'Suriname')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (203, N'SS', N'South Sudan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (204, N'ST', N'São Tomé & Príncipe')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (205, N'SU', N'Soviet Union')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (206, N'SV', N'El Salvador')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (207, N'SY', N'Syria')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (208, N'SZ', N'Eswatini (Swaziland)')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (209, N'TC', N'Turks & Caicos Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (210, N'TD', N'Chad')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (211, N'TF', N'French Southern Territories')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (212, N'TG', N'Togo')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (213, N'TH', N'Thailand')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (214, N'TJ', N'Tajikistan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (215, N'TK', N'Tokelau')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (216, N'TL', N'Timor-Leste')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (217, N'TM', N'Turkmenistan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (218, N'TN', N'Tunisia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (219, N'TO', N'Tonga')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (220, N'TP', N'East Timor')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (221, N'TR', N'Turkey')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (222, N'TT', N'Trinidad & Tobago')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (223, N'TV', N'Tuvalu')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (224, N'TW', N'Taiwan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (225, N'TZ', N'Tanzania')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (226, N'UA', N'Ukraine')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (227, N'UG', N'Uganda')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (228, N'UM', N'U.S. Outlying Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (229, N'US', N'United States')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (230, N'UY', N'Uruguay')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (231, N'UZ', N'Uzbekistan')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (232, N'VA', N'Vatican City')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (233, N'VC', N'St. Vincent & Grenadines')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (234, N'VE', N'Venezuela')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (235, N'VG', N'British Virgin Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (236, N'VI', N'U.S. Virgin Islands')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (237, N'VN', N'Vietnam')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (238, N'VU', N'Vanuatu')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (239, N'WF', N'Wallis & Futuna')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (240, N'WS', N'Samoa')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (241, N'XC', N'Czechoslovakia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (242, N'XG', N'East Germany')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (243, N'XI', N'Northern Ireland')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (244, N'XK', N'Kosovo')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (245, N'YE', N'Yemen')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (246, N'YT', N'Mayotte')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (247, N'YU', N'Yugoslavia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (248, N'ZA', N'South Africa')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (249, N'ZM', N'Zambia')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (250, N'ZR', N'Zaire')
GO
INSERT [dbo].[Countries] ([IdCountry], [Iso31661], [Country]) VALUES (251, N'ZW', N'Zimbabwe')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (1, 1, N'AD', N'Andorra')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (2, 1, N'AE', N'Emiratos Árabes Unidos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (3, 1, N'AF', N'Afganistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (4, 1, N'AG', N'Antigua y Barbuda')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (5, 1, N'AI', N'Anguila')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (6, 1, N'AL', N'Albania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (7, 1, N'AM', N'Armenia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (8, 1, N'AN', N'Antillas Neerlandesas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (9, 1, N'AO', N'Angola')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (10, 1, N'AQ', N'Antártida')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (11, 1, N'AR', N'Argentina')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (12, 1, N'AS', N'Samoa Americana')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (13, 1, N'AT', N'Austria')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (14, 1, N'AU', N'Australia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (15, 1, N'AW', N'Aruba')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (16, 1, N'AZ', N'Azerbaiyán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (17, 1, N'BA', N'Bosnia-Herzegovina')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (18, 1, N'BB', N'Barbados')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (19, 1, N'BD', N'Bangladés')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (20, 1, N'BE', N'Bélgica')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (21, 1, N'BF', N'Burkina Faso')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (22, 1, N'BG', N'Bulgaria')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (23, 1, N'BH', N'Baréin')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (24, 1, N'BI', N'Burundi')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (25, 1, N'BJ', N'Benín')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (26, 1, N'BM', N'Bermudas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (27, 1, N'BN', N'Brunéi')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (28, 1, N'BO', N'Bolivia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (29, 1, N'BR', N'Brasil')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (30, 1, N'BS', N'Bahamas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (31, 1, N'BT', N'Bután')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (32, 1, N'BU', N'Burma')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (33, 1, N'BV', N'Isla Bouvet')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (34, 1, N'BW', N'Botsuana')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (35, 1, N'BY', N'Bielorrusia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (36, 1, N'BZ', N'Belice')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (37, 1, N'CA', N'Canadá')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (38, 1, N'CC', N'Islas Cocos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (39, 1, N'CD', N'República Democrática del Congo')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (40, 1, N'CF', N'República Centroafricana')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (41, 1, N'CG', N'República del Congo')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (42, 1, N'CH', N'Suiza')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (43, 1, N'CI', N'Costa de Marfil')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (44, 1, N'CK', N'Islas Cook')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (45, 1, N'CL', N'Chile')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (46, 1, N'CM', N'Camerún')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (47, 1, N'CN', N'China')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (48, 1, N'CO', N'Colombia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (49, 1, N'CR', N'Costa Rica')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (50, 1, N'CS', N'Serbia and Montenegro')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (51, 1, N'CU', N'Cuba')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (52, 1, N'CV', N'Cabo Verde')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (53, 1, N'CX', N'Isla Christmas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (54, 1, N'CY', N'Chipre')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (55, 1, N'CZ', N'República Checa')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (56, 1, N'DE', N'Alemania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (57, 1, N'DJ', N'Yibuti')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (58, 1, N'DK', N'Dinamarca')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (59, 1, N'DM', N'Dominica')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (60, 1, N'DO', N'República Dominicana')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (61, 1, N'DZ', N'Argelia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (62, 1, N'EC', N'Ecuador')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (63, 1, N'EE', N'Estonia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (64, 1, N'EG', N'Egipto')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (65, 1, N'EH', N'Sáhara Occidental')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (66, 1, N'ER', N'Eritrea')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (67, 1, N'ES', N'España')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (68, 1, N'ET', N'Etiopía')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (69, 1, N'FI', N'Finlandia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (70, 1, N'FJ', N'Fiyi')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (71, 1, N'FK', N'Islas Malvinas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (72, 1, N'FM', N'Micronesia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (73, 1, N'FO', N'Islas Feroe')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (74, 1, N'FR', N'Francia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (75, 1, N'GA', N'Gabón')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (76, 1, N'GB', N'Reino Unido')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (77, 1, N'GD', N'Granada')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (78, 1, N'GE', N'Georgia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (79, 1, N'GF', N'Guayana Francesa')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (80, 1, N'GH', N'Ghana')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (81, 1, N'GI', N'Gibraltar')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (82, 1, N'GL', N'Groenlandia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (83, 1, N'GM', N'Gambia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (84, 1, N'GN', N'Guinea')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (85, 1, N'GP', N'Guadalupe')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (86, 1, N'GQ', N'Guinea Ecuatorial')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (87, 1, N'GR', N'Grecia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (88, 1, N'GS', N'Islas Georgia del Sur y Sandwich del Sur')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (89, 1, N'GT', N'Guatemala')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (90, 1, N'GU', N'Guam')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (91, 1, N'GW', N'Guinea-Bisáu')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (92, 1, N'GY', N'Guyana')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (93, 1, N'HK', N'RAE de Hong Kong (China)')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (94, 1, N'HM', N'Islas Heard y McDonald')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (95, 1, N'HN', N'Honduras')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (96, 1, N'HR', N'Croacia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (97, 1, N'HT', N'Haití')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (98, 1, N'HU', N'Hungría')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (99, 1, N'ID', N'Indonesia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (100, 1, N'IE', N'Irlanda')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (101, 1, N'IL', N'Israel')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (102, 1, N'IN', N'India')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (103, 1, N'IO', N'Territorio Británico del Océano Índico')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (104, 1, N'IQ', N'Iraq')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (105, 1, N'IR', N'Irán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (106, 1, N'IS', N'Islandia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (107, 1, N'IT', N'Italia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (108, 1, N'JM', N'Jamaica')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (109, 1, N'JO', N'Jordania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (110, 1, N'JP', N'Japón')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (111, 1, N'KE', N'Kenia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (112, 1, N'KG', N'Kirguistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (113, 1, N'KH', N'Camboya')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (114, 1, N'KI', N'Kiribati')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (115, 1, N'KM', N'Comoras')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (116, 1, N'KN', N'San Cristóbal y Nieves')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (117, 1, N'KP', N'Corea del Norte')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (118, 1, N'KR', N'Corea del Sur')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (119, 1, N'KW', N'Kuwait')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (120, 1, N'KY', N'Islas Caimán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (121, 1, N'KZ', N'Kazajistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (122, 1, N'LA', N'Laos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (123, 1, N'LB', N'Líbano')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (124, 1, N'LC', N'Santa Lucía')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (125, 1, N'LI', N'Liechtenstein')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (126, 1, N'LK', N'Sri Lanka')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (127, 1, N'LR', N'Liberia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (128, 1, N'LS', N'Lesoto')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (129, 1, N'LT', N'Lituania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (130, 1, N'LU', N'Luxemburgo')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (131, 1, N'LV', N'Letonia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (132, 1, N'LY', N'Libia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (133, 1, N'MA', N'Marruecos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (134, 1, N'MC', N'Mónaco')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (135, 1, N'MD', N'Moldavia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (136, 1, N'ME', N'Montenegro')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (137, 1, N'MG', N'Madagascar')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (138, 1, N'MH', N'Islas Marshall')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (139, 1, N'MK', N'Macedonia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (140, 1, N'ML', N'Mali')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (141, 1, N'MM', N'Myanmar (Birmania)')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (142, 1, N'MN', N'Mongolia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (143, 1, N'MO', N'RAE de Macao (China)')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (144, 1, N'MP', N'Islas Marianas del Norte')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (145, 1, N'MQ', N'Martinica')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (146, 1, N'MR', N'Mauritania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (147, 1, N'MS', N'Montserrat')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (148, 1, N'MT', N'Malta')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (149, 1, N'MU', N'Mauricio')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (150, 1, N'MV', N'Maldivas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (151, 1, N'MW', N'Malaui')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (152, 1, N'MX', N'México')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (153, 1, N'MY', N'Malasia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (154, 1, N'MZ', N'Mozambique')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (155, 1, N'NA', N'Namibia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (156, 1, N'NC', N'Nueva Caledonia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (157, 1, N'NE', N'Níger')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (158, 1, N'NF', N'Isla Norfolk')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (159, 1, N'NG', N'Nigeria')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (160, 1, N'NI', N'Nicaragua')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (161, 1, N'NL', N'Países Bajos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (162, 1, N'NO', N'Noruega')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (163, 1, N'NP', N'Nepal')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (164, 1, N'NR', N'Nauru')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (165, 1, N'NU', N'Isla Niue')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (166, 1, N'NZ', N'Nueva Zelanda')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (167, 1, N'OM', N'Omán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (168, 1, N'PA', N'Panamá')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (169, 1, N'PE', N'Perú')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (170, 1, N'PF', N'Polinesia Francesa')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (171, 1, N'PG', N'Papúa Nueva Guinea')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (172, 1, N'PH', N'Filipinas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (173, 1, N'PK', N'Pakistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (174, 1, N'PL', N'Polonia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (175, 1, N'PM', N'San Pedro y Miquelón')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (176, 1, N'PN', N'Islas Pitcairn')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (177, 1, N'PR', N'Puerto Rico')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (178, 1, N'PS', N'Territorios Palestinos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (179, 1, N'PT', N'Portugal')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (180, 1, N'PW', N'Palau')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (181, 1, N'PY', N'Paraguay')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (182, 1, N'QA', N'Catar')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (183, 1, N'RE', N'Reunión')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (184, 1, N'RO', N'Rumanía')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (185, 1, N'RS', N'Serbia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (186, 1, N'RU', N'Rusia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (187, 1, N'RW', N'Ruanda')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (188, 1, N'SA', N'Arabia Saudí')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (189, 1, N'SB', N'Islas Salomón')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (190, 1, N'SC', N'Seychelles')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (191, 1, N'SD', N'Sudán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (192, 1, N'SE', N'Suecia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (193, 1, N'SG', N'Singapur')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (194, 1, N'SH', N'Santa Elena')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (195, 1, N'SI', N'Eslovenia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (196, 1, N'SJ', N'Svalbard y Jan Mayen')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (197, 1, N'SK', N'Eslovaquia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (198, 1, N'SL', N'Sierra Leona')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (199, 1, N'SM', N'San Marino')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (200, 1, N'SN', N'Senegal')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (201, 1, N'SO', N'Somalia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (202, 1, N'SR', N'Surinam')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (203, 1, N'SS', N'Sudán del Sur')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (204, 1, N'ST', N'Santo Tomé y Príncipe')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (205, 1, N'SU', N'Soviet Union')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (206, 1, N'SV', N'El Salvador')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (207, 1, N'SY', N'Siria')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (208, 1, N'SZ', N'Suazilandia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (209, 1, N'TC', N'Islas Turcas y Caicos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (210, 1, N'TD', N'Chad')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (211, 1, N'TF', N'Territorios Australes Franceses')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (212, 1, N'TG', N'Togo')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (213, 1, N'TH', N'Tailandia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (214, 1, N'TJ', N'Tayikistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (215, 1, N'TK', N'Tokelau')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (216, 1, N'TL', N'Timor Oriental')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (217, 1, N'TM', N'Turkmenistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (218, 1, N'TN', N'Túnez')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (219, 1, N'TO', N'Tonga')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (220, 1, N'TP', N'East Timor')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (221, 1, N'TR', N'Turquía')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (222, 1, N'TT', N'Trinidad y Tobago')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (223, 1, N'TV', N'Tuvalu')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (224, 1, N'TW', N'Taiwán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (225, 1, N'TZ', N'Tanzania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (226, 1, N'UA', N'Ucrania')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (227, 1, N'UG', N'Uganda')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (228, 1, N'UM', N'Islas menores alejadas de EE. UU.')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (229, 1, N'US', N'Estados Unidos')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (230, 1, N'UY', N'Uruguay')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (231, 1, N'UZ', N'Uzbekistán')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (232, 1, N'VA', N'Ciudad del Vaticano')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (233, 1, N'VC', N'San Vicente y las Granadinas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (234, 1, N'VE', N'Venezuela')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (235, 1, N'VG', N'Islas Vírgenes Británicas')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (236, 1, N'VI', N'Islas Vírgenes de EE. UU.')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (237, 1, N'VN', N'Vietnam')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (238, 1, N'VU', N'Vanuatu')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (239, 1, N'WF', N'Wallis y Futuna')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (240, 1, N'WS', N'Samoa')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (241, 1, N'XC', N'Czechoslovakia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (242, 1, N'XG', N'East Germany')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (243, 1, N'XI', N'Northern Ireland')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (244, 1, N'XK', N'Kosovo')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (245, 1, N'YE', N'Yemen')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (246, 1, N'YT', N'Mayotte')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (247, 1, N'YU', N'Yugoslavia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (248, 1, N'ZA', N'Sudáfrica')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (249, 1, N'ZM', N'Zambia')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (250, 1, N'ZR', N'Zaire')
GO
INSERT [dbo].[CountriesSpecsByLanguage] ([IdCountry], [IdLanguage], [Iso31661], [Country]) VALUES (251, 1, N'ZW', N'Zimbabue')
GO
SET IDENTITY_INSERT [dbo].[Departments] ON 
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (1, N'Acting')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (2, N'Actors')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (11, N'Art')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (8, N'Camera')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (9, N'Costume & Make-Up')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (13, N'Crew')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (5, N'Directing')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (4, N'Editing')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (12, N'Lighting')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (7, N'Production')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (10, N'Sound')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (6, N'Visual Effects')
GO
INSERT [dbo].[Departments] ([IdDepartment], [Department]) VALUES (3, N'Writing')
GO
SET IDENTITY_INSERT [dbo].[Departments] OFF
GO
INSERT [dbo].[Genders] ([IdGender], [Gender]) VALUES (0, N'Not Especified')
GO
INSERT [dbo].[Genders] ([IdGender], [Gender]) VALUES (1, N'Female')
GO
INSERT [dbo].[Genders] ([IdGender], [Gender]) VALUES (2, N'Male')
GO
INSERT [dbo].[Genders] ([IdGender], [Gender]) VALUES (3, N'No Binary')
GO
INSERT [dbo].[GendersSpecsByLanguage] ([IdGender], [IdLanguage], [Gender]) VALUES (1, 1, N'Femenino')
GO
INSERT [dbo].[GendersSpecsByLanguage] ([IdGender], [IdLanguage], [Gender]) VALUES (2, 1, N'Masculino')
GO
INSERT [dbo].[GendersSpecsByLanguage] ([IdGender], [IdLanguage], [Gender]) VALUES (3, 1, N'No Binario')
GO
INSERT [dbo].[GendersSpecsByLanguage] ([IdGender], [IdLanguage], [Gender]) VALUES (0, 1, N'No Especificado')
GO
SET IDENTITY_INSERT [dbo].[Genres] ON 
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (1, N'Action', NULL, 28)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (2, N'Adventure', NULL, 12)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (3, N'Animation', NULL, 16)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (4, N'Comedy', NULL, 35)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (5, N'Crime', NULL, 80)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (6, N'Documentary', NULL, 99)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (7, N'Drama', NULL, 18)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (8, N'Family', NULL, 10751)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (9, N'Fantasy', NULL, 14)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (10, N'History', NULL, 36)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (11, N'Horror', NULL, 27)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (12, N'Music', NULL, 10402)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (13, N'Mystery', NULL, 9648)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (14, N'Romance', NULL, 10749)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (15, N'Science Fiction', NULL, 878)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (16, N'TV Movie', NULL, 10770)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (17, N'Thriller', NULL, 53)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (18, N'War', NULL, 10752)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (19, N'Western', NULL, 37)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (20, N'Action & Adventure', NULL, 10759)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (21, N'Kids', NULL, 10762)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (22, N'News', NULL, 10763)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (23, N'Reality', NULL, 10764)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (24, N'Sci-Fi & Fantasy', NULL, 10765)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (25, N'Soap', NULL, 10766)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (26, N'Talk', NULL, 10767)
GO
INSERT [dbo].[Genres] ([IdGenre], [Genre], [ImdbId], [TMDBId]) VALUES (27, N'War & Politics', NULL, 10768)
GO
SET IDENTITY_INSERT [dbo].[Genres] OFF
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (1, 1, N'Acción')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (20, 1, N'Action & Adventure')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (3, 1, N'Animación')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (2, 1, N'Aventura')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (18, 1, N'Bélica')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (15, 1, N'Ciencia ficción')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (4, 1, N'Comedia')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (5, 1, N'Crimen')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (6, 1, N'Documental')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (7, 1, N'Drama')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (8, 1, N'Familia')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (9, 1, N'Fantasía')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (10, 1, N'Historia')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (21, 1, N'Kids')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (13, 1, N'Misterio')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (12, 1, N'Música')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (22, 1, N'News')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (16, 1, N'Película de TV')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (23, 1, N'Reality')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (14, 1, N'Romance')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (24, 1, N'Sci-Fi & Fantasy')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (25, 1, N'Soap')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (17, 1, N'Suspense')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (26, 1, N'Talk')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (11, 1, N'Terror')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (27, 1, N'War & Politics')
GO
INSERT [dbo].[GenresSpecsByLanguage] ([IdGenre], [IdLanguage], [Genre]) VALUES (19, 1, N'Western')
GO
INSERT [dbo].[Languages] ([IdLanguage], [Language]) VALUES (0, N'en')
GO
INSERT [dbo].[Languages] ([IdLanguage], [Language]) VALUES (1, N'es')
GO
INSERT [dbo].[MediaTypes] ([IdMediaType], [IdLanguage], [MediaType]) VALUES (0, 0, N'Movie')
GO
INSERT [dbo].[MediaTypes] ([IdMediaType], [IdLanguage], [MediaType]) VALUES (0, 1, N'Película')
GO
INSERT [dbo].[MediaTypes] ([IdMediaType], [IdLanguage], [MediaType]) VALUES (1, 1, N'Serie')
GO
INSERT [dbo].[MediaTypes] ([IdMediaType], [IdLanguage], [MediaType]) VALUES (1, 0, N'Tv Serie')
GO
INSERT [dbo].[TvSeriesStatus] ([IdTvSerieStatus], [TvSerieStatus]) VALUES (4, N'Canceled')
GO
INSERT [dbo].[TvSeriesStatus] ([IdTvSerieStatus], [TvSerieStatus]) VALUES (5, N'Ended')
GO
INSERT [dbo].[TvSeriesStatus] ([IdTvSerieStatus], [TvSerieStatus]) VALUES (1, N'In Production')
GO
INSERT [dbo].[TvSeriesStatus] ([IdTvSerieStatus], [TvSerieStatus]) VALUES (2, N'Pilot')
GO
INSERT [dbo].[TvSeriesStatus] ([IdTvSerieStatus], [TvSerieStatus]) VALUES (0, N'Planned')
GO
INSERT [dbo].[TvSeriesStatus] ([IdTvSerieStatus], [TvSerieStatus]) VALUES (3, N'Returning Series')
GO
INSERT [dbo].[TvSeriesStatusSpecsByLanguage] ([IdTvSerieStatus], [IdLanguage], [TvSerieStatus]) VALUES (4, 1, N'Cancelada')
GO
INSERT [dbo].[TvSeriesStatusSpecsByLanguage] ([IdTvSerieStatus], [IdLanguage], [TvSerieStatus]) VALUES (1, 1, N'En Producción')
GO
INSERT [dbo].[TvSeriesStatusSpecsByLanguage] ([IdTvSerieStatus], [IdLanguage], [TvSerieStatus]) VALUES (2, 1, N'Piloto')
GO
INSERT [dbo].[TvSeriesStatusSpecsByLanguage] ([IdTvSerieStatus], [IdLanguage], [TvSerieStatus]) VALUES (0, 1, N'Planeada')
GO
INSERT [dbo].[TvSeriesStatusSpecsByLanguage] ([IdTvSerieStatus], [IdLanguage], [TvSerieStatus]) VALUES (3, 1, N'Serie que Retorna')
GO
INSERT [dbo].[TvSeriesStatusSpecsByLanguage] ([IdTvSerieStatus], [IdLanguage], [TvSerieStatus]) VALUES (5, 1, N'Terminada')
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_BookmarksTag]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[BookmarksTag] ADD  CONSTRAINT [IX_BookmarksTag] UNIQUE NONCLUSTERED 
(
	[BookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_CastAndCrews_SearchCovering]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_CastAndCrews_SearchCovering] ON [dbo].[CastAndCrew]
(
	[Name] ASC
)
INCLUDE([IdCastAndCrew],[Biography]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Countries_2]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[Countries] ADD  CONSTRAINT [IX_Countries_2] UNIQUE NONCLUSTERED 
(
	[Country] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Countries]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[CountriesSpecsByLanguage] ADD  CONSTRAINT [IX_Countries] UNIQUE NONCLUSTERED 
(
	[Country] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Countries_1]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_Countries_1] ON [dbo].[CountriesSpecsByLanguage]
(
	[IdCountry] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Departments]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[Departments] ADD  CONSTRAINT [IX_Departments] UNIQUE NONCLUSTERED 
(
	[Department] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Genders_1]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[Genders] ADD  CONSTRAINT [IX_Genders_1] UNIQUE NONCLUSTERED 
(
	[IdGender] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Genders]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[GendersSpecsByLanguage] ADD  CONSTRAINT [IX_Genders] UNIQUE NONCLUSTERED 
(
	[Gender] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_GenresUS]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[Genres] ADD  CONSTRAINT [IX_GenresUS] UNIQUE NONCLUSTERED 
(
	[Genre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Genres]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[GenresSpecsByLanguage] ADD  CONSTRAINT [IX_Genres] UNIQUE NONCLUSTERED 
(
	[Genre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Languages]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[Languages] ADD  CONSTRAINT [IX_Languages] UNIQUE NONCLUSTERED 
(
	[Language] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MediaTypes]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[MediaTypes] ADD  CONSTRAINT [IX_MediaTypes] UNIQUE NONCLUSTERED 
(
	[MediaType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Movies_SearchCovering]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_Movies_SearchCovering] ON [dbo].[Movies]
(
	[Title] ASC
)
INCLUDE([IdMovie],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Movies_Title]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_Movies_Title] ON [dbo].[Movies]
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MoviesCast_IdCastAndCrew]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_MoviesCast_IdCastAndCrew] ON [dbo].[MoviesCast]
(
	[IdCastAndCrew] ASC
)
INCLUDE([IdMovie],[Character]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MoviesCrew_IdCastAndCrew]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_MoviesCrew_IdCastAndCrew] ON [dbo].[MoviesCrew]
(
	[IdCastAndCrew] ASC
)
INCLUDE([IdMovie],[IdDepartment]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Core_MoviesSpecs_Search]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_Core_MoviesSpecs_Search] ON [dbo].[MoviesSpecsByLanguage]
(
	[IdLanguage] ASC
)
INCLUDE([IdMovie],[Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TvSeries_SearchCovering]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeries_SearchCovering] ON [dbo].[TvSeries]
(
	[Title] ASC
)
INCLUDE([IdTvSerie],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TvSeries_Title]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeries_Title] ON [dbo].[TvSeries]
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TvSeriesCast]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[TvSeriesCast] ADD  CONSTRAINT [IX_TvSeriesCast] UNIQUE NONCLUSTERED 
(
	[IdTvSerie] ASC,
	[IdCastAndCrew] ASC,
	[Character] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesCast_IdCastAndCrew]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesCast_IdCastAndCrew] ON [dbo].[TvSeriesCast]
(
	[IdCastAndCrew] ASC
)
INCLUDE([IdTvSeriesCast],[IdTvSerie],[Character]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesCrew]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[TvSeriesCrew] ADD  CONSTRAINT [IX_TvSeriesCrew] UNIQUE NONCLUSTERED 
(
	[IdTvSerie] ASC,
	[IdCastAndCrew] ASC,
	[IdDepartment] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesCrew_IdCastAndCrew]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesCrew_IdCastAndCrew] ON [dbo].[TvSeriesCrew]
(
	[IdCastAndCrew] ASC
)
INCLUDE([IdTvSerieCrew],[IdTvSerie],[IdDepartment]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesEpisode_1]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[TvSeriesEpisode] ADD  CONSTRAINT [IX_TvSeriesEpisode_1] UNIQUE NONCLUSTERED 
(
	[IdTvSerieSeason] ASC,
	[Episode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesEpisode_IdTvSerieSeason]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesEpisode_IdTvSerieSeason] ON [dbo].[TvSeriesEpisode]
(
	[IdTvSerieSeason] ASC
)
INCLUDE([Episode],[Title],[AirDate]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesEpisodeCast_IdTvSeriesCast]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesEpisodeCast_IdTvSeriesCast] ON [dbo].[TvSeriesEpisodeCast]
(
	[IdTvSeriesCast] ASC
)
INCLUDE([IdTvSerieEpisode]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesEpisodeCrew_IdTvSerieCrew]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesEpisodeCrew_IdTvSerieCrew] ON [dbo].[TvSeriesEpisodeCrew]
(
	[IdTvSerieCrew] ASC
)
INCLUDE([IdTvSerieEpisode]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesGenre_IdTvSerie]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesGenre_IdTvSerie] ON [dbo].[TvSeriesGenre]
(
	[IdTvSerie] ASC
)
INCLUDE([IdGenre]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesSeason]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[TvSeriesSeason] ADD  CONSTRAINT [IX_TvSeriesSeason] UNIQUE NONCLUSTERED 
(
	[IdTvSerie] ASC,
	[Season] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesSeason_IdTvSerie]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesSeason_IdTvSerie] ON [dbo].[TvSeriesSeason]
(
	[IdTvSerie] ASC
)
INCLUDE([Season],[Title],[AirDate]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Core_TvSeriesSpecs_Search]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_Core_TvSeriesSpecs_Search] ON [dbo].[TvSeriesSpecsByLanguage]
(
	[IdLanguage] ASC
)
INCLUDE([IdTvSerie],[Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesSpecsByLanguage_Search]    Script Date: 11/26/2026 4:15:08 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesSpecsByLanguage_Search] ON [dbo].[TvSeriesSpecsByLanguage]
(
	[IdLanguage] ASC,
	[IdTvSerie] ASC
)
INCLUDE([Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TvSerieStatus]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[TvSeriesStatus] ADD  CONSTRAINT [IX_TvSerieStatus] UNIQUE NONCLUSTERED 
(
	[TvSerieStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TvSeriesStatusSpecsByLanguage]    Script Date: 11/26/2026 4:15:08 PM ******/
ALTER TABLE [dbo].[TvSeriesStatusSpecsByLanguage] ADD  CONSTRAINT [IX_TvSeriesStatusSpecsByLanguage] UNIQUE NONCLUSTERED 
(
	[TvSerieStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[CastAndCrew] ADD  CONSTRAINT [DF_CastAndCrew_IdGender]  DEFAULT ((0)) FOR [IdGender]
GO
ALTER TABLE [dbo].[Movies] ADD  CONSTRAINT [DF_Movies_backdropImg]  DEFAULT ((0)) FOR [BackdropImg]
GO
ALTER TABLE [dbo].[Movies] ADD  CONSTRAINT [DF_Movies_Poster]  DEFAULT ((0)) FOR [PosterImg]
GO
ALTER TABLE [dbo].[TvSeries] ADD  CONSTRAINT [DF_TvSeries_backdropImg]  DEFAULT ((0)) FOR [backdropImg]
GO
ALTER TABLE [dbo].[TvSeries] ADD  CONSTRAINT [DF_Table_1_Poster]  DEFAULT ((0)) FOR [PosterImg]
GO
ALTER TABLE [dbo].[Bookmarks]  WITH CHECK ADD  CONSTRAINT [FK_Bookmarks_BookmarksTag] FOREIGN KEY([IdBookmarkTag])
REFERENCES [dbo].[BookmarksTag] ([IdBookmarkTag])
GO
ALTER TABLE [dbo].[Bookmarks] CHECK CONSTRAINT [FK_Bookmarks_BookmarksTag]
GO
ALTER TABLE [dbo].[Bookmarks]  WITH CHECK ADD  CONSTRAINT [FK_Bookmarks_CastAndCrew] FOREIGN KEY([IdCastAndCrew])
REFERENCES [dbo].[CastAndCrew] ([IdCastAndCrew])
GO
ALTER TABLE [dbo].[Bookmarks] CHECK CONSTRAINT [FK_Bookmarks_CastAndCrew]
GO
ALTER TABLE [dbo].[Bookmarks]  WITH CHECK ADD  CONSTRAINT [FK_Bookmarks_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
GO
ALTER TABLE [dbo].[Bookmarks] CHECK CONSTRAINT [FK_Bookmarks_Movies]
GO
ALTER TABLE [dbo].[Bookmarks]  WITH CHECK ADD  CONSTRAINT [FK_Bookmarks_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
GO
ALTER TABLE [dbo].[Bookmarks] CHECK CONSTRAINT [FK_Bookmarks_TvSeries]
GO
ALTER TABLE [dbo].[Bookmarks]  WITH CHECK ADD  CONSTRAINT [FK_Bookmarks_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
GO
ALTER TABLE [dbo].[Bookmarks] CHECK CONSTRAINT [FK_Bookmarks_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[Bookmarks]  WITH CHECK ADD  CONSTRAINT [FK_Bookmarks_TvSeriesSeason] FOREIGN KEY([IdTvSerieSeason])
REFERENCES [dbo].[TvSeriesSeason] ([IdTvSerieSeason])
GO
ALTER TABLE [dbo].[Bookmarks] CHECK CONSTRAINT [FK_Bookmarks_TvSeriesSeason]
GO
ALTER TABLE [dbo].[CastAndCrew]  WITH CHECK ADD  CONSTRAINT [FK_CastAndCrew_Genders] FOREIGN KEY([IdGender])
REFERENCES [dbo].[Genders] ([IdGender])
GO
ALTER TABLE [dbo].[CastAndCrew] CHECK CONSTRAINT [FK_CastAndCrew_Genders]
GO
ALTER TABLE [dbo].[CastAndCrewSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_CastAndCrewSpecsByLanguage_CastAndCrew] FOREIGN KEY([IdCastAndCrew])
REFERENCES [dbo].[CastAndCrew] ([IdCastAndCrew])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[CastAndCrewSpecsByLanguage] CHECK CONSTRAINT [FK_CastAndCrewSpecsByLanguage_CastAndCrew]
GO
ALTER TABLE [dbo].[CastAndCrewSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_CastAndCrewSpecsByLanguage_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[CastAndCrewSpecsByLanguage] CHECK CONSTRAINT [FK_CastAndCrewSpecsByLanguage_Languages]
GO
ALTER TABLE [dbo].[CountriesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_Countries_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[CountriesSpecsByLanguage] CHECK CONSTRAINT [FK_Countries_Languages]
GO
ALTER TABLE [dbo].[CountriesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_CountriesSpecsByLanguage_Countries] FOREIGN KEY([IdCountry])
REFERENCES [dbo].[Countries] ([IdCountry])
GO
ALTER TABLE [dbo].[CountriesSpecsByLanguage] CHECK CONSTRAINT [FK_CountriesSpecsByLanguage_Countries]
GO
ALTER TABLE [dbo].[GendersSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_Genders_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[GendersSpecsByLanguage] CHECK CONSTRAINT [FK_Genders_Languages]
GO
ALTER TABLE [dbo].[GendersSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_GendersSpecsByLanguage_Genders] FOREIGN KEY([IdGender])
REFERENCES [dbo].[Genders] ([IdGender])
GO
ALTER TABLE [dbo].[GendersSpecsByLanguage] CHECK CONSTRAINT [FK_GendersSpecsByLanguage_Genders]
GO
ALTER TABLE [dbo].[GenresSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_Genres_Genres] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[GenresSpecsByLanguage] CHECK CONSTRAINT [FK_Genres_Genres]
GO
ALTER TABLE [dbo].[GenresSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_GenresSpecsByLanguage_Genres] FOREIGN KEY([IdGenre])
REFERENCES [dbo].[Genres] ([IdGenre])
GO
ALTER TABLE [dbo].[GenresSpecsByLanguage] CHECK CONSTRAINT [FK_GenresSpecsByLanguage_Genres]
GO
ALTER TABLE [dbo].[MediaTypes]  WITH CHECK ADD  CONSTRAINT [FK_MediaTypes_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[MediaTypes] CHECK CONSTRAINT [FK_MediaTypes_Languages]
GO
ALTER TABLE [dbo].[MoviesCast]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCast_CastAndCrew] FOREIGN KEY([IdCastAndCrew])
REFERENCES [dbo].[CastAndCrew] ([IdCastAndCrew])
GO
ALTER TABLE [dbo].[MoviesCast] CHECK CONSTRAINT [FK_MoviesCast_CastAndCrew]
GO
ALTER TABLE [dbo].[MoviesCast]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCast_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesCast] CHECK CONSTRAINT [FK_MoviesCast_Movies]
GO
ALTER TABLE [dbo].[MoviesCountry]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCountries_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesCountry] CHECK CONSTRAINT [FK_MoviesCountries_Movies]
GO
ALTER TABLE [dbo].[MoviesCountry]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCountry_Countries] FOREIGN KEY([IdCountry])
REFERENCES [dbo].[Countries] ([IdCountry])
GO
ALTER TABLE [dbo].[MoviesCountry] CHECK CONSTRAINT [FK_MoviesCountry_Countries]
GO
ALTER TABLE [dbo].[MoviesCrew]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCrew_CastAndCrew] FOREIGN KEY([IdCastAndCrew])
REFERENCES [dbo].[CastAndCrew] ([IdCastAndCrew])
GO
ALTER TABLE [dbo].[MoviesCrew] CHECK CONSTRAINT [FK_MoviesCrew_CastAndCrew]
GO
ALTER TABLE [dbo].[MoviesCrew]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCrew_Departments] FOREIGN KEY([IdDepartment])
REFERENCES [dbo].[Departments] ([IdDepartment])
GO
ALTER TABLE [dbo].[MoviesCrew] CHECK CONSTRAINT [FK_MoviesCrew_Departments]
GO
ALTER TABLE [dbo].[MoviesCrew]  WITH CHECK ADD  CONSTRAINT [FK_MoviesCrew_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesCrew] CHECK CONSTRAINT [FK_MoviesCrew_Movies]
GO
ALTER TABLE [dbo].[MoviesGenre]  WITH CHECK ADD  CONSTRAINT [FK_MoviesGenre_GenresUS] FOREIGN KEY([IdGenre])
REFERENCES [dbo].[Genres] ([IdGenre])
GO
ALTER TABLE [dbo].[MoviesGenre] CHECK CONSTRAINT [FK_MoviesGenre_GenresUS]
GO
ALTER TABLE [dbo].[MoviesGenre]  WITH CHECK ADD  CONSTRAINT [FK_MoviesGenre_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesGenre] CHECK CONSTRAINT [FK_MoviesGenre_Movies]
GO
ALTER TABLE [dbo].[MoviesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_MoviesSpecsByLanguage_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[MoviesSpecsByLanguage] CHECK CONSTRAINT [FK_MoviesSpecsByLanguage_Languages]
GO
ALTER TABLE [dbo].[MoviesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_MoviesSpecsByLanguage_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesSpecsByLanguage] CHECK CONSTRAINT [FK_MoviesSpecsByLanguage_Movies]
GO
ALTER TABLE [dbo].[TvSeries]  WITH CHECK ADD  CONSTRAINT [FK_TvSeries_TvSeriesStatus] FOREIGN KEY([IdTvSerieStatus])
REFERENCES [dbo].[TvSeriesStatus] ([IdTvSerieStatus])
GO
ALTER TABLE [dbo].[TvSeries] CHECK CONSTRAINT [FK_TvSeries_TvSeriesStatus]
GO
ALTER TABLE [dbo].[TvSeriesCast]  WITH NOCHECK ADD  CONSTRAINT [FK_TvSeriesCast_CastAndCrew] FOREIGN KEY([IdCastAndCrew])
REFERENCES [dbo].[CastAndCrew] ([IdCastAndCrew])
GO
ALTER TABLE [dbo].[TvSeriesCast] CHECK CONSTRAINT [FK_TvSeriesCast_CastAndCrew]
GO
ALTER TABLE [dbo].[TvSeriesCast]  WITH NOCHECK ADD  CONSTRAINT [FK_TvSeriesCast_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesCast] CHECK CONSTRAINT [FK_TvSeriesCast_TvSeries]
GO
ALTER TABLE [dbo].[TvSeriesCrew]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesCrew_CastAndCrew] FOREIGN KEY([IdDepartment])
REFERENCES [dbo].[Departments] ([IdDepartment])
GO
ALTER TABLE [dbo].[TvSeriesCrew] CHECK CONSTRAINT [FK_TvSeriesCrew_CastAndCrew]
GO
ALTER TABLE [dbo].[TvSeriesCrew]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesCrew_CastAndCrew1] FOREIGN KEY([IdCastAndCrew])
REFERENCES [dbo].[CastAndCrew] ([IdCastAndCrew])
GO
ALTER TABLE [dbo].[TvSeriesCrew] CHECK CONSTRAINT [FK_TvSeriesCrew_CastAndCrew1]
GO
ALTER TABLE [dbo].[TvSeriesCrew]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesCrew_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesCrew] CHECK CONSTRAINT [FK_TvSeriesCrew_TvSeries]
GO
ALTER TABLE [dbo].[TvSeriesEpisode]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisode_TvSeriesSeason] FOREIGN KEY([IdTvSerieSeason])
REFERENCES [dbo].[TvSeriesSeason] ([IdTvSerieSeason])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisode] CHECK CONSTRAINT [FK_TvSeriesEpisode_TvSeriesSeason]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCast]  WITH NOCHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeCast_TvSeriesCast] FOREIGN KEY([IdTvSeriesCast])
REFERENCES [dbo].[TvSeriesCast] ([IdTvSeriesCast])
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCast] CHECK CONSTRAINT [FK_TvSeriesEpisodeCast_TvSeriesCast]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCast]  WITH NOCHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeCast_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCast] CHECK CONSTRAINT [FK_TvSeriesEpisodeCast_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCrew]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeCrew_TvSeriesCrew] FOREIGN KEY([IdTvSerieCrew])
REFERENCES [dbo].[TvSeriesCrew] ([IdTvSerieCrew])
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCrew] CHECK CONSTRAINT [FK_TvSeriesEpisodeCrew_TvSeriesCrew]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCrew]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeCrew_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeCrew] CHECK CONSTRAINT [FK_TvSeriesEpisodeCrew_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeGuestStar]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesGuestStar_TvSeriesCast] FOREIGN KEY([IdTvSeriesCast])
REFERENCES [dbo].[TvSeriesCast] ([IdTvSeriesCast])
GO
ALTER TABLE [dbo].[TvSeriesEpisodeGuestStar] CHECK CONSTRAINT [FK_TvSeriesGuestStar_TvSeriesCast]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeGuestStar]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesGuestStar_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeGuestStar] CHECK CONSTRAINT [FK_TvSeriesGuestStar_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeSpecsByLanguage_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesEpisodeSpecsByLanguage_Languages]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeSpecsByLanguage_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesEpisodeSpecsByLanguage_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[TvSeriesGenre]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesGenre_Genres] FOREIGN KEY([IdGenre])
REFERENCES [dbo].[Genres] ([IdGenre])
GO
ALTER TABLE [dbo].[TvSeriesGenre] CHECK CONSTRAINT [FK_TvSeriesGenre_Genres]
GO
ALTER TABLE [dbo].[TvSeriesGenre]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesGenre_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesGenre] CHECK CONSTRAINT [FK_TvSeriesGenre_TvSeries]
GO
ALTER TABLE [dbo].[TvSeriesSeason]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeason_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSeason] CHECK CONSTRAINT [FK_TvSeriesSeason_TvSeries]
GO
ALTER TABLE [dbo].[TvSeriesSeasonSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeasonSpecsByLanguage_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[TvSeriesSeasonSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesSeasonSpecsByLanguage_Languages]
GO
ALTER TABLE [dbo].[TvSeriesSeasonSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeasonSpecsByLanguage_TvSeriesSeason] FOREIGN KEY([IdTvSerieSeason])
REFERENCES [dbo].[TvSeriesSeason] ([IdTvSerieSeason])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSeasonSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesSeasonSpecsByLanguage_TvSeriesSeason]
GO
ALTER TABLE [dbo].[TvSeriesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSpecsByLanguage_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[TvSeriesSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesSpecsByLanguage_Languages]
GO
ALTER TABLE [dbo].[TvSeriesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSpecsByLanguage_TvSeriesSpecsByLanguage] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesSpecsByLanguage_TvSeriesSpecsByLanguage]
GO
ALTER TABLE [dbo].[TvSeriesStatusSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesStatusSpecsByLanguage_Languages] FOREIGN KEY([IdLanguage])
REFERENCES [dbo].[Languages] ([IdLanguage])
GO
ALTER TABLE [dbo].[TvSeriesStatusSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesStatusSpecsByLanguage_Languages]
GO
ALTER TABLE [dbo].[TvSeriesStatusSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesStatusSpecsByLanguage_TvSeriesStatus] FOREIGN KEY([IdTvSerieStatus])
REFERENCES [dbo].[TvSeriesStatus] ([IdTvSerieStatus])
GO
ALTER TABLE [dbo].[TvSeriesStatusSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesStatusSpecsByLanguage_TvSeriesStatus]
GO
