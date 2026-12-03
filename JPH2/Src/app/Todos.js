"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Todo = void 0;
class Todo {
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
exports.Todo = Todo;
//# sourceMappingURL=Todos.js.map