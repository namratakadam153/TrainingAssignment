"use strict";
class Coment {
    constructor(postId, id, name, email, body) {
        this.postId = postId;
        this.id = id;
        this.name = name;
        this.email = email;
        this.body = body;
    }
    postId;
    id;
    name;
    email;
    body;
    getCommentInfo() {
        return `Post ID: ${this.postId}
Comment ID: ${this.id}
Name: ${this.name}
Email: ${this.email}
Body: ${this.body}`;
    }
}
//# sourceMappingURL=Comment.js.map