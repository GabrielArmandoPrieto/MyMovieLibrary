import { EntityToAddDirectoryType } from "../../enums/beyond.enums";
import { BaseModel } from "../base-model";

export class MediaTaskModel extends BaseModel<MediaTaskModel> {
  idMediaTask!: number;
  mediaId!: string;
  mediaType!: EntityToAddDirectoryType;
  postedOn!: string;
  finishedOn!: string;
  status!: string;

  get durationInMinutes(): number | null {
    if (!this.postedOn || !this.finishedOn) return null;
    const start = new Date(this.postedOn).getTime();
    const end = new Date(this.finishedOn).getTime();
    return Math.round((end - start) / 60000);
  }

  get statusTranslationKey(): string {
    return `SYSTEM.TASK_STATUS.${this.status.toUpperCase()}`;
  }
}
