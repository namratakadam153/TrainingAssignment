
console.log('customer module started!');

import BajajPerson from "./person";

export default class Customer extends BajajPerson {

    constructor(fname: string, lname: string, city: string) {
        super(fname, lname, city);
        console.log('customer class constructor executed');
    }
}

console.log('customer module ended!');
