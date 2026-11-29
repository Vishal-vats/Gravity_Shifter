//using Unity.Cinemachine;
//using UnityEngine;

//public class CameraViewFix : MonoBehaviour
//{
//    private CinemachineFollow cameraFollow;
//    private CinemachineRotationComposer rotationComposer;

//    [SerializeField] private Vector3 positionOffset;
//    [SerializeField] private Vector3 rotationOffset;

//    private void Awake()
//    {
//        cameraFollow = GetComponent<CinemachineFollow>();
//        rotationComposer = GetComponent<CinemachineRotationComposer>();
//    }

//    private void Start()
//    {
//        rotationComposer.TargetOffset = rotationOffset;
//        cameraFollow.FollowOffset = positionOffset;
//    }

//    private void Update()
//    {
        
//    }


//    public void FixView()
//    {
//        if (!Player.Instance.shiftGravity.isGravityShifted)
//        {
//            cameraFollow.FollowOffset.y = positionOffset.y;
//        }
//        else
//        {
//            cameraFollow.FollowOffset.y = -positionOffset.y;
//        }
//    }


//}
