using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class WallNote : MonoBehaviourPun
{
  [SerializeField] private NotePopupUI popupUI;
  [SerializeField] private TelemetryAndApi telemetryApi;
  [SerializeField] private string noteTitle = "Записка";
  [TextArea(3, 8)]
  [SerializeField] private string noteBody = "Текст записки...";
  [SerializeField] private Vector3 popupOffset = new Vector3(0f, 0.25f, -0.15f);

  public void OnHoverEntered()
  {
    if (telemetryApi != null)
      telemetryApi.RecordNoteViewed(string.IsNullOrEmpty(noteTitle) ? gameObject.name : noteTitle);

    if (popupUI == null)
      return;

    Vector3 spawnPos = transform.position + transform.TransformDirection(popupOffset);

    if (PhotonNetwork.InRoom && photonView != null)
      photonView.RPC(nameof(RPC_ShowNote), RpcTarget.All, noteTitle, noteBody, spawnPos);
    else
      popupUI.ShowNote(noteTitle, noteBody, spawnPos);
  }

  public void OnHoverExited()
  {
    if (popupUI == null)
      return;

    if (PhotonNetwork.InRoom && photonView != null)
      photonView.RPC(nameof(RPC_HideNote), RpcTarget.All);
    else
      popupUI.HideNote();
  }

  [PunRPC]
  private void RPC_ShowNote(string title, string body, Vector3 worldPosition)
  {
    if (popupUI != null)
      popupUI.ShowNote(title, body, worldPosition);
  }

  [PunRPC]
  private void RPC_HideNote()
  {
    if (popupUI != null)
      popupUI.HideNote();
  }
}