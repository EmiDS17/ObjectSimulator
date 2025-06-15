export interface SimulatedTypeModel {
  id: number;
  name: string;
}

export interface AttributeModel {
  id: number;
  accessType: number;
  name: string;
  simulatedType: SimulatedTypeModel;
}

export interface ParameterModel {
  id: number;
  name: string;
  simulatedType: SimulatedTypeModel;
}

export interface LocalVariableModel {
  id: number;
  name: string;
  simulatedType: SimulatedTypeModel;
}

export interface InnerMethodModel {
  id: number;
  source: string;
  methodName: string;
}

export interface MethodModel {
  id: number;
  name: string;
  isAbstract: boolean;
  isSealed: boolean;
  returnType: SimulatedTypeModel;
  accessType: number;
  parameters: ParameterModel[];
  localVariables: LocalVariableModel[];
  innerMethods: InnerMethodModel[];
}



export interface ClassDetailModel {
  id: number;
  name: string;
  isAbstract: boolean;
  isSealed: boolean;
  baseClass: ClassDetailModel;
  attributes: AttributeModel[];
  methods: MethodModel[];
} 