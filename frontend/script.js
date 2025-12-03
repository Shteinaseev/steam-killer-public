const container = document.querySelector('.three-container');
console.log(container)

const scene = new THREE.Scene();

scene.background = new THREE.Color(0x0a0a15);

const camera = new THREE.PerspectiveCamera(75, window.innerWidth / window.innerHeight, 0.1, 1000);
const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setSize(window.innerWidth, window.innerHeight);
container.appendChild(renderer.domElement);

// Неоновый свет
const light = new THREE.PointLight(0x00ff88, 2);
light.position.set(0, 0, 5);
scene.add(light);

// Куб как заглушка
const geometry = new THREE.BoxGeometry(3, 4, 0.5);
const material = new THREE.MeshBasicMaterial({ color: 0x00ff88, wireframe: true });
const cube = new THREE.Mesh(geometry, material);
scene.add(cube);

camera.position.z = 8;

function animate() {
    requestAnimationFrame(animate);
    cube.rotation.y += 0.005;
    renderer.render(scene, camera);
}
animate();

window.addEventListener('resize', () => {
    camera.aspect = window.innerWidth / window.innerHeight;
    camera.updateProjectionMatrix();
    renderer.setSize(window.innerWidth, window.innerHeight);
});