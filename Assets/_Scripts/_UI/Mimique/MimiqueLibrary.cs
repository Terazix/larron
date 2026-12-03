using UnityEngine;

[CreateAssetMenu(fileName = "MimiqueLibrary", menuName = "Larron/Mimique/Mimique Library")]
public class MimiqueLibrary : ScriptableObject
{
    [SerializeField] private MimiqueData[] _mimiques;

    public MimiqueData Get(MimiqueType type)
    {
        if (_mimiques == null)
            return null;

        for (int i = 0; i < _mimiques.Length; i++)
        {
            if (_mimiques[i] != null && _mimiques[i].Type == type)
                return _mimiques[i];
        }

        return null;
    }
}
