import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonModal, IonHeader, IonToolbar, IonTitle, IonFooter, IonButton, IonButtons } from '@ionic/angular/standalone';
import { TranslocoPipe } from '@jsverse/transloco';
import { InputService } from 'src/app/core/services/input.service';

@Component({
  selector: 'app-input-modal',
  templateUrl: './input-modal.component.html',
  styleUrls: ['./input-modal.component.scss'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    IonModal,
    IonHeader,
    IonToolbar,
    IonTitle,
    IonFooter,
    IonButton,
    IonButtons,
    TranslocoPipe,
  ]
})
export class InputModalComponent {
  public inputS = inject(InputService);

  onConfirm() {
    if (this.inputS.isModified()) {
      this.inputS.confirm(this.inputS.inputValue());
    }
  }

  onCancel() {
    this.inputS.cancel();
  }

  onKeydownEnter(event: Event) {
    const keyEvent = event as KeyboardEvent;
    if (!keyEvent.shiftKey) {
      event.preventDefault();
      this.onConfirm();
    }
  }
}
