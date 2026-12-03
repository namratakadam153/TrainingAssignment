"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
console.log('customer module started!');
const person_1 = __importDefault(require("./person"));
class Customer extends person_1.default {
    constructor(fname, lname, city) {
        super(fname, lname, city);
        console.log('customer class constructor executed');
    }
}
exports.default = Customer;
console.log('customer module ended!');
//# sourceMappingURL=customer.js.map