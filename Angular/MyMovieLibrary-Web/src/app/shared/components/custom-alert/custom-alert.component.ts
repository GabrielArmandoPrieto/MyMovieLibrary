import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslocoDirective } from '@jsverse/transloco';
import { AlertService } from 'src/app/core/services/alert.service';
import { IonIcon } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  alertCircleOutline,
  informationCircleOutline,
  helpCircleOutline
} from 'ionicons/icons';

@Component({
  selector: 'app-custom-alert',
  standalone: true,
  imports: [CommonModule, TranslocoDirective, IonIcon],
  templateUrl: './custom-alert.component.html',
  styleUrls: ['./custom-alert.component.scss']
})
export class CustomAlertComponent {
  public alertS = inject(AlertService);

  constructor() {
    addIcons({
      'alert-circle-outline': alertCircleOutline,
      'information-circle-outline': informationCircleOutline,
      'help-circle-outline': helpCircleOutline
    });
  }
}
