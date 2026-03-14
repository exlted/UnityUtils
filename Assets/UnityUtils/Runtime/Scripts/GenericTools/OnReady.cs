using UnityEngine;
using UnityEngine.Events;

public class OnReady : MonoBehaviour
{
    [SerializeField] private UnityEvent onReady;
    
    private void Start()
    {
        onReady?.Invoke();
    }
}
