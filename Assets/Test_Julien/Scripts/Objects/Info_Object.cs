using UnityEngine;
using UnityEngine.Splines;

public class Info_Object : MonoBehaviour
{
    [SerializeField] protected string _name;
    [SerializeField] protected MeshFilter _meshFilter;
    [SerializeField] protected MeshRenderer _meshRenderer;

    //Pouvoir stocker la position de l'objet au démarrage du monde
    //Pouvoir récupérer la position de l'objet en tout circonstance
    private Vector3 _objectPosition;
    private Quaternion _objectRotation;

    public bool HaveObj => MeshFilter.mesh.vertexCount > 0;

    public MeshFilter MeshFilter => _meshFilter;
    public MeshRenderer MeshRenderer => _meshRenderer;


    public string GetObjectName()
    {  
        return _name;
    }

    public void SetObjectName(string value)
    {  
        _name = value;
    }

    public Vector3 GetObjectPosition()
    {
        return _objectPosition;
    }

    public void SetObjectPosition(Vector3 newPosition)
    {
        _objectPosition = newPosition;
    }

    public Quaternion GetObjectRotation()
    {
        return _objectRotation;
    }

    public void SetObjectRotation(Quaternion newRotation)
    {
        _objectRotation = newRotation;
    }


    // Fonction au démarrage, initialise les coordonnées dans objectPosition()
    protected virtual void Awake()
    {
        SetObjectPosition(transform.position);
        SetObjectRotation(transform.rotation);
    }

    public void Init(Info_Object obj)
    {
        transform.localScale = obj.transform.localScale;

        _meshFilter.mesh = obj.MeshFilter.mesh;
        _meshRenderer.material = obj.MeshRenderer.material;
        _name = obj.GetObjectName();
    }

    public void Clear()
    {
        _meshFilter = null;
        _meshRenderer = null;
        _name = "";
    }
}
