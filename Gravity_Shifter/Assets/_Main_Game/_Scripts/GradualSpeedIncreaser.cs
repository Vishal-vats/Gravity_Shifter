using UnityEngine;

public class GradualSpeedIncreaser : MonoBehaviour
{
    [SerializeField] private DataContainerSO timeStampData;
    [SerializeField] private DataContainerSO playerSpeedData;
    [SerializeField] private float speedChangeDuration = 3f;
    [SerializeField] private float firstTimeSpeedChangeDuration = 2f;
    [SerializeField] private float normalSpeedChangeDuration = 2f;

    private bool forFirstTime = true;
    private bool canChangeSpeed = false;
    private bool isChanging = false;
    private float timer;
    private float speedTimer;
    private float currentMoveSpeed;
    private int counter = 0;


    private void Start()
    {
        canChangeSpeed = true;
    }

    private void Update()
    {
        ChangeTimeStamps();

        if (canChangeSpeed)
        {
            StartChangeSpeed();
        }

        if (isChanging)
        {
            IncreaseSpeedGradually();
        }
    }

    private void ChangeTimeStamps()
    {
        if (counter > timeStampData.data.Count - 1)
            return;

        timer += Time.deltaTime;

        if (timer > timeStampData.data[counter])
        {
            canChangeSpeed = true;
            counter++;
        }
    }


    private void StartChangeSpeed()
    {
        canChangeSpeed = false;
        currentMoveSpeed = AllReferenceScript.Instance.player.GetPlayerMoveSpeed();
        isChanging = true;
        speedTimer = 0f;
    }

    private void IncreaseSpeedGradually()
    {
        if (counter > playerSpeedData.data.Count - 1)
            return;

        if (forFirstTime)
        {
            speedChangeDuration = firstTimeSpeedChangeDuration;
        }
        else
        {
            speedChangeDuration = normalSpeedChangeDuration;
        }

        speedTimer += Time.deltaTime;

        float t = speedTimer / speedChangeDuration;

        float speed = Mathf.Lerp(currentMoveSpeed, playerSpeedData.data[counter], t);

        AllReferenceScript.Instance.player.SetPlayerMoveSpeed(speed);

        if (speedTimer > speedChangeDuration)
        {
            isChanging = false;
        }

    }



    //For Running Animation
    public float GetMoveSpeedNormalized02()
    {
        if (forFirstTime)
        {
            if (AllReferenceScript.Instance.player.GetPlayerMoveSpeed() >= playerSpeedData.data[0])
            {
                forFirstTime = false;
            }
            return AllReferenceScript.Instance.player.GetPlayerMoveSpeed() / playerSpeedData.data[0];
        }
        else
        {
            return MoveSpeedNormalized03();
        }
    }

    private float MoveSpeedNormalized03()
    {
        float speed = (AllReferenceScript.Instance.player.GetPlayerMoveSpeed() - playerSpeedData.data[0]) / (playerSpeedData.data[playerSpeedData.data.Count - 1] - playerSpeedData.data[0]);// min max formula for normalizing value between 0 and 1.
        //Debug.Log(speed + 1);
        return speed + 1;
    }

}
