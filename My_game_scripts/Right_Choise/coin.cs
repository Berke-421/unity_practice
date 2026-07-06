using DG.Tweening;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class coin : MonoBehaviour
{
    public Player player;

    public GameObject ParentCoin;

    public bool coinCollected;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Para alındı");
            player.score += 3;
            coinCollected = true;
            ParentCoin.SetActive(false);
        }

    }

    void Start()
    {
        transform.DORotate(new Vector3(0, 360, 0), 3f, RotateMode.FastBeyond360)
         .SetEase(Ease.Linear)
         .SetLoops(-1, LoopType.Restart);

        coinCollected = false;

        player = GameObject.FindAnyObjectByType<Player>();
    }
}
