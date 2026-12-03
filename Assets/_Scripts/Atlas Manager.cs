using UnityEngine;
using UnityEngine.U2D;

public class AtlasManager : MonoBehaviour
{
    [SerializeField] SpriteAtlas atlas;

    public Sprite GetSprite(string name)
    {
        Sprite sprite = atlas.GetSprite(name);

        if (sprite == null)
        {
            Debug.LogWarning("Sprite is null");
            return null;
        }

        if (atlas.CanBindTo(sprite))
            return sprite;

        return null;
    }

}
