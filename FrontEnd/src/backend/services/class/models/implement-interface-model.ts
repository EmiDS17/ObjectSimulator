export interface ImplementInterfaceParameterModel {
  parameterName: string;
  referenceTypeName: string;
}

export interface ImplementInterfaceLocalVariableModel {
  localVariableName: string;
  referenceTypeName: string;
  instanceTypeName: string;
}

export interface ImplementInterfaceParameterInstanceModel {
  parameterName: string;
  instanceTypeName: string;
}

export interface ImplementInterfaceInnerMethodCallModel {
  innerMethodId: number;
  callerName: string;
  parameterInstances: ImplementInterfaceParameterInstanceModel[];
}

export interface ImplementInterfaceMethodModel {
  methodName: string;
  isAbstract: boolean;
  isSealed: boolean;
  isStatic: boolean;
  isVirtual: boolean;
  isOverride: boolean;
  returnTypeName: string;
  accessTypeName: string;
  parameters: ImplementInterfaceParameterModel[];
  localVariables: ImplementInterfaceLocalVariableModel[];
  innerMethodCalls: ImplementInterfaceInnerMethodCallModel[];
}

export interface ImplementInterfaceModel {
  interfaceName: string;
  methods: ImplementInterfaceMethodModel[];
} 