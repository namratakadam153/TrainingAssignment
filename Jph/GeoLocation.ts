class GeoLocation {

    constructor(
        public lat: number,
        public lng: number
    ) {}

    getLocation(): string {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}

class Address {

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

export class User {

    public userId: number;
    public name: string;
    public username: string;
    public email: string;
    private _phone: string;
    public website: string;
    public address: Address;

    // Constructor overload 1
    constructor(userId: number, name: string, username: string, email: string,
        phone: string, website: string, address: Address);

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
            this.address = new Address("", "", "", "", new GeoLocation(0, 0));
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

const geo = new GeoLocation(18.5204, 73.8567);

const address = new Address(
    "MG Road",
    "Apt 101",
    "Pune",
    "411001",
    geo
);

const user1 = new User(
    1,
    "Aditya",
    "aditya123",
    "aditya@gmail.com",
    "9876543210",
    "aditya.com",
    address
);

const user2 = new User(
    "Namrata",
    "namrata@gmail.com"
);

console.log(user1.getUserInfo());
console.log(user2.getUserInfo());
console.log(user1.address.getAddress());
console.log(user1.address.geo.getLocation());
console.log(user2.address.getAddress());    
console.log(user2.address.geo.getLocation());