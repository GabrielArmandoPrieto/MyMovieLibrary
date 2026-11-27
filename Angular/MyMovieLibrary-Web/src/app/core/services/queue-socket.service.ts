import { inject, Injectable, Injector, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { ProcessingTaskMedia } from 'src/app/domain/models/core/enqueue-media.model';
import { environment } from 'src/environments/environment';
import { AuthService } from './auth-service';

@Injectable({
  providedIn: 'root',
})
export class QueueSocketService {
  private injector = inject(Injector);
  private authS = inject(AuthService);

  private hubConnection?: signalR.HubConnection;
  public activeTask = signal<ProcessingTaskMedia | null>(null);

  public startConnection(): void {
    if (!this.authS.isAdmin) {
      return;
    }

    let hubUrl = '';
    if (environment.apiUrl === '/api') {
      hubUrl = '/hubs/media-queue';
    } else {
      const baseUrl = environment.apiUrl.replace(/\/api\/?$/, '');
      hubUrl = `${baseUrl}/hubs/media-queue`;
    }

    console.log('>>> Connecting SignalR to:', hubUrl);

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl, {
        accessTokenFactory: () => {
          return this.authS.token || '';
        }
      })
      .configureLogging(signalR.LogLevel.Information)
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('✅ SignalR Connected');
        this.registerEvents();

        this.hubConnection?.invoke('RequestActiveTask')
          .catch(err => console.error('Error invoking RequestActiveTask:', err));
      })
      .catch((err) => console.error('❌ Error SignalR:', err));
  }

  private registerEvents(): void {
    this.hubConnection?.on('TaskProgressUpdated', (task: ProcessingTaskMedia | null) => {
      console.log('>>> SignalR TaskProgressUpdated:', task);
      this.activeTask.set(task);
    });

    this.hubConnection?.on('TaskFinished', () => {
      console.log('>>> SignalR TaskFinished');
      this.activeTask.set(null);
    });
  }

  public stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }
  }
}
