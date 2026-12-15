namespace Birch.Game
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    /// <summary>
    /// Central state handler for the global game flow: menu, playing, paused,
    /// won, lost. Pausing freezes Time.timeScale; restart resets the prototype
    /// run in place. Esc toggles pause, Enter starts or restarts.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] GameObject menuPanel;
        [SerializeField] GameObject pausePanel;
        [SerializeField] GameObject endPanel;
        [SerializeField] ItemPlacer placer;

        GameStateMachine machine;
        RunController run;
        InputAction pauseAction;
        InputAction submitAction;

        /// <summary>The current global game state.</summary>
        public GameState State => machine.State;

        /// <summary>The menu overlay, settable for runtime wiring and tests.</summary>
        public GameObject MenuPanel
        {
            get => menuPanel;
            set => menuPanel = value;
        }

        /// <summary>The pause overlay, settable for runtime wiring and tests.</summary>
        public GameObject PausePanel
        {
            get => pausePanel;
            set => pausePanel = value;
        }

        /// <summary>The ending overlay, settable for runtime wiring and tests.</summary>
        public GameObject EndPanel
        {
            get => endPanel;
            set => endPanel = value;
        }

        /// <summary>The item scatterer, settable for runtime wiring and tests.</summary>
        public ItemPlacer Placer
        {
            get => placer;
            set => placer = value;
        }

        void Awake()
        {
            machine = new GameStateMachine();
            run = FindAnyObjectByType<RunController>();

            var uiMap = FindMap(actions, "UI");
            pauseAction = FindAction(uiMap, "Cancel");
            submitAction = FindAction(uiMap, "Submit");
            if (pauseAction != null)
            {
                pauseAction.Enable();
                pauseAction.performed += OnPausePerformed;
            }

            if (submitAction != null)
            {
                submitAction.Enable();
                submitAction.performed += OnSubmitPerformed;
            }

            if (run != null)
            {
                run.Won += () => machine.Win();
                run.Lost += () => machine.Lost();
            }

            machine.StateChanged += (_, _) => ApplyState();
            ApplyState();
        }

        void OnDestroy()
        {
            if (pauseAction != null)
            {
                pauseAction.performed -= OnPausePerformed;
            }

            if (submitAction != null)
            {
                submitAction.performed -= OnSubmitPerformed;
            }

            Time.timeScale = 1f;
        }

        void OnPausePerformed(InputAction.CallbackContext context) => TogglePause();

        void OnSubmitPerformed(InputAction.CallbackContext context) => OnSubmit();

        /// <summary>Starts a run from the menu, or restarts after an ending.</summary>
        public void OnSubmit()
        {
            if (machine.State == GameState.Menu)
            {
                StartGame();
            }
            else if (machine.CanRestart())
            {
                RestartGame();
            }
        }

        /// <summary>Toggles pause while playing, or resumes while paused.</summary>
        public void TogglePause()
        {
            if (machine.CanPause())
            {
                machine.Pause();
            }
            else if (machine.CanResume())
            {
                machine.Resume();
            }
        }

        /// <summary>Starts the first run from the menu. Exposed for tests.</summary>
        public void StartGame()
        {
            machine.Start();
            placer?.RandomizePlacement();
            run?.StartRun();
        }

        /// <summary>Resets the run in place after an ending. Exposed for tests.</summary>
        public void RestartGame()
        {
            machine.Restart();
            placer?.RandomizePlacement();
            run?.Restart();
        }

        void ApplyState()
        {
            var state = machine.State;
            if (menuPanel != null)
            {
                menuPanel.SetActive(state == GameState.Menu);
            }

            if (pausePanel != null)
            {
                pausePanel.SetActive(state == GameState.Paused);
            }

            if (endPanel != null)
            {
                endPanel.SetActive(state == GameState.Won || state == GameState.Lost);
            }

            Time.timeScale = state == GameState.Paused ? 0f : 1f;
        }

        static InputActionMap FindMap(InputActionAsset asset, string name)
        {
            if (asset == null)
            {
                return null;
            }

            foreach (var map in asset.actionMaps)
            {
                if (map.name == name)
                {
                    return map;
                }
            }

            return null;
        }

        static InputAction FindAction(InputActionMap map, string name)
        {
            if (map == null)
            {
                return null;
            }

            foreach (var action in map.actions)
            {
                if (action.name == name)
                {
                    return action;
                }
            }

            return null;
        }
    }
}