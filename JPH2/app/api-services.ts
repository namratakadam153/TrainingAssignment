
export class ApiService {

    // Method 1: Fetch a single object
    async getSingle<T>(
        resource: string,
        id: number
    ): Promise<T> {

        const url = `https://jsonplaceholder.typicode.com/${resource}/${id}`;

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error(`Error: ${response.status}`);
        }

        const data: T = await response.json();

        return data;
    }

    // Method 2: Fetch all objects
    async getAll<T>(
        resource: string
    ): Promise<T[]> {

        const url = `https://jsonplaceholder.typicode.com/${resource}`;

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error(`Error: ${response.status}`);
        }

        const data: T[] = await response.json();

        return data;
    }
}
