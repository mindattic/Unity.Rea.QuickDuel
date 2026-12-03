---
layer: spec
status: living
---
# Unity.Rea.QuickDuel — Product specification

> The complete product, written down before it is built (owner, 2026-11-30, MAT-T360). Every epic, feature and
> story the finished product will have is listed here, built or not. The ticket tree mirrors this file one to one:
> every ID below is a ticket. Nothing gets built unless it is here, and anything taken out of here is closed wont-do
> in the tree. `docs/RELEASE.md` says which part of this the current milestone delivers.

## 1. Product definition
A **product** in `docs/ECOSYSTEM.md` (Games): a Unity.Rea faithful port; owner rule: fix bugs only, never change the gameplay.
A Unity 6 reaction duel rebuilt faithfully from the core of the owner's *Bushido Coda* (GameMaker, 2013): two duelists wait through an unreadable standoff and whoever strikes first after the cue wins. It is for the owner and friends, local on one keyboard or pad, against the computer, or online.

The finished product is the original duel, faithfully reproduced (owner rule: fix bugs only, never change the gameplay), shipped as Installed Windows players, with its online PvP mode proven between two machines.

## 2. Scope boundary
### 2.1 In the product
- The duel rules: standoff, randomised cue, first strike, early strikes, first to three
- Local two-player and vs-computer play at three difficulties
- The original art, arenas, fighters, staging, audio, fonts and front end
- Online PvP from the Duel scene's Host / Join menu
- An installed Release Windows player at `<Release folder>\Unity.Rea.QuickDuel`, headless launch for tooling

### 2.2 Never in the product
A request that lands here is closed wont-do, not filed as proposed.
- Any change to gameplay, timing, controls feel or content: the owner rule is resurrect the original faithfully, fix bugs only.
- The opt-in tuning options (arena per round, letter strike keys and the rest) ever becoming defaults; they stay off and get no further work.
- New modes, arenas, fighters or the rest of Bushido Coda beyond the duel.
- Mobile, console or store builds (the Android .apk files on R: are leftovers, not a product).

## 3. Users and roles
- **The owner**: plays it, signs off each milestone.
- **Players**: two at one machine, one against the computer, or two online.
- **Agents and tooling**: launch it headless through Unity.Shared's launcher for scripted checks.

## 4. Requirements
Status is **built** (closed ticket, with evidence) or the milestone that delivers it: **MS-41** (active, `docs/RELEASE.md`) or **MS-130** (planned, the finished product). Every unbuilt item is approved and prioritised in build order; the planner splits a story into tasks when the queue reaches it.

### E1. Duel core — UQD-T113 — built
The duel rules of Bushido Coda: standoff, cue, first strike, rounds and match

#### F1.1 Duel rules — UQD-T114 — built
Standoff, randomised cue, first strike wins, early strikes lose, first to three

- **S1.1.1 Standoff, cue and first strike** — UQD-T1 — built
  Scaffold Unity.QuickDuel: engine-free duel core (startup, countdown, randomized drumroll, cue, first strike wins, early strike loses, near-tie clash) with NUnit tests
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T1 closed.
- **S1.1.2 A strike in the countdown is early** — UQD-T22 — built
  A strike during the 3-2-1 countdown loses the round as an early strike (Duel.Strike treats any press before CueAt as early), but BushidoCoda.gmx action_attack.gml only acts in the drumroll and action modes, so the original ignored presses during startup and countdown; BIBLE §2 also says only a strike during the standoff loses. Ignore strikes in the Countdown phase (Duel, OnlineDuelClient) and test it
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T22 closed.
- **S1.1.3 Early-strike taunt** — UQD-T6 — built
  Early-strike taunt: on an early strike, show one random line from the Bushido Coda list (Jumped the Gun, Too Soon, Overzealous, ...)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T6 closed.
