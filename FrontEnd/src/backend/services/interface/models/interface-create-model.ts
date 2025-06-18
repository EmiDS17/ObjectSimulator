export interface InterfaceParameterModel {
    parameterName: string;
    referenceTypeName: string;
}

export interface InterfaceLocalVariableModel {
    localVariableName: string;
    referenceTypeName: string;
    instanceTypeName: string;
}

export interface InterfaceParameterInstanceModel {
    parameterName: string;
    instanceTypeName: string;
}

export interface InterfaceInnerMethodCallModel {
    innerMethodId: number;
    callerName: string;
    parameterInstances: InterfaceParameterInstanceModel[];
}

export interface InterfaceMethodModel {
    methodName: string;
    isAbstract: boolean;
    isSealed: boolean;
    isStatic: boolean;
    isVirtual: boolean;
    isOverride: boolean;
    returnTypeName: string;
    accessTypeName: string;
    parameters: InterfaceParameterModel[];
    localVariables: InterfaceLocalVariableModel[];
    innerMethodCalls: InterfaceInnerMethodCallModel[];
}

export interface InterfaceCreateModel {
    name: string;
    namespaceName: string;
    methods: InterfaceMethodModel[];
} 