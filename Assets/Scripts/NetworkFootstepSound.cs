using Photon.Pun;
using UnityEngine;

public class NetworkFootstepSound : MonoBehaviourPun
{
  [SerializeField] private AudioSource footstepAudio;
  [SerializeField] private float stepDistance = 1.2f;
  [SerializeField] private float minStepInterval = 0.25f;
  [SerializeField] private bool randomizePitch = true;
  [SerializeField] private float minPitch = 0.92f;
  [SerializeField] private float maxPitch = 1.08f;

  private Vector3 lastStepPos;
  private float lastStepTime;

  private void Start()
  {
    if (footstepAudio == null)
      footstepAudio = GetComponent<AudioSource>();

    if (footstepAudio != null)
    {
      footstepAudio.playOnAwake = false;
      footstepAudio.loop = false;
    }

    if (photonView.IsMine)
    {
      enabled = false;
      return;
    }

    lastStepPos = transform.position;
    lastStepTime = -minStepInterval;
  }

  private void Update()
  {
    if (photonView.IsMine || footstepAudio == null)
      return;

    float movedDist = Vector3.Distance(transform.position, lastStepPos);
    if (movedDist >= stepDistance && Time.time - lastStepTime >= minStepInterval)
    {
      lastStepPos = transform.position;
      lastStepTime = Time.time;

      if (randomizePitch)
        footstepAudio.pitch = Random.Range(minPitch, maxPitch);

      if (footstepAudio.clip != null)
        footstepAudio.PlayOneShot(footstepAudio.clip);
      else
        footstepAudio.Play();
    }
  }
}