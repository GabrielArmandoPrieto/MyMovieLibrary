import { EntityToAddDirectoryType } from "../../enums/beyond.enums";
import { ProcessingTaskStatus } from "../../enums/system.enums";
import { BaseModel } from "../base-model";

export class ProcessingTaskMediaModel extends BaseModel<ProcessingTaskMediaModel> {
  id!: string; // Guid en C#
  mediaId?: string;
  mediaType!: EntityToAddDirectoryType;
  status!: ProcessingTaskStatus;
  progress: number = 0;
  step?: string;
  postedOn!: string;
  finishedOn?: string;
  posterUrl?: string;
  mediaTitle?: Record<string, string>;

  get isCompleted(): boolean {
    return this.status === ProcessingTaskStatus.Completed;
  }

  get isRunning(): boolean {
    return this.status === ProcessingTaskStatus.FetchingData;
  }

  get isQueued(): boolean {
    return this.status === ProcessingTaskStatus.Queued;
  }

  get isSkipped(): boolean {
    return this.status === ProcessingTaskStatus.SkipFromQueue;
  }

  get progressPercentage(): number {
    return Math.round((this.progress || 0) * 100);
  }

  get statusColor(): string {
    switch (this.status) {
      case ProcessingTaskStatus.Completed: return 'success';
      case ProcessingTaskStatus.FetchingData: return 'primary';
      case ProcessingTaskStatus.Queued: return 'warning';
      case ProcessingTaskStatus.SkipFromQueue: return 'medium';
      case ProcessingTaskStatus.Error: return 'danger';
      default: return 'medium';
    }
  }

  get ionIcon(): string {
    switch (this.mediaType) {
      case EntityToAddDirectoryType.movie: return 'film-outline';
      case EntityToAddDirectoryType.tv: return 'tv-outline';
      default: return 'hardware-chip-outline';
    }
  }
}
