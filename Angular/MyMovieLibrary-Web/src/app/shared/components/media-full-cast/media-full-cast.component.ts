import { Component, computed, inject, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonIcon } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { personOutline, arrowBackOutline } from 'ionicons/icons';
import { CastMemberPayload, CrewMemberPayload } from 'src/app/domain/models/beyond/movie.model';
import { NavigationService } from 'src/app/core/services/navigation.service';
import { TranslocoPipe } from '@jsverse/transloco';

@Component({
  selector: 'app-media-full-cast',
  standalone: true,
  imports: [CommonModule, IonIcon, TranslocoPipe],
  templateUrl: './media-full-cast.component.html',
  styleUrl: './media-full-cast.component.scss'
})
export class MediaFullCastComponent {
  private navigationS = inject(NavigationService);

  public title = input.required<string>();
  public releaseYear = input<number | string>('');
  public cast = input<CastMemberPayload[]>([]);
  public crew = input<CrewMemberPayload[]>([]);

  public backRequested = output<void>();

  constructor() {
    addIcons({ 'person-outline': personOutline, 'arrow-back-outline': arrowBackOutline });
  }

  public sortedCast = computed(() => {
    return [...this.cast()];
  });

  public groupedCrew = computed(() => {
    const groups: { [department: string]: CrewMemberPayload[] } = {};
    this.crew().forEach(member => {
      const dept = member.departmentName || 'Other';
      if (!groups[dept]) groups[dept] = [];
      groups[dept].push(member);
    });

    return Object.keys(groups).map(dept => ({
      department: dept,
      members: groups[dept].sort((a, b) => (b.person.popularity ?? 0) - (a.person.popularity ?? 0))
    }));
  });

  public onPersonClick(idCastAndCrew: string): void {
    if (idCastAndCrew) {
      this.navigationS.navigateToCastAndCrew(idCastAndCrew);
    }
  }

  public onBack(): void {
    this.backRequested.emit();
  }

  public onImgError(event: Event): void {
    (event.target as HTMLElement).style.display = 'none';
  }
}
