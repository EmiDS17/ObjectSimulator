export interface SimulatedTypeModel {
  id: number;
  name: string;
}

export interface NamespaceModel {
  id: number;
  name: string;
  parent: string;
}

export interface AttributeModel {
  id: number;
  accessType: number;
  name: string;
  isStatic: boolean;
  referenceType: SimulatedTypeModel;
  instanceType: SimulatedTypeModel;
}

export interface ParameterModel {
  id: number;
  name: string;
  simulatedType: SimulatedTypeModel;
}

export interface LocalVariableModel {
  id: number;
  name: string;
  referenceType: SimulatedTypeModel;
  instanceType: SimulatedTypeModel;
}

export interface ParameterInstanceModel {
  id: number;
  name: string;
  instanceType: SimulatedTypeModel;
}

export interface InnerMethodModel {
  id: number;
  source: string;
  methodName: string;
  parameterInstances: ParameterInstanceModel[];
}

export interface MethodModel {
  id: number;
  name: string;
  isAbstract: boolean;
  isSealed: boolean;
  isStatic: boolean;
  isVirtual: boolean;
  isOverride: boolean;
  returnType: SimulatedTypeModel;
  accessType: number;
  parameters: ParameterModel[];
  localVariables: LocalVariableModel[];
  innerMethods: InnerMethodModel[];
}

export interface InterfaceModel {
  id: number;
  name: string;
}

export interface ClassDetailModel {
  id: number;
  name: string;
  isAbstract: boolean;
  isSealed: boolean;
  baseClass: SimulatedTypeModel;
  namespace: NamespaceModel;
  attributes: AttributeModel[];
  methods: MethodModel[];
  interfaces: InterfaceModel[];
} 