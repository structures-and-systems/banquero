import { useEffect, useRef } from "react";
import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import type { Borrower, BorrowerStatus } from "./types";

interface BorrowerCloudProps {
  borrowers: Borrower[];
  onSelect: (borrower: Borrower | null) => void;
}

const statusColours: Record<BorrowerStatus, THREE.Color> = {
  Healthy: new THREE.Color("#64805d"),
  Stressed: new THREE.Color("#bd913b"),
  Distressed: new THREE.Color("#b95e4b"),
  Defaulted: new THREE.Color("#302a26"),
};

function mapAxis(value: number, maximum: number): number {
  return -5 + (Math.log1p(Math.max(0, value)) / Math.log1p(maximum)) * 10;
}

export default function BorrowerCloud({ borrowers, onSelect }: BorrowerCloudProps) {
  const containerRef = useRef<HTMLDivElement>(null);
  const selectRef = useRef(onSelect);
  const borrowersRef = useRef(borrowers);
  const targetPositionsRef = useRef<Float32Array>(new Float32Array());
  const targetColoursRef = useRef<Float32Array>(new Float32Array());

  useEffect(() => {
    selectRef.current = onSelect;
    borrowersRef.current = borrowers;
  }, [borrowers, onSelect]);

  useEffect(() => {
    const container = containerRef.current;
    if (!container) return;

    const scene = new THREE.Scene();
    scene.background = new THREE.Color("#e4d1c4");

    const camera = new THREE.PerspectiveCamera(42, 1, 0.1, 100);
    camera.position.set(11, 9, 12);

    const renderer = new THREE.WebGLRenderer({ antialias: true, alpha: false });
    renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    container.appendChild(renderer.domElement);

    const orbit = new OrbitControls(camera, renderer.domElement);
    orbit.enableDamping = true;
    orbit.dampingFactor = 0.08;
    orbit.target.set(0, 0, 0);

    const grid = new THREE.GridHelper(10, 10, "#88876f", "#cdb596");
    grid.position.y = -5;
    scene.add(grid);
    scene.add(new THREE.AxesHelper(5.2));

    const geometry = new THREE.BufferGeometry();
    const positions = new Float32Array(borrowers.length * 3);
    const colours = new Float32Array(borrowers.length * 3);

    for (let index = 0; index < borrowers.length; index++) {
      const borrower = borrowers[index];
      const point = index * 3;
      positions[point] = mapAxis(borrower.savings, 45_000);
      positions[point + 1] = mapAxis(borrower.debt, 40_000);
      positions[point + 2] = mapAxis(borrower.income, 8_000);
      const colour = statusColours[borrower.status];
      colours[point] = colour.r;
      colours[point + 1] = colour.g;
      colours[point + 2] = colour.b;
    }

    geometry.setAttribute("position", new THREE.BufferAttribute(positions, 3));
    geometry.setAttribute("color", new THREE.BufferAttribute(colours, 3));

    const points = new THREE.Points(
      geometry,
      new THREE.PointsMaterial({
        size: 0.085,
        vertexColors: true,
        sizeAttenuation: true,
        transparent: true,
        opacity: 0.92,
      }),
    );
    scene.add(points);

    targetPositionsRef.current = positions.slice();
    targetColoursRef.current = colours.slice();
    let animationFrame = 0;

    const resize = () => {
      const width = container.clientWidth;
      const height = container.clientHeight;
      if (width === 0 || height === 0) return;
      camera.aspect = width / height;
      camera.updateProjectionMatrix();
      renderer.setSize(width, height);
    };

    const resizeObserver = new ResizeObserver(resize);
    resizeObserver.observe(container);
    resize();

    const raycaster = new THREE.Raycaster();
    raycaster.params.Points!.threshold = 0.14;
    const pointer = new THREE.Vector2();
    let pointerDown: [number, number] | null = null;

    const onPointerDown = (event: PointerEvent) => {
      pointerDown = [event.clientX, event.clientY];
    };

    const onPointerUp = (event: PointerEvent) => {
      if (!pointerDown || Math.hypot(event.clientX - pointerDown[0], event.clientY - pointerDown[1]) > 5) {
        pointerDown = null;
        return;
      }

      const bounds = renderer.domElement.getBoundingClientRect();
      pointer.set(
        ((event.clientX - bounds.left) / bounds.width) * 2 - 1,
        -((event.clientY - bounds.top) / bounds.height) * 2 + 1,
      );
      raycaster.setFromCamera(pointer, camera);
      const hit = raycaster.intersectObject(points)[0];
      const borrower = hit ? borrowersRef.current[hit.index ?? -1] : null;
      selectRef.current(borrower ?? null);
      pointerDown = null;
    };

    renderer.domElement.addEventListener("pointerdown", onPointerDown);
    renderer.domElement.addEventListener("pointerup", onPointerUp);

    const animate = () => {
      const positionAttribute = geometry.getAttribute("position") as THREE.BufferAttribute;
      const colourAttribute = geometry.getAttribute("color") as THREE.BufferAttribute;
      const currentPositions = positionAttribute.array as Float32Array;
      const currentColours = colourAttribute.array as Float32Array;
      const targetPositions = targetPositionsRef.current;
      const targetColours = targetColoursRef.current;

      for (let index = 0; index < currentPositions.length; index++) {
        currentPositions[index] += (targetPositions[index] - currentPositions[index]) * 0.09;
        currentColours[index] += (targetColours[index] - currentColours[index]) * 0.12;
      }
      positionAttribute.needsUpdate = true;
      colourAttribute.needsUpdate = true;
      orbit.update();
      renderer.render(scene, camera);
      animationFrame = requestAnimationFrame(animate);
    };

    animate();

    return () => {
      cancelAnimationFrame(animationFrame);
      resizeObserver.disconnect();
      renderer.domElement.removeEventListener("pointerdown", onPointerDown);
      renderer.domElement.removeEventListener("pointerup", onPointerUp);
      orbit.dispose();
      geometry.dispose();
      (points.material as THREE.Material).dispose();
      renderer.dispose();
      renderer.domElement.remove();
    };
  }, []);

  useEffect(() => {
    const positions = new Float32Array(borrowers.length * 3);
    const colours = new Float32Array(borrowers.length * 3);

    for (let index = 0; index < borrowers.length; index++) {
      const borrower = borrowers[index];
      const point = index * 3;
      positions[point] = mapAxis(borrower.savings, 45_000);
      positions[point + 1] = mapAxis(borrower.debt, 40_000);
      positions[point + 2] = mapAxis(borrower.income, 8_000);
      const colour = statusColours[borrower.status];
      colours[point] = colour.r;
      colours[point + 1] = colour.g;
      colours[point + 2] = colour.b;
    }

    targetPositionsRef.current = positions;
    targetColoursRef.current = colours;
  }, [borrowers]);

  return <div className="borrower-cloud" ref={containerRef} aria-label="Interactive 3D borrower population" />;
}
