export enum AccessModifier {
    Public = 'public',
    Private = 'private',
    Protected = 'protected'
}

export interface AttributeCreateModel {
    id: number;
    name: string;
    simulatedType: string;
    accessType: number;
} 