using UnityEngine;

public class AllReferenceScript : MonoBehaviour
{
    public static AllReferenceScript Instance { get; private set; }

    public Player player;
    public PlayerAnimation playerAnimation;
    public PlayerDamage playerDamage;
    public GradualSpeedIncreaser gradualSpeedIncreaser;
    public ShiftGravity shiftGravity;
    public PlayerInput input;
    public LevelGenerator levelGenerator;


    private void Awake()
    {
        Instance = this;
    }


}
