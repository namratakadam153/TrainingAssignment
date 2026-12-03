
import { GeoLocation } from "./GeoLocation.js";

export class Address {

    constructor(
        public street: string,
        public suite: string,
        public city: string,
        public zipcode: string,
        public geo: GeoLocation
    ) {}

    getAddress(): string {
        return `${this.street}, ${this.suite}, ${this.city}, ${this.zipcode}`;
    }
}
