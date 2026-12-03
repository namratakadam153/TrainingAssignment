"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.User = void 0;
const Address_js_1 = require("./Address.js");
const GeoLocation_js_1 = require("./GeoLocation.js");
class User {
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
            this.address = new Address_js_1.Address("", "", "", "", new GeoLocation_js_1.GeoLocation(0, 0));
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
exports.User = User;
//# sourceMappingURL=User.js.map