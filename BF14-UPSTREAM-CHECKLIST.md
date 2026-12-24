# Battlefield14 integration and source comparison

Snapshot: Klovnstation master `96c7ba6aa9fa2795f1ca1ab6d436716a9b261d9c`; Battlefield14 source main `12cc6629d25b9a067df2d8b5bdc45aa08f1819dc`; local repository origin master `24ca46ad5d`. The local branch merged Klovnstation and the newer BF14 repository changes; integration uses merges to retain PR history.

## Existing local work

- [x] Inventory slots and chamber-magazine auto-open bolt: PR #1, `1c996249d1`, `a69ba57d5d`.
- [x] Wield delay and crosshair: PR #3, `7a9fc025d1`.
- [x] Gun attachments and armor plates: PR #4, `f48557ab63`.
- [x] Initial supported weapons, clothing, medical content and BF14 prototype IDs: PR #5, `aac89a084c`, `2de9bbee95`.
- [x] HeFrag, submunitions and compatible projectiles: PR #6, `2cf9e85364`, `7924bcd1c4`, `43c3cd14df`.
- [x] Tracers, pistols, SMGs, shotguns, rifles, machine guns, ammo and medication: part 1d through 1f commits `e0a09f4e6d` through `9e439d1151`.
- [x] Keyless triggers, grenades, mines and charges: PR #12, `aa261337da`, `ef5778b179`.
- [x] Item mapper, projectile damage multiplier, AKs, sniper rifles and associated kit: PR #13, `40f3c1c82d`, `53e9d9c31e`, `fd553130ad`.
- [x] Solution changes: PR #14, `e6f720d119`.
- [x] New local PRs #15 through #19: unfinished Mono armor penetration and its wallbang test were deliberately removed; large-caliber projectiles, additional clothing, updated AKs, boots and gloves were added. Preserve the removal unless the feature is separately redesigned.
- [x] Local PRs #20 and #21 add voidsuits, EVA kits and equipment, G36 and UMP45 sprites, sound changes and explosion/projectile changes. Their behavior and source parity remain to be reviewed.
- [x] The distinct AK-12 prototype (`BF14WeaponRifleRUAK12Prototype`) and its AK12Proto sprite are now present after PR #18. Their presence does not establish full behavioral equivalence with source #671.

## Inventory and limits

`BF14-SOURCE-PRS.csv` inventories all 681 source PRs: 662 merged and 19 unmerged. For every merged PR, it compares first-parent changed paths against current source-tip and local-index blobs. A PR can contain changes beyond its title. These counts compare current whole files, not historical patch equivalence, and cannot identify renamed or adapted implementations.

`BF14-SOURCE-COMMITS.tsv` lists 1,267 reachable commits since 2025-12-25 touching `_Battlefield14` paths. Of these, 177 match a source PR merge ID. Parent-range analysis of 661 available merge commits maps 1,083 additional commits to possible containing PRs (1,046 non-merge and 37 merge commits); 24 map to more than one PR. Source PR #148 records one additional commit as its head, leaving six entries without either kind of match (one merge and five non-merge commits). GitHub returned no associated PRs for those five non-merge commits. The TSV records these possible PRs. Parent ranges can overlap, include earlier merged work, or be incomplete in shallow history, so they are review leads rather than definitive PR attribution. The history is shallow and this list excludes BF14 work in inherited paths, so it is not a complete fork-specific commit audit.

`BF14-SOURCE-PATHS.csv` compares all 5,766 source-tip paths under `_Battlefield14`: 3,504 paths exist at the same local path, of which 3,031 have identical blobs and 473 differ. Another 2,262 have no same-path counterpart. Identical paths/blobs do not prove behavior or prototype wiring; missing paths may have been moved or adapted.

| Source area | Source paths | Same local path | Identical blob |
| --- | ---: | ---: | ---: |
| Prototypes | 521 | 129 | 0 |
| Textures | 4,389 | 3,017 | 2,682 |
| Audio | 707 | 355 | 349 |
| Maps | 82 | 0 | 0 |
| Client/server/shared code | 25 | 0 | 0 |
| English locale | 37 | 3 | 0 |

