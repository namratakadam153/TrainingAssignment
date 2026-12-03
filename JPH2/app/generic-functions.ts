
// Generic function to return a single value
export function getValue<T>(value: T): T {
    return value;
}

// Generic function to return an array
export function getArray<T>(items: T[]): T[] {
    return items;
}

// Generic function to return the first element
export function getFirst<T>(items: T[]): T | undefined {
    return items[0];
}
