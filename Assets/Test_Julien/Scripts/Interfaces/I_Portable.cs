using UnityEngine;

public interface I_Portable
{
    // L'objet vient d'être rammassé
    // Fonction qui active desactive des états ( enleve la physique, déclenche animation, etc)
    void ObjectPickUp();

    // L'objet vient d'être posé
    // Fonction qui active desactive des états ( remet la physique, déclenche animation, etc)
    void ObjectDrop();

    //L'objet vient d'être lancé
    // Fonction qui active desactive des états ( remet la physique après un delai, déclenche animation, trainée, etc)
    void ObjectShoot();


    //Effect complémentaire si Spin avec l'objet quand il est portée
    void SpinEffect();
}
