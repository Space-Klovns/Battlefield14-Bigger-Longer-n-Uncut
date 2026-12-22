# Battlefield14 upstream integration checklist

Snapshot: Klovnstation master `1e0ac1f46b396b639fc43d6f1599ed10a8ec49e9`; Battlefield14 main `12cc6629d25b9a067df2d8b5bdc45aa08f1819dc`. Existing BF14-BLU base: `d03094285c`; pre-merge head: `73ff9e004f`. Upstream integration is a merge to retain the port PR history.

## Existing work and follow-up

- [x] Inventory slots and chamber-magazine auto-open bolt: PR #1, commits `1c996249d1`, `a69ba57d5d`.
- [x] Wield delay and crosshair: PR #3, `7a9fc025d1`.
- [x] Gun attachments and armor plates: PR #4, `f48557ab63`.
- [x] Initial supported weapons, clothing, medical and BF14 prototype IDs: PR #5, `aac89a084c`, `2de9bbee95`.
- [x] HeFrag, submunitions, and compatible projectiles: PR #6, `2cf9e85364`, `7924bcd1c4`, `43c3cd14df`.
- [x] Tracers, pistols, SMGs, shotguns, wall penetration, rifles, machine guns, ammo and medication: part 1d–1f commits `e0a09f4e6d` through `9e439d1151`.
- [x] Keyless triggers, grenades, mines and charges: PR #12, `aa261337da`, `ef5778b179`.
- [x] Item mapper, projectile damage multiplier, AKs, sniper rifles and associated kit: PR #13, `40f3c1c82d`, `53e9d9c31e`, `fd553130ad`.
- [x] Solution changes: PR #14, `e6f720d119`.
- [ ] Verify all above features against upstream changes to prediction, ray collisions, damage, equipment layers and prototype loading; resolved merge conflicts alone do not prove behavior.
- [ ] Restore dependencies and build both client and server against the updated RobustToolbox; run relevant tests, prototype validation and `UninitializedSaveTest`.
- [ ] Update and verify submodules, including private `_KsModule` pointers, where access is available.

## Battlefield14 source comparison still required

The following are source PR examples, not claims that all their content is missing. Compare their actual changes and dependencies with the existing ports before selecting or implementing them. The recent 100 PR titles were inspected; a complete PR-by-PR and commit-by-commit inventory has not yet been completed.

- [ ] Weapons and attachments: compare #605 attachments, #653 AK bayonets, #665 UMP45, #674 Saiga 9 and #671 AK-12 prototype with existing gun/attachment ports.
- [ ] Grenades and damage: compare #636 grenade variants, #657 HEAT rework and #659 grenade sprites with existing triggers, projectiles and assets.
- [ ] Equipment and inventory: compare #661 webbing slot and #676 webbing rework with existing inventory slots and clothing.
- [ ] Medical: compare #619 medical sprites and #635 blister packs with the part 1f medication ports.
- [ ] Modes and maps: evaluate #608 KOTH, #611 TDM, #622 gamemode truncation, and #644/#650/#681 ODP Cassius against the intended BF14 scope and Klovnstation game modes.
- [ ] Engine and compatibility: evaluate #678 RobustToolbox update and #679 engine fix against the selected Klovnstation engine; port behavior only where applicable.
- [ ] Review #658 relicensing and asset metadata before importing additional source content.
- [ ] Enumerate all remaining merged source PRs and BF14-specific commits, identify their dependencies, map each to existing code or an explicit outstanding task, and validate selected ports in game.

## Source inventory and tree comparison (2026-12-22)

The companion `BF14-SOURCE-PRS.csv` lists all 681 source PRs returned by GitHub, including closed unmerged PRs. Every PR remains marked for individual review: a title or a matching merge hash does not establish semantic equivalence. `BF14-SOURCE-COMMITS.tsv` lists 1,267 reachable commits since 2025-12-25 touching `_Battlefield14` paths; it is not a complete list of BF14 changes outside those paths. History is shallow, and PRs or commits can contain changes in inherited directories, so neither file proves full coverage.

