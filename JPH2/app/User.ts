
import { Address } from "./Address.js";
import { GeoLocation } from "./GeoLocation.js";

export class User {

    public userId: number;
    public name: string;
    public username: string;
    public email: string;
    private _phone: string;
    public website: string;
    public address: Address;

    // Constructor overload 1
    constructor(
        userId: number,
        name: string,
        username: string,
        email: string,
        phone: string,
        website: string,
        address: Address
    );

    // Constructor overload 2
    constructor(name: string, email: string);

    // Constructor implementation
    constructor(
        userIdOrName: number | string,
        nameOrEmail: string,
        username?: string,
        email?: string,
        phone?: string,
        website?: string,
        address?: Address
    ) {
        if (typeof userIdOrName === "number") {
            this.userId = userIdOrName;
            this.name = nameOrEmail;
            this.username = username!;
            this.email = email!;
            this._phone = phone!;
            this.website = website!;
            this.address = address!;
        }
        else {
            this.userId = 0;
            this.name = userIdOrName;
            this.username = "";
            this.email = nameOrEmail;
            this._phone = "";
            this.website = "";
            this.address = new Address(
                "", "", "", "",
                new GeoLocation(0, 0)
            );
        }
    }

    get phone(): string {
        return this._phone;
    }

    set phone(value: string) {
        if (value.trim() === "") {
            throw new Error("Phone cannot be empty");
        }
        this._phone = value;
    }

    getUserInfo(): string {
        return `User: ${this.name}, Email: ${this.email}, Phone: ${this.phone}`;
    }
}
