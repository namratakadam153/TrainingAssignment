
export class GeoLocation {

    constructor(
        public lat: number,
        public lng: number
    ) {}

    getLocation(): string {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}
