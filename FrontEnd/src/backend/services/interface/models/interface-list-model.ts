export interface InterfaceListModel {
  interfaces: InterfaceModel[];
}

export interface InterfaceModel {
  id: number;
  name: string;
  namespaceName: string;
  methods: InterfaceMethodModel[];
}

export interface InterfaceMethodModel {
  methodName: string;
  returnTypeName: string;
  parameters: InterfaceParameterModel[];
}

export interface InterfaceParameterModel {
  parameterName: string;
  referenceTypeName: string;
} 