- **S1.1.4 First to three rounds** — UQD-T7 — built
  Match scoring: first to 3 round wins takes the match, scoreboard shows rounds and each player best reaction in ms
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T7 closed.
- **S1.1.5 Startup runs as the original** — UQD-T66 — built
  Run the startup by itself as gameclock_startup did: the countdown begins 3 s (startup_time) after the loading fade has cleared, and on the duel's first round 3 s from the scene's start (juststarted); a left click skips straight to it; Space / Start no longer begins a round and the next-round prompt goes; startupSeconds joins tuning.json
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T66 closed.
- **S1.1.6 A round waits for the first strike** — UQD-T68 — built
  Let a local round wait for the first strike with the count running, as gameclock_action did (no timeout: in Versus nobody striking left the action running); the 3 s strike timeout and 'Nobody struck' stay for online play only, where a peer can vanish
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T68 closed.

#### F1.2 Players and opponents — UQD-T115 — built
Two local players or one player against the AI at three difficulties

- **S1.2.1 Two-player local input** — UQD-T2 — built
  Two-player local input: Left key A / Right key L plus one gamepad each, via the Input System with event timestamps fed to Duel.Strike; Space or Start begins the next round
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T2 closed.
- **S1.2.2 AI opponent** — UQD-T8 — built
  Single-player mode: an AI opponent whose reaction time is drawn from a difficulty-tuned range
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T8 closed.
- **S1.2.3 Versus or vs AI with difficulty** — UQD-T15 — built
  Single-player mode toggle in the runtime: menu or key to switch PvP local vs AI (AiOpponent, Easy/Normal/Hard); the AI strikes at AiOpponent.StrikeTime(duel) as the right-hand player (follow-up to UQD-T8)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T15 closed.
- **S1.2.4 Original strike keys** — UQD-T69 — built
  Restore the original's strike keys: against the computer Space or the left mouse button strikes for the player (obj_game's Space and global left press), in Versus Left Ctrl strikes for the left fighter and Right Ctrl for the right (obj_game's keyboard event), the mouse there only skipping the startup; A and L are gone, the pads and touch stay as the pad and touch stand-ins
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T69 closed.
- **S1.2.5 Mouse strike against the AI** — UQD-T25 — built
  In vs-AI mode the left duelist cannot strike with the mouse/touch: the original single-player duel (obj_game global left-pressed event, and Space) struck with a click, a holdover from the Android touch build, but DuelInput binds only A and gamepad 1. Add a pointer press (mouse left button / touchscreen press, by its event timestamp) as a left-side strike, keep Space as next round, and test it in DuelInputTests
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T25 closed.

### E2. Original presentation — UQD-T116 — built
The original art, audio, staging and front end

#### F2.1 Arenas and fighters — UQD-T117 — built
The original eleven arenas, five fighters and their effects

- **S2.1.1 Original art and audio imported** — UQD-T32 — built
  Parity: asset pipeline for the original art and audio: copy the used sprites (five fighters with idle, run, attack and defeat strips, weapons and ground weapons, 11 arenas, the 14 loading images, title, corner art, blood and splatter, flash, katana cursor), the four hit-ground sfx, flick and click sfx and the fonts into Assets with generated import settings (sprite mode, pixels per unit 1, point filter), an asset manifest data file and the credits text, via an Editor generator rather than hand-clicks
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T32 closed.
- **S2.1.2 The eleven arenas** — UQD-T33 — built
  Parity: the 11 original arenas (Wastes of Nod, Pastel Fields, Frozen Tundra, The Fumaroles, Dusty Junction, Sozza's Point, South Ridge, Arid Plains, Interior Sea, Tu'verone Forest, Harvest Crescent) as a data file with name, sprite and description; one drawn at random per round (the original rolled once per game, irandom_range 0 to 9); the cue inversion becomes a real colour invert of the whole backdrop, not a tint of UI boxes
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T33 closed.
- **S2.1.3 The five fighters** — UQD-T34 — built
  Parity: the five original fighters (Myrmidon, Ronin, Gypsy, Vagabond, Exile) as cosmetic data (name, idle, run, attack and defeat sprite strips, weapon sprites; no stats, per the BIBLE) standing at a quarter and three quarters of the screen width facing each other, fading in at 0.01 alpha per frame, with a red and blue tint when both are the same fighter; the BIBLE changes first to say fighters are cosmetic
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T34 closed.
- **S2.1.4 Arena ambient effects** — UQD-T49 — built
  Parity: the original's per-arena ambient effects as particle emitters (sand in the Wastes of Nod, butterflies in Pastel Fields, snow in Frozen Tundra, fog in the Fumaroles, flies in Arid Plains; the original's unused rain, leaf and firefly emitters included as options), driven from the arena data
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T49 closed.
- **S2.1.5 Arena chosen once per match** — UQD-T63 — built
  Roll the arena once per match, not per round: the original chose its arena only in obj_location (choose_random_arena), once per visit to the gamescreen, so every round of a game was fought on the same arena; the rebuild's per-round roll (a 'deliberate deviation') changes a working behaviour (faithful-port rule, 2026-10-26)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T63 closed.

