export enum AccessModifier {
    Public = 1,
    Private = 2,
    Protected = 3
}

export interface MethodParameterModel {
    parameterName: string;
    referenceTypeName: string;
}

export interface MethodLocalVariableModel {
    localVariableName: string;
    referenceTypeName: string;
    instanceTypeName: string;
}

export interface ParameterInstanceModel {
    parameterName: string;
    instanceTypeName: string;
}

export interface InnerMethodCallModel {
    innerMethodId: number;
    callerName: string;
    parameterInstances: ParameterInstanceModel[];
}

export interface MethodCreateModel {
    methodName: string;
    isAbstract: boolean;
    isSealed: boolean;
    isStatic: boolean;
    isVirtual: boolean;
    isOverride: boolean;
    returnTypeName: string;
    accessTypeName: string;
    parameters: MethodParameterModel[];
    localVariables: MethodLocalVariableModel[];
    innerMethodCalls: InnerMethodCallModel[];
} 