import { Injectable } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { Storage } from '@ionic/storage-angular';

export interface CacheHandlerParameters {
  pointers: (FormControl | FormGroup | VariableRef)[];
}

export class VariableRef {
  public getValue: () => any;
  public setValue: (value: any) => any;

  constructor(getValue: () => any, setValue: (value: any) => any) {
    this.getValue = getValue;
    this.setValue = setValue;
  }
}

export enum CacheViews {
  'search-home',
  'search-directories',
  'search-cds',
  'directories',
  'cds'
}

export interface ControlIdentifier {
  name: string;
  control: FormControl;
}

export class CacheHandler {
  pointers: {
    formControls: FormControl[];
    variableRef: VariableRef[];
    formGroups: FormGroup[];
  };
  private lastParameters?: CacheHandlerParameters;
  public cacheValues: any[] = [];
  public formControlEqvByLabel: string[] = [];
  public onCached?: () => void;

  constructor(public storage: Storage | null, private storageKey: string, initialData?: any[]) {
    this.pointers = {
      formControls: [],
      variableRef: [],
      formGroups: []
    };

    if (initialData) {
      this.cacheValues = initialData;
    }
  }

  get hasValues() {
    return this.cacheValues && this.cacheValues.length > 0;
  }

  public init(parameters?: CacheHandlerParameters) {
    if (parameters) {
      this.lastParameters = parameters;
    }

    const paramsToUse = parameters || this.lastParameters;

    this.pointers = {
      formControls: [],
      variableRef: [],
      formGroups: []
    };

    if (paramsToUse) {
      paramsToUse.pointers.forEach(n => {
        if (n instanceof FormControl) {
          this.pointers.formControls.push(n as FormControl);
        }
        else if (n instanceof FormGroup) {
          const formGroupRef = n as FormGroup;
          this.pointers.formGroups.push(formGroupRef);
          Object.keys(formGroupRef.controls).forEach(controlName => {
            this.pointers.formControls.push(formGroupRef.get(controlName) as FormControl);
          });
        }
        else if (n instanceof VariableRef) {
          this.pointers.variableRef.push(n as VariableRef);
        }
      });
    }

    if (this.cacheValues.length > 0) {
      let index = 0;
      this.pointers.formControls.forEach(p => {
        if (index < this.cacheValues.length) p.patchValue(this.cacheValues[index++]);
      });
      this.pointers.variableRef.forEach(p => {
        // if (index < this.cacheValues.length) p.setValue(JSON.parse(JSON.stringify(this.cacheValues[index++])));
        if (index < this.cacheValues.length) {
          const val = this.cacheValues[index++];
          if (val != null) {
            p.setValue(JSON.parse(JSON.stringify(val)));
          }
          else {
            p.setValue(undefined);
          }
        };
      });
    }
  }

  cache() {
    this.cacheValues = [];
    this.pointers.formControls.forEach(n => this.cacheValues.push(n.value));
    this.pointers.variableRef.forEach(n => this.cacheValues.push(n.getValue()));

    this.storage?.set(this.storageKey, this.cacheValues);
    if (this.onCached) this.onCached();
  }

  getCacheValue(controlName: string) {
    const i = this.formControlEqvByLabel?.findIndex(n => n === controlName);
    if (!this.cacheValues || i === -1 || i === undefined) { return null; }

    return this.cacheValues[i];
  }

  getCacheValueByIndex(index: number) {
    if (!this.cacheValues) { return null; }
    return this.cacheValues[index];
  }

  setCacheValue(controlName: string, value: any) {
    if (!this.cacheValues) { this.cacheValues = []; }
    const i = this.formControlEqvByLabel.findIndex(n => n === controlName);
    this.cacheValues[i] = value;
  }

  copyControlPointersFrom(item: CacheHandler, identifiers: ControlIdentifier[]) {
    identifiers.forEach(g => {
      const pointer = item.formControlEqvByLabel.map((n, i) => {
        if (g.name === n) { return { control: g.control, value: item.pointers.formControls[i].value }; }
        return null;
      }).find(n => n);

      if (pointer) {
        pointer.control.setValue(pointer.value);
      }
    });
  }
}

@Injectable({
  providedIn: 'root'
})
export class CacheViewService {
  private static handlers: { [id: string]: CacheHandler } = { };
  private static storageInstance: Storage | null = null;
  private static preloadedData: { [key: string]: any } = {};

  private static isReady: Promise<void>;

  private static getKey(cacheView: CacheViews | string): string {
    if (typeof cacheView === 'number') {
      return CacheViews[cacheView];
    }
    return String(cacheView);
  }

  public static exist(cacheView: CacheViews): CacheHandler {
    const key = CacheViewService.getKey(cacheView);
    return CacheViewService.handlers[key];
  }

  public static deleteItem(cacheView: CacheViews) {
    const key = CacheViewService.getKey(cacheView);
    delete CacheViewService.handlers[key];
    delete CacheViewService.preloadedData[key];
    (CacheViewService.storageInstance as any)?.remove(key);
  }

  constructor(private storage: Storage) {
    if (!CacheViewService.isReady) {
      CacheViewService.isReady = this.initStorage();
    }
  }

  private async initStorage() {
    if (!CacheViewService.storageInstance) {
      const storage = await this.storage.create();
      CacheViewService.storageInstance = storage;

      Object.keys(CacheViewService.handlers).forEach(key => {
        CacheViewService.handlers[key].storage = storage;
      });

      await storage.forEach((value, key) => {
        CacheViewService.preloadedData[key] = value;
        if (CacheViewService.handlers[key]) {
          CacheViewService.handlers[key].cacheValues = value;
          CacheViewService.handlers[key].init();
        }
      });
    }
  }

  public async waitUntilReady(): Promise<void> {
    if (CacheViewService.isReady) {
      await CacheViewService.isReady;
    }
  }

  public init(cacheView: CacheViews, parameters?: CacheHandlerParameters): CacheHandler {
    const cacheViewString = CacheViewService.getKey(cacheView);

    if (!CacheViewService.handlers[cacheViewString]) {
      const initialData = CacheViewService.preloadedData[cacheViewString];

      CacheViewService.handlers[cacheViewString] = new CacheHandler(
        CacheViewService.storageInstance,
        cacheViewString,
        initialData
      );
    }

    if (CacheViewService.storageInstance) {
      CacheViewService.handlers[cacheViewString].storage = CacheViewService.storageInstance;
    }

    CacheViewService.handlers[cacheViewString].init(parameters);
    return CacheViewService.handlers[cacheViewString];
  }

  public insertCacheHandlerIfNotExist(cacheView: CacheViews, handler: CacheHandler): { existPreviously: boolean; handler: CacheHandler; } {
    const cacheViewString = CacheViewService.getKey(cacheView);

    if (!CacheViewService.handlers[cacheViewString]) {
      CacheViewService.handlers[cacheViewString] = handler;
      return {
        existPreviously: false,
        handler: CacheViewService.handlers[cacheViewString]
      };
    }

    return {
      existPreviously: true,
      handler: CacheViewService.handlers[cacheViewString]
    };
  }

  dispose() {
    CacheViewService.handlers = {};
    CacheViewService.preloadedData = {};
    CacheViewService.storageInstance?.clear();
  }
}
