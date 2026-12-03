// DreamNature — vanilla JavaScript interactions
const $ = (selector, root=document) => root.querySelector(selector);
const $$ = (selector, root=document) => [...root.querySelectorAll(selector)];

window.addEventListener("load", () => {
  setTimeout(() => $("#loader").classList.add("hidden"), 550);
  document.body.classList.remove("loading");
});
document.body.classList.add("loading");
$("#year").textContent = new Date().getFullYear();

// Mobile navigation
const menuToggle = $("#menuToggle"), nav = $("#nav");
menuToggle.addEventListener("click", () => {
  const open = nav.classList.toggle("open");
  menuToggle.setAttribute("aria-expanded", String(open));
  menuToggle.textContent = open ? "✕" : "☰";
});
$$(".nav-link").forEach(link => link.addEventListener("click", () => {
  nav.classList.remove("open"); menuToggle.setAttribute("aria-expanded", "false"); menuToggle.textContent = "☰";
}));

// Reveal elements as they enter the viewport
const revealObserver = new IntersectionObserver(entries => {
  entries.forEach(entry => {
    if(entry.isIntersecting){ entry.target.classList.add("visible"); revealObserver.unobserve(entry.target); }
  });
}, {threshold:.12});
$$(".reveal").forEach(el => revealObserver.observe(el));

// Current section navigation highlight
const sectionObserver = new IntersectionObserver(entries => {
  entries.forEach(entry => {
    if(entry.isIntersecting){
      $$(".nav-link").forEach(a => a.classList.toggle("active", a.getAttribute("href") === "#" + entry.target.id));
    }
  });
}, {rootMargin:"-35% 0px -55% 0px"});
$$("main section[id]").forEach(section => sectionObserver.observe(section));

// Hero mouse parallax (disabled on touch / reduced motion)
const heroArt = $(".hero-art");
if(matchMedia("(hover:hover) and (prefers-reduced-motion:no-preference)").matches){
  heroArt.addEventListener("mousemove", e => {
    const r=heroArt.getBoundingClientRect(), x=(e.clientX-r.left)/r.width-.5, y=(e.clientY-r.top)/r.height-.5;
    heroArt.style.transform=`translate(${x*10}px,${y*10}px)`;
  });
  heroArt.addEventListener("mouseleave",()=>heroArt.style.transform="translateY(15px)");
}

// Global play / pause
$("#watchBtn").addEventListener("click", () => {
  document.body.classList.toggle("paused");
  const paused=document.body.classList.contains("paused");
  $("#watchBtn").innerHTML=paused?'<span class="play-icon">▶</span> Resume experience':'<span class="play-icon">Ⅱ</span> Pause experience';
});
$$(".scene-toggle").forEach(btn=>btn.addEventListener("click",()=>{
  const scene=btn.closest(".world-card");
  scene.classList.toggle("scene-paused");
  scene.querySelectorAll("*").forEach(el=>el.style.animationPlayState=scene.classList.contains("scene-paused")?"paused":"running");
  btn.textContent=scene.classList.contains("scene-paused")?"▶":"Ⅱ";
}));

// Gallery category filters
$$(".filter").forEach(button=>button.addEventListener("click",()=>{
  $$(".filter").forEach(b=>b.classList.remove("active")); button.classList.add("active");
  const category=button.dataset.filter;
  $$(".gallery-item").forEach(item=>item.classList.toggle("hidden",category!=="all"&&item.dataset.category!==category));
}));

// Particle canvases: lightweight drifting dots, scaled for high-DPI screens
const particleSystems=[];
$$(".particle-canvas").forEach(canvas=>{
  const ctx=canvas.getContext("2d"); let particles=[], w=0,h=0;
  function resize(){const rect=canvas.getBoundingClientRect();w=rect.width;h=rect.height;const dpr=Math.min(devicePixelRatio||1,2);canvas.width=w*dpr;canvas.height=h*dpr;ctx.setTransform(dpr,0,0,dpr,0,0);particles=Array.from({length:Math.min(65,Math.floor(w/13)),},()=>({x:Math.random()*w,y:Math.random()*h,r:Math.random()*1.7+.3,v:.15+Math.random()*.45,a:.15+Math.random()*.55}));}
  resize();new ResizeObserver(resize).observe(canvas);
  particleSystems.push(()=>{ctx.clearRect(0,0,w,h);particles.forEach(p=>{p.y-=p.v;p.x+=Math.sin(p.y*.01)*.15;if(p.y<0){p.y=h;p.x=Math.random()*w}ctx.beginPath();ctx.arc(p.x,p.y,p.r,0,Math.PI*2);ctx.fillStyle=`rgba(220,245,220,${p.a})`;ctx.fill();});});
});
let animationRunning=true;
function animateParticles(){if(animationRunning&&!document.body.classList.contains("paused"))particleSystems.forEach(draw=>draw());requestAnimationFrame(animateParticles)}
animateParticles();

