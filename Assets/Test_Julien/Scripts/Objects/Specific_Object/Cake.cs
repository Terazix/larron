using UnityEngine;

public class Cake : Object_SpecialEffect
{
    private void Start()
    {
        AllSuccess.Instance?.AddCounter(EnumSuccess.LARRON_PATISSIER);
    }
}
