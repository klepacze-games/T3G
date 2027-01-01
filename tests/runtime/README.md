# RangeComponent runtime verification

This standalone 3D scene exercises the real `RangeComponent` in a graphical Godot runtime. It does not replace or modify the project's main scene.

## Launch

From the project directory, run the installed Godot Mono executable without `--headless`:

```bash
godot-mono --path . res://tests/runtime/range_component_runtime_test.tscn
```

The initial detector radius is 4.5 units. The `Enemy` target starts at X = 8, outside the range. Its `CharacterBody3D` is on physics layer 1; the detector's mask is configured to layer 1. The floor is on layer 2 and is included in the target body's collision mask.

## Controls

- **A / D** — move the target left / right through `CharacterBody3D.Velocity` and `MoveAndSlide()`.
- **R** — move the target back to its starting position using physics movement, and center its secondary collider.
- **V** — toggle the RangeComponent sphere visualization. DetectionArea monitoring remains enabled.
- **W / S** — increase / decrease `DetectionRange` by 0.5 units.
- **C** — toggle the target's secondary `Area3D` collider between centered and 4 units left of the body.
- **Escape** — close the runtime test.

## Manual checks

1. Confirm the initial UI shows zero detected entities and zero entry/exit events.
2. Hold **A** until the target is inside the blue sphere. The detected count should become 1 and the entry-event count should increment once, even though the target has both a `CharacterBody3D` and an `Area3D` collider.
3. Hold **D** until both colliders leave. The detected count should return to 0 and the exit-event count should increment once.
4. Move the target inside again, press **C** to offset the secondary area, then move right. When the body leaves while the area remains inside, the count should stay at 1. Continue right until the secondary area leaves; only then should the count fall to 0 and one exit event be emitted.
5. Press **V** while an entity is inside and verify the sphere visibility changes while detection continues and `DetectionArea.Monitoring` remains true.
6. Press **W** or **S** and verify the displayed radius and the actual component sphere/shape change together.

The overlay reads the live `RangeComponent` properties, `GetObjectsInRange()`, `DetectionArea.Monitoring`, and the component's entry/exit signals. It does not calculate overlap membership itself.
