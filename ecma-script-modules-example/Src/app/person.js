"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
console.log('person module started!');
class person {
    firstname;
    lastname;
    city;
    constructor(firstname, lastname, city) {
        this.firstname = firstname;
        this.lastname = lastname;
        this.city = city;
        console.log('person class constructor');
    }
    getPersonInfo() {
        return `Person ${this.firstname} ${this.lastname} lives in city ${this.city}`;
    }
}
exports.default = person;
console.log('person module ended!');
//# sourceMappingURL=person.js.map