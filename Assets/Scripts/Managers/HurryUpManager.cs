using System;
using Injection;

public sealed class HurryUpManager
{
    public event Action OnTimeStart;
    public event Action OnTick;
    public event Action OnTimeEnd;

    private int _secondsLeft;

    private readonly int _secondsPerRound;

    public bool IsPaused;

    public int SecondsLeft => _secondsLeft;

    public HurryUpManager(int secondsPerRound)
    {
        _secondsPerRound = secondsPerRound;
    }

    public void Initialize()
    {
        RestoreTime();
    }

    public void RestoreTime()
    {
        _secondsLeft = _secondsPerRound;

        OnTimeStart.SafeInvoke();
    }

    public void DoSecondTick()
    {
        if (IsPaused)
        {
            return;
        }

        if (_secondsLeft == 0)
        {
            return;
        }

        _secondsLeft -= 1;

        OnTick.SafeInvoke();

        if (_secondsLeft == 0)
        {
            OnTimeEnd.SafeInvoke();
        }
    }
}
