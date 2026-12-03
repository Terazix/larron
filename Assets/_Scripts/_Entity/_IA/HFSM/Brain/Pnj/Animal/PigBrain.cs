using UnityEngine;

public class PigBrain : AnimalBrain
{
    [Header("Shit")]
    [SerializeField] private AnimatorControler _pigAnimator;
    [SerializeField] private GameObject _shitPrefab;
    [SerializeField, Range(0f, 1f)] private float _spawnShit;
    [SerializeField, Range(0, 10)] private int _maxShit;
    public bool PigCanShit => _maxShit > 0;

    protected override void Awake()
    {
        BaseAwake();

        AddMode<Pig_Wok>();

        ChangeMode(typeof(Pig_Wok));

        _fieldAreaMask = Agent.areaMask;
        //Agent.areaMask += 1; // Add walkable
    }

    public void SpawShit() // call in anim pig joint
    {
        if (Random.Range(0f, 1f) < _spawnShit) return;

        Instantiate(_shitPrefab, transform.position, Quaternion.identity);

        _maxShit--;
    }

    public void ActivePigAnimator()
    {
        AnimatorControler.Animator.enabled = false;
        _pigAnimator.Animator.enabled = true;

        _pigAnimator.ActiveParameters("Shit");
    }

    public void ActiveAnimator()
    {
        AnimatorControler.Animator.enabled = true;
        _pigAnimator.Animator.enabled = false;

        AnimatorControler.ActiveParameters("IsWalking", false);
    }
}
