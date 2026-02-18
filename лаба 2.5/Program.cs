using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба_2._5
{
    internal class Program
    {
        public class MyStack<T> where T : IComparable<T>
        {
            
            public class Node
            {
                public T Data { get; set; }
                public Node Next { get; set; }

                public Node(T data)
                {
                    Data = data;
                    Next = null;
                }
            }

            
            private Node top;
            private int count;

            
            public int Count => count;
            public bool IsEmpty => top == null;

            
            public MyStack()
            {
                top = null;
                count = 0;
            }

         
            public void Push(T data)
            {
                Node newNode = new Node(data);
                newNode.Next = top;
                top = newNode;
                count++;
            }

            public T Peek()
            {
                if (IsEmpty)
                    throw new InvalidOperationException("Стек пуст");
                return top.Data;
            }

            
            public T Pop()
            {
                if (IsEmpty)
                    throw new InvalidOperationException("Стек пуст");

                T data = top.Data;
                top = top.Next;
                count--;
                return data;
            }

            

            public Node FindNode(T data)
            {
                Node current = top;
                while (current != null)
                {
                    if (current.Data.CompareTo(data) == 0)
                        return current;
                    current = current.Next;
                }
                return null;
            }

           
            public bool UpdateNode(T oldData, T newData)
            {
                Node node = FindNode(oldData);
                if (node != null)
                {
                    node.Data = newData;
                    return true;
                }
                return false;
            }

           
            public Node FindMaxNode()
            {
                if (IsEmpty) return null;

                Node maxNode = top;
                Node current = top.Next;

                while (current != null)
                {
                    if (current.Data.CompareTo(maxNode.Data) > 0)
                        maxNode = current;
                    current = current.Next;
                }
                return maxNode;
            }

           
            public Node FindMinNode()
            {
                if (IsEmpty) return null;

                Node minNode = top;
                Node current = top.Next;

                while (current != null)
                {
                    if (current.Data.CompareTo(minNode.Data) < 0)
                        minNode = current;
                    current = current.Next;

                }
                return minNode;
            }

            public Node GetNextNode(Node node)
            {
                if (node == null) return null;
                return node.Next;
            }

            
            public T GetNextValue(Node node)
            {
                if (node == null || node.Next == null)
                    throw new InvalidOperationException("Нет следующего элемента");
                return node.Next.Data;
            }

           
            public void Clear()
            {
                top = null;
                count = 0;
            }

          
            public bool Contains(T data)
            {
                return FindNode(data) != null;
            }

            
            public T[] ToArray()
            {
                T[] array = new T[count];
                Node current = top;
                int index = 0;

                while (current != null)
                {
                    array[index++] = current.Data;
                    current = current.Next;
                }

                
                Array.Reverse(array); 
                return array;
            }
        }
    
        static void Main(string[] args)
        {

            var stack = new MyStack<int>();

            
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            
            var node20 = stack.FindNode(20);
            Console.WriteLine($"Найден узел: {node20?.Data}");

            stack.UpdateNode(20, 25);

           
            var maxNode = stack.FindMaxNode();
            var minNode = stack.FindMinNode();
            Console.WriteLine($"Max: {maxNode?.Data}, Min: {minNode?.Data}");

            
            if (node20 != null)
            {
                var nextNode = stack.GetNextNode(node20);
                var nextValue = stack.GetNextValue(node20);
                Console.WriteLine($"Следующий: {nextValue}");
            }

           
            int popped = stack.Pop();
            Console.WriteLine($"Извлечено: {popped}");
        }
    }

    
}
