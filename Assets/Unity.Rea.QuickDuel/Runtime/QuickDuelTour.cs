using System;
using System.Collections;
using Unity.Rea.QuickDuel.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Unity.Rea.QuickDuel
{
    // The self-playing showcase, started by --tour on the command line, for filming: the intro types its story out, then
    // the main menu is walked and pressed, and the duels are fought, by a bot issuing the very commands a player's
    // pointer, keys and pad issue (MainMenu.PointAt / Activate, DuelController.Strike, VerdictScreen.Activate). It loops
    // through a match against the computer at Normal, a two-player Versus match, then the credits and a match against
    // the computer at Hard, and starts over, with now and then a premature strike so the taunt is seen too. Nothing is
    // saved (the game keeps no scores, and settings.json is never written). Escape quits; any other key, click or pad
    // button hands the game back to the player.
    public sealed class QuickDuelTour : MonoBehaviour
    {
        public const string CommandLineSwitch = "--tour";

        private static readonly MenuButtonKind[] Choices = { MenuButtonKind.NewGame, MenuButtonKind.Versus, MenuButtonKind.NewGame };
        private static readonly AiDifficulty[] Difficulties = { AiDifficulty.Normal, AiDifficulty.Normal, AiDifficulty.Hard };
        private static readonly bool[] ShowsCredits = { false, false, true };

        private readonly System.Random random = new System.Random();
        private int menuVisits;

        public static bool Requested()
        {
            foreach (var arg in Environment.GetCommandLineArgs())
                if (string.Equals(arg, CommandLineSwitch, StringComparison.OrdinalIgnoreCase) || string.Equals(arg, "-tour", StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnLoad()
        {
            if (!Requested()) return;
            Debug.Log("QuickDuel: tour mode, the game plays itself (Escape quits, any other input takes over).");
            var host = new GameObject("QuickDuelTour");
            DontDestroyOnLoad(host);
            host.AddComponent<QuickDuelTour>();
        }

        private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
        private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void Start() => Direct();

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Direct();

        private void Direct()
        {
            StopAllCoroutines();
            var menu = FindAnyObjectByType<MainMenuController>();
            if (menu != null)
            {
                StartCoroutine(PlayMenu(menu, menuVisits++ % Choices.Length));
                return;
            }
            var duel = FindAnyObjectByType<DuelController>();
            if (duel != null && !duel.IsOnline)
                StartCoroutine(PlayDuel(duel));
            // The intro plays and leaves for the menu by itself.
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                Application.Quit();
                return;
            }
            if (PlayerPressed())
            {
                Debug.Log("QuickDuel: tour ended, the player has the game.");
                Destroy(gameObject);
            }
        }

        private static bool PlayerPressed()
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
            var mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)) return true;
            foreach (var pad in Gamepad.all)
                if (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame)
                    return true;
            return false;
        }

        private IEnumerator PlayMenu(MainMenuController controller, int visit)
        {
            yield return Wait(2.0);
            var menu = controller.Menu;
            if (menu == null) yield break;

            // Walk the buttons, as a mouse passing over them would.
            foreach (var button in menu.Buttons)
            {
                menu.PointAt(button.X, button.Y);
                yield return Wait(0.6);
            }

            if (ShowsCredits[visit])
            {
                Point(menu, MenuButtonKind.Credits);
                menu.Activate();
                yield return Wait(9.0);
                menu.Activate();
                yield return Wait(1.5);
            }

            while (menu.Difficulty != Difficulties[visit])
            {
                Point(menu, MenuButtonKind.Difficulty);
                yield return Wait(0.5);
                menu.Activate();
                yield return Wait(0.9);
            }

            Point(menu, Choices[visit]);
            yield return Wait(0.8);
            menu.Activate();
        }

        private static void Point(MainMenu menu, MenuButtonKind kind)
        {
            var button = menu.Button(kind);
            if (button != null) menu.PointAt(button.X, button.Y);
        }

        private IEnumerator PlayDuel(DuelController controller)
        {
            var verdict = controller.GetComponent<DuelVerdict>();
            var plannedRound = 0;
            double? leftAt = null, rightAt = null;
            while (controller != null)
            {
                if (verdict != null && verdict.Shown)
                {
                    yield return Wait(5.0);
                    var screen = verdict.Screen;
                    if (screen == null) continue;
                    screen.PointAt(screen.Button.X, screen.Button.Y);
                    yield return Wait(0.6);
                    screen.Activate();
                    yield break;
                }

                var phase = controller.Phase;
                if (phase == DuelPhase.Standoff && plannedRound != controller.Round)
                {
                    plannedRound = controller.Round;
                    var versus = !controller.Session.AiPlaysRight;
                    leftAt = PlanStrike(controller);
                    rightAt = versus ? PlanStrike(controller) : null;
                    // Two players now and then both freeze, to show a round nobody wins.
                    if (versus && random.NextDouble() < 0.06)
                        leftAt = rightAt = null;
                }

                if (phase == DuelPhase.Standoff || phase == DuelPhase.Strike)
                {
                    var now = controller.Now;
                    if (leftAt.HasValue && now >= leftAt.Value)
                    {
                        leftAt = null;
                        controller.Strike(Side.Left, now);
                    }
                    if (rightAt.HasValue && now >= rightAt.Value)
                    {
                        rightAt = null;
                        controller.Strike(Side.Right, now);
                    }
                }
                yield return null;
            }
        }

        // When a duelist strikes this round: mostly a quick reaction after the cue, sometimes a premature strike.
        private double PlanStrike(DuelController controller)
        {
            var now = controller.Now;
            var cue = controller.CueAt;
            if (random.NextDouble() < 0.1 && cue - now > 0.6)
                return now + (cue - now) * (0.3 + 0.4 * random.NextDouble());
            return cue + 0.17 + 0.28 * random.NextDouble();
        }

        private static WaitForSecondsRealtime Wait(double seconds) => new WaitForSecondsRealtime((float)seconds);
    }
}
