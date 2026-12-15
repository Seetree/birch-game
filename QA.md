# QA Checklist

Per-iteration verification for the prototype. The automated flow tests cover
the task list below; the manual pass covers feel, which automation cannot
judge.

## Automated pass

Run the EditMode and PlayMode suites headless before every build handoff.
The PlayMode flow tests mirror the manual tasks: full win flow, timeout loss
flow, and a clean end state after either outcome.

## Manual pass

1. Start the prototype scene; the player spawns centered and the HUD shows the
   pickup counter and a counting-down timer.
2. Move with WASD or arrows; movement feels responsive and the camera follows
   at a fixed angled top-down pitch.
3. Zoom with the mouse wheel in and out; the view clamps without snapping.
4. Collect every cube; the counter reaches full and the win message appears.
5. Start a new run and let the timer expire; the loss message appears and the
   run stops cleanly.
6. Quit the play session; nothing errors on exit.

## Notes

- UI placement and styling are temporary graybox; judge function, not polish.
- Add a manual task here when the pass grows one, and a matching flow test
  when the behavior is automatable.