Source commit `d24a6e8c2f5d995e6bdd0a2571e406923e53f883` (PR #661) is cited by the existing submunition port and is an ancestor of the audited source tip. Fifty reachable source commits and 20 first-parent PR merges (#662 through #681) follow it. This is a useful boundary for that port, not proof that earlier features are complete. `BF14-AFTER-661.csv` compares the 1,103 aggregate source paths changed across that boundary: 197 same-path blobs are identical, 560 differ, 317 lack the same path locally and 29 were deleted at source tip. `BF14-AFTER-661-COMMITS.csv` lists the 50 commits individually. The large source #678 engine/content update accounts for much of the divergence.

## Requirements to review

- [ ] Audit each merged source PR and relevant non-PR commit semantically, including inherited paths and engine changes. Record the source change, local implementation or deliberate omission, dependencies and validation. Treat the CSVs as leads, not proof of port completion; separate unmerged and reverted changes.
- [ ] #605 and local PRs #4/#13: compare attachment slots, effects, item mapper visuals and supported guns. The local ES attachment system and mapper exist; exact feature parity remains unverified.
- [ ] #619/#635: compare medical sprites and blister packs against local syrettes, hyposprays and medication from part 1f.
- [ ] #657 and local PR #15: inspect HEAT launcher rounds, arming distance, penetration and fragment dependencies. The source launcher has 84mm, M72 and RPG7 HEAT definitions; their expected BF14-prefixed IDs were absent in the checked local prototypes. The local removal of unfinished Mono wallbang behavior is intentional.
- [ ] #659: compare grenade prototypes, triggers and sprite states. Of its current source paths, 45 match local blobs, 12 differ and 56 have no same-path counterpart.
- [ ] #660: compare recoil across rifles, SMGs, automatic rifles and ammunition. Local M16A1 retains the source patch's listed GunWieldBonus and Gun angle/increase/decay values; other weapons and runtime behavior are not verified.
- [ ] #662/#663/#670/#681: decide scope and dependencies for ODP Cassius, Bengalsk, Goydin and MANPADS. Source #681 changes two maps and a shuttle prototype with no same-path local counterparts.
- [ ] #664: assess BF14 round-start sounds against Klovnstation's `KsRoundStart` collection rather than replacing round flow blindly.
- [ ] #665/#669/#674: review UMP45 and Saiga-9 weapons, magazines, sprites, sounds and loadouts. Local Vityaz and `.45 ACP` cartridge prototypes exist; BF14-prefixed UMP45 weapon and magazine definitions were not found. Source Saiga-9 derives from Vityaz.
- [ ] #666/#668/#671-#673/#675/#677: compare MG36, G36, AK, AK-12 and RPK sprites, variants, roles and loadouts. Source #671's AK-12 prototype is now locally present. These PRs also touch gloves, inventory templates, vendors, maps, clothing, ghost roles and starting gear.
- [ ] #667: decide whether the Kies mob, spell actions, sounds and sprites are in scope; its ten changed paths have no same-path local counterpart.
- [ ] #668/#676: compare webbing slots and storage, pouches, fills, vendors and loadouts. The source human webbing dependency changed from `outerClothing` to `jumpsuit`; the local human and other checked species templates still use `outerClothing`. Test the intended equip/unequip behavior across species.
- [ ] #678/#679: assess source engine/content fixes against the Klovnstation-pinned engine. #679's first-parent paths include ship/map prototypes and texture metadata; do not infer scope from its title or automatically replace the Klovnstation engine pointer.
- [ ] #680: review AK weapons, ammunition, magazines, VDV vendor and sprites as well as the Shuddih Town and SWAT role changes.
- [ ] Evaluate source #608 KOTH, #611 TDM, #622 gamemode changes and other maps, factions, vendors and loadouts against the intended project scope.
- [ ] Review source #658 relicensing and asset metadata before importing additional content.
- [ ] Compare source code for faction tracking, capture, CEZ/projectiles, chemical smoke, HEAT, plasma release, through-wall fire, sonar and storage animation to local systems. The source submunition system has a documented local KS14 prediction-aware adaptation; other differently named equivalents require investigation.

## Validation

- [x] Restore dependencies and merge Klovnstation master and current local origin master.
- [x] Build the newly merged DebugOpt solution: zero errors and 3,693 warnings on the full build; the incremental rebuild after the voidsuit fix reported 43 warnings and zero errors. Assess the existing warning and NuGet advisory baseline separately.
- [x] Post-build targeted checks: 65 passed and prototype saving initially failed for three combat voidsuits; declaring their containers fixed it and the isolated prototype-save rerun passed.
- [ ] Historical Content.Tests result before the latest merges: 463 passed, one skipped. The user requested minimal testing for this update.
- [ ] Earlier integration results predate the latest merges; the user requested minimal testing for this update. The 74 targeted merge tests, 7,307 prototype/construction tests, 596 map tests, 60 round-flow tests, 2,066 tests in the first Klovnstation-specific shard, 1,674 tests in the second and 621 UI tests passed; the remaining shards have not yet been verified. The round-flow rerun passed after fixing smoke teardown and helmet marker sprite states. Earlier successful shards exercised the previous tree and cannot validate the new BF14 content.
- [ ] The user requested minimal testing for this update; the Release build and prototype save, map, game-mode and affected gun/inventory tests remain unverified on this latest tree. The previous extraction run was interrupted; its chronometer assertion fix passed in isolation and failed when the production map guard was deliberately removed.
- [ ] Review all changed submodule pointers and validate availability of pinned public and private modules.

Direct comparison of source #671 with the newly ported AK-12 prototype confirms the same three-round burst, 10.8 burst fire rate, 0.3 burst cooldown and sprite, with local BF14-prefixed parent and magazine IDs. Test attachment behavior and inherited gun mechanics before marking the PR fully equivalent.

Attachment code comparison: three source ES attachment component files (`ESAttachableGunComponent`, `ESGunAttachmentComponent`, `ESGunSoundAttachmentComponent`) have identical local blobs. The source `ESGunComponentAttachmentComponent`, `ESGunRecoilAttachmentComponent` and `ESGunWieldRecoilAttachmentComponent` have no same-path local files, and `ESSharedGunAttachmentsSystem` differs. Searches did not find those three exact component names locally. Review their behavior and any KS14 equivalents before marking source #605 complete.
Direct source review confirms `ESGunRecoilAttachmentComponent` carries recoil recovery/increase and min/max spread multipliers. The local attachment system forwards gun modifier refresh events and handles sound attachments, but no exact source recoil component type was found. Identify a KS14 equivalent or implement and behavior-test these modifiers before claiming parity.
Direct source system review for #605: the source subscribes the recoil component to gun modifier refresh (multiplying angle increase/decay and min/max spread), the wield recoil component to wield modifier refresh, and the component attachment to add/remove gun components on equip/unequip. Those subscriptions are absent from the local ES system. Search for any alternative handlers and add behavioral tests before considering those attachment effects covered.
Direct suppressor comparison: the source 9x19mm pistol suppressor and local `BF14GunAttachmentSuppressorPistol9x19mm` use the same M9 sprite, sound volume and suppressor tag. The local port renames the sound collection and maps the source range to `maxDistance`; the local pistol prototype references the suppressor tag. Runtime attachment and sound behavior still need testing.

Source attachment prototype review: `_Mono/.../Attachments/base.yml` defines grip and optic bases using `ESGunRecoilAttachment` and `ESGunComponentAttachment`; source Erebus vertical grip, laser/light grips, pistol laser and 2x/4x/8x optics depend on those components. Searches of the local prototype tree found no corresponding Erebus grip/optic IDs or grip/optic base names. The local suppressor base and BF14 9x19mm suppressor do exist. Treat the absent source attachments and their recoil/component behavior as outstanding requirements if those items are in scope; do not infer that the present suppressor implements them.

The newer local #21 changes include `BF14BulletRifle473x33HEAP`, which uses projectile damage plus an impact-triggered explosion. This is a separate rifle round, not evidence that the source #657 HEAT launcher rounds or the intentionally removed wallbang system are present. Review the launcher arming, fragmentation and penetration requirements independently.
The source 84mm HEAT projectile in #657 combines `ArmorPiercing` (thickness 3), 30 HE fragments and a demolition-charge explosion after an arming-distance projectile. The local Mono armor-piercing system was intentionally removed by local #15; any future HEAT port must first choose and validate a replacement penetration mechanism rather than restoring that removed implementation implicitly.
Source #608's first-parent diff includes KOTH, CTF and TDM maps/prototypes and changes to game preset and respawn code, alongside unrelated port files. No `KOTH` or `king of the hill` text was found in the local server/shared code or KS14/BF14 prototypes. Map source rules and respawn behavior to any differently named KS14 equivalent before deciding whether to adapt the mode; the existing KS14 deathmatch framework alone does not establish parity.
Direct source history review corrects the #608/#622 mode checklist: #622 removes the `BF14_KOTH` and `BF14_CTF` game presets and adds `BF14_TDMObjective`; the audited source tip still lacks those KOTH/CTF preset IDs and retains TDM, FFA, hardcore TDM and Team Objective. The source #608 KOTH/CTF maps remain in the tree, but their existence alone does not mean those presets are active. This branch has a separate `KsDeathmatch` minigame; searches found no BF14 source preset IDs locally. Compare the desired current modes, respawn rules and map pools rather than porting removed presets by default.
Source #658 changes asset metadata, including the AK-12 RSI license and copyright fields. The local AK-12 metadata currently has the same two fields as the source tip; the PR's other changed paths include 63 different local blobs and seven without a same-path local file. Review each imported asset's current metadata and permissions individually; matching fields alone does not establish permission to reuse or edit it.
Direct review of the grenade prototype changes in source #659 confirms the local BF14-prefixed M18 smoke grenade uses the updated M18 sprite and the local RGN impact grenade uses the updated `rgn.rsi` sprite. Other changes in that PR, including mine, role and asset changes, still need separate review.
The parent-range scan excludes source PR #148 because its recorded merge commit has one parent; the PR API identifies commit `2488628264aeff53462dfcfc9e9afdba07a2b580` as its head. It also excludes non-merged PRs and cannot identify changes outside the TSV's `_Battlefield14` path/date boundary; inspect those separately.

The six source-history entries still lacking a PR association include `8965aa6264` (US/Russian shipyard prototypes), `1bcc4f1d90` (shuttle navigation, armor-plate system and uniform prototype changes), `138b88eb61` (point capture), plus the `b0487eb9a5` revert, `169c24698e` reapply and `2eda800c1a` merge. GitHub returned no associated PRs for the five non-merge commits. Inspect the revert/reapply pair as history, not as two independent requirements.

Direct source-tip review of point capture: `POICaptureSystem` uses a grace period, a hand interaction with a movement/damage-interruptible do-after, faction checks before and after interaction, capture/interruption progress, and start/interruption events. Searches found no local `POICaptureComponent` or those exact capture events; a differently named equivalent is still possible. If porting is in scope, compare faction lookup and game-rule consumers and adapt source player-facing popup/announcement text to this repository's localization rules rather than copying the source strings.
In the TSV, `possible_containing_prs` is a semicolon-separated set of parent-range or PR-head matches; `-` means no such match. A separate `matching_source_pr` value identifies a recorded PR merge commit directly.

The 1,103 source paths changed after the cited snapshot include substantial work outside `_Battlefield14`, so the BF14-path commit list is not sufficient on its own:

| Path group | Changed source paths | Same-path identical | Same-path different | No same path | Deleted at source tip |
| --- | ---: | ---: | ---: | ---: | ---: |
| `_Battlefield14` paths | 333 | 190 | 27 | 90 | 26 |
| Other content code | 677 | 4 | 497 | 176 | 0 |
| `_ES`, `_Mono` and `_CE` content code | 27 | 0 | 0 | 27 | 0 |
| Other resources | 47 | 1 | 22 | 23 | 1 |
| Engine pointer | 1 | 0 | 1 | 0 | 0 |
| Build, tooling and other | 18 | 2 | 13 | 1 | 2 |

These categories describe paths in the aggregate source diff, not authorship or feature parity. The source engine update in #678 affects many shared paths; compare its fixes to the Klovnstation engine/content before treating those differences as BF14-specific work.
Direct field comparison for source #658 is in `BF14-ASSET-METADATA-658.csv`: among 83 changed RSI metadata files, 13 have matching source/local license and copyright fields, 63 differ, and seven local same-path files are absent. For example, source and local AK-12 fields match; source medicalV2 and RPOA files say `All rights reserved` while local fields say `Custom`, and source SMAWD says `All rights reserved` while local says `CC-BY-SA-4.0`. These are metadata differences only, not a determination of rights, authorization, or whether the assets are equivalent. Verify provenance and permission for each affected asset before importing or redistributing it.
The current tree includes all 16 same-path files from the source-tip `UMP45.rsi`, with identical Git blobs; local PR #21 added the sprites. The local BF14 prototype search still finds no UMP45 weapon or magazine definition. All six source-tip `Saiga9.rsi` paths lack the same local paths. These observations distinguish imported art from usable weapon prototypes; sound and behavior remain to be verified.
A source-tip identifier comparison of `grenades.yml` found 33 of 34 source IDs with either the same or a BF14-prefixed local ID in the corresponding local file. The unmatched source `OffensiveGrenadeCMBMK3A2` is a distinct light-equipped CMB variant of the MK3A2; the local `BF14OffensiveGrenadeUSMK3A2` is its basic counterpart, not the CMB variant. Compare the remaining behavior and assets before marking the 33 identifier matches equivalent.
A source-tip comparison of `land_mine.yml` found the two PFM-1 IDs locally, but no straightforward local IDs or names for the TM-62 and M16A2 APM placed mines or their placeable items. The source items use `SpawnAfterInteract` with a placement delay; review explosion/trigger behavior, assets and the local crew-vehicle no-build restriction if these mines are selected for porting.

## Prototype identifier cross-check

`BF14-PROTOTYPE-ID-COMPARISON.csv` scans all 521 source `_Battlefield14` YAML files at the audited source tip against 3,001 local YAML files visible to `rg` under `Resources/Prototypes`. It found 2,527 source-file/entity-ID pairs: 810 have an exact, BF14-prefixed or `BF_`-to-`BF14` local entity-ID match; 1,717 have no match under those naming rules. The scan found no entity IDs in 229 source files, and no source file was unavailable. A file can contain non-entity prototypes and the local scan excludes ignored files and code-generated prototypes.

These are identifier leads, not feature-completion counts: a match can differ in inheritance, component data, resources or behavior, and unmatched IDs can be renamed, replaced by KS14 systems or intentionally out of scope. For example, 458 source weapon-file entity IDs have straightforward local matches while 225 do not; 434 source catalog entity IDs have no straightforward match. The source grenade file's 33/34 match and distinct CMB MK3A2 variant were checked separately above. Use the CSV's local locations to review source behavior and dependencies before changing any checklist item to complete.

`BF14-PROTOTYPE-COMPONENT-COMPARISON.csv` compares explicitly declared component type names for the 815 source/local match rows (810 source file/ID pairs; five have multiple local matches). Explicit component-type sets match in 548 rows and differ in 267. This text-level comparison does not resolve prototype inheritance, component data, renamed equivalents, enabled state or behavior. The most common source-only explicit type is `ExtendDescription` (103 rows); no local `ExtendDescriptionComponent` type was found by name. Review the intended player-facing descriptions and any alternate implementation rather than assuming they were ported.

Several differences correspond to known local adaptations: 37 rows pair source `WieldedCrosshair` with local `KsWieldedCrosshair`, 14 pair `SubmunitionProjectile` with `KsSubmunitionProjectile`, 12 pair `OnUseTimerTrigger` with `TriggerOnUse`, five pair `HeFragProjectile` with `BF14HeFragProjectile`, six pair `WieldDelay` with `KsWieldDelay`, and 49 pair `SolutionContainerManager` with `SolutionManager`. These are co-occurrences, not proof of equivalent tuning or behavior; inspect inheritance, supporting components and validation for each selected port.
Direct source code review shows `ExtendDescriptionSystem` appends localized, formatted description entries on examine, optionally only at detail range. The local search found no component or system with that name; the 103 flagged rows may therefore lack those source examine details unless another local mechanism supplies them. Check representative weapons and medical items, their localization and any alternate examine systems before deciding whether to port the behavior.
Direct medical comparison: source `InaprovalineMedipen` declares a 10-unit hypospray with six units of inaprovaline and four of iron. Local `BF14InaprovalineMedipen` inherits `ChemicalMedipen`'s `Injector` and declares the same 10-unit solution; its injector is inherited, so the component comparison's lack of an explicit local `Injector` is not a missing implementation. Compare non-mob targeting and injection behavior before claiming full parity. Other hypospray, autoinjector and syrette matches use explicit local `Injector`/`SolutionManager` adaptations and still need individual behavior review.
The component CSV also lists common explicitly declared component blocks whose source/local YAML text is the same or different after trimming line-end whitespace. Of 815 matched rows, 478 have at least one common component block with different text and 65 have no common explicitly declared component blocks. Common differing types include `Tag` (135 rows), `BallisticAmmoProvider` (110), `ItemSlots` (99), `Gun` (79), `CartridgeAmmo` (53) and `Explosive` (22). Differences can be ID renames, comments, formatting or actual data changes; the text comparison does not establish semantic inequality or resolve inherited values. Review the rows and their parent prototypes before making parity decisions.
For the M16A1 example in #660, direct source/local `Gun` block comparison found only the gunshot collection ID changed. The source `BF_M16_Gunshots` and local `BF14M16Gunshots` collections list the same six paths, and those six same-path audio blobs match. This checks the declared gun block and collection contents, not runtime recoil or sound behavior.
