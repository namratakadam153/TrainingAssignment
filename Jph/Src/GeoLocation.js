class GeoLocation {
    lat;
    lng;
    constructor(lat, lng) {
        this.lat = lat;
        this.lng = lng;
    }
    getLocation() {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}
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
export class User {
    userId;
    name;
    username;
    email;
    _phone;
    website;
    address;
    // Constructor implementation
    constructor(userIdOrName, nameOrEmail, username, email, phone, website, address) {
        if (typeof userIdOrName === "number") {
            this.userId = userIdOrName;
            this.name = nameOrEmail;
            this.username = username;
            this.email = email;
            this._phone = phone;
            this.website = website;
            this.address = address;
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
    get phone() {
        return this._phone;
    }
    set phone(value) {
        if (value.trim() === "") {
            throw new Error("Phone cannot be empty");
        }
        this._phone = value;
    }
    getUserInfo() {
        return `User: ${this.name}, Email: ${this.email}, Phone: ${this.phone}`;
    }
}
const geo = new GeoLocation(18.5204, 73.8567);
const address = new Address("MG Road", "Apt 101", "Pune", "411001", geo);
const user1 = new User(1, "Aditya", "aditya123", "aditya@gmail.com", "9876543210", "aditya.com", address);
const user2 = new User("Namrata", "namrata@gmail.com");
console.log(user1.getUserInfo());
console.log(user2.getUserInfo());
console.log(user1.address.getAddress());
console.log(user1.address.geo.getLocation());
console.log(user2.address.getAddress());
console.log(user2.address.geo.getLocation());
//# sourceMappingURL=GeoLocation.js.map