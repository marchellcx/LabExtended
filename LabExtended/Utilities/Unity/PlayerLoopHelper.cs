using LabExtended.API;
using LabExtended.Attributes;
using LabExtended.Core;
using LabExtended.Extensions;

using Mirror;

using NorthwoodLib.Pools;

using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

using static UnityEngine.LowLevel.PlayerLoopSystem;

namespace LabExtended.Utilities.Unity;

/// <summary>
/// Provides utilities for inspecting and modifying Unity's player loop.
/// </summary>
public static class PlayerLoopHelper
{
    private static Action? mirrorRuntimeInitialize =
        typeof(NetworkLoop).FindMethod(x => x.Name == "RuntimeInitializeOnLoad")
            .CreateDelegate(typeof(Action)) as Action;
    
    /// <summary>
    /// Represents a custom phase before the Unity player loop.
    /// </summary>
    public struct CustomBeforePlayerLoop { }

    /// <summary>
    /// Represents a custom phase that runs after the Unity player loop.
    /// </summary>
    public struct CustomAfterPlayerLoop { }

    /// <summary>
    /// Occurs before each player loop iteration.
    /// </summary>
    public static event Action? BeforeLoop;

    /// <summary>
    /// Occurs after the player loop completes.
    /// </summary>
    public static event Action? AfterLoop;

    /// <summary>
    /// Gets the default Unity player loop system.
    /// </summary>
    public static PlayerLoopSystem DefaultSystem => PlayerLoop.GetDefaultPlayerLoop();

    /// <summary>
    /// Gets or sets the current player loop system.
    /// </summary>
    public static PlayerLoopSystem System
    {
        get => PlayerLoop.GetCurrentPlayerLoop();
        set => PlayerLoop.SetPlayerLoop(value);
    }

    /// <summary>
    /// Restores the player loop to the default system and reinstalls the custom initialization and post-late-update
    /// hooks.
    /// </summary>
    public static void ResetSystem()
    {
        System = DefaultSystem;

        ModifySystem(x =>
        {
            x.InjectBefore<Initialization.ProfilerStartFrame>(InvokeBefore, typeof(CustomBeforePlayerLoop));
            x.InjectAfter<PostLateUpdate.UpdateVideo>(InvokeAfter, typeof(CustomAfterPlayerLoop));

            return x;
        });

        mirrorRuntimeInitialize?.Invoke();
    }

    /// <summary>
    /// Modifies the current Unity PlayerLoop system.
    /// </summary>
    /// <remarks>The current system remains unchanged when modifier returns no value.</remarks>
    /// <param name="modifier">The function that modifies the current PlayerLoop system.</param>
    /// <exception cref="ArgumentNullException">Thrown when modifier is null.</exception>
    public static void ModifySystem(Func<PlayerLoopSystem, PlayerLoopSystem?> modifier)
    {
        if (modifier is null)
            throw new ArgumentNullException(nameof(modifier));

        var system = System;
        var newSystem = modifier(system);

        if (!newSystem.HasValue)
            return;

        System = newSystem.Value;
    }

    /// <summary>
    /// Inserts an update function before a specified system type in the target player loop system.
    /// </summary>
    /// <typeparam name="TSystem">The type of the player loop system to update.</typeparam>
    /// <param name="system">The player loop system to modify.</param>
    /// <param name="method">The update function to insert.</param>
    /// <param name="systemType">The system type before which to insert the update function.</param>
    /// <returns><see langword="true"/> if the update function was inserted; otherwise, <see langword="false"/>.</returns>
    public static bool InjectBefore<TSystem>(this PlayerLoopSystem system, UpdateFunction method, Type systemType)
        => InjectBefore(system, method, typeof(TSystem), systemType);

    /// <summary>
    /// Inserts an update function before the specified player loop system.
    /// </summary>
    /// <typeparam name="TCustom">The custom player loop system type to insert.</typeparam>
    /// <typeparam name="TSystem">The player loop system type before which the update function is inserted.</typeparam>
    /// <param name="system">The player loop system.</param>
    /// <param name="method">The update function to insert.</param>
    /// <returns><see langword="true"/> if the update function was inserted successfully; otherwise, <see langword="false"/>.</returns>
    public static bool InjectBefore<TCustom, TSystem>(this PlayerLoopSystem system, UpdateFunction method)
        => InjectBefore<TSystem>(system, method, typeof(TCustom));

