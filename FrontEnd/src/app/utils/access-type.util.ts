/**
 * Access Type Mapping Utility
 * Ensures consistent mapping throughout the application:
 * - public = 1
 * - private = 2  
 * - protected = 3
 */

export const ACCESS_TYPE_MAP = {
  'public': 1,
  'private': 2,
  'protected': 3
} as const;

export const ACCESS_TYPE_OPTIONS = ['public', 'private', 'protected'];

export function getAccessTypeText(value: number): string {
  const reverseMap = {
    1: 'public',
    2: 'private',
    3: 'protected'
  } as const;
  
  return reverseMap[value as keyof typeof reverseMap] || 'public';
}

export function getAccessTypeNumber(text: string): number {
  return ACCESS_TYPE_MAP[text as keyof typeof ACCESS_TYPE_MAP] || 1;
}

export function isValidAccessType(value: number): boolean {
  return value >= 1 && value <= 3;
} 