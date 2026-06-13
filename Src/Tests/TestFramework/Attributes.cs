using System;

namespace SpaceRoguelike.Tests.TestFramework;

[AttributeUsage(AttributeTargets.Class)]
public class TestClass: Attribute
{
    
}


[AttributeUsage(AttributeTargets.Method)]
public class Test: Attribute
{
    
}