    /// <summary>
    /// Injects a system update method immediately after the specified target system.
    /// </summary>
    /// <typeparam name="TSystem">The system type used to determine the injection position.</typeparam>
    /// <param name="system">The player loop system to modify.</param>
    /// <param name="method">The update function to inject.</param>
    /// <param name="systemType">The type whose update interval contains the target system.</param>
    /// <returns><see langword="true"/> if the method was injected successfully; otherwise, <see langword="false"/>.</returns>
    public static bool InjectAfter<TSystem>(this PlayerLoopSystem system, UpdateFunction method, Type systemType)
        => InjectAfter(system, method, typeof(TSystem), systemType);

    /// <summary>
    /// Inserts an update function after the specified custom system in the target system loop.
    /// </summary>
    /// <typeparam name="TCustom">The custom system type whose position defines the insertion point.</typeparam>
    /// <typeparam name="TSystem">The target system loop type.</typeparam>
    /// <param name="system">The player loop system to modify.</param>
    /// <param name="method">The update function to insert.</param>
    /// <returns><see langword="true"/> when the update function is inserted; otherwise, <see langword="false"/>.</returns>
    public static bool InjectAfter<TCustom, TSystem>(this PlayerLoopSystem system, UpdateFunction method)
        => InjectAfter<TSystem>(system, method, typeof(TCustom));

    /// <summary>
    /// Gets the parent player loop system matching the specified type.
    /// </summary>
    /// <typeparam name="T">The type used to identify the parent player loop system.</typeparam>
    /// <param name="system">The player loop system whose parent to retrieve.</param>
    /// <returns>A reference to the matching parent player loop system.</returns>
    public static ref PlayerLoopSystem GetParentSystem<T>(this PlayerLoopSystem system)
        => ref GetParentSystem(system, typeof(T));

    /// <summary>
    /// Gets a reference to the player loop system associated with the specified type.
    /// </summary>
    /// <typeparam name="T">The type associated with the player loop system.</typeparam>
    /// <param name="system">The player loop system containing the system to retrieve.</param>
    /// <returns>A reference to the matching player loop system.</returns>
    public static ref PlayerLoopSystem GetSystem<T>(this PlayerLoopSystem system)
        => ref GetSystem(system, typeof(T));

    /// <summary>
    /// Gets the parent type corresponding to the specified type in the player loop system.
    /// </summary>
    /// <typeparam name="T">The type used to locate the parent type.</typeparam>
    /// <param name="system">The player loop system to search.</param>
    /// <returns>The parent type corresponding to <typeparamref name="T" />, or <see langword="null" /> if it cannot be found.</returns>
    public static Type GetParentType<T>(this PlayerLoopSystem system)
        => GetParentType(system, typeof(T));

