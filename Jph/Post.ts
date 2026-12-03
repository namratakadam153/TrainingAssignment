export class Post {

    constructor(
        public postId: number,
        public userId: number,
        private _title: string,
        private _body: string
    ) {}

    get title(): string {
        return this._title;
    }

    set title(value: string) {
        if (value.trim() === "") {
            throw new Error("Post title cannot be empty");
        }
        this._title = value;
    }

    get body(): string {
        return this._body;
    }

    set body(value: string) {
        if (value.trim() === "") {
            throw new Error("Post body cannot be empty");
        }
        this._body = value;
    }

    getPostInfo(): string {
        return `Post ID: ${this.postId}, User ID: ${this.userId}, Title: ${this.title}`;
    }
}

const post = new Post(
    101,
    1,
    "Learning TypeScript",
    "TypeScript is interesting"
);

console.log(post.getPostInfo());