import { Component, computed, inject, signal, Signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AlertMessageComponent } from '../../shared/components/alert-message/alert-message.component';
import { AuthService } from '../../core/services/auth-service';
import { UserCredentialsModel, ValidateCredentialsResult } from '../../domain/models/system/user.model';
import { firstValueFrom } from 'rxjs';
import { LoadingService } from '../../core/services/loading.service';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
  styleUrl: './login.page.scss',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    AlertMessageComponent,
    TranslocoDirective
  ]
})
export class LoginPage {
  private authS = inject(AuthService);
  private loadingS = inject(LoadingService);

  public payload = new  UserCredentialsModel({ username: '', password: '' });
  public errorType = signal<ValidateCredentialsResult | null>(null);
  public submitting = computed(() => this.loadingS.isLoading());

  async onLogin(event: Event) {
    event.preventDefault();
    this.errorType.set(null)

    if (!this.payload.username.trim() || !this.payload.password.trim()) {
      this.errorType.set('InvalidUserPassword');
      return;
    }

    try {
      const r = await this.authS.login(this.payload);
      if (r !== 'Success') {
        this.errorType.set(r);
        return;
      }

      this.payload = new UserCredentialsModel({ username: '', password: '' });
    } catch {
      this.errorType.set('Error');
    }
  }
}
