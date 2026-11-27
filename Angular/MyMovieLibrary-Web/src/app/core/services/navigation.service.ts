import { inject, Injectable, signal } from '@angular/core';
import { Router, UrlTree } from '@angular/router';
import { NavController } from '@ionic/angular/standalone';
import { SearchCrawlItemModel, SearchResultsMediaType, SearchResultsModel } from 'src/app/domain/models/beyond/search.model';
import { NumericString } from '../etc';
import { EditModeService } from './edit-mode.service';
import { DirectoryContentItem, DirectoryItem, EntityToAddDirectoryType, GetDirectoriesMap } from 'src/app/domain/models/beyond/directory.model';
import { LoadingService } from './loading.service';
import { CookieService } from './cookie.service';
import { CDContent, EntityToAddCDType, GetCDsResponse } from 'src/app/domain/models/beyond/cd.model';
import { CastAndCrewTvMoviePayload } from 'src/app/domain/models/beyond/person.model';

type NavigationOptions = Parameters<NavController['navigateForward']>[1];
export type SummaryType = 'directory' | 'cd';
export type ViewMode = 'list' | 'grid';

@Injectable({
  providedIn: 'root',
})
export class NavigationService {
  private readonly Series = 'series';
  private readonly Season = 'season';

  private navigationController = inject(NavController);
  private editModeS = inject(EditModeService);
  private loadingS = inject(LoadingService);
  private cookieS = inject(CookieService);
  private router = inject(Router);

  private readonly LAST_DIRECTORY_VISITED_KEY = 'mymoviewlibrary_last_directory_visited';
  private readonly LAST_CD_VISITED_KEY = 'mymoviewlibrary_last_cd_visited';

  public summaryItems = signal<SearchResultsModel[]>([]);
  public summaryAddCallback = signal<((item: SearchResultsModel) => Promise<void>) | null>(null);
  public summaryRemoveCallback = signal<((item: SearchResultsModel) => Promise<void>) | null>(null);
  public summaryType = signal<SummaryType | null>(null);
  public viewModeCD = signal<ViewMode>('list');
  public viewModeDirectory = signal<ViewMode>('list');

  private get LastDirectoryVisited() {
    const d = this.cookieS.get<string | null>(this.LAST_DIRECTORY_VISITED_KEY);
    return d;
  }
  private set LastDirectoryVisited(directory: string | null) {
    this.cookieS.set(this.LAST_DIRECTORY_VISITED_KEY, directory, { expires: 36500, secure: true });
  }

  private get LastCdVisited() {
    const d = this.cookieS.get<string | null>(this.LAST_CD_VISITED_KEY);
    return d;
  }
  private set LastCdVisited(cd: string | null) {
    this.cookieS.set(this.LAST_CD_VISITED_KEY, cd, { expires: 36500, secure: true });
  }

  public navigateRoot(url: string | UrlTree | any[], options?: NavigationOptions) {
    if (this.loadingS.isLoading()) return;
    this.navigationController.navigateRoot(url, options);
  }

  public navigateForward(url: string | UrlTree | any[], options?: NavigationOptions) {
    if (this.loadingS.isLoading()) return;
    if (document.activeElement instanceof HTMLElement) {
      document.activeElement.blur();
    }

    this.navigationController.navigateForward(url, options);
  }

  public navigateBack(url: string | UrlTree | any[], options?: NavigationOptions) {
    if (this.loadingS.isLoading()) return;
    this.navigationController.navigateBack(url, options);
  }

