#nullable enable
using System;
using System.Collections.Generic;

namespace UnityUtils.Runtime.Scripts.TurnHandler
{
    public class TurnQueue<TElement>
    {
        private sealed class QueueData : IComparable<QueueData>
        {
            public readonly TElement Element;
            public int Priority;

            public QueueData(TElement element,  int priority)
            {
                Element = element;
                Priority = priority;
            }

            public int CompareTo(QueueData? other)
            {
                if (ReferenceEquals(this, other)) return 0;
                return other is null ? 1 : Priority.CompareTo(other.Priority);
            }
        }
        
        private readonly List<QueueData> _turns = new();

        public void Enqueue(TElement element, int priority)
        {
            var queueData = new QueueData(element, priority);
            
            if (_turns.Count == 0 || _turns[^1].CompareTo(queueData) <= 0)
            {
                _turns.Add(queueData);
                return;
            }
            
            if (_turns[0].CompareTo(queueData) >= 0)
            {
                _turns.Insert(0, queueData);
                return;
            }
            
            var index = _turns.BinarySearch(queueData);
            if (index < 0) index = ~index;
            _turns.Insert(index, queueData);
        }

        public TElement? TryDequeue()
        {
            if (_turns.Count == 0)
            {
                return default;
            }
            
            var  returnValue = _turns[0];
            _turns.RemoveAt(0);

            // This is what makes a TurnQueue different from a PriorityQueue.
            // When a Turn is removed from the front of the queue, it can be immediately re-added without worry, allowing for 
            foreach (var element in _turns)
            {
                element.Priority -= returnValue.Priority;
            }
            
            return returnValue.Element;
        }
    }
}