#### F2.2 Duel staging — UQD-T118 — built
Countdown, cue, run-in, aftermath, blood and thrown weapons as the original drew them

- **S2.2.1 Duel scene** — UQD-T3 — built
  Duel scene and bootstrap: one scene, two duelists facing each other, a DuelController MonoBehaviour that drives Duel.Tick and maps phases to visuals; a PlayMode test that a round resolves
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T3 closed.
- **S2.2.2 Duel presentation** — UQD-T4 — built
  Duel presentation: 3-2-1 countdown text, letterboxed standoff, cue flash (inverted colors) on the Strike phase, winner stands and loser falls, reaction times shown in ms
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T4 closed.
- **S2.2.3 Duel audio** — UQD-T5 — built
  Audio: countdown beeps, standoff drumroll, unsheath on the cue, slash on resolution; replace with original Bushido Coda sounds where licensing allows
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T5 closed.
- **S2.2.4 Get Ready countdown** — UQD-T37 — built
  Parity: the countdown shows the original's Get Ready banner above the number, and each of 3, 2, 1 appears at full alpha with its beep and fades out at 0.02 per frame; the BIBLE records the original's 1 s Get Ready plus 3 s countdown against the countdown length used here
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T37 closed.
- **S2.2.5 Run-in at the cue** — UQD-T35 — built
  Parity: at the cue both fighters switch to their run sprite and stand at 40% and 60% of the screen width, creeping together 0.01 px per frame; the winner plays the attack strip and dashes to the middle (easing 1 + 0.1 times the gap), the loser plays the defeat strip, and the winner returns to idle when the round settles
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T35 closed.
- **S2.2.6 Millisecond counter** — UQD-T38 — built
  Parity: during the Strike phase the centre of the screen shows a counting-up millisecond number (the original's ceil(count) at 1 ms per tick) that fades out, driven from the event clock and not the frame, and freezes at the first strike
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T38 closed.
- **S2.2.7 Aftermath winner text** — UQD-T39 — built
  Parity: the aftermath shows the winner's name and Wins! on the loser's side and the winner's reaction number sliding one pixel per frame away from the loser, fading at 0.003 per frame, and Premature Strike! centred when someone struck early; the taunt wording stays the Android list
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T39 closed.
- **S2.2.8 Blood emitter** — UQD-T40 — built
  Parity: on resolve, a blood emitter at the centre spurting drops every 2 ticks (velocity x -5 to 5, y 2 to 12, one in 32 a 12 to 24 spurt, gravity 1) with the two drop sprites, 6 to 12 random splatters (10 sprites, alpha 0.95 fading at 0.0003 per frame, wiped quickly by a click or key), and a full-screen white flash at alpha 0.6 blinking 10 times
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T40 closed.
- **S2.2.9 Thrown weapons** — UQD-T41 — built
  Parity: the loser's weapon (plus the Myrmidon's shield and the Ronin's second sword) is thrown away from the loser, spinning 15 degrees per tick (x velocity 5 to 6, y 12 to 20, gravity 1), landing at ground level minus 0 to 10 with one of the four hit-ground sounds and switching to its ground sprite
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T41 closed.
- **S2.2.10 Loser holds the defeat frame** — UQD-T64 — built
  Hold a round's loser on the first defeat frame unless the round decides the match, as obj_player did (HP > 0 keeps image_index 0; only the killing blow plays the whole strip, and its Animation End destroys the blood emitter); the rebuild plays the full strip every round
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T64 closed.
- **S2.2.11 Victory and defeat sting** — UQD-T24 — built
  Round resolution is missing the original victory/defeat sting: BushidoCoda.gmx determine_winner.gml plays sfx_victory when the left duelist wins and sfx_defeat when the right one does, but DuelAudio only plays the slash. Import sfx_victory/sfx_defeat from BushidoCoda.gmx/sound/audio, wire them in DuelSceneBuilder and play them on Resolved (not on NoStrike/Tie), with a DuelAudioTests case
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T24 closed.

#### F2.3 Front end — UQD-T119 — built
Intro, menu, credits, verdict screens and transitions

- **S2.3.1 Intro scene** — UQD-T44 — built
  Parity: an intro scene with four drifting cloud layers (speed -1, alpha 0.5, wrapping), the original's typewriter story text (4 ticks per character, the Enlightened Ruler paragraphs, about 5 s hold), a random loading-art fade, and click or key to skip straight to the menu
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T44 closed.
- **S2.3.2 Main menu** — UQD-T45 — built
  Parity: a main menu scene with the title art, New Game (vs computer) and Versus (two players) buttons that fade into the duel, and Quit; hover plays the flick sound and highlights the button, click plays the click sound; the Tab / Select mode cycle stays as the shortcut and the AI difficulty is chosen on this menu
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T45 closed.
- **S2.3.3 Katana cursor** — UQD-T46 — built
  Parity: the katana cursor sprite replaces the system cursor in the menu and duel scenes (hotspot at the tip, hidden while a gamepad is the active device)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T46 closed.
- **S2.3.4 Credits** — UQD-T47 — built
  Parity: a Credits entry on the main menu opens a screen listing the arena photo credits from the original's credits.txt (Dusty Junction, The Fumaroles, Sozza's Point, South Ridge, Arid Plains and the rest) and Ryan's own credit, loaded from the data file
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T47 closed.
- **S2.3.5 Victory and game over screens** — UQD-T48 — built
  Parity: the match verdict uses the original's victory and game over backgrounds (bg_victory, bg_gameover) with a Game Over or victory heading and a Retry or Continue button that returns to the menu or starts a new match; the original's HP-based end is replaced by best of 3, as the BIBLE already says
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T48 closed.
- **S2.3.6 Loading-image transitions** — UQD-T42 — built
  Parity: the round transition fades one of the 14 loading images in (0.005 alpha per tick) after the 3 s aftermath, clears the blood, splatter and weapons, resets the fighters to idle for the 3 s startup, and fades the image out; replaces the plain jump to the next round
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T42 closed.
- **S2.3.7 Corner art slide-in** — UQD-T43 — built
  Parity: the left and right corner art sliding in from off-screen on start (x += 1 + 0.05 times the distance left, until in place), as the duel scene's framing
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T43 closed.
- **S2.3.8 Original fonts** — UQD-T36 — built
  Parity: the original's fonts (Old English for the banners and countdown, the mono face for the intro, the basic face for HUD and buttons, tiny) imported as font assets from the oldenglish, sansation, cyberia, gnuolane, infinity and junction ttf files, with the outlined text the original drew (draw_text_outline, outline thickness 1 or 2) as a shared text style
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T36 closed.

