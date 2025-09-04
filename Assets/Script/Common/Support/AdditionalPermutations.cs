using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Support
{
    public class FixedSizeQueue<T> where T : struct
    {
        private Queue<T> queue = new Queue<T>();
        private int capacity;

        public FixedSizeQueue(int maxCapacity)
        {
            capacity = maxCapacity;
        }

        public void Enqueue(T item)
        {
            if (queue.Count >= capacity)
            {
                queue.Dequeue(); // 移除最舊的
            }
            queue.Enqueue(item);
        }

        public T Dequeue() => queue.Dequeue();

        public void Clear()=>queue.Clear();

        public int Count => queue.Count;

        public T[] ToArray() => queue.ToArray();
    }


}//----namespace