`BF14-SOURCE-PATHS.csv` compares every one of the 5,766 source paths containing `_Battlefield14/` with the current merge index. 3,238 paths match exactly. A match proves path presence only; content, prototype IDs, dependencies, and behavior can differ. A missing path does not prove a feature is missing: the port deliberately moves and adapts code to KS14 systems.

| Source area | Source paths | Same local path | Concrete next review |
| --- | ---: | ---: | --- |
| Prototype definitions | 521 | 126 | Compare definitions and references after BF14 ID renaming; roles, loadouts, vendor and map definitions have no same-path copies. |
| Textures | 4,389 | 2,760 | Check sprite states and metadata against selected ported content. |
| Audio | 707 | 349 | Check referenced sounds and licensing for selected ports. |
| Maps | 82 | 0 | Decide which planetary, deathmatch, shuttle, station, commando and civil-unrest maps to adapt. |
| Client/server/shared code | 25 | 0 | Map each source system to its KS14 adaptation or an explicit missing feature; prediction, ballistics, storage, capture, faction tracking, sonar and through-wall firing need individual review. |
| English locale | 37 | 3 | Compare player-visible strings and add translations required by CONTRIBUTING.md. |

- [ ] Review each merged source PR and relevant non-PR commit against the indexed paths and feature behavior; record source and destination commits, dependencies and tests. Mark unmerged and reverted changes separately.
- [ ] Expand source history as necessary and audit non-`_Battlefield14` changes, including inherited fork code and engine/submodule updates. The path inventory alone cannot find them.
- [ ] Resolve scope for modes, maps, factions, vendors and loadouts before treating their absence as a defect.

Git blob comparison further separates the 3,238 same-path files: 2,612 have identical content and 626 differ. All 349 same-path audio files are identical; 2,263 of 2,760 same-path texture files are identical; all 126 same-path prototype files differ. The CSV includes both object IDs so these comparisons can be reproduced without assuming that modified prototype content is equivalent.

The PR inventory now compares first-parent changed paths for all 662 merged PRs against both source-tip and local-index blobs; 19 PRs are unmerged. It compares current files, not historical PR patch equivalence, and cannot identify renamed/adapted implementations. Examples:

- Source #676 webbing: of 30 changed paths, 2 differ locally, 27 have no same-path local file, and one no longer exists at source tip; inspect the inventory-slot adaptation before porting.
- Source #659 grenade sprites: 45 identical, 12 different and 56 absent at the same local path; compare the ported grenade prototypes and sprite states.
- Source #657 HEAT: its one changed path differs locally; review its semantics against KS14 projectile and damage systems.
- Source #608 KOTH: 149 of 227 changed paths have no same-path local file; decide mode and map scope.
- Source #605 attachments: 12 identical, 12 different and 41 absent at the same path; compare with local PR #4 and item-mapper PR #13.

## Validation in progress

- [x] Restore solution dependencies and align public engine and available private submodules with the merge index.
- [x] Build the DebugOpt solution and Release shared project (with upstream warnings).
- [x] Pass 463 Content.Tests tests (one skipped), and 74 targeted integration tests including ray collision, predicted spawning, injector, gun damage, prototype saves and the non-stack placer.
- [x] Confirm the non-stack vehicle test fails when its fix is removed and passes with the fix.
- [ ] Rerun the full integration suite against the final binaries; the first run was interrupted after the non-stack placer failure. An atmosphere test failed in that run but passed in isolation and needs a suite-order/timing investigation if it recurs.
- [ ] Complete semantic review of each source PR and relevant commit; the inventories are evidence for review, not proof of port completion.

A direct check of source #657 at the source tip found `BulletRocket84mmHEAT`, `BulletRocketM72HEAT`, and `BulletRocketRPG7HEAT` in the launcher projectile file. The local counterpart contains other BF14 launcher rounds but no definitions or references for the corresponding `BF14`-prefixed IDs. Review the launchers, arming distance, piercing and fragment dependencies before porting these rounds; an equivalent differently named implementation has not been ruled out.

