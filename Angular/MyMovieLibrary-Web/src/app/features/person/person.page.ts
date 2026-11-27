import { Component, computed, inject, signal, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonContent, IonFab, IonFabButton, IonIcon } from '@ionic/angular/standalone';
import { TranslocoPipe } from '@jsverse/transloco';
import { PersonService } from 'src/app/core/services/person.service';
import { NavigationService } from 'src/app/core/services/navigation.service';
import {
  CastAndCrewTvMoviePayload,
  NormalizedActingGroup,
  NormalizedDepartmentGroup
} from 'src/app/domain/models/beyond/person.model';
import { addIcons } from 'ionicons';
import { personOutline, arrowBackOutline, filmOutline, arrowUpOutline } from 'ionicons/icons';
import { LanguageService } from 'src/app/core/services/language.service';

@Component({
  selector: 'app-person',
  templateUrl: './person.page.html',
  styleUrls: ['./person.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    IonContent,
    TranslocoPipe,
    IonIcon,
    IonFab,
    IonFabButton,
  ],
  providers: [
    PersonService
  ]
})
export class PersonPage {
  @ViewChild(IonContent) content!: IonContent;
  public personS = inject(PersonService);
  private navigationS = inject(NavigationService);
  public languageS = inject(LanguageService);

  public showFullCredits = signal<boolean>(false);
  public showScrollTop = signal<boolean>(false);

  constructor() {
    addIcons({
      'person-outline': personOutline,
      'arrow-back-outline': arrowBackOutline,
      'film-outline': filmOutline,
      'arrow-up-outline': arrowUpOutline,
    });
  }

  public onScroll(event: CustomEvent): void {
    const scrollTop = event.detail.scrollTop;
    this.showScrollTop.set(scrollTop > 300);
  }

  public scrollToTop(): void {
    this.content?.scrollToTop(400);
  }

  public person = computed(() => this.personS.person());

  // Extrae todos los items de actuaciones (acting) ordenados por fecha descendente
  public allActingItems = computed<CastAndCrewTvMoviePayload[]>(() => {
    const rawActing = this.person()?.acting ?? [];
    const items: CastAndCrewTvMoviePayload[] = [];

    for (const group of rawActing) {
      const groupItems = group.items ?? group.Value ?? [];
      items.push(...groupItems);
    }

    return items.sort((a, b) => {
      const dateA = a.date ? new Date(a.date).getTime() : 0;
      const dateB = b.date ? new Date(b.date).getTime() : 0;
      return dateB - dateA;
    });
  });

  // Top 10 producciones más recientes para el carrusel principal
  public top10Productions = computed(() => {
    return this.allActingItems().slice(0, 10);
  });

  // Agrupado de actuación (acting) normalizado por año para la vista extendida
  public normalizedActingGroups = computed<NormalizedActingGroup[]>(() => {
    const rawActing = this.person()?.acting ?? [];
    return rawActing.map(g => ({
      year: g.key ?? g.Key ?? 0,
      items: g.items ?? g.Value ?? []
    })).sort((a, b) => b.year - a.year);
  });

  // Agrupado por departamentos (crew) normalizado para la vista extendida
  public normalizedDepartmentGroups = computed<NormalizedDepartmentGroup[]>(() => {
    const rawDepts = this.person()?.departments ?? [];
    return rawDepts.map(g => ({
      department: g.key ?? g.Key ?? 'Other',
      items: g.items ?? g.Value ?? []
    }));
  });

  public toggleFullCredits(show: boolean): void {
    this.showFullCredits.set(show);
  }

  public onMediaClick(item: CastAndCrewTvMoviePayload): void {
    this.navigationS.navigateToMediaDetail(item);
  }

  public onImgError(event: Event): void {
    (event.target as HTMLElement).style.display = 'none';
  }
}
