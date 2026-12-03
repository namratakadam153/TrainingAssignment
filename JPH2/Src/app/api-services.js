"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.ApiService = void 0;
class ApiService {
    // Method 1: Fetch a single object
    async getSingle(resource, id) {
        const url = `https://jsonplaceholder.typicode.com/${resource}/${id}`;
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error(`Error: ${response.status}`);
        }
        const data = await response.json();
        return data;
    }
    // Method 2: Fetch all objects
    async getAll(resource) {
        const url = `https://jsonplaceholder.typicode.com/${resource}`;
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error(`Error: ${response.status}`);
        }
        const data = await response.json();
        return data;
    }
}
exports.ApiService = ApiService;
//# sourceMappingURL=api-services.js.map