For source-code paths, the source `SubmunitionProjectileSystem` has a documented adaptation in `Content.Server/_Battlefield14/Projectiles/KsSubmunitionProjectileSystem.cs`, with shared/client prediction code and component; it is not a same-path match. Searches for the source class names for faction tracking, POI capture, CEZ projectile, chemical smoke, HEAT, plasma release, through-wall fire, sonar module, and storage animation found no same-named local classes. These are review leads rather than proof of missing functionality: differently named upstream or KS14 equivalents may exist.
The BF14-path commit inventory links 177 entries to source PR merge commits; 1,090 entries do not match those merge IDs and require separate inspection (they can include commits within PR branches). These counts do not cover changes outside `_Battlefield14`.

The local BF14 commits and Klovnstation's new commits both touched five paths since `d03094285c`: predicted spawning, ray collision, species appearance, damage application, and melee sword prototypes. The first three required conflict resolution. The automatic merges retained the BF14 damage-event replacement and machete tag; their behavior still needs coverage in the full test pass.
The one merged PR whose merge commit was not present in the fetched history is source #149 (“another setup”); retrieve that commit or PR diff before marking its comparison complete. Source #676 also includes webbing, loadout, vendor, map and unrelated asset paths, so review the actual first-parent diff rather than assigning its title to every changed path.

## Changes after the port's cited source snapshot

