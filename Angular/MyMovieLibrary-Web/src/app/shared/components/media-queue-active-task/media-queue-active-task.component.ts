import { Component, ChangeDetectionStrategy, inject, computed, Injector } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslocoDirective, TranslocoPipe } from '@jsverse/transloco';
import { QueueSocketService } from 'src/app/core/services/queue-socket.service';
import { LanguageService } from 'src/app/core/services/language.service';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-media-queue-active-task',
  standalone: true,
  imports: [CommonModule, TranslocoPipe, TranslocoDirective],
  templateUrl: './media-queue-active-task.component.html',
  styleUrls: ['./media-queue-active-task.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MediaQueueActiveTaskComponent {
  private queueSocketS = inject(QueueSocketService);
  private languageS = inject(LanguageService);
  private injector = inject(Injector);

  public currentLanguage = toSignal(this.languageS.currentLang$, { injector: this.injector });
  public activeTask = this.queueSocketS.activeTask;

  public localizedTitle = computed(() => {
    const lang = this.currentLanguage();
    const task = this.activeTask();

    if (!task || !task.title) return 'Crawl in progress...';

    const titles = task.title as Record<string, string>;

    if (lang && titles[lang]) {
      return titles[lang];
    }
    if (titles['es']) return titles['es'];
    if (titles['en']) return titles['en'];

    const firstValue = Object.values(titles)[0];
    return firstValue || 'Crawl in progress...';
  });
}
