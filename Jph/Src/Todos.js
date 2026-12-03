export class Todo {
    todoId;
    userId;
    _title;
    _completed;
    constructor(todoId, userId, _title, _completed) {
        this.todoId = todoId;
        this.userId = userId;
        this._title = _title;
        this._completed = _completed;
    }
    get title() {
        return this._title;
    }
    set title(value) {
        if (value.trim() === "") {
            throw new Error("Todo title cannot be empty");
        }
        this._title = value;
    }
    get completed() {
        return this._completed;
    }
    set completed(value) {
        this._completed = value;
    }
    getTodoInfo() {
        return `Todo ID: ${this.todoId}, User ID: ${this.userId}, Title: ${this.title}, Completed: ${this.completed}`;
    }
}
const todo = new Todo(201, 1, "Learn TypeScript", false);
console.log(todo.getTodoInfo());
//# sourceMappingURL=Todos.js.map