
import { ApiService } from "./api-services.js";

import type {
    UserResponse,
    PostResponse,
    CommentResponse,
    TodoResponse
} from "./ApiResponses.js";

// Creating API service object

const api = new ApiService();

async function fetchResources() {

    // 1. Fetch single User
    const user = await api.getSingle<UserResponse>("users", 1);
    console.log("Single User:", user);

    // 2. Fetch all Users
    const users = await api.getAll<UserResponse>("users");
    console.log("All Users:", users);

    // 3. Fetch single Post
    const post = await api.getSingle<PostResponse>("posts", 1);
    console.log("Single Post:", post);

    // 4. Fetch all Posts
    const posts = await api.getAll<PostResponse>("posts");
    console.log("All Posts:", posts);

    // 5. Fetch single Comment
    const comment = await api.getSingle<CommentResponse>("comments", 1);
    console.log("Single Comment:", comment);

    // 6. Fetch all Comments
    const comments = await api.getAll<CommentResponse>("comments");
    console.log("All Comments:", comments);

    // 7. Fetch single Todo
    const todo = await api.getSingle<TodoResponse>("todos", 1);
    console.log("Single Todo:", todo);

    // 8. Fetch all Todos
    const todos = await api.getAll<TodoResponse>("todos");
    console.log("All Todos:", todos);
}

fetchResources().catch(error => console.error(error));
