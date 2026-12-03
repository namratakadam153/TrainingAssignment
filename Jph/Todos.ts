export class Todo {

    constructor(
        public todoId: number,
        public userId: number,
        private _title: string,
        private _completed: boolean
    ) {}

    get title(): string {
        return this._title;
    }

    set title(value: string) {
        if (value.trim() === "") {
            throw new Error("Todo title cannot be empty");
        }
        this._title = value;
    }

    get completed(): boolean {
        return this._completed;
    }

    set completed(value: boolean) {
        this._completed = value;
    }

    getTodoInfo(): string {
        return `Todo ID: ${this.todoId}, User ID: ${this.userId}, Title: ${this.title}, Completed: ${this.completed}`;
    }
}

const todo = new Todo(
    201,
    1,
    "Learn TypeScript",
    false
);

console.log(todo.getTodoInfo());