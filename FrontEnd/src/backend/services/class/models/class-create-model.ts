interface SimulatedType {
    id: number;
    name: string;
}

interface NamespaceDto {
    id: number;
    name: string;
    parent: null;
}

interface ClassDto {
    id: number;
    name: string;
    isAbstract: boolean;
    isSealed: boolean;
    baseClass: ClassDto | null;
    namespace: NamespaceDto;
    attributes: Attribute[];
    methods: Method[];
}

interface ReferenceType {
    id: number;
    name: string;
}

interface InstanceType {
    id: number;
    name: string;
}

interface Attribute {
    id: number;
    accessType: number;
    name: string;
    isStatic: boolean;
    referenceType: ReferenceType;
    instanceType: InstanceType;
}

interface Parameter {
    id: number;
    name: string;
    simulatedType: SimulatedType;
}

interface LocalVariable {
    id: number;
    name: string;
    referenceType: ReferenceType;
    instanceType: InstanceType;
}

interface ParameterInstance {
    id: number;
    name: string;
    instanceType: InstanceType;
}

interface InnerMethod {
    id: number;
    source: string;
    methodName: string;
    parameterInstances: ParameterInstance[];
}

interface Method {
    id: number;
    name: string;
    isAbstract: boolean;
    isSealed: boolean;
    isStatic: boolean;
    isVirtual: boolean;
    isOverride: boolean;
    returnType: SimulatedType;
    accessType: number;
    parameters: Parameter[];
    localVariables: LocalVariable[];
    innerMethods: InnerMethod[];
}

interface InterfaceDto {
    id: number;
    name: string;
}

export interface ClassCreateModel {
    id: number;
    name: string;
    isAbstract: boolean;
    isSealed: boolean;

    baseClass: ClassDto | null;
    namespace: NamespaceDto;
    Interfaces: InterfaceDto[];

    attributes: Attribute[];
    methods: Method[];
    interfaces: InterfaceDto[];
}