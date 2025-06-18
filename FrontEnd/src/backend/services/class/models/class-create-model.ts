interface SimulatedType {
    id: number;
    name: string;
}

interface Attribute {
    id: number;
    accessType: number;
    name: string;
    simulatedType: SimulatedType;
}

interface Parameter {
    id: number;
    name: string;
    simulatedType: SimulatedType;
}

interface LocalVariable {
    id: number;
    name: string;
    simulatedType: SimulatedType;
}

interface InnerMethod {
    id: number;
    source: string;
    methodName: string;
}

interface Method {
    id: number;
    name: string;
    isAbstract: boolean;
    isSealed: boolean;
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
<<<<<<< Updated upstream
    baseClass?: string;
=======
    baseClass: ClassDto | null;
    namespace: NamespaceDto;
    Interfaces: InterfaceDto[];
>>>>>>> Stashed changes
    attributes: Attribute[];
    methods: Method[];
}