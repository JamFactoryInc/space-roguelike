using System;
using System.Collections.Generic;
using System.Threading;
using Godot;

namespace SpaceRoguelike;

public partial class ObjectPool: Node
{
    public static ObjectPool Instance { get; private set; } = null!;
    
    public PackedScene BodyScene { get; private set; } = null!;
    
    public override void _EnterTree()
    {
        Instance = this;
        // Pool<Projectile>.scene = ResourceLoader.Load<PackedScene>("res://projectile.tscn");
    }
    
    public static PoolObject<T> Borrow<T>() where T: Node, IPoolable
    {
        var instance = Pool<T>.availableObjects.Count == 0
            ? Pool<T>.SpawnNewInstance()
            : Pool<T>.availableObjects.Pop();
        return new PoolObject<T>(
            instance
        );
    }

    public class Pool<T> where T : Node, IPoolable
    {
        private const int BUFFER_AMOUNT = 5;
        private const int MAX_INSTANCE_COUNT = 100;
        private static int instanceCount = 0;
        public static Stack<T> availableObjects = new();
        public static HashSet<T> borrowedObjects = new();
        public static PackedScene scene = null!;
        public static T SpawnNewInstance()
        {
            instanceCount++;
            var instance = scene.Instantiate<T>();
            borrowedObjects.Add(instance);
            return instance;
        }

        public static void ReturnInstance(T instance)
        {
            if (instanceCount > MAX_INSTANCE_COUNT && availableObjects.Count > BUFFER_AMOUNT)
            {
                instance.QueueFree();
                return;
            }
            availableObjects.Push(instance);
        }
    }
    
    public class PoolObject<T> where T: Node, IPoolable
    {
        private readonly T instance;
        private bool returned = false;

        public PoolObject(T instance)
        {
            this.instance = instance;
        }
    
        public ref readonly T Borrow() {
            if (returned)
            {
                throw new InvalidOperationException("Cannot borrow a returned object");
            }

            return ref instance;
        }
        
        public void Return()
        {
            this.returned = true;
            Pool<T>.ReturnInstance(this.instance);
        }
    }
}

public interface IPoolable
{
    
}

public interface IPoolable<InitData> : IPoolable
{
    public void Init(InitData data);
}
