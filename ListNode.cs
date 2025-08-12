using System.Collections.Generic;

namespace Collections;

public class ListNode<T> where T : IComparable<T>// this is a one Node in SLL
{
    public T? Value { get; set; } // Node value data 
    public ListNode<T>? Next { get; set; }// referans to next Node if it last node next is null

    public ListNode(T val, ListNode<T>? next = null)
    {
        Value = val;
        Next = next;
    }
}