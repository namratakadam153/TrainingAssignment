"use strict";
class User {
    constructor(id, name, email, phone) {
        this.id = id;
        this.name = name;
        this.email = email;
        this.phone = phone;
    }
    id;
    name;
    email;
    phone;
    getUserInfo() {
        return `ID: ${this.id}
Name: ${this.name}
Email: ${this.email}
Phone: ${this.phone}`;
    }
}
const user1 = new User(1, "John Doe", "john.doe@gmail.com", "123-456-7890");
console.log(user1.getUserInfo());
//# sourceMappingURL=User.js.map