The existing submunition port cites source commit `d24a6e8c2f5d995e6bdd0a2571e406923e53f883` (source PR #661, 2026-11-16). That commit is an ancestor of the audited source tip. There are 50 reachable commits after it and exactly 20 first-parent source PR merges, #662–#681. This is a useful starting boundary for that port, not proof that every earlier BF14 feature was ported.

- [ ] #662–#663, #670, #681: compare ODP Cassius/Bengalsk maps and MANPADS; no same-path local maps were found in the tree audit.
- [ ] #664: compare round-start sound collection wiring with the Klovnstation round flow.
- [ ] #665, #669, #674: compare UMP45 and Saiga 9 definitions, sounds and dependencies against the ported weapons and attachments.
- [ ] #666, #668, #671–#673, #675, #677: review MG36, G36, AK-12, AK and RPK prototype and sprite changes against the existing AK/rifle port.
- [ ] #667: inspect the actual diff; the title does not describe the change.
- [ ] #676: compare the webbing rework, pouches, vendors and loadouts with the existing BF14 belt prototypes and KS14 inventory slots.
- [ ] #678–#679: review engine-related content fixes for applicability to the Klovnstation-pinned engine; the source engine pointer must not automatically replace the Klovnstation pointer.
- [ ] #680: inspect the Shuddih Town map/gameplay change and its dependencies.

For per-PR first-parent file counts and links, see `BF14-SOURCE-PRS.csv`; the first-parent diff can include changes beyond the title. Review commit-level changes as well, including the 50 commits in this interval.

`BF14-AFTER-661.csv` inventories the aggregate source tree changes across that boundary: 941 modified, 133 added and 29 deleted paths. Against this merge's index, seven source-tip blobs at the same path are identical, 677 differ, and 390 source-tip paths have no same-path counterpart. These are whole-file comparisons, not evidence that all those differences are unported; source PR #678 alone includes a large engine/content update and the two forks already differed before this boundary.
`BF14-AFTER-661-COMMITS.csv` separately lists all 50 reachable commits after the cited snapshot, their first-parent changed-path counts and source-tip/local-blob comparisons. Counts overlap across commits and indicate where to review, not whether each patch was applied.

A local prototype search finds an AK-12 base and variants in `Resources/Prototypes/_Battlefield14/Entities/Objects/Weapons/Guns/Rifles/ak.yml`, so source #671–#673 need a version/sprite comparison, not a blanket “missing” classification. The same search found no `UMP45` or `Saiga 9` text under the BF14 prototype tree or ES gun-attachment code; check for differently named equivalents before planning #665/#669/#674 ports.
Direct patch review of source #671 shows it adds the distinct `WeaponRifleRUAK12Prototype` variant, AK12Proto sprite, burst settings and bayonet attachment wiring. Neither that identifier nor `AK12Proto` occurs in the local BF14 prototype/texture tree. The existing standard AK-12 therefore does not establish that this variant is present; its dependencies and behavior need a port review.
Direct source patch review of #665 identifies `WeaponSubmachinegunDEUMP45`, `MagazineSubmachinegunUMP45`, the `.45 ACP` cartridge and `UMP45.rsi` as its core dependencies. No UMP45-named definitions were found in the local BF14 prototype tree; check the cartridge and magazine compatibility and source #669 sounds when planning a port.
Direct source patch review of #674 identifies `WeaponSubmachinegunRUSaiga9` as a Vityaz-derived variant using `Saiga9.rsi`; neither name appeared in the local BF14 prototype search. Verify the Vityaz parent, sprites and firing behavior when reviewing the variant.
Direct first-parent path review of source #679 found map/ship prototypes and texture metadata changes, rather than a RobustToolbox pointer change; review those content fixes separately from #678's engine update.
Direct source patch review of #676 adds `BF14ClothingBaseWebbingStorage`, dump pouches and webbing vests using the `WEBBING` slot. This branch already defines the `WEBBING` slot flag and has BF14 pouch and belt prototypes, but the new webbing-storage prototype names were not found in the local tree; compare inventory templates, storage UI, fills and loadouts before adapting them.
Source #664 changes round-start sound collections and announcement files. The current `Resources/Prototypes/round_announcements.yml` points at `KsRoundStart`; the specific source `enough`/`sneakybeaky` references were not found in the checked local collection files. Preserve Klovnstation's round flow when assessing whether to add those sounds.
Source #681 changes the SVO Goydin and ODP Cassius maps and the Goydin shuttle prototype; none of those three source paths exists at the same path locally. Map and game-mode scope must be decided before these follow-up changes can be applied.
Source #667 (“the thing”) changes the Kies mob, its spell actions, two sounds and sprite assets; its ten changed source paths have no same-path counterpart in this tree. Check design scope and dependencies before selecting it for porting.
Source #660's recoil pass predates the cited snapshot but touches BF14 rifle, SMG, automatic-rifle, cartridge, pouch and mine prototype files. Their same-path presence does not prove the recoil tuning survived KS14's gun-system adaptation; compare selected weapon behavior and tuning explicitly.
Source #680's first-parent diff also changes AK weapons, ammunition boxes, cartridges, magazines, a VDV vendor and magazine sprites in addition to the Shuddih Town and SWAT role changes named by its title. Review the weapon changes even if the map is outside scope.
Further first-parent path review found cross-feature changes hidden by titles: #666 also changes glove prototypes and loadouts; #668 changes the human inventory template; #672–#673 change roles and vendors; #675 changes a Shuddih Town map, clothing and spawners; #677 changes loadouts, ghost roles and starting gear. Several of these merges also include Kies files from #667. Inspect each diff rather than porting only the named sprites.
Direct patch review of source #668 shows its human `webbing` slot dependency changed from `outerClothing` to `jumpsuit`. The local human template still depends on `outerClothing`; other local species templates also use that dependency. Decide and test the intended equip/unequip behavior across species before adapting this change.
For source #660, direct comparison confirms the local M16A1 retains the source patch's `GunWieldBonus` angles and `Gun` min/max angle, increase and decay values. This is one checked prototype; other weapons and runtime recoil behavior still need review.
The local tree already defines `BF14WeaponSubmachinegunRUVityaz` and `BF14CartridgePistol45ACP`, which can be evaluated as the Saiga-9 parent and UMP45 ammunition dependencies respectively. Searches did not find BF14-prefixed UMP45 gun or magazine definitions.
