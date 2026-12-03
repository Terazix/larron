using UnityEngine;

public interface I_Breakable
{
    // Lorsque l'objet subit un impact, fonction qui active son comportement
    // -Disable Mesh / BoxCollider
    // -instantiate NewObject
    // - Animation + Particule
    void ObjectImpact();

    // Fait apparaitre l'objet dans son état initial a sa position d'origine
    void RespawnObject();

}