    /// <summary>
    /// Returns the direct parent type of the specified subsystem type in a player loop hierarchy.
    /// </summary>
    /// <param name="system">The root player loop system to search.</param>
    /// <param name="type">The subsystem type whose direct parent type is returned.</param>
    /// <returns>The direct parent type if found; otherwise, <see langword="null" />.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="type" /> is <see langword="null" />.</exception>
    public static Type? GetParentType(this PlayerLoopSystem system, Type type)
    {
        if (type is null)
            throw new ArgumentNullException(nameof(type));

        var systems = new Stack<PlayerLoopSystem>();

        systems.Push(system);

        while (systems.Count > 0) 
        {
            var parent = systems.Pop();

            if (parent.subSystemList != null)
            {
                for (int i = 0; i < parent.subSystemList.Length; i++)
                {
                    var subSystem = parent.subSystemList[i];

                    if (subSystem.type != null && subSystem.type == type)
                        return parent.type;

                    systems.Push(subSystem);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the parent system of the specified type in a player loop.
    /// </summary>
    /// <param name="system">The player loop system.</param>
    /// <param name="type">The type of the parent player loop system.</param>
    /// <returns>A reference to the parent player loop system.</returns>
    /// <exception cref="Exception">The parent system of the specified type does not exist.</exception>
    public static ref PlayerLoopSystem GetParentSystem(this PlayerLoopSystem system, Type type)
    {
        var parentType = GetParentType(system, type);

        if (parentType != null)
            return ref GetSystem(system, parentType);

        throw new Exception($"Player loop parent type {type.FullName} doesn't exist");
    }

    /// <summary>
    /// Finds a player loop system with the specified type.
    /// </summary>
    /// <param name="system">The root player loop system to search.</param>
    /// <param name="type">The type of the player loop system to find.</param>
    /// <returns>A reference to the matching player loop system.</returns>
    /// <exception cref="Exception">No player loop system with the specified type exists.</exception>
    public static ref PlayerLoopSystem GetSystem(this PlayerLoopSystem system, Type type)
    {
        var length = system.subSystemList.Length;

        for (int i = 0; i < length; i++)
        {
            ref var subSystemA = ref system.subSystemList[i];

            if (subSystemA.type == type)
                return ref subSystemA;

            var lengthA = subSystemA.subSystemList?.Length;

            for (int a = 0; a < lengthA; a++)
            {
                ref var subSystemB = ref subSystemA.subSystemList[a];

                if (subSystemB.type == type)
                    return ref subSystemB;

                var lengthB = subSystemB.subSystemList?.Length;

                for (int b = 0; b < lengthB; b++)
                {
                    ref var subSystemC = ref subSystemB.subSystemList[b];

                    if (subSystemC.type == type)
                        return ref subSystemC;

                    var lengthC = subSystemC.subSystemList?.Length;

                    for (int c = 0; c < lengthC; c++)
                    {
                        ref var subSystemD = ref subSystemC.subSystemList[c];

                        if (subSystemD.type == type)
                            return ref subSystemD;
                    }
                }
            }
        }

        throw new Exception($"Player loop system type {type} doesn't exist");
    }

    /// <summary>
    /// Inserts an update delegate after the specified target subsystem in the Unity player loop.
    /// </summary>
    /// <param name="system">The player loop system to modify.</param>
    /// <param name="method">The update delegate to insert.</param>
    /// <param name="targetType">The type of the subsystem after which to insert the update delegate.</param>
    /// <param name="systemType">The type to assign to the inserted subsystem.</param>
    /// <returns><see langword="true"/> if the subsystem was inserted; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="method"/>, <paramref name="targetType"/>, or <paramref name="systemType"/> is <see
    /// langword="null"/>.</exception>
    public static bool InjectAfter(this PlayerLoopSystem system, UpdateFunction method, Type targetType, Type systemType)
    {
        if (method is null)
            throw new ArgumentNullException(nameof(method));

        if (systemType is null)
            throw new ArgumentNullException(nameof(systemType));

        if (targetType is null)
            throw new ArgumentNullException(nameof(targetType));

        ref var parentSystem = ref GetParentSystem(system, targetType);

        for (int i = 0; i < parentSystem.subSystemList.Length; i++)
        {
            ref var subSystem = ref parentSystem.subSystemList[i];

            if (subSystem.type == systemType)
                return false;
        }

        for (int i = 0; i < parentSystem.subSystemList.Length; i++)
        {
            ref var subSystem = ref parentSystem.subSystemList[i];

            if (subSystem.type == targetType)
            {
                var customSystem = new PlayerLoopSystem();

                customSystem.type = systemType;
                customSystem.updateDelegate = method;

                var subSystemList = ListPool<PlayerLoopSystem>.Shared.Rent(parentSystem.subSystemList);

                subSystemList.Insert(i, customSystem);

                parentSystem.subSystemList = ListPool<PlayerLoopSystem>.Shared.ToArrayReturn(subSystemList);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Inserts a custom player loop system immediately before the specified target system.
    /// </summary>
    /// <param name="system">The root or parent player loop system.</param>
    /// <param name="method">The update function for the custom player loop system.</param>
    /// <param name="targetType">The type of the player loop system before which the custom system is inserted.</param>
    /// <param name="systemType">The type of the custom player loop system.</param>
    /// <returns><see langword="true"/> when the custom system is inserted; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="method"/>, <paramref name="systemType"/>, or <paramref name="targetType"/> is <see
    /// langword="null"/>.</exception>
    public static bool InjectBefore(this PlayerLoopSystem system, UpdateFunction method, Type targetType, Type systemType)
    {
        if (method is null)
            throw new ArgumentNullException(nameof(method));

        if (systemType is null)
            throw new ArgumentNullException(nameof(systemType));

        if (targetType is null)
            throw new ArgumentNullException(nameof(targetType));

        ref var parentSystem = ref GetParentSystem(system, targetType);

        for (int i = 0; i < parentSystem.subSystemList.Length; i++)
        {
            ref var subSystem = ref parentSystem.subSystemList[i];

            if (subSystem.type == systemType)
                return false;
        }

        for (int i = -1; i < parentSystem.subSystemList.Length; i++)
        {
            if ((i + 1) < parentSystem.subSystemList.Length)
            {
                ref var subSystem = ref parentSystem.subSystemList[i + 1];

                if (subSystem.type == targetType)
                {
                    var customSystem = new PlayerLoopSystem();

                    customSystem.type = systemType;
                    customSystem.updateDelegate = method;

                    var subSystemList = ListPool<PlayerLoopSystem>.Shared.Rent(parentSystem.subSystemList);

                    subSystemList.Insert(i < 0 ? 0 : i, customSystem);

                    parentSystem.subSystemList = ListPool<PlayerLoopSystem>.Shared.ToArrayReturn(subSystemList);
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Removes the first subsystem of the specified type from a player loop system.
    /// </summary>
    /// <param name="system">The player loop system to modify.</param>
    /// <param name="targetType">The type of the subsystem to remove.</param>
    /// <returns><see langword="true"/> if a matching subsystem was removed; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="targetType"/> is <see langword="null"/>.</exception>
    public static bool RemoveSystem(this PlayerLoopSystem system, Type targetType)
    {
        if (targetType is null)
            throw new ArgumentNullException(nameof(targetType));

        ref var parentSystem = ref GetParentSystem(system, targetType);

        var copy = ListPool<PlayerLoopSystem>.Shared.Rent(parentSystem.subSystemList);

        for (int i = 0; i < parentSystem.subSystemList.Length; i++)
        {
            ref var subSystem = ref parentSystem.subSystemList[i];

            if (subSystem.type == targetType)
            {
                copy.RemoveAt(i);

                parentSystem.subSystemList = ListPool<PlayerLoopSystem>.Shared.ToArrayReturn(copy);
                return true;
            }
        }

        ListPool<PlayerLoopSystem>.Shared.Return(copy);
        return false;
    }

    /// <summary>
    /// Removes sub-system entries from the player loop that match a specified predicate.
    /// </summary>
    /// <param name="system">The player loop system whose sub-systems are evaluated.</param>
    /// <param name="predicate">The predicate used to identify sub-system entries for removal.</param>
    public static void RemoveSystems(this PlayerLoopSystem system, Predicate<PlayerLoopSystem> predicate)
    {
        var removeList = ListPool<Type>.Shared.Rent();

        for (int i = 0; i < system.subSystemList.Length; i++)
        {
            if (system.subSystemList[i].subSystemList is null || system.subSystemList[i].type is null)
                continue;

            for (int y = 0; y < system.subSystemList[i].subSystemList.Length; y++)
            {
                var sub = system.subSystemList[i].subSystemList[y];

                if (sub.type is null)
                    continue;

                if (!predicate(sub))
                    continue;

                removeList.Add(sub.type);
            }

            if (removeList.Count > 0)
            {
                var copyList = ListPool<PlayerLoopSystem>.Shared.Rent(system.subSystemList[i].subSystemList);

                ref var copyRef = ref system.subSystemList[i];

                copyList.RemoveAll(p => p.type != null && removeList.Contains(p.type));
                copyRef.subSystemList = ListPool<PlayerLoopSystem>.Shared.ToArrayReturn(copyList);
            }
        }

        ListPool<Type>.Shared.Return(removeList);
    }

    /// <summary>
    /// Gets the fully qualified names of player loop systems.
    /// </summary>
    /// <param name="system">The root player loop system.</param>
    /// <returns>A list of fully qualified names for the player loop systems found while the server is running.</returns>
    public static List<string> GetLoopNames(this PlayerLoopSystem system)
    {
        var loops = new List<string>();

        if (system.subSystemList != null)
        {
            var list = new Stack<PlayerLoopSystem>();

            list.Push(system);

            while (list.Count > 0 && ExServer.IsRunning)
            {
                var sys = list.Pop();

                if (sys.type != null)
                {
                    loops.Add(sys.type.FullName);
                }

                if (sys.subSystemList != null)
                {
                    for (int i = 0; i < sys.subSystemList.Length; i++)
                    {
                        list.Push(sys.subSystemList[i]);
                    }
                }
            }
        }

        return loops;
    }

    /// <summary>
    /// Gets the fully qualified names of the typed systems in a player loop hierarchy.
    /// </summary>
    /// <remarks>Traversal stops when the server is no longer running.</remarks>
    /// <param name="system">The player loop system to traverse.</param>
    /// <param name="indent">The indentation appended at each hierarchy depth.</param>
    /// <returns>A newline-separated list of typed player loop system names.</returns>
    public static string GetPlayerLoopNames(this PlayerLoopSystem system, string indent = "    ")
    {
        var builder = StringBuilderPool.Shared.Rent();

        if (system.subSystemList != null)
        {
            var list = new Stack<Tuple<int, PlayerLoopSystem>>();

            list.Push(new Tuple<int, PlayerLoopSystem>(0, system));

            while (list.Count > 0 && ExServer.IsRunning)
            {
                var tuple = list.Pop();
                var depth = tuple.Item1;

                if (tuple.Item2.type != null)
                {
                    for (int i = 0; i < depth; i++)
                        builder.Append(indent);

                    builder.Append(tuple.Item2.type.FullName);
                    builder.AppendLine();
                }
                else
                {
                    depth--;
                }

                if (tuple.Item2.subSystemList != null)
                {
                    for (int i = 0; i < tuple.Item2.subSystemList.Length; i++)
                    {
                        list.Push(new Tuple<int, PlayerLoopSystem>(depth + 1, tuple.Item2.subSystemList[i]));
                    }
                }
            }
        }

        return StringBuilderPool.Shared.ToStringReturn(builder);
    }

    private static void InvokeAfter()
        => AfterLoop?.InvokeSafe();

    private static void InvokeBefore()
        => BeforeLoop?.InvokeSafe();

    internal static void Internal_InitFirst()
    {
        ModifySystem(x =>
        {
            x.InjectBefore<Initialization.ProfilerStartFrame>(InvokeBefore, typeof(CustomBeforePlayerLoop));
            x.InjectAfter<PostLateUpdate.UpdateVideo>(InvokeAfter, typeof(CustomAfterPlayerLoop));

            return x;
        });
    }

    internal static void Internal_InitLast()
    {
        ModifySystem(x =>
        {
            var config = ApiLoader.ApiConfig.LoopSection;

            if (config.ModifyLoops)
            {
                var count = 0;

                x.RemoveSystems(s =>
                {
                    if (config.RemovedLoops.Contains(s.type.FullName) || config.RemovedLoops.Contains(s.type.Name))
                    {
                        count++;
                        return true;
                    }

                    return false;
                });
            }

            var allLoops = x.GetLoopNames();

            if (config.AllLoops.Count != allLoops.Count || !config.AllLoops.SequenceEqual(allLoops))
            {
                config.AllLoops = allLoops;

                ApiLoader.SaveConfig();
            }
            
            return x;
        });
    }
}