#### F2.4 Window and keys — UQD-T120 — built
Fullscreen, letterbox and the original's keys

- **S2.4.1 F1 fullscreen and letterbox** — UQD-T50 — built
  Parity: F1 toggles fullscreen (the original's F1 handler), the 640 by 480 original frame is letterboxed to any window size, and a round clock mm:ss slides in at the top centre and runs while a match is on; the original's F12 debug overlay (reaction numbers per side) becomes a developer toggle
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T50 closed.
- **S2.4.2 Escape returns to the menu** — UQD-T65 — built
  Escape in the duel leaves for the main menu at any moment, as obj_game's Escape left for character select (room_goto, mid-round too) - the dropped screen that stood between the menu and the duel; it no longer quits the player, and does nothing under the verdict screen, where the original's victory and gameover rooms had no Escape
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T65 closed.

### E3. Online and platform — UQD-T121 — built
Online PvP, the Windows build and the verification tooling

#### F3.1 Online PvP — UQD-T122 — built
Host and join a duel over Unity.Multiplayer

- **S3.1.1 Online PvP design** — UQD-T13 — built
  Online PvP (idea: Christopher Danielson): a listening host sends each round's standoff length; each client times its own reaction from its own cue and sends only the reaction time; the host compares them, so latency cannot decide a duel. Add a DuelJudge to Core, transport via Unity.Multiplayer, plus sanity checks on reported times
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T13 closed.
- **S3.1.2 Online transport** — UQD-T14 — built
  Online PvP transport: host/client over Unity.Multiplayer (sibling repo D:\Projects\MindAttic\Unity.Multiplayer), host sends standoff length per round, clients report reaction times to DuelJudge (follow-up to UQD-T13)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T14 closed.
- **S3.1.3 Host / Join menu** — UQD-T21 — built
  Online PvP in the Duel scene: a Host / Join menu, and DuelSession/DuelView driven by OnlineDuel instead of a local Duel
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T21 closed.
- **S3.1.4 One path for local and online** — UQD-T70 — built
  Put local and online play through one path: a single IDuelAuthority seam (round, phase, verdict, match, rolls, BeginRound, Strike, Tick, events) implemented by a local authority over MatchSession and by the online duel, so DuelController holds one authority instead of branching 'online != null ?' on every member (rebuild standard point 9: local play goes through the same path)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T70 closed.

#### F3.2 Build and verification — UQD-T123 — built
Windows build, headless launch, opt-in options and the end-to-end check

- **S3.2.1 Windows build** — UQD-T11 — built
  Windows build: deploy.ps1 that builds a standalone Windows player into Build/ via Unity batch mode
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T11 closed.
- **S3.2.2 Headless launch** — UQD-T97 — built
  Adopt the shared off-by-default --headless launch mode (Unity.Shared)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T97 closed.
- **S3.2.3 Opt-in tuning options, off by default** — UQD-T72 — built
  SPIKE (future enhancement): offer the rebuild's old deviations as tuning options that are never the default - an arena drawn per round (UQD-T63), A / L strike keys (UQD-T69), a Ready phase that waits for Space / Start (UQD-T66), the in-duel Tab / Select mode cycle (UQD-T67) and a local strike timeout (UQD-T68)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T72 closed.
- **S3.2.4 End-to-end parity verification** — UQD-T54 — built
  Parity: final verification, with the Windows build run end to end (intro, menu, each mode, a clean win, a premature strike, no strike, the verdict) and screenshots compared side by side against the GameMaker build; every row of docs/RECONSTRUCTION.md marked built or deliberately dropped, and the repo declared complete
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: UQD-T54 closed.

### E4. Faithful port — UQD-T103 — MS-41
Confirmed bugs fixed and a recorded Release play-through that matches the original

#### F4.1 Faithful play without bugs — UQD-T105 — MS-41
Fix every confirmed bug without changing gameplay

- **S4.1.1 Exhaustive bughunt** — UQD-T100 — MS-41 (task)
  Hunt Unity.Rea.QuickDuel for real bugs (rooms, input, saves, edge cases) against docs/RECONSTRUCTION.md and fix every confirmed one without changing gameplay (owner rule: fix bugs only); any fix too big for this session goes to its own fix task under Faithful play without bugs

#### F4.2 Release play-through — UQD-T106 — MS-41
The deployed Release player played start to finish against RECONSTRUCTION

- **S4.2.1 Release play-through** — UQD-T109 — MS-41 (task)
  Play the Release player from <Release folder>\Unity.Rea.QuickDuel start to finish (intro, menu, a match in every mode, victory and game over) against docs/RECONSTRUCTION.md, record the run and its evidence in RECONSTRUCTION.md, and file a fix task under Faithful play without bugs for each gap

### E5. Windows release — UQD-T104 — MS-41
Release player deployed and the owner sign-off

#### F5.1 Installed Windows players — UQD-T107 — MS-41
The Release player deploys to the Release folder and launches

- **S5.1.1 QuickDuel Release verified** — UQD-T102 — MS-41 (task)
  Verify the Unity.Rea.QuickDuel deploy: run.ps1 -Redeploy, then Run Release starts the player from <Release folder>\Unity.Rea.QuickDuel and Run Debug opens the project in the Unity Editor, and no other copy of its player remains (delete a confirmed leftover, nothing else). Outcome: the Release player launches and no other copy exists

#### F5.2 Owner sign-off — UQD-T108 — MS-41
The owner plays the Release player end to end

- **S5.2.1 Owner plays Release** — UQD-T110 — MS-41 (task)
  OWNER ACTION, not for agents: play the Release player from <Release folder>\Unity.Rea.QuickDuel end to end (intro, menu, a match in every mode, victory and game over) and sign off the faithful-port milestone, or file what is wrong

### E6. Online play verified — UQD-T124 — MS-130
Online play, already built (Online PvP from the Duel scene's Host / Join menu (OnlineDuelMenu over Unity.Multiplayer), one IDuelAuthority path for local and online rounds), proven between two machines and released as 1.1

#### F6.1 Two-machine online session — UQD-T125 — MS-130
A host and a joining player on two machines play a full session by the original's rules

- **S6.1.1 Host and join on two machines** — UQD-T126 — MS-130
  As a player, I host the Release player on one PC and a friend joins from another, so we play QuickDuel together online. Acceptance: given two Windows Release players on different machines, when one hosts and the other joins, then both stay in the same game state through a full session; each gap found is filed as a fix task under this feature.
- **S6.1.2 Online keeps the original rules** — UQD-T127 — MS-130 (after UQD-T126)
  As the owner, an online session plays by exactly the rules of local play, so the port stays faithful online. Acceptance: given the same inputs, when played locally and online, then outcomes match docs/RECONSTRUCTION.md; any difference is a bug, recorded and filed as a fix task.

#### F6.2 Polish and release 1.1 — UQD-T128 — MS-130
Fit and finish, docs current, Release player redeployed, owner sign-off of the finished product

- **S6.2.1 Redeploy, docs current, sign-off** — UQD-T129 — MS-130 (after UQD-T127)
  As the owner, the 1.1 Release player is redeployed to <Release folder>\Unity.Rea.QuickDuel, docs/overview.md, BIBLE and RECONSTRUCTION describe the online mode as verified, and I sign off the finished product. Acceptance: given the redeployed Release player, when the owner plays local and online sessions, then the owner signs off or files what is wrong (owner action for the sign-off).

## 5. Non-functional requirements
Windows only. The original 640 by 480 frame letterboxed to any window (F1 fullscreen). Reaction times measured from input event timestamps, so the duel is fair at any frame rate. No accounts, no saved data beyond the shared profile, no secrets.

## 6. Interfaces and dependencies
- Platform repos used, by concern (`docs/ECOSYSTEM.md` §2.1): engine kits: Unity.Shared (profiles, settings, headless mode) and Unity.Multiplayer (online host and join); shipping: the shared run menu. Installed players require Unity.Shared's stable package (MAU-T25); online play requires Unity.Multiplayer release 3 (UM-T98).
Unity 6 with URP and the Input System; com.mindattic.unity.shared (profiles, mute, headless launch); Unity.Multiplayer (online PvP); MindAttic.Agency's shared run menu (`run.ps1`) to deploy to the Release folder. Nothing consumes it.

## 7. Release sequence
1. **MS-41 — faithful playable port** (active, `docs/RELEASE.md`): UQD-T103 Faithful port (900), UQD-T104 Windows release (800). Bugs fixed, a recorded Release play-through, Installed Windows players, the owner's sign-off.
2. **MS-130 — Unity.Rea.QuickDuel 1.1: online play verified** (planned, the finished product): UQD-T124 Online play verified (700), ending with polish and release (UQD-T128, 780). When it is reached, the product is finished.

## 8. Change log
| Date | Change to scope | Ticket |
|---|---|---|
| 2026-11-30 | Specification written from the BIBLE, RECONSTRUCTION, charter, code and ticket history. Every built story is a closed ticket under a built epic. The one unbuilt capability the docs describe, the online mode (built, never proven between two machines), became planned milestone MS-130. For the owner: confirm that verifying online play is the right finish line. | MAT-T380 |
| 2026-11-30 | MAT-T462 single-source pass: 2 renamed (renamed to capabilities (features named for an install path or an activity), summaries stripped of paths, scripts and class names), 0 buckets dissolved, 7 requires added (2 cross-repo to the Unity platform kits), 0 platform re-points (the game already uses the owner kits; links make the order explicit) | MAT-T473 |
