
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Godot;

namespace SpaceRoguelike.Tests.TestFramework;

class TestResult
{
    
}

public class TestRunner
{
    public static void Run()
    {
        var testClasses = FindTestClasses();
        
        foreach (var testClass in testClasses)
        {
            ExecuteTestClass(testClass);
        }
    }

    private static void ExecuteTestClass(Type testClass)
    {
        var methods = testClass.GetMethods();

        var testClassCtor = testClass.GetConstructor(BindingFlags.Public | BindingFlags.Instance, []);
        if (testClassCtor == null)
        {
            throw new Exception($"Test class {testClass.Name} must have a default constructor");
        }
        var testClassInstance = testClassCtor.Invoke([]);
                    
        foreach (var method in methods)
        {
            if (method.GetCustomAttribute<Test>() == null) continue;
            if (method.GetParameters().Length != 0) throw new Exception($"Test method {method.Name} must have 0 parameters");

            method.Invoke(testClassInstance, []);
        }
    }

    private static List<Type> FindTestClasses()
    {
        var testClasses = new List<Type>();
        
        var testModule = FindTestModule();
        var types = testModule.GetTypes();
        foreach (var type in types)
        {
            if (type.GetCustomAttribute<TestClass>() != null)
            {
                testClasses.Add(type);
            }
        }

        return testClasses;
    }

    private static Module FindTestModule()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        foreach (var assembly in assemblies)
        {
            foreach (var module in assembly.Modules)
            {
                if (module.ScopeName == "Space Roguelike.dll")
                {
                    return module;
                }
            }
        }

        throw new DllNotFoundException("'Space Roguelike' module not found");
    }
}