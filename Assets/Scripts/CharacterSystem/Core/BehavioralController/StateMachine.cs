using UnityEngine;

public abstract class StateMachine
{
    protected IState currentState;
    protected IState previousState;

    [field: SerializeField] public string CurrentStateName { get; private set; }
    [field: SerializeField] public string PreviousStateName { get; private set; }

    public void ChangeState(IState newState)
    {
        previousState = currentState;
        currentState?.Exit();

        currentState = newState;
        currentState.Enter();

        CurrentStateName = currentState.GetType().Name;
        PreviousStateName = previousState?.GetType().Name;
    }

    public void Update()
    {
        currentState?.Update();
    }
}
