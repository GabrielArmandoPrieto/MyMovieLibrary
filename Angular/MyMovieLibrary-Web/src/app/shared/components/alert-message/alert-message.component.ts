import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';

export type AlertType = 'error' | 'success' | 'warning' | 'info';

@Component({
  selector: 'app-alert-message',
  templateUrl: './alert-message.component.html',
  styleUrls: ['./alert-message.component.scss'],
  imports: [CommonModule]
})
export class AlertMessageComponent {
  @Input() message?: string;
  @Input() translocoMessage?: string;
  @Input() type: AlertType = 'error';

  constructor() { }

  get hadMessage() {
    return this.message || this.translocoMessage;
  }
}
