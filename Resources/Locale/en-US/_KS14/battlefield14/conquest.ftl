bf14-conquest-capture-verb = Capture point
bf14-conquest-point-beacon = Capture point
bf14-conquest-no-faction = You need a faction uniform to capture this point.
bf14-conquest-already-owned = Your faction already controls this point.
bf14-conquest-started = Starting capture.
bf14-conquest-captured = { CAPITALIZE($point) } has been captured by { $faction ->
    [nato] NATO
    [warpact] PACT
   *[other] an unknown faction
}.
bf14-conquest-standings = Conquest standings: NATO { $nato } / { $target }, PACT { $pact } / { $target }.
bf14-conquest-winner = { $faction ->
    [nato] NATO wins!
    [warpact] PACT wins!
   *[other] The match is over.
}
ent-BF14BaseCapturePoint = capture point
    .desc = A strategic location that can be captured and controlled by factions.
ent-BF14CapturePoint = { ent-BF14BaseCapturePoint }
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointDeathmatchKOTH = { ent-BF14BaseCapturePoint }
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointEngineering = engineering control point
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointMedical = medical control point
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointBridge = bridge control point
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointBridge20Minutes = { ent-BF14CapturePointBridge }
    .desc = { ent-BF14CapturePointBridge.desc }
ent-BF14CapturePointSecurity = security control point
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointCargo = cargo control point
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointAtmospherics = atmospherics control point
    .desc = { ent-BF14BaseCapturePoint.desc }
ent-BF14CapturePointResearch = research control point
    .desc = { ent-BF14BaseCapturePoint.desc }
