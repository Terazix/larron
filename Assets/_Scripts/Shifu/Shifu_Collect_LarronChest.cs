using UnityEngine;
using UnityEngine.VFX;

public class Shifu_Collect_LarronChest : MonoBehaviour
{
    Shifu _shifu;
    [SerializeField] VisualEffect visualEffect;

    public void Init(Shifu shifu)
    {
        _shifu = shifu;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out LarronChest larronChest))
        {
            Enum_LarronChest chestIndex = larronChest.GetEnumLarronChest();
            _shifu.UnlockPainting(chestIndex);
            _shifu.LaunchDialogue(chestIndex);
            _shifu.GainSkin(chestIndex);
            larronChest.CollectLarronChest();
            visualEffect.transform.position = other.transform.position;
            visualEffect.Play();
        }
    }
}
