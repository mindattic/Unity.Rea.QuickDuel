---
layer: release
status: living
---
# Unity.Rea.QuickDuel — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A Unity 6 reaction duel rebuilt from the core of Ryan's *Bushido Coda* (GameMaker 2013): two duelists wait through an unreadable standoff and whoever strikes first after the cue wins (BIBLE §1).

## 2. The milestone: Unity.Rea.QuickDuel faithful port {#milestone}
- **Milestone:** MS-41, "Unity.Rea.QuickDuel faithful playable port"
- **Published means:** one Release Windows player at `<Release folder>\Unity.Rea.QuickDuel\`
  (internal; not on a store).
- **The natural stopping point:** the port is already built; this milestone confirms it as a deployed, playable,
  bug-fixed Release player that plays as the original did, then stops. Owner rule: resurrect the original
  faithfully, fix bugs only, never change the gameplay.

## 3. Done when (acceptance checks)
1. build — `run.ps1 -Redeploy` (or /release) builds the Release Windows player clean on main.
2. exists — `<Release folder>\Unity.Rea.QuickDuel` holds a player that launches.
3. signoff — the owner plays the Release player end to end: intro, menu, a match in each mode (two players, vs AI Easy/Normal/Hard), victory or game over.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | UQD-T103 Faithful port | Confirmed bugs fixed, a recorded Release play-through | UQD-T105 Port bug fixes (990), UQD-T106 Release play-through (980) |
| 800 | UQD-T104 Windows release | Release player deployed, owner sign-off | UQD-T107 Release player deployed (890), UQD-T108 Owner sign-off (880) |

## 5. Out of scope (not before this milestone)
Permanent exclusions are the **Never in the product** list in `docs/SPEC.md` §2.2; online verification is the next milestone, MS-130.
- Any change or improvement to gameplay, controls feel or content: the owner rule is resurrect the original faithfully and fix bugs only.
- The opt-in tuning options (arena per round, letter strike keys, ...): they stay off by default, no further work.
- New modes, arenas or the rest of Bushido Coda beyond the duel.
- Mobile, console or store builds.

## 6. Current verified state
- Status complete: every RECONSTRUCTION row built or dropped on purpose; play-through evidence in docs/parity (UQD-T54).
- Bughunt UQD-T94 landed (79e8fc8, 4c6b0e5).
- The shared run menu deploys one flat Release player to `<Release folder>\Unity.Rea.QuickDuel` (19a950e, MAT-T312; Release-only since MAT-T550); it has not been redeployed there yet.

## 7. Decision record
- 2026-11-27 — charter drafted from README/BIBLE/RECONSTRUCTION/tickets; Legion vote: Approve, plurality quorum reached, 9/9 voters answered, all Approve; no dissent (the rest had no provider key).
- Triage: 2 open -> done 0, duplicate 0, wont-do 0, kept 2 (UQD-T100 bughunt reworded to a bounded task); new tasks 2 (Release play-through, owner sign-off).
- 2026-11-30 — MAT-T360 consolidation: 10 open → done 0, superseded 0, wont-do 0, kept 10; spec: built 45, active 4, next milestones 3 stories (MS-130, online play verified, the finished product). See `docs/SPEC.md`.
