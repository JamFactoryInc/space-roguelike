using System;
using System.Runtime.InteropServices;
using System.Threading;
using Godot;

namespace SpaceRoguelike;

public unsafe class SyncedBuffer<T> where T: unmanaged
{
    private static readonly nuint ITEM_SIZE = (nuint) Marshal.SizeOf<T>();
    
    public readonly ReaderWriterLockSlim rwLock = new();
    
    private T* buffer;
    private int capacity = 64;
    private int length = 0;

    public SyncedBuffer()
    {
        buffer = (T*) NativeMemory.Alloc((nuint) this.capacity * ITEM_SIZE);
    }

    // doubles the capacity of the buffer if there's no room for any more elements
    private void ResizeIfFull()
    {
        if (this.length < this.capacity) return;

        this.capacity *= 2;
        
        this.rwLock.EnterWriteLock();
        this.buffer = (T*) NativeMemory.Realloc(this.buffer, (nuint) capacity * ITEM_SIZE);
        this.rwLock.ExitWriteLock();
    }

    public void EnsureCapacity(int elements)
    {
        if (this.capacity > elements) return;

        this.capacity = Mathf.NearestPo2(elements);
        this.buffer = (T*) NativeMemory.Realloc(this.buffer, (nuint) capacity * ITEM_SIZE);
    }
    
    public void SwapRemoveFast(ProjectileIndex projectileIndex)
    {
        this.buffer[projectileIndex.Index] = this.buffer[--this.length];
    }

    public T SwapRemove(ProjectileIndex projectileIndex)
    {
        ref var poppedValueRef = ref this.buffer[projectileIndex.Index];
        var poppedValue = poppedValueRef;
        poppedValueRef = this.buffer[--this.length];
        
        return poppedValue;
    }
    
    public void SetLength(int len)
    {
        this.length = len;
    }

    public void Append(T value)
    {
        this.ResizeIfFull();
        this.buffer[this.length] = value;
        ++this.length;
    }
    
    public ref T this[nuint i] => ref buffer[i];
    public ref T this[ulong i] => ref buffer[i];

    public Span<T> AsSpan => new(this.buffer, this.length);
    
    public nuint Length => (nuint) length;
}