/****** Object:  Table [dbo].[Bookmarks]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Bookmarks](
	[IdBookmark] [smallint] IDENTITY(1,1) NOT NULL,
	[Bookmark] [varchar](150) NOT NULL,
	[Notes] [varchar](2000) NULL,
 CONSTRAINT [PK_Bookmarks] PRIMARY KEY CLUSTERED 
(
	[IdBookmark] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_Bookmarks] UNIQUE NONCLUSTERED 
(
	[Bookmark] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookmarksSpecsByLanguage]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookmarksSpecsByLanguage](
	[IdBookmark] [smallint] NOT NULL,
	[IdLanguage] [tinyint] NOT NULL,
	[Bookmark] [varchar](150) NULL,
	[Notes] [varchar](2000) NULL,
 CONSTRAINT [PK_BookmarksSpecsByLanguage] PRIMARY KEY CLUSTERED 
(
	[IdBookmark] ASC,
	[IdLanguage] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CDs]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CDs](
	[IdCD] [smallint] IDENTITY(1,1) NOT NULL,
	[Letter] [char](1) NOT NULL,
	[Number] [smallint] NOT NULL,
 CONSTRAINT [PK_CDs] PRIMARY KEY CLUSTERED 
(
	[IdCD] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_CDs] UNIQUE NONCLUSTERED 
(
	[Letter] ASC,
	[Number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Directories]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Directories](
	[IdDirectory] [int] IDENTITY(1,1) NOT NULL,
	[Directory] [varchar](500) NOT NULL,
	[ParentId] [int] NULL,
 CONSTRAINT [PK_Directories] PRIMARY KEY CLUSTERED 
(
	[IdDirectory] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DirectoriesBookmarksTag]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DirectoriesBookmarksTag](
	[IdBookmarkTag] [int] IDENTITY(1,1) NOT NULL,
	[IdDirectory] [int] NOT NULL,
	[IdBookmark] [smallint] NOT NULL,
 CONSTRAINT [PK_DirectoriesBookmarksTag] PRIMARY KEY CLUSTERED 
(
	[IdBookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_DirectoriesBookmarksTag] UNIQUE NONCLUSTERED 
(
	[IdDirectory] ASC,
	[IdBookmark] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Movies]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Movies](
	[IdMovie] [int] NOT NULL,
	[IdDirectory] [int] NULL,
	[IdCD] [smallint] NULL,
 CONSTRAINT [PK_Movies] PRIMARY KEY CLUSTERED 
(
	[IdMovie] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesBookmarksTag]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoviesBookmarksTag](
	[IdBookmarkTag] [int] IDENTITY(1,1) NOT NULL,
	[IdMovie] [int] NOT NULL,
	[IdBookmark] [smallint] NOT NULL,
 CONSTRAINT [PK_MoviesBookmarksTag] PRIMARY KEY CLUSTERED 
(
	[IdBookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_MoviesBookmarksTag] UNIQUE NONCLUSTERED 
(
	[IdMovie] ASC,
	[IdBookmark] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoviesSpecsByLanguage]    Script Date: 11/26/2026 4:27:19 PM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeries]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeries](
	[IdTvSerie] [int] NOT NULL,
	[IdDirectory] [int] NULL,
	[IdCD] [smallint] NULL,
 CONSTRAINT [PK_TvSeries] PRIMARY KEY CLUSTERED 
(
	[IdTvSerie] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesBookmarksTag]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesBookmarksTag](
	[IdBookmarkTag] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerie] [int] NOT NULL,
	[IdBookmark] [smallint] NOT NULL,
 CONSTRAINT [PK_TvSeriesBookmarkTag] PRIMARY KEY CLUSTERED 
(
	[IdBookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_TvSeriesBookmarkTag] UNIQUE NONCLUSTERED 
(
	[IdBookmark] ASC,
	[IdTvSerie] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisode]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisode](
	[IdTvSerieEpisode] [int] NOT NULL,
	[IdTvSerieSeason] [int] NOT NULL,
	[Episode] [smallint] NOT NULL,
	[IdDirectory] [int] NULL,
	[IdCD] [smallint] NULL,
 CONSTRAINT [PK_TvSeriesEpisode] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieEpisode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisodeBookmarksTag]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesEpisodeBookmarksTag](
	[IdBookmarkTag] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerieEpisode] [int] NOT NULL,
	[IdBookmark] [smallint] NOT NULL,
 CONSTRAINT [PK_TvSeriesEpisodeBookmarksTag] PRIMARY KEY CLUSTERED 
(
	[IdBookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_TvSeriesEpisodeBookmarksTag] UNIQUE NONCLUSTERED 
(
	[IdBookmark] ASC,
	[IdTvSerieEpisode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesEpisodeSpecsByLanguage]    Script Date: 11/26/2026 4:27:19 PM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSeason]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesSeason](
	[IdTvSerieSeason] [int] NOT NULL,
	[IdTvSerie] [int] NOT NULL,
	[Season] [tinyint] NOT NULL,
	[IdDirectory] [int] NULL,
	[IdCD] [smallint] NULL,
 CONSTRAINT [PK_TvSeriesSeason] PRIMARY KEY CLUSTERED 
(
	[IdTvSerieSeason] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSeasonBookmarksTag]    Script Date: 11/26/2026 4:27:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TvSeriesSeasonBookmarksTag](
	[IdBookmarkTag] [int] IDENTITY(1,1) NOT NULL,
	[IdTvSerieSeason] [int] NOT NULL,
	[IdBookmark] [smallint] NOT NULL,
 CONSTRAINT [PK_TvSeriesSeasonBookmarksTag] PRIMARY KEY CLUSTERED 
(
	[IdBookmarkTag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_TvSeriesSeasonBookmarksTag] UNIQUE NONCLUSTERED 
(
	[IdBookmark] ASC,
	[IdTvSerieSeason] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSeasonSpecsByLanguage]    Script Date: 11/26/2026 4:27:19 PM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TvSeriesSpecsByLanguage]    Script Date: 11/26/2026 4:27:19 PM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MoviesBookmarksTag_Bookmark_Movie]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_MoviesBookmarksTag_Bookmark_Movie] ON [dbo].[MoviesBookmarksTag]
(
	[IdBookmark] ASC
)
INCLUDE([IdMovie]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_MoviesSpecs_Search]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_MoviesSpecs_Search] ON [dbo].[MoviesSpecsByLanguage]
(
	[IdLanguage] ASC
)
INCLUDE([IdMovie],[Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesBookmarksTag_Bookmark_TvSerie]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesBookmarksTag_Bookmark_TvSerie] ON [dbo].[TvSeriesBookmarksTag]
(
	[IdBookmark] ASC
)
INCLUDE([IdTvSerie]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_TvSeriesEpisode_IdTvSerieSeason]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_TvSeriesEpisode_IdTvSerieSeason] ON [dbo].[TvSeriesEpisode]
(
	[IdTvSerieSeason] ASC
)
INCLUDE([IdTvSerieEpisode],[IdDirectory],[IdCD]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesEpisodeBookmarksTag_Bookmark_Episode]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesEpisodeBookmarksTag_Bookmark_Episode] ON [dbo].[TvSeriesEpisodeBookmarksTag]
(
	[IdBookmark] ASC
)
INCLUDE([IdTvSerieEpisode]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_TvSeriesEpisodeSpecs_Search]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_TvSeriesEpisodeSpecs_Search] ON [dbo].[TvSeriesEpisodeSpecsByLanguage]
(
	[IdLanguage] ASC
)
INCLUDE([IdTvSerieEpisode],[Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_TvSeriesSeason_IdTvSerie]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_TvSeriesSeason_IdTvSerie] ON [dbo].[TvSeriesSeason]
(
	[IdTvSerie] ASC
)
INCLUDE([IdTvSerieSeason],[IdDirectory],[IdCD]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TvSeriesSeasonBookmarksTag_Bookmark_Season]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_TvSeriesSeasonBookmarksTag_Bookmark_Season] ON [dbo].[TvSeriesSeasonBookmarksTag]
(
	[IdBookmark] ASC
)
INCLUDE([IdTvSerieSeason]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_TvSeriesSeasonSpecs_Search]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_TvSeriesSeasonSpecs_Search] ON [dbo].[TvSeriesSeasonSpecsByLanguage]
(
	[IdLanguage] ASC
)
INCLUDE([IdTvSerieSeason],[Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_TvSeriesSpecs_IdTvSerie]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_TvSeriesSpecs_IdTvSerie] ON [dbo].[TvSeriesSpecsByLanguage]
(
	[IdTvSerie] ASC,
	[IdLanguage] ASC
)
INCLUDE([Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Beyond_TvSeriesSpecs_Search]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED INDEX [IX_Beyond_TvSeriesSpecs_Search] ON [dbo].[TvSeriesSpecsByLanguage]
(
	[IdLanguage] ASC
)
INCLUDE([IdTvSerie],[Title],[Overview]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_BookmarksSpecsByLanguage]    Script Date: 11/26/2026 4:27:19 PM ******/
CREATE NONCLUSTERED COLUMNSTORE INDEX [IX_BookmarksSpecsByLanguage] ON [dbo].[BookmarksSpecsByLanguage]
(
	[IdLanguage],
	[Bookmark]
)WITH (DROP_EXISTING = OFF, COMPRESSION_DELAY = 0) ON [PRIMARY]
GO
ALTER TABLE [dbo].[BookmarksSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_BookmarksSpecsByLanguage_Bookmarks] FOREIGN KEY([IdBookmark])
REFERENCES [dbo].[Bookmarks] ([IdBookmark])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[BookmarksSpecsByLanguage] CHECK CONSTRAINT [FK_BookmarksSpecsByLanguage_Bookmarks]
GO
ALTER TABLE [dbo].[Directories]  WITH CHECK ADD  CONSTRAINT [FK_Directories_Directories] FOREIGN KEY([ParentId])
REFERENCES [dbo].[Directories] ([IdDirectory])
GO
ALTER TABLE [dbo].[Directories] CHECK CONSTRAINT [FK_Directories_Directories]
GO
ALTER TABLE [dbo].[DirectoriesBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_DirectoriesBookmarksTag_Bookmarks] FOREIGN KEY([IdBookmark])
REFERENCES [dbo].[Bookmarks] ([IdBookmark])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[DirectoriesBookmarksTag] CHECK CONSTRAINT [FK_DirectoriesBookmarksTag_Bookmarks]
GO
ALTER TABLE [dbo].[DirectoriesBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_DirectoriesBookmarksTag_Directories] FOREIGN KEY([IdDirectory])
REFERENCES [dbo].[Directories] ([IdDirectory])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[DirectoriesBookmarksTag] CHECK CONSTRAINT [FK_DirectoriesBookmarksTag_Directories]
GO
ALTER TABLE [dbo].[Movies]  WITH CHECK ADD  CONSTRAINT [FK_Movies_CDs] FOREIGN KEY([IdCD])
REFERENCES [dbo].[CDs] ([IdCD])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[Movies] CHECK CONSTRAINT [FK_Movies_CDs]
GO
ALTER TABLE [dbo].[Movies]  WITH CHECK ADD  CONSTRAINT [FK_Movies_Directories] FOREIGN KEY([IdDirectory])
REFERENCES [dbo].[Directories] ([IdDirectory])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[Movies] CHECK CONSTRAINT [FK_Movies_Directories]
GO
ALTER TABLE [dbo].[MoviesBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_MoviesBookmarksTag_Bookmarks] FOREIGN KEY([IdBookmark])
REFERENCES [dbo].[Bookmarks] ([IdBookmark])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesBookmarksTag] CHECK CONSTRAINT [FK_MoviesBookmarksTag_Bookmarks]
GO
ALTER TABLE [dbo].[MoviesBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_MoviesBookmarksTag_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesBookmarksTag] CHECK CONSTRAINT [FK_MoviesBookmarksTag_Movies]
GO
ALTER TABLE [dbo].[MoviesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_MoviesSpecsByLanguage_Movies] FOREIGN KEY([IdMovie])
REFERENCES [dbo].[Movies] ([IdMovie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MoviesSpecsByLanguage] CHECK CONSTRAINT [FK_MoviesSpecsByLanguage_Movies]
GO
ALTER TABLE [dbo].[TvSeries]  WITH CHECK ADD  CONSTRAINT [FK_TvSeries_CDs] FOREIGN KEY([IdCD])
REFERENCES [dbo].[CDs] ([IdCD])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[TvSeries] CHECK CONSTRAINT [FK_TvSeries_CDs]
GO
ALTER TABLE [dbo].[TvSeries]  WITH CHECK ADD  CONSTRAINT [FK_TvSeries_Directories] FOREIGN KEY([IdDirectory])
REFERENCES [dbo].[Directories] ([IdDirectory])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[TvSeries] CHECK CONSTRAINT [FK_TvSeries_Directories]
GO
ALTER TABLE [dbo].[TvSeriesBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesBookmarksTag_Bookmarks] FOREIGN KEY([IdBookmark])
REFERENCES [dbo].[Bookmarks] ([IdBookmark])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesBookmarksTag] CHECK CONSTRAINT [FK_TvSeriesBookmarksTag_Bookmarks]
GO
ALTER TABLE [dbo].[TvSeriesBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesBookmarksTag_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesBookmarksTag] CHECK CONSTRAINT [FK_TvSeriesBookmarksTag_TvSeries]
GO
ALTER TABLE [dbo].[TvSeriesEpisode]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisode_CDs] FOREIGN KEY([IdCD])
REFERENCES [dbo].[CDs] ([IdCD])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[TvSeriesEpisode] CHECK CONSTRAINT [FK_TvSeriesEpisode_CDs]
GO
ALTER TABLE [dbo].[TvSeriesEpisode]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisode_Directories] FOREIGN KEY([IdDirectory])
REFERENCES [dbo].[Directories] ([IdDirectory])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[TvSeriesEpisode] CHECK CONSTRAINT [FK_TvSeriesEpisode_Directories]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeBookmarksTag_Bookmarks] FOREIGN KEY([IdBookmark])
REFERENCES [dbo].[Bookmarks] ([IdBookmark])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeBookmarksTag] CHECK CONSTRAINT [FK_TvSeriesEpisodeBookmarksTag_Bookmarks]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeBookmarksTag_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeBookmarksTag] CHECK CONSTRAINT [FK_TvSeriesEpisodeBookmarksTag_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesEpisodeSpecsByLanguage_TvSeriesEpisode] FOREIGN KEY([IdTvSerieEpisode])
REFERENCES [dbo].[TvSeriesEpisode] ([IdTvSerieEpisode])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesEpisodeSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesEpisodeSpecsByLanguage_TvSeriesEpisode]
GO
ALTER TABLE [dbo].[TvSeriesSeason]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeason_CDs] FOREIGN KEY([IdCD])
REFERENCES [dbo].[CDs] ([IdCD])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[TvSeriesSeason] CHECK CONSTRAINT [FK_TvSeriesSeason_CDs]
GO
ALTER TABLE [dbo].[TvSeriesSeason]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeason_Directories] FOREIGN KEY([IdDirectory])
REFERENCES [dbo].[Directories] ([IdDirectory])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[TvSeriesSeason] CHECK CONSTRAINT [FK_TvSeriesSeason_Directories]
GO
ALTER TABLE [dbo].[TvSeriesSeasonBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeasonBookmarksTag_Bookmarks] FOREIGN KEY([IdBookmark])
REFERENCES [dbo].[Bookmarks] ([IdBookmark])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSeasonBookmarksTag] CHECK CONSTRAINT [FK_TvSeriesSeasonBookmarksTag_Bookmarks]
GO
ALTER TABLE [dbo].[TvSeriesSeasonBookmarksTag]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeasonBookmarksTag_TvSeriesSeason] FOREIGN KEY([IdTvSerieSeason])
REFERENCES [dbo].[TvSeriesSeason] ([IdTvSerieSeason])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSeasonBookmarksTag] CHECK CONSTRAINT [FK_TvSeriesSeasonBookmarksTag_TvSeriesSeason]
GO
ALTER TABLE [dbo].[TvSeriesSeasonSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSeasonSpecsByLanguage_TvSeriesSeason] FOREIGN KEY([IdTvSerieSeason])
REFERENCES [dbo].[TvSeriesSeason] ([IdTvSerieSeason])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSeasonSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesSeasonSpecsByLanguage_TvSeriesSeason]
GO
ALTER TABLE [dbo].[TvSeriesSpecsByLanguage]  WITH CHECK ADD  CONSTRAINT [FK_TvSeriesSpecsByLanguage_TvSeries] FOREIGN KEY([IdTvSerie])
REFERENCES [dbo].[TvSeries] ([IdTvSerie])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TvSeriesSpecsByLanguage] CHECK CONSTRAINT [FK_TvSeriesSpecsByLanguage_TvSeries]
GO
ALTER TABLE [dbo].[Directories]  WITH CHECK ADD  CONSTRAINT [CK_NoTrailingSlash] CHECK  ((NOT [Directory] like '%/'))
GO
ALTER TABLE [dbo].[Directories] CHECK CONSTRAINT [CK_NoTrailingSlash]
GO
ALTER TABLE [dbo].[TvSeriesEpisode]  WITH CHECK ADD  CONSTRAINT [CK_TvSeriesEpisode_Episode_GT_Zero] CHECK  (([Episode]>(0)))
GO
ALTER TABLE [dbo].[TvSeriesEpisode] CHECK CONSTRAINT [CK_TvSeriesEpisode_Episode_GT_Zero]
GO
ALTER TABLE [dbo].[TvSeriesEpisode]  WITH CHECK ADD  CONSTRAINT [CK_TvSeriesEpisode_IdTvSerieSeason_GT_Zero] CHECK  (([IdTvSerieSeason]>(0)))
GO
ALTER TABLE [dbo].[TvSeriesEpisode] CHECK CONSTRAINT [CK_TvSeriesEpisode_IdTvSerieSeason_GT_Zero]
GO
ALTER TABLE [dbo].[TvSeriesSeason]  WITH CHECK ADD  CONSTRAINT [CK_TvSeriesSeason_IdTvSerie_GT_Zero] CHECK  (([IdTvSerie]>(0)))
GO
ALTER TABLE [dbo].[TvSeriesSeason] CHECK CONSTRAINT [CK_TvSeriesSeason_IdTvSerie_GT_Zero]
GO
ALTER TABLE [dbo].[TvSeriesSeason]  WITH CHECK ADD  CONSTRAINT [CK_TvSeriesSeason_Season_GT_Zero] CHECK  (([Season]>(0)))
GO
ALTER TABLE [dbo].[TvSeriesSeason] CHECK CONSTRAINT [CK_TvSeriesSeason_Season_GT_Zero]
GO
