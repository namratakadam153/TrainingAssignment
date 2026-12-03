# DreamNature (HTML5 + CSS + Vanilla JavaScript)

A cinematic surreal nature experience built without React or a build tool.

## Run in VS Code (Windows)
1. Extract this folder.
2. Open the `dreamnature` folder in VS Code.
3. Install the **Live Server** extension (by Ritwick Dey).
4. Right-click `index.html` → **Open with Live Server**.
5. Your browser opens the site. Save edits and Live Server refreshes automatically.

You can also double-click `index.html`; Live Server is recommended for consistent local behavior.

## Project structure
```
dreamnature/
├── index.html
├── css/
│   └── style.css
├── js/
│   └── main.js
├── images/          # Add your local artwork here
├── frames/          # Add frame sequences here
└── README.md
```

## Features
- Responsive cinematic landing page and navigation
- Floating Forest and Dream Ocean CSS scenes
- Drifting canvas particles and animation pause/resume
- Reveal-on-scroll and mouse parallax
- Pinterest-like CSS masonry gallery with category filters
- Canvas scroll frame study (procedurally drawn sample)

## Add your own images
1. Copy an image into `images/`, e.g. `images/forest.jpg`.
2. In `index.html`, replace a remote image URL with `images/forest.jpg`.
3. Keep image names simple (no spaces). Prefer WebP/AVIF and compressed images.
4. Unsplash images in this starter are remote demo assets and require internet. Replace with local images for offline use.

## Customize the scenes
- Forest: `.forest-scene`, `.scene-sun`, `.scene-cloud`, `.scene-island`, `.scene-waterfall` in `css/style.css`.
- Ocean: `.ocean-scene`, `.moon`, `.wave`, `.floating-flower` in `css/style.css`.
- Timing and particle count: `js/main.js` (search `particleSystems`).
- Colors and typography: CSS variables at the top of `css/style.css`.

## MP4 to image frames using FFmpeg
Install FFmpeg and ensure `ffmpeg` works in Command Prompt:
```bat
ffmpeg -version
```
Extract 24 frames per second (adjust fps and size as needed):
```bat
mkdir frames
ffmpeg -i nature.mp4 -vf "fps=24,scale=1280:-2" frames/frame_%04d.jpg
```
For a lighter sequence, use 12 fps and width 960:
```bat
ffmpeg -i nature.mp4 -vf "fps=12,scale=960:-2" frames/frame_%04d.jpg
```
Frames are named `frame_0001.jpg`, `frame_0002.jpg`, etc. Put them in `public/frames/` if you later use a server-based project, or in this project's `frames/` folder and reference them as `frames/frame_0001.jpg`.

## Use real frames in the canvas
The sample animation is generated with canvas drawing so the page works immediately. In `js/main.js`, near the bottom, see **REAL IMAGE SEQUENCE OPTION**. It demonstrates lazy image creation. To use real footage:
- Set `FRAME_COUNT` to the number of extracted frames.
- Implement `getFrame(index)` with your naming pattern.
- In `drawSampleFrame(index)`, draw the loaded image to canvas when it is ready.
- Preload only the current frame and a small neighborhood (for example index ±2), not the entire sequence.
- For large sequences, resize/compress source frames and use WebP where supported. Avoid hundreds of full-resolution images loaded at once.

## Troubleshooting
- **Blank page:** check the browser DevTools Console (F12); verify `css/style.css` and `js/main.js` paths.
- **Images not visible:** remote Unsplash images need internet; test a URL or replace with local assets.
- **Live Server not listed:** install/enable the Live Server extension, then reload VS Code.
- **Canvas looks blurry:** resize canvas with devicePixelRatio (already handled in this starter).
- **Mobile menu stays open:** tap a nav link or the menu close icon.
- **Animations don't move:** check reduced-motion settings; the browser may honor “Reduce motion”.
- **FFmpeg not recognized:** add FFmpeg's `bin` directory to Windows PATH and restart VS Code/Command Prompt.
