export class PostComment {

    constructor(
        public commentId: number,
        public postId: number,
        public name: string,
        private _email: string,
        private _body: string
    ) {}

    get email(): string {
        return this._email;
    }

    set email(value: string) {
        if (!value.includes("@")) {
            throw new Error("Invalid email address");
        }
        this._email = value;
    }

    get body(): string {
        return this._body;
    }

    set body(value: string) {
        if (value.trim() === "") {
            throw new Error("Comment cannot be empty");
        }
        this._body = value;
    }

    getCommentInfo(): string {
        return `Comment ID: ${this.commentId}, Post ID: ${this.postId}, Name: ${this.name}, Email: ${this.email}`;
    }
}

const comment = new PostComment(
    501,
    101,
    "Aditya",
    "aditya@gmail.com",
    "Very informative post!"
);

console.log(comment.getCommentInfo());