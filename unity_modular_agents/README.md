# Unity Physics Controller

Physics-based character controllers in Unity using MuJoCo simulation and Sentis ONNX inference. Supports both DeepMimic (single motion imitation) and AMP (multi-motion style transfer) policies trained with the `learning/` pipeline.

## Setup

### Windows

1. Open the project in [Unity 6000.3.3f1](https://unity.com/releases/editor/archive)

### macOS

1. Download the [MuJoCo 3.3.8 macOS app](https://github.com/google-deepmind/mujoco/releases/tag/3.3.8)
2. Move the app to the Applications folder
3. [Run the app at least once](https://mujoco.readthedocs.io/en/latest/unity.html#macos)
4. Copy `/Applications/MuJoCo.app/Contents/Frameworks/mujoco.framework/Versions/Current/libmujoco.3.3.8.dylib` to `Assets/`
5. Rename `libmujoco.3.3.8.dylib` to `mujoco.dylib`
6. Open the project in [ARM64 Silicon Unity 6000.3.3f1](https://unity.com/releases/editor/archive)
7. Press Play

## Scenes

AMP and DeepMimic scenes are in `Assets/Scenes/`. Scenes prefixed with `AMP-` use adversarial style reward policies; scenes prefixed with `DeepMimic-` use single-motion imitation policies.

To run: open a scene, press Play.

### Creating Scenes

**From ONNX models in `Assets/onnx/`:**
Menu → **Artanim → Create All Scenes** — creates one scene per ONNX model.

**From a training run:**
Menu → **Artanim → Create Scene from Log...** — pick `logs/{experiment}/` folder, copies ONNX + creates scene.

`CreateScenesFromMjcf.cs` imports the MJCF skeleton from metadata, auto-detects model type (AMP vs DeepMimic), and configures all controller settings from the `_metadata.json` sidecar.

## Controller Settings

`ArticharController` is the runtime component on each character:

| Field | AMP | DeepMimic | Notes |
|-------|-----|-----------|-------|
| `controlEveryNFrames` | 3 | 4 | ctrl_dt / sim_dt |
| `actionScale` | 0.6 | 1.0 | Scales policy output |
| `_nq` / `_nv` / `_nu` | 54 / 53 / 47 | 54 / 53 / 47 | MM mink humanoid |
| `observedBodiesNames` | 6 end-effectors | 6 end-effectors | Hips, Head, hands, feet |

For joystick-controlled policies, `enableJoystick=true` adds WASD/QE input (3 extra obs: lin_vel_x, lin_vel_y, ang_vel_yaw).

## Validation Pipeline

After training, validate that the policy works correctly end-to-end from checkpoint to Unity:

```bash
# Full automated pipeline (from project root)
uv run validation/run_validation_pipeline.py logs/{experiment}
```

Steps:
1. **Export ONNX** — checkpoint → ONNX + `_metadata.json` in `Assets/onnx/`
2. **CPU Assessment** — MuJoCo C + onnxruntime rollout (10s), saves `eval_cpu_metrics.json`
3. **Create Unity Scene** — batch mode scene creation
4. **Unity Headless Test** — Sentis inference, saves `test_qpos_*.json`
5. **Validation Report** — three-way comparison (MJX vs CPU vs Unity), pass/fail thresholds

```bash
# CPU-only (skip Unity steps 3-4)
uv run validation/run_validation_pipeline.py logs/{experiment} --skip-unity

# Force re-run all steps
uv run validation/run_validation_pipeline.py logs/{experiment} --force

# Individual steps
uv run validation/export_amp_onnx.py logs/{experiment}       # ONNX export only
uv run validation/eval_policy.py logs/{experiment}            # CPU assessment only
uv run validation/run_unity_tests.py                          # Headless Unity test
uv run validation/validate_unity_metrics.py logs/{experiment}  # Validation report
uv run validation/render_amp_video.py                         # Video from test results
```

Cross-validation tolerance: Sentis vs onnxruntime Float32 diffs up to ~1.5 are normal (threshold: 2.0). See [`docs/artichar/metrics.md`](../docs/artichar/metrics.md) for metric definitions and pass/fail thresholds.

## Troubleshooting

| Issue | Solution |
|-------|----------|
| MuJoCo simulation doesn't start | Enable the `Global Settings` GameObject |
| Character falls into void | Enable the `floor` GameObject |
| Character falls through floor | Menu → Artanim → Fix Foot Collisions |
| Character falls immediately (AMP) | Check `actionScale` is 0.6, not 1.0 |
| Character vibrates/explodes | Check `controlEveryNFrames` (AMP=3, DeepMimic=4) |
| Observation size mismatch | Verify `_nq=54, _nv=53, _nu=47` and `observedBodiesNames` |

See [`docs/artichar/unity.md`](../docs/artichar/unity.md) for the deployment workflow.
