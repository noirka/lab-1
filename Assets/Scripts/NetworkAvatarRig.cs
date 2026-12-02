using Photon.Pun;
using Unity.XR.CoreUtils;
using UnityEngine;

public class NetworkAvatarRig : MonoBehaviourPun
{
  [SerializeField] private Transform avatarHead;
  [SerializeField] private Transform avatarLeftHand;
  [SerializeField] private Transform avatarRightHand;

  [Header("Налаштування рук і камери")]
  [SerializeField] private bool hideLocalHeadMesh = true;
  [Tooltip("0 = миттєво за ціллю, 8..15 = м'яке підтягування")]
  [SerializeField] private float handFollowSpeed = 12f;

  [Header("Імена об'єктів у XR Origin (VR)")]
  [SerializeField] private string leftControllerName = "Left Controller";
  [SerializeField] private string rightControllerName = "Right Controller";
  [SerializeField] private string leftWristName = "L_Wrist";
  [SerializeField] private string rightWristName = "R_Wrist";

  private Transform xrRoot;
  private Transform xrHead;
  private Transform xrLeftController;
  private Transform xrRightController;
  private Transform xrLeftWrist;
  private Transform xrRightWrist;
  private bool loggedFoundTargets;

  private void Start()
  {
    if (!photonView.IsMine)
      return;

    if (hideLocalHeadMesh && avatarHead != null)
    {
      foreach (var r in avatarHead.GetComponentsInChildren<Renderer>(true))
      {
        r.enabled = false;
      }
    }

    TryBindXrTargets();
  }

  private void TryBindXrTargets()
  {
    if (xrRoot == null)
    {
      var origin = FindAnyObjectByType<XROrigin>();
      if (origin != null)
      {
        xrRoot = origin.transform;
      }
      else
      {
        GameObject go = GameObject.Find("XR Origin (VR)") ?? GameObject.Find("XR Origin");
        if (go != null)
          xrRoot = go.transform;
      }
    }

    if (xrHead == null && Camera.main != null)
      xrHead = Camera.main.transform;

    if (xrRoot != null)
    {
      if (xrLeftController == null) xrLeftController = FindChildRecursive(xrRoot, leftControllerName);
      if (xrRightController == null) xrRightController = FindChildRecursive(xrRoot, rightControllerName);
      if (xrLeftWrist == null) xrLeftWrist = FindChildRecursive(xrRoot, leftWristName);
      if (xrRightWrist == null) xrRightWrist = FindChildRecursive(xrRoot, rightWristName);
    }

    if (!loggedFoundTargets && xrHead != null &&
        (xrLeftController != null || xrRightController != null || xrLeftWrist != null || xrRightWrist != null))
    {
      loggedFoundTargets = true;
      Debug.Log($"[AvatarRig] Прив'язано: Head={xrHead?.name}, L_Ctrl={xrLeftController?.name}, R_Ctrl={xrRightController?.name}, L_Wrist={xrLeftWrist?.name}, R_Wrist={xrRightWrist?.name}");
    }
  }

  private Transform FindChildRecursive(Transform parent, string targetName)
  {
    if (parent == null || string.IsNullOrWhiteSpace(targetName))
      return null;

    for (int i = 0; i < parent.childCount; i++)
    {
      Transform child = parent.GetChild(i);
      if (child.name == targetName)
        return child;

      Transform found = FindChildRecursive(child, targetName);
      if (found != null)
        return found;
    }

    return null;
  }

  private Transform GetActiveTarget(Transform controller, Transform wrist)
  {
    if (controller != null && controller.gameObject.activeInHierarchy)
      return controller;

    if (wrist != null && wrist.gameObject.activeInHierarchy)
      return wrist;

    return controller != null ? controller : wrist;
  }

  private void UpdateHand(Transform avatarHand, Transform target, float dt)
  {
    if (avatarHand == null || target == null)
      return;

    if (handFollowSpeed <= 0f)
    {
      avatarHand.position = target.position;
      avatarHand.rotation = target.rotation;
      return;
    }

    float factor = 1f - Mathf.Exp(-handFollowSpeed * dt);
    avatarHand.position = Vector3.Lerp(avatarHand.position, target.position, factor);
    avatarHand.rotation = Quaternion.Slerp(avatarHand.rotation, target.rotation, factor);
  }

  private void LateUpdate()
  {
    if (!photonView.IsMine)
      return;

    if (xrHead == null ||
        (xrLeftController == null && xrRightController == null && xrLeftWrist == null && xrRightWrist == null))
    {
      TryBindXrTargets();
    }

    float dt = Mathf.Min(Time.deltaTime, 0.05f);

    if (xrHead != null && avatarHead != null)
    {
      avatarHead.position = xrHead.position;
      avatarHead.rotation = xrHead.rotation;
    }

    UpdateHand(avatarLeftHand, GetActiveTarget(xrLeftController, xrLeftWrist), dt);
    UpdateHand(avatarRightHand, GetActiveTarget(xrRightController, xrRightWrist), dt);
  }
}