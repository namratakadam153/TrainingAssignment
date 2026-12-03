"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Address = void 0;
class Address {
    street;
    suite;
    city;
    zipcode;
    geo;
    constructor(street, suite, city, zipcode, geo) {
        this.street = street;
        this.suite = suite;
        this.city = city;
        this.zipcode = zipcode;
        this.geo = geo;
    }
    getAddress() {
        return `${this.street}, ${this.suite}, ${this.city}, ${this.zipcode}`;
    }
}
exports.Address = Address;
//# sourceMappingURL=Address.js.map