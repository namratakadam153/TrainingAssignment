"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.PostComment = void 0;
class PostComment {
    commentId;
    postId;
    name;
    _email;
    _body;
    constructor(commentId, postId, name, _email, _body) {
        this.commentId = commentId;
        this.postId = postId;
        this.name = name;
        this._email = _email;
        this._body = _body;
    }
    get email() {
        return this._email;
    }
    set email(value) {
        if (!value.includes("@")) {
            throw new Error("Invalid email address");
        }
        this._email = value;
    }
    get body() {
        return this._body;
    }
    set body(value) {
        if (value.trim() === "") {
            throw new Error("Comment cannot be empty");
        }
        this._body = value;
    }
    getCommentInfo() {
        return `Comment ID: ${this.commentId}, Post ID: ${this.postId}, Name: ${this.name}, Email: ${this.email}`;
    }
}
exports.PostComment = PostComment;
//# sourceMappingURL=PostComment.js.map