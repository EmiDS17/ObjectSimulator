export enum AccessModifier {
    Public = 'public',
    Private = 'private',
    Protected = 'protected'
}

export interface AttributeCreateModel {
    id: number;
    name: string;
    isStatic: boolean;
    accessType: number;
    referenceType: string;
    instanceType: string;
} 