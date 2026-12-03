using System.Collections.Generic;
using UnityEngine;

public class FusionRecipeDatabase : MonoBehaviour
{
    [SerializeField] private List<FusionRecipe> _recipes = new List<FusionRecipe>();

    public bool TryGetRecipe(FusionIdentity firstIdentity, FusionIdentity secondIdentity, out FusionRecipe recipeFound)
    {
        foreach (FusionRecipe recipe in _recipes)
        {
            if (recipe != null && recipe.Matches(firstIdentity, secondIdentity))
            {
                recipeFound = recipe;
                return true;
            }
        }

        recipeFound = null;
        return false;
    }
}