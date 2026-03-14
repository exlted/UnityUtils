using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class Awaiter : MonoBehaviour
{
    private float _duration;
    [SerializeField] private UnityEvent callback;
    
    public void StartAwait(float duration)
    {
        _duration = duration;
    }

    // Update is called once per frame
    private void Update()
    {
        if (_duration > 0)
        {
            _duration -= Time.deltaTime;
            if (_duration <= 0)
            {
                callback.Invoke(); 
                _duration = 0;
            }
        }
    }
}
