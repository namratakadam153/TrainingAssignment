
export interface UserResponse {
    id: number;
    name: string;
    username: string;
    email: string;
    address: {
        street: string;
        suite: string;
        city: string;
        zipcode: string;
        geo: {
            lat: string;
            lng: string;
        };
    };
    phone: string;
    website: string;
}

export interface PostResponse {
    userId: number;
    id: number;
    title: string;
    body: string;
}

export interface CommentResponse {
    postId: number;
    id: number;
    name: string;
    email: string;
    body: string;
}

export interface TodoResponse {
    userId: number;
    id: number;
    title: string;
    completed: boolean;
}
