
console.log('person module started!');

export default class person {

    constructor(
        public firstname: string,
        public lastname: string,
        public city: string
    ) {
        console.log('person class constructor');
    }

    getPersonInfo(): string {
        return `Person ${this.firstname} ${this.lastname} lives in city ${this.city}`;
    }
}

console.log('person module ended!');
