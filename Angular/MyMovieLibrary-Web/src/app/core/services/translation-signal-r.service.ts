import { inject, Injectable, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { AuthService } from './auth-service';

@Injectable({
  providedIn: 'root'
})
export class TranslationSignalRService {
  private authS = inject(AuthService);

  private hubConnection?: signalR.HubConnection;
  public isTranslating = signal<boolean>(false);

  constructor() {
    this.startConnection();
  }

  public startConnection(): void {
    let hubUrl = '';
    if (environment.apiUrl === '/api') {
      hubUrl = '/hubs/translation';
    } else {
      const baseUrl = environment.apiUrl.replace(/\/api\/?$/, '');
      hubUrl = `${baseUrl}/hubs/translation`;
    }

    console.log('>>> Connecting Translation SignalR to:', hubUrl);

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl, {
        accessTokenFactory: () => {
          return this.authS.token || localStorage.getItem('token') || '';
        }
      })
      .configureLogging(signalR.LogLevel.Information)
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('✅ Translation SignalR Connected');
        this.registerEvents();

      this.hubConnection?.invoke('RequestTranslationStatus')
        .catch(err => console.error('Error invoking RequestTranslationStatus:', err));
    })
    .catch((err) => console.error('❌ Error Translation SignalR:', err));
  }

  private registerEvents(): void {
    this.hubConnection?.on('OnTranslationStatusChanged', (isTranslating: boolean) => {
      console.log(`>>> SignalR Translation StatusChanged: isTranslating = ${isTranslating}`);
      this.isTranslating.set(isTranslating);
    });
  }

  public stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }
  }
}
