using System.Collections;
using UnityEngine;

public sealed class SimpleCharacter : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private int _waveLoopDelay = 3;

    [SerializeField]
    private int _waveInitialDelay = 1;

    private Coroutine _waveCoroutine;

    private void OnEnable()
    {
        _waveCoroutine = StartCoroutine(WaveCoroutine());
    }

    private void OnDisable()
    {
        StopCoroutine(_waveCoroutine);
    }
    
    private IEnumerator WaveCoroutine()
    {
        yield return new WaitForSeconds(_waveInitialDelay);

        while(true)
        {
            _animator.SetTrigger("Wave");

             yield return new WaitForSeconds(_waveLoopDelay);
        }
    }
}