// Canvas frame sequence sample: generated landscape frames, replace with real images below.
const frameCanvas=$("#frameCanvas"), frameCtx=frameCanvas.getContext("2d"), frameStage=$("#frameStage"), frameCounter=$("#frameCounter");
const FRAME_COUNT=24; let frameIndex=0, canvasW=0,canvasH=0;
function resizeFrameCanvas(){const rect=frameCanvas.getBoundingClientRect(),dpr=Math.min(devicePixelRatio||1,2);canvasW=rect.width;canvasH=rect.height;frameCanvas.width=canvasW*dpr;frameCanvas.height=canvasH*dpr;frameCtx.setTransform(dpr,0,0,dpr,0,0);drawSampleFrame(frameIndex);}
function drawSampleFrame(index){
  const t=index/(FRAME_COUNT-1),w=canvasW,h=canvasH;if(!w||!h)return;
  const sky=frameCtx.createLinearGradient(0,0,0,h);sky.addColorStop(0,`hsl(${155+t*35}, 28%, ${18+t*12}%)`);sky.addColorStop(.6,"#263d31");sky.addColorStop(1,"#0a160d");frameCtx.fillStyle=sky;frameCtx.fillRect(0,0,w,h);
  // soft sun
  const sx=w*(.72-t*.18),sy=h*(.25+t*.08),rad=Math.min(w,h)*.12;
  const glow=frameCtx.createRadialGradient(sx,sy,2,sx,sy,rad*2.5);glow.addColorStop(0,"#fff5c6aa");glow.addColorStop(1,"#fff5c600");frameCtx.fillStyle=glow;frameCtx.fillRect(0,0,w,h);
  frameCtx.fillStyle="#d9e9b9";frameCtx.beginPath();frameCtx.arc(sx,sy,rad*.45,0,Math.PI*2);frameCtx.fill();
  // layered mountains
  for(let layer=0;layer<3;layer++){frameCtx.beginPath();frameCtx.moveTo(0,h);let base=h*(.52+layer*.13);for(let x=0;x<=w+20;x+=20){let y=base+Math.sin(x*.008+layer*2+t*3)*h*.035+Math.sin(x*.021+layer)*h*.025;frameCtx.lineTo(x,y)}frameCtx.lineTo(w,h);frameCtx.closePath();frameCtx.fillStyle=["#526d56","#29452f","#102718"][layer];frameCtx.fill();}
  // floating island silhouette
  frameCtx.save();frameCtx.translate(w*.5,h*(.58+Math.sin(t*Math.PI)*.04));frameCtx.scale(1+t*.04,1);frameCtx.beginPath();frameCtx.moveTo(-w*.34,0);frameCtx.quadraticCurveTo(-w*.15,-h*.12,0,-h*.08);frameCtx.quadraticCurveTo(w*.2,-h*.15,w*.34,0);frameCtx.lineTo(w*.2,h*.18);frameCtx.lineTo(-w*.16,h*.15);frameCtx.closePath();frameCtx.fillStyle="#152e1b";frameCtx.fill();
  // stylized trees
  for(let i=0;i<13;i++){let x=-w*.29+i*w*.048,y=-h*.04-Math.sin(i*1.4)*h*.035;frameCtx.fillStyle="#0b1e10";frameCtx.fillRect(x-2,y,4,h*.09);frameCtx.beginPath();frameCtx.moveTo(x,y-h*.13);frameCtx.lineTo(x-h*.055,y+h*.015);frameCtx.lineTo(x+h*.055,y+h*.015);frameCtx.closePath();frameCtx.fillStyle=i%3?"#23452a":"#365b38";frameCtx.fill();}
  frameCtx.restore();
  // floating motes
  for(let i=0;i<45;i++){let x=(i*83.7+index*1.7)%w,y=(i*41.3+Math.sin(index*.1+i)*20)%h;frameCtx.fillStyle="rgba(220,245,190,.45)";frameCtx.fillRect(x,y,1.5,1.5)}
  frameCounter.textContent=String(index+1).padStart(2,"0")+" — "+FRAME_COUNT;
}
let targetFrame=0,drawFrame=0;
function updateFrameScroll(){const r=frameStage.getBoundingClientRect(),travel=frameStage.offsetHeight-innerHeight;const progress=Math.min(1,Math.max(0,-r.top/Math.max(1,travel)));targetFrame=Math.round(progress*(FRAME_COUNT-1));}
function frameLoop(){if(drawFrame!==targetFrame){drawFrame+=Math.sign(targetFrame-drawFrame);drawSampleFrame(drawFrame)}requestAnimationFrame(frameLoop)}
window.addEventListener("scroll",updateFrameScroll,{passive:true});window.addEventListener("resize",resizeFrameCanvas);resizeFrameCanvas();updateFrameScroll();frameLoop();

// REAL IMAGE SEQUENCE OPTION:
// 1) Put files in public/frames/ named frame_0001.jpg, frame_0002.jpg ...
// 2) Replace drawSampleFrame(index) with image drawing logic and preload only nearby frames.
// Example:
// const frameImages = new Map();
// function getFrame(i){ if(!frameImages.has(i)){const img=new Image();img.src=`/frames/frame_${String(i+1).padStart(4,"0")}.jpg`;frameImages.set(i,img)}return frameImages.get(i)}
// In drawSampleFrame: const img=getFrame(index); if(img.complete) frameCtx.drawImage(img,0,0,canvasW,canvasH);
