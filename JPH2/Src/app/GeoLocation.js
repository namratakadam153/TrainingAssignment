"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.GeoLocation = void 0;
class GeoLocation {
    lat;
    lng;
    constructor(lat, lng) {
        this.lat = lat;
        this.lng = lng;
    }
    getLocation() {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}
exports.GeoLocation = GeoLocation;
//# sourceMappingURL=GeoLocation.js.map