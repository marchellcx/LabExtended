using DisplayKit.Elements;

using LabExtended.Core;
using LabExtended.Events;
using LabExtended.Extensions;

using MEC;

using NorthwoodLib.Pools;

using UnityEngine;

namespace LabExtended.API.DisplayKit;

/// <summary>
/// Represents a display canvas that is automatically hidden or destroyed after a specified duration.
/// </summary>
public class TimedCanvas
{
    /// <summary>
    /// Gets the collection of active timed canvases.
    /// </summary>
    public static readonly List<TimedCanvas> Instances = new();

    internal bool destroyed;
    
    /// <summary>
    /// Gets or sets the remaining time.
    /// </summary>
    public float Remaining;

    /// <summary>
    /// Gets or sets a value indicating whether the canvas is global.
    /// </summary>
    public bool Global;
    
    /// <summary>
    /// Gets or sets a value indicating whether the object should be destroyed.
    /// </summary>
    public bool Destroy;

    /// <summary>
    /// Gets or sets the action invoked every frame to update the timed canvas.
    /// </summary>
    public Action<TimedCanvas>? Update;
    
    /// <summary>
    /// Gets or sets the display canvas.
    /// </summary>
    public DisplayCanvas Canvas;

    /// <summary>
    /// Gets or sets the players displayed by the canvas.
    /// </summary>
    public List<ExPlayer> Players = ListPool<ExPlayer>.Shared.Rent();
    
    /// <summary>
    /// Schedules a canvas to hide after the specified duration.
    /// </summary>
    /// <param name="canvas">The canvas to hide.</param>
    /// <param name="time">The delay, in seconds, before hiding the canvas.</param>
    /// <param name="hideGlobally">Whether to hide the canvas globally.</param>
    /// <param name="destroyCanvas">Whether to destroy the canvas after hiding it.</param>
    /// <param name="updateCanvas">A callback invoked while the timed canvas is active.</param>
    /// <returns>The timed canvas associated with the specified canvas.</returns>
    /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when time is less than or equal to zero.</exception>
    public static TimedCanvas HideAfter(DisplayCanvas canvas, float time, bool hideGlobally, bool destroyCanvas, Action<TimedCanvas>? updateCanvas = null)
    {
        if (canvas == null)
            throw new ArgumentNullException(nameof(canvas));
        
        if (time <= 0f)
            throw new ArgumentOutOfRangeException(nameof(time));

        var timed = Instances.Find(x => x?.Canvas != null && x.Canvas == canvas);

        if (timed != null)
        {
            timed.Remaining = time;
            timed.Global = hideGlobally;
            timed.Destroy = destroyCanvas;
            timed.Update ??= updateCanvas;

            return timed;
        }

        timed = new();
        
        timed.Canvas = canvas;
        timed.Remaining = time;
        timed.Global = hideGlobally;
        timed.Destroy = destroyCanvas;
        timed.Update = updateCanvas;
        
        Instances.Add(timed);
        return timed;
    }

    private static IEnumerator<float> CanvasUpdate()
    {
        while (true)
        {
            try
            {
                var anyHidden = false;

                for (var x = 0; x < Instances.Count; x++)
                {
                    var instance = Instances[x];

                    if (instance?.Canvas == null)
                    {
                        anyHidden = true;
                        continue;
                    }

                    instance.Remaining -= Time.deltaTime;
                    instance.Update?.InvokeSafe(instance);

                    if (instance.Remaining > 0f)
                        continue;

                    instance.destroyed = true;

                    anyHidden = true;

                    if (instance.Destroy)
                    {
                        instance.Canvas.Destroy();
                        continue;
                    }

                    if (instance.Global)
                    {
                        instance.Canvas.Hide();
                    }
                    else
                    {
                        instance.Players.ForEach(p =>
                        {
                            if (p?.ReferenceHub != null)
                            {
                                instance.Canvas.Hide(p?.ReferenceHub);
                            }
                        });
                    }
                }

                if (anyHidden)
                {
                    Instances.RemoveAll(c =>
                    {
                        if (c?.Canvas == null || c.destroyed)
                        {
                            if (c != null)
                                ListPool<ExPlayer>.Shared.Return(c.Players);
                            
                            return true;
                        }

                        return false;
                    });
                }
            }
            catch (Exception ex)
            {
                ApiLog.Error("TimedCanvas", $"Failed to update timed canvases:\n{ex}");
            }

            yield return Timing.WaitForOneFrame;
        }
    }

    private static void OnRestarting()
    {
        Instances.Clear();
    }

    internal static void Initialize()
    {
        ExRoundEvents.Restarting += OnRestarting;

        Timing.RunCoroutine(CanvasUpdate());
    }
}