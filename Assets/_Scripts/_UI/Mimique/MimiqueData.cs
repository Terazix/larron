using UnityEngine;

[CreateAssetMenu(fileName = "MimiqueData", menuName = "Larron/Mimique/Mimique Data")]
public class MimiqueData : ScriptableObject
{
    [SerializeField] private MimiqueType _type;

    [Header("Frames")]
    [SerializeField] private Sprite[] _frames;

    [Header("Playback")]
    [SerializeField] private float _frameRate = 12f;

    [SerializeField] private float _duration = 2f;

    [SerializeField] private bool _loop = true;

    public MimiqueType Type => _type;
    public Sprite[] Frames => _frames;
    public float FrameRate => _frameRate;
    public float Duration => _duration;
    public bool Loop => _loop;
}
