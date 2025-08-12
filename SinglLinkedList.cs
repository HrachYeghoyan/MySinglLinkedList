using System.Collections.Generic;
using System.Collections;
using Microsoft.VisualBasic;

namespace Collections;

public class SinglLinkedList<T> : IEnumerable<T> where T : IComparable<T>
{
    internal ListNode<T>? _head;// referans to fist Node in SLL
    private long _count;// Nodes count

    public ListNode<T>? Head => _head;// readonly property
    public long Count => _count;// readonly property

    public SinglLinkedList()// constructor creating empty SLL
    {
        _head = null;// because SLL is empty;
        _count = 0; //becuse have not a nodes yet;
    }
    public void AddFirst(T val)// add new element in first SLL
    {
        _head = new ListNode<T>(val, _head);// creating new node hade referans now looking in this node and new node next will be see in that node how look head before adding new node 
        _count++;// count adding one node 
    }
    public void AddLast(T val)// Adding new element in the end of SLL
    {
        ListNode<T> newlistnode = new ListNode<T>(val);
        if (_head == null)// if SLL is empty head will be looking this new node
        {
            _head = newlistnode;
        }
        else// if SLL is not empty we are finding last node and this last node next will be looking my new node and new node next by difolt looking null because nodes constructor creating new node this way
        {
            ListNode<T> curent = _head;
            while (curent.Next != null)
            {
                curent = curent.Next;
            }
            curent.Next = newlistnode;
        }
        _count++;// adding count one more node 
    }
    public bool RemoveFirst()// remove first elemant in SLL 
    {
        if (_head == null) return false;// if SLL is empty can not remove element becasuse return false
        _head = _head.Next;// else hade will be looking to next onde and first is removoing
        _count--;
        return true;
    }
    public ListNode<T>? Finde(T val)// searching to given values node
    {
        ListNode<T>? curent = _head;
        while (curent != null)
        {
            if (EqualityComparer<T>.Default.Equals(curent.Value, val)) return curent;// looking if the given value equal the curent node valuue return this node
            curent = curent.Next;

        }
        return null;// if not finde that node return null
    }
    public void Clear()// cleaning all SLL
    {
        _head = null;
        _count = 0;
    }

    public ListNode<T>? GetMideElement(ListNode<T>? head)// findeing in a midel node in SLL
    {
        if (head == null) return null; // if SLL is empty have not mid element
        ListNode<T>? fast = head;
        ListNode<T>? slow = head;
        ListNode<T>? prev = null;
        while (fast != null && fast.Next != null)
        {
            prev = slow;
            slow = slow!.Next;
            fast = fast.Next.Next;
        }
        return (fast == null) ? prev : slow;
    }
    public bool GetCycal()// chacking  if have cycal in SLL or not 
    {
        ListNode<T>? fast = _head;
        ListNode<T>? slow = _head;
        while (fast != null && fast.Next != null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;
            if (slow == fast) return true;
        }
        return false;
    }
    public void Revers()
    {
        ListNode<T>? curent = _head;
        ListNode<T>? prev = null;
        ListNode<T>? next = null;
        while (curent != null)
        {
            next = curent.Next;
            curent.Next = prev;
            prev = curent;
            curent = next;
        }
        _head = prev;
    }
    public void MergeSort()
    {
        _head = MergeSort(_head);
    }
    private ListNode<T>? MergeSort(ListNode<T>? head)//
    {
        if (head == null || head.Next == null) return head;
        var midel = GetMideElement(head);
        var next = midel?.Next;
        if (midel != null)
            midel.Next = null;

        var left = MergeSort(head);
        var right = MergeSort(next);

        return Merge(left, right);
    }
    private ListNode<T>? Merge(ListNode<T>? list1, ListNode<T>? list2)//This methode Merged given tow Sorted SLL
    {
        if (list1 == null) return list2;// checking if list1 is empty returning list2
        if (list2 == null) return list1;// same for list2
        ListNode<T> dummy = new ListNode<T>(default!);//creating new node for returning new merged list
        ListNode<T>? curent = dummy;
        while (list1 != null && list2 != null)
        {
            if (Comparer<T>.Default.Compare(list1.Value, list2.Value) <= 0)// checking valuse in list and creatig new list
            {
                dummy.Next = list1;
                list1 = list1.Next;
            }
            else
            {
                dummy.Next = list2;
                list2 = list2.Next;
            }
            curent = curent!.Next;
        }
        if (list1 == null)// checking if list1 already finish dummy looking to list2 nodes
        {
            dummy.Next = list2;
        }
        if (list2 == null)// same for list2
        {
            dummy.Next = list1;
        }
        return dummy.Next;

    }

    public IEnumerator<T> GetEnumerator()
    {
        ListNode<T>? curent = _head;
        while (curent != null)
        {
            yield return curent.Value;
            curent = curent.Next;
        }
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }


}