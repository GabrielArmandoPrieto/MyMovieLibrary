import { Component, computed, inject, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonIcon } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { personOutline } from 'ionicons/icons';
import { CastMemberPayload, CrewMemberPayload } from 'src/app/domain/models/beyond/movie.model';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { TranslocoPipe } from '@jsverse/transloco';

@Component({
  selector: 'app-media-cast-crew',
  standalone: true,
  imports: [CommonModule, IonIcon, TranslocoPipe],
  templateUrl: './media-cast-crew.component.html',
  styleUrl: './media-cast-crew.component.scss'
})
export class MediaCastCrewComponent {
  private navigationS = inject(NavigationService);

  public cast = input<CastMemberPayload[]>([]);
  public crew = input<CrewMemberPayload[]>([]);

  public viewFullCastRequested = output<void>();

  constructor() {
    addIcons({ 'person-outline': personOutline });
  }

  public topCast = computed(() => {
    return [...this.cast()]
      .slice(0, 10);
  });

  public onPersonClick(idCastAndCrew: string): void {
    if (idCastAndCrew) {
      this.navigationS.navigateToCastAndCrew(idCastAndCrew);
    }
  }

  public onViewFullCast(): void {
    this.viewFullCastRequested.emit();
  }

  public onImgError(event: Event): void {
    (event.target as HTMLElement).style.display = 'none';
  }
}
