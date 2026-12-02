using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PhotonRoomConnector : MonoBehaviourPunCallbacks
{
  [SerializeField] private string roomName = "MazeRoom";
  [SerializeField] private byte maxPlayers = 4;
  [SerializeField] private string avatarPrefabPath = "Network/NetworkAvatarPrefab";
  [SerializeField] private Transform xrOriginTransform;

  private void Start()
  {
    PhotonNetwork.AutomaticallySyncScene = false;

    if (xrOriginTransform == null)
    {
      GameObject xrObj = GameObject.Find("XR Origin (VR)") ?? GameObject.Find("XR Origin");
      if (xrObj != null)
        xrOriginTransform = xrObj.transform;
    }

    Debug.Log("[Photon] Підключення до сервера...");
    PhotonNetwork.ConnectUsingSettings();
  }

  public override void OnConnectedToMaster()
  {
    Debug.Log("[Photon] Підключено до Master Server. Вхід у кімнату...");
    RoomOptions options = new RoomOptions { MaxPlayers = maxPlayers };
    PhotonNetwork.JoinOrCreateRoom(roomName, options, TypedLobby.Default);
  }

  public override void OnJoinedRoom()
  {
    Debug.Log($"[Photon] Успішно в кімнаті '{PhotonNetwork.CurrentRoom.Name}'. Гравців зараз: {PhotonNetwork.CurrentRoom.PlayerCount}");
    SpawnAvatar();
  }

  public override void OnJoinRoomFailed(short returnCode, string message)
  {
    Debug.LogWarning($"[Photon] Помилка входу в кімнату: {message} ({returnCode})");
  }

  private void SpawnAvatar()
  {
    Vector3 spawnPos = Vector3.zero;
    Quaternion spawnRot = Quaternion.identity;

    if (xrOriginTransform != null)
    {
      spawnPos = xrOriginTransform.position;
      spawnRot = xrOriginTransform.rotation;
    }
    else if (Camera.main != null)
    {
      spawnPos = Camera.main.transform.position;
      spawnRot = Camera.main.transform.rotation;
    }

    PhotonNetwork.Instantiate(avatarPrefabPath, spawnPos, spawnRot);
  }
}