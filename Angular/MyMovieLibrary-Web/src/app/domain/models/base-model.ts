export abstract class BaseModel<T> {
  constructor(data?: Partial<T>) {
    if (data) {
      Object.assign(this, data);
    }
  }

  static fromJsonList<T extends BaseModel<T>>(
    this: new (data?: Partial<T>) => T,
    jsonList: Partial<T>[]
  ): T[] {
    if (!jsonList || !Array.isArray(jsonList)) return [];
    return jsonList.map(item => new this(item));
  }
}
