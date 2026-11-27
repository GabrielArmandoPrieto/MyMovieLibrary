import { inject } from "@angular/core";
import { Router } from "@angular/router";

export type Language = 'en' | 'es';
export const defaultRoot = ['/search'];
export type NumericString = string | null | undefined;

export function arrToDictionary<T, K extends keyof T>(
  arr: T[],
  fieldName: K
): Record<Extract<T[K], PropertyKey>, T> {
  const itemsMap = {} as Record<Extract<T[K], PropertyKey>, T>;

  arr.forEach((item) => {
    const keyValue = item[fieldName] as unknown as PropertyKey;
    if (keyValue !== undefined && keyValue !== null) {
      itemsMap[keyValue as Extract<T[K], PropertyKey>] = item;
    }
  });

  return itemsMap;
}

export function arrToDictionaryByFn<T, K extends PropertyKey>(
  arr: T[],
  keySelector: (item: T) => K | null | undefined
): Record<K, T> {
  const itemsMap = {} as Record<K, T>;

  arr.forEach((item) => {
    const keyValue = keySelector(item);
    if (keyValue !== undefined && keyValue !== null) {
      itemsMap[keyValue] = JSON.parse(JSON.stringify(item));
    }
  });

  return itemsMap;
}

export const isAControlledError = (error: any) => error?.name === 'EmptyError';

export function formatDateByLang(
  dateStr?: string | null,
  lang: string = 'es',
  style: 'short' | 'medium' | 'long' = 'medium'
): string {
  if (!dateStr) return '';

  const cleanDate = dateStr.split('T')[0];
  const parts = cleanDate.split('-');
  if (parts.length !== 3) return dateStr;

  const year = parseInt(parts[0], 10);
  if (year < 1920) return '';
  const month = parseInt(parts[1], 10) - 1;
  const day = parseInt(parts[2], 10);

  const date = new Date(year, month, day);
  if (isNaN(date.getTime())) return dateStr;

  const optionsMap: Record<string, Intl.DateTimeFormatOptions> = {
    short: { year: 'numeric', month: 'numeric', day: 'numeric' },
    medium: { year: 'numeric', month: 'short', day: 'numeric' },
    long: { year: 'numeric', month: 'long', day: 'numeric' }
  };

  return new Intl.DateTimeFormat(lang, optionsMap[style] || optionsMap['medium']).format(date);
}
