// Adapted from Battlefield14 12cc6629d25b9a067df2d8b5bdc45aa08f1819dc.
using Content.Client.Eui;
using Content.Shared.Eui;
using JetBrains.Annotations;

namespace Content.Client._KS14.Battlefield14.Calculator;

[UsedImplicitly]
public sealed class BF14BasicCalculatorEui : BaseEui
{
    private readonly BF14BasicCalculatorWindow _window;

    public BF14BasicCalculatorEui()
    {
        _window = new BF14BasicCalculatorWindow();
        _window.OnClose += SendClosedMessage;
    }

    public override void Opened()
    {
        base.Opened();
        _window.OpenCentered();
    }

    public override void Closed()
    {
        base.Closed();
        _window.OnClose -= SendClosedMessage;
        _window.Close();
    }

    private void SendClosedMessage()
    {
        SendMessage(new CloseEuiMessage());
    }
}
