# QA Checklist

Per-iteration verification for the prototype. The automated flow tests cover
the task list below; the manual pass covers feel, which automation cannot
judge.

## Automated pass

Run the EditMode and PlayMode suites headless before every build handoff.
The PlayMode flow tests mirror the manual tasks: full win flow, timeout loss
flow, and a clean end state after either outcome.

## Manual pass

1. Press Play, then Enter at the menu; items scatter to random spots inside the
   walls, never overlapping each other or the spawn point. The player spawns
   centered and the HUD shows the pickup counter and a counting-down timer.
2. Before pressing Enter, walk into an item; the counter stays at zero and the
   item stays in place.
3. Move with WASD or arrows; movement feels responsive and the camera follows
   at a fixed angled top-down pitch.
4. Zoom with the mouse wheel in and out; the view clamps without snapping.
5. Collect every cube; the counter reaches full and the win message appears.
6. Start a new run and let the timer expire; the loss message appears and the
   run stops cleanly.
7. Press Enter to restart; items scatter to fresh positions and the timer
   resets.
8. Quit the play session; nothing errors on exit.

## Notes

- UI placement and styling are temporary graybox; judge function, not polish.
- Add a manual task here when the pass grows one, and a matching flow test
  when the behavior is automatable.