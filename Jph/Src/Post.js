export class Post {
    postId;
    userId;
    _title;
    _body;
    constructor(postId, userId, _title, _body) {
        this.postId = postId;
        this.userId = userId;
        this._title = _title;
        this._body = _body;
    }
    get title() {
        return this._title;
    }
    set title(value) {
        if (value.trim() === "") {
            throw new Error("Post title cannot be empty");
        }
        this._title = value;
    }
    get body() {
        return this._body;
    }
    set body(value) {
        if (value.trim() === "") {
            throw new Error("Post body cannot be empty");
        }
        this._body = value;
    }
    getPostInfo() {
        return `Post ID: ${this.postId}, User ID: ${this.userId}, Title: ${this.title}`;
    }
}
const post = new Post(101, 1, "Learning TypeScript", "TypeScript is interesting");
console.log(post.getPostInfo());
//# sourceMappingURL=Post.js.map