import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class LoadingService {
  private loadingState = signal<boolean>(false);

  readonly isLoading = this.loadingState.asReadonly();

  show() {
    this.loadingState.set(true);
  }

  hide() {
    this.loadingState.set(false);
  }

  setLoading(state: boolean) {
    this.loadingState.set(state);
  }
}
