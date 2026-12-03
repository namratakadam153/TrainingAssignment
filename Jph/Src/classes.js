"use strict";
class Post {
    constructor(userId, id, title, body) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.body = body;
    }
    userId;
    id;
    title;
    body;
    getPostInfo() {
        return `User ID: ${this.userId}
Post ID: ${this.id}
Title: ${this.title}
Body: ${this.body}`;
    }
}
const post1 = new Post(1, 101, "Introduction to TypeScript", "TypeScript is a strongly typed programming language.");
console.log(post1.getPostInfo());
//# sourceMappingURL=classes.js.map