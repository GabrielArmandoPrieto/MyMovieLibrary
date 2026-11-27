import { Component, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonicModule } from '@ionic/angular';

@Component({
  selector: 'app-bookmark-item',
  templateUrl: './bookmark-item.component.html',
  styleUrl: './bookmark-item.component.scss',
  standalone: true,
  imports: [CommonModule, IonicModule]
})
export class BookmarkItemComponent {
  public label = input.required<string>();
  public removable = input<boolean>(false);
  public removed = output<void>();

  public onRemove(event: MouseEvent): void {
    event.stopPropagation();
    this.removed.emit();
  }
}
