
console.log('main module started');

import advanceMathModuleMessage, { square, squareroot } from "./app/advance-math";
import Customer from "./app/customer";

import basicMathModuleMessage, {
    addition,
    subtraction,
    multiplication,
    division
} from "./app/basic-math";

// Advance Math
console.log(advanceMathModuleMessage());
console.log(`Square: ${square(67)}`);
console.log(`Square Root: ${squareroot(25)}`);

// Basic Math
console.log(basicMathModuleMessage());

console.log(`Addition: ${addition(100, 200)}`);
console.log(`Subtraction: ${subtraction(500, 200)}`);
console.log(`Multiplication: ${multiplication(10, 450)}`);
console.log(`Division: ${division(1000, 200)}`);

// Customer
const c1 = new Customer("amrutha", "varshini", "hyderabad");
console.log(c1.getPersonInfo());

const c2 = new Customer("namrata", "kadam", "pune");
console.log(c2.getPersonInfo());

console.log('main module ended');
