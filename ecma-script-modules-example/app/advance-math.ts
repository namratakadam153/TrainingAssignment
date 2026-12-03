
console.log('Advance Math module started!');

export default function advanceMathModuleMessage(): string {
    return "I am coming from advance math module";
}

export function square(num: number): number {
    return num * num;
}

export function squareroot(num: number): number {
    return Math.sqrt(num);
}

console.log('Advance Math module ended!');
