bf14-conquest-capture-verb = Захватить точку
bf14-conquest-point-beacon = Контрольная точка
bf14-conquest-no-faction = Для захвата этой точки нужна форма фракции.
bf14-conquest-already-owned = Ваша фракция уже контролирует эту точку.
bf14-conquest-started = Захват начат.
bf14-conquest-captured = { CAPITALIZE($point) } захвачена фракцией { $faction ->
    [nato] НАТО
    [warpact] ОВД
   *[other] неизвестной фракцией
}.
bf14-conquest-standings = Счёт: НАТО { $nato } / { $target }, ОВД { $pact } / { $target }.
bf14-conquest-winner = { $faction ->
    [nato] Победа НАТО!
    [warpact] Победа ОВД!
   *[other] Матч завершён.
}
ent-BF14BaseCapturePoint = контрольная точка
    .desc = Стратегическая позиция, которую могут захватить и удерживать фракции.
ent-BF14CapturePoint = { ent-BF14BaseCapturePoint }
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointDeathmatchKOTH = { ent-BF14BaseCapturePoint }
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointEngineering = контрольная точка инженерного отдела
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointMedical = контрольная точка медицинского отдела
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointBridge = контрольная точка мостика
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointBridge20Minutes = { ent-BF14CapturePointBridge }
    .desc = { ent-BF14CapturePointBridge.desc }
ent-BF14CapturePointSecurity = контрольная точка службы безопасности
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointCargo = контрольная точка снабжения
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointAtmospherics = контрольная точка атмосферного отдела
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointResearch = контрольная точка научного отдела
    .desc = { ent-BF14BaseCapturePoint.desc }
