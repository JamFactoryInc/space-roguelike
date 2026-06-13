using System;
using Godot;

namespace SpaceRoguelike;

public static class Utils
{
    public static float ClampMagnitude(this float value, float magnitude) => Mathf.Clamp(value, -magnitude, +magnitude);
}

public class ArrayStack<T>
{
    public T[] array = new T[32];
    public int length = 0;

    public void Push(T value)
    {
        if (length == array.Length)
        {
            var newArr = new T[array.Length * 2];
            Array.Copy(array, newArr, length);
            array = newArr;
        }

        array[length] = value;
        ++length;
    }

    public void Pop()
    {
        --length;
    }
    
    public void SwapPop(ulong index)
    {
        array[index] = array[--length];
    }

    public ref T Get(nuint index) => ref array[index];
    internal ref T Get(ProjectileIndex index) => ref array[index.Index];


}