  /** By Default goes forward... */
  public navigateToMediaDetail(item: SearchResultsModel
    | SearchCrawlItemModel
    | DirectoryContentItem
    | GetDirectoriesMap
    | DirectoryItem
    | CDContent
    | GetCDsResponse
    | CastAndCrewTvMoviePayload, forward = true) {
    const isDirectory = item.iType === 'GetDirectoriesMap'
      || (item.iType === 'DirectoryContentItem' && item.type === 'directory');
    const isCD = item.iType === 'GetCDsResponse' ;
    const getId = () => {
      if (item.iType === 'SearchResultsModel') { return item.id; }
      if (item.iType === 'SearchCrawlItemModel') { return item.idItemOnDB; }
      if (item.iType === 'GetDirectoriesMap') { return item.idDirectory; }
      if (item.iType === 'DirectoryContentItem') { return item.id; }
      if (item.iType === 'DirectoryItem') { return item.idDirectory; }
      if (item.iType === 'CDContent') { return item.id; }
      if (item.iType === 'GetCDsResponse') { return item.idCd; }
      if (item.iType === 'CastAndCrewTvMoviePayload') { return item.id; }

      return (item as any)['id'];
    }

    const getUrl = () => {
      const getMediaType = (): SearchResultsMediaType | EntityToAddDirectoryType | EntityToAddCDType | 'cd' => {
        if (item.iType === 'SearchResultsModel') { return item.mediaType; }
        if (item.iType === 'GetDirectoriesMap') { return 'directory'; }
        if (item.iType === 'DirectoryItem') { return 'directory'; }
        if (item.iType === 'DirectoryContentItem') { return item.type; }
        if (item.iType === 'SearchCrawlItemModel') {
          if (item.mediaType === 'person') { return 'castAndCrew'}
          return item.mediaType as SearchResultsMediaType;
        }
        if (item.iType === 'CDContent') { return item.type; }
        if (item.iType === 'CastAndCrewTvMoviePayload') { return item.type; }

        return 'cd';
      }

      switch(getMediaType()) {
        case 'movie': return 'movie';
        case 'castAndCrew': return 'person';
        case 'tv':
        case 'tvSeries': return this.Series;
        case 'tvSeason': return this.Season;
        case 'directory': return 'directories';
        case 'tvEpisode': return 'episode'
        default: return 'cds';
      }
    };

    if (isDirectory) {
      this.LastDirectoryVisited = `/${getUrl()}/${getId()}`;
    }

    if (isCD) {
      this.LastCdVisited = `/${getUrl()}/${getId()}`;
    }

    if (forward) {
      this.navigateForward([`/${getUrl()}`, getId()]);
    }
    else {
      this.navigateRoot([`/${getUrl()}`, getId()]);
    }

    return `/${getUrl()}/${getId()}`;
  }

  public navigateToDirectory(id: NumericString) {
    if (id) {
      this.navigateForward(['/directories', id]);
      this.LastDirectoryVisited = `/directories/${id}`;
    }
  }

  public navigateToCd(id: NumericString = null) {
    if (id) {
      this.navigateForward(['/cds', id]);
      return;
    }

    this.LastCdVisited = '/cds';
    this.router.navigateByUrl('/cds');
  }

  public navigateToSeries(id: NumericString) {
    this.navigateForward([this.Series, id]);
  }

  public navigateToCastAndCrew(id: NumericString) {
    this.navigateForward(['/person', id]);
  }

  public navigateToSeason(id: NumericString) {
    this.navigateForward([this.Season, id]);
  }

  public navigateToEpisode(id: NumericString) {
    this.navigateForward(['/episode', id]);
  }

  /** By Default goes root... */
  public navigateTo(url: string, forward = false) {
    this.editModeS.existConfirmMessage(() => {
      if (forward) {
        this.navigateForward(url);
      }
      else {
        this.navigateRoot(url);
      }
    })
  }

  public clearSummary() {
    this.summaryType.set(null);
    this.summaryItems.set([]);
    this.summaryAddCallback.set(null);
    this.summaryRemoveCallback.set(null);
  }

  public navigateToLastDirectoryVisited() {
    this.navigateTo(this.LastDirectoryVisited ?? '/directories');
  }

  public navigateToLastCdVisited() {
    this.navigateTo(this.LastCdVisited ?? '/cds');
  }
}

