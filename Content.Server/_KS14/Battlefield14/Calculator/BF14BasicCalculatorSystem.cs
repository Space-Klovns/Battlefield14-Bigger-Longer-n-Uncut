using Content.Server.EUI;
using Content.Shared._KS14.Battlefield14.Calculator;
using Content.Shared.Interaction.Events;
using Content.Shared.Verbs;
using Robust.Server.Player;

namespace Content.Server._KS14.Battlefield14.Calculator;

/// <summary>Opens the BF14 calculator when it is used or examined.</summary>
public sealed class BF14BasicCalculatorSystem : EntitySystem
{
    [Dependency] private IPlayerManager _playerManager = default!;
    [Dependency] private EuiManager _euiManager = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BF14BasicCalculatorComponent, UseInHandEvent>(OnUseInHand);
        SubscribeLocalEvent<BF14BasicCalculatorComponent, GetVerbsEvent<ExamineVerb>>(OnGetExamineVerb);
    }

    private void OnUseInHand(EntityUid uid, BF14BasicCalculatorComponent component, UseInHandEvent args)
    {
        if (args.Handled)
            return;

        OpenCalculator(args.User);
        args.Handled = true;
    }

    private void OnGetExamineVerb(EntityUid uid, BF14BasicCalculatorComponent component, GetVerbsEvent<ExamineVerb> args)
    {
        if (!args.CanInteract || !args.CanAccess)
            return;

        var user = args.User;
        args.Verbs.Add(new ExamineVerb
        {
            Text = Loc.GetString("bf14-calculator-open"),
            Act = () => OpenCalculator(user),
        });
    }

    private void OpenCalculator(EntityUid user)
    {
        if (_playerManager.TryGetSessionByEntity(user, out var session))
            _euiManager.OpenEui(new BF14BasicCalculatorEui(), session);
    }
}
