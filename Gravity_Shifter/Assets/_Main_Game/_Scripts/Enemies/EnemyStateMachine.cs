using UnityEngine;

public class EnemyStateMachine
{
    public IEnemyState currentState { get; private set; }

    private MonoBehaviour owner;
    private bool debugTransition;


    public EnemyStateMachine(MonoBehaviour owner, bool debugTransition)
    {
        this.owner = owner;
        this.debugTransition = debugTransition;
    }

    public void ChangeState(IEnemyState newState)
    {
        if (newState == null)
        {
            return;
        }

        if (currentState == newState)
            return;

        string oldState = currentState?.GetType().Name ?? "None";

        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();

        if (debugTransition)
        {
            Debug.Log($"{owner.name}: {oldState} -> {currentState.GetType().Name}", owner);
        }

    }

    public void Update()
    {
        currentState?.Update();
    }

    public void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

}
