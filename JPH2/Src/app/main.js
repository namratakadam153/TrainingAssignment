"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const api_services_js_1 = require("./api-services.js");
// Creating API service object
const api = new api_services_js_1.ApiService();
async function fetchResources() {
    // 1. Fetch single User
    const user = await api.getSingle("users", 1);
    console.log("Single User:", user);
    // 2. Fetch all Users
    const users = await api.getAll("users");
    console.log("All Users:", users);
    // 3. Fetch single Post
    const post = await api.getSingle("posts", 1);
    console.log("Single Post:", post);
    // 4. Fetch all Posts
    const posts = await api.getAll("posts");
    console.log("All Posts:", posts);
    // 5. Fetch single Comment
    const comment = await api.getSingle("comments", 1);
    console.log("Single Comment:", comment);
    // 6. Fetch all Comments
    const comments = await api.getAll("comments");
    console.log("All Comments:", comments);
    // 7. Fetch single Todo
    const todo = await api.getSingle("todos", 1);
    console.log("Single Todo:", todo);
    // 8. Fetch all Todos
    const todos = await api.getAll("todos");
    console.log("All Todos:", todos);
}
fetchResources().catch(error => console.error(error));
//# sourceMappingURL=main.js.map