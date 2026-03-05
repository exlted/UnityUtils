using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace UnityUtils.Runtime.Scripts.TurnHandler
{
    [Serializable]
    public struct TurnStep
    {
        public UnityEvent trigger;
        public int initialPriority;
        public int requeuePriority;
    }
    
    public class TurnHandler : MonoBehaviour
    {
        private TurnQueue<TurnStep> _turns;
        [SerializeField] private List<TurnStep> turnDefinitions;

        private void Start()
        {
            _turns =  new TurnQueue<TurnStep>();
            
            foreach (var turnDefinition in turnDefinitions)
            {
                _turns.Enqueue(turnDefinition, turnDefinition.initialPriority);
            }
        }
        
        public void EndTurn()
        {
            var turn = _turns.TryDequeue();
            turn.trigger?.Invoke();
            _turns.Enqueue(turn, turn.requeuePriority);
        }

        public void AddTurn(TurnStep turnStep, int priority)
        {
            _turns.Enqueue(turnStep, priority);
        }
    }
}
