export enum AccessModifier {
    Public = 0,
    Private = 1,
    Protected = 2
}

export interface MethodParameterModel {
    parameterName: string;
    simulatedTypeName: string;
}

export interface MethodLocalVariableModel {
    localVariableName: string;
    simulatedTypeName: string;
}

export interface InnerMethodCallModel {
    innerMethodId: number;
    callerName: string;
}

export interface MethodCreateModel {
    methodName: string;
    isAbstract: boolean;
    isSealed: boolean;
    returnTypeName: string;
    accessTypeName: string;
    parameters: MethodParameterModel[];
    localVariables: MethodLocalVariableModel[];
    innerMethodCalls: InnerMethodCallModel[];
} 