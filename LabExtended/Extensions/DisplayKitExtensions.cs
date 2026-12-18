using DisplayKit.Enums;
using DisplayKit.Elements;
using DisplayKit.Interfaces;

using LabExtended.API.DisplayKit;

using UnityEngine;
using UnityEngine.UIElements;

namespace LabExtended.Extensions;

/// <summary>
/// Provides extension methods for display canvas operations.
/// </summary>
public static class DisplayKitExtensions
{
    /// <summary>
    /// Schedules the canvas to hide after a specified delay.
    /// </summary>
    /// <param name="canvas">The canvas to hide.</param>
    /// <param name="time">The delay, in seconds, before hiding the canvas.</param>
    /// <param name="hideGlobally">Whether the canvas should be hidden globally.</param>
    /// <param name="destroyCanvas">Whether the canvas should be destroyed after hiding.</param>
    /// <param name="updateCanvas">A callback invoked during the hide operation.</param>
    /// <returns>The timed canvas created for the hide operation.</returns>
    public static TimedCanvas HideAfter(this DisplayCanvas canvas, float time, bool hideGlobally, bool destroyCanvas, Action<TimedCanvas>? updateCanvas = null)
    {
        return TimedCanvas.HideAfter(canvas, time, hideGlobally, destroyCanvas, updateCanvas);
    }

    /// <summary>
    /// Adds a child display element arranged in a column.
    /// </summary>
    /// <param name="parent">The display element to add the column child to.</param>
    /// <param name="configure">The action that configures the column display element.</param>
    /// <returns>The newly created column display element.</returns>
    public static DisplayElement Column(this IDisplayElement parent, Action<DisplayElement>? configure = null)
    {
        var el = parent.AddChild();

        el.Flex.Direction = FlexDirection.Column;

        configure?.Invoke(el);
        return el;
    }

    /// <summary>
    /// Adds a child display element configured as a row.
    /// </summary>
    /// <param name="parent">The display element to add the row to.</param>
    /// <param name="configure">An optional action that configures the row element.</param>
    /// <returns>The newly created row display element.</returns>
    public static DisplayElement Row(this IDisplayElement parent, Action<DisplayElement>? configure = null)
    {
        var el = parent.AddChild();

        el.Flex.Direction = FlexDirection.Row;

        configure?.Invoke(el);
        return el;
    }

    /// <summary>
    /// Adds a card-style display element to a parent element.
    /// </summary>
    /// <remarks>The card uses a column flex direction and hides overflowing content.</remarks>
    /// <param name="parent">The parent display element.</param>
    /// <param name="background">The card background color. Uses a dark translucent default when not specified.</param>
    /// <param name="borderColor">The card border color. Uses a translucent white default when not specified.</param>
    /// <param name="borderWidth">The card border width.</param>
    /// <param name="radius">The card corner radius.</param>
    /// <param name="configure">The optional action used to configure the created card.</param>
    /// <returns>The newly created card display element.</returns>
    public static DisplayElement Card(this IDisplayElement parent, Color? background = null, Color? borderColor = null, float borderWidth = 1f, float radius = 8f, Action<DisplayElement>? configure = null)
    {
        var el = parent.AddChild();

        el.Flex.Direction = FlexDirection.Column;
        el.Background.Color = background ?? new Color(0.06f, 0.07f, 0.09f, 0.78f);

        el.Border.Color = borderColor ?? new Color(1f, 1f, 1f, 0.14f);
        el.Border.Width = borderWidth;
        el.Border.Radius = radius;

        el.Display.Overflow = Overflow.Hidden;

        configure?.Invoke(el);
        return el;
    }

    /// <summary>
    /// Adds a text label to a display element.
    /// </summary>
    /// <param name="parent">The display element that receives the text label.</param>
    /// <param name="text">The text displayed by the label.</param>
    /// <param name="fontSize">The font size of the label text.</param>
    /// <param name="font">The font used by the label.</param>
    /// <param name="color">The text color. Uses white when unspecified.</param>
    /// <param name="align">The alignment of the label text.</param>
    /// <param name="configure">An optional callback that further configures the label.</param>
    /// <returns>The created text label.</returns>
    public static DisplayText Label(this IDisplayElement parent, string text = "", float fontSize = 13f, FontType font = FontType.RobotoRegular, Color? color = null, TextAnchor align = TextAnchor.MiddleLeft, Action<DisplayText>? configure = null)
    {
        var lbl = parent.AddTextChild(text);

        lbl.Text.Font = font;
        lbl.Text.FontSize = fontSize;

        lbl.Text.Color = color ?? Color.white;
        lbl.Text.Align = align;

        configure?.Invoke(lbl);
        return lbl;
    }

    /// <summary>
    /// Adds a styled badge containing text to the display element.
    /// </summary>
    /// <remarks>The badge uses a bold Roboto Mono font and a padded, rounded background.</remarks>
    /// <param name="parent">The display element to add the badge to.</param>
    /// <param name="text">The text displayed by the badge.</param>
    /// <param name="background">The badge background color.</param>
    /// <param name="textColor">The badge text color, or <see langword="null"/> to use white.</param>
    /// <param name="fontSize">The badge text font size.</param>
    /// <param name="configure">An optional action that configures the created badge.</param>
    /// <returns>The newly created display text badge.</returns>
    public static DisplayText Badge(this IDisplayElement parent, string text, Color background, Color? textColor = null, float fontSize = 10f, Action<DisplayText>? configure = null)
    {
        var badge = parent.AddTextChild(text);

        badge.Text.Font = FontType.RobotoMonoBold;
        badge.Text.FontSize = fontSize;

        badge.Text.Color = textColor ?? Color.white;

        badge.Background.Color = background;
        badge.Border.Radius = 3f;

        badge.Padding(2f, 6f);

        configure?.Invoke(badge);
        return badge;
    }

    /// <summary>
    /// Restricts the display text to a maximum width and truncates overflow with an ellipsis.
    /// </summary>
    /// <param name="lbl">The display text to configure.</param>
    /// <param name="maxWidth">The maximum width of the display text.</param>
    /// <returns>The configured display text.</returns>
    public static DisplayText Ellipsis(this DisplayText lbl, float maxWidth)
    {
        lbl.Size.MaxWidth = maxWidth;

        lbl.Text.Wrap = WhiteSpace.NoWrap;
        lbl.Text.Overflow = TextOverflow.Ellipsis;

        return lbl;
    }

    /// <summary>
    /// Applies a text shadow to the display text.
    /// </summary>
    /// <param name="lbl">The display text to which the shadow is applied.</param>
    /// <param name="color">The shadow color. Uses a semi-transparent black when omitted.</param>
    /// <param name="offsetX">The horizontal shadow offset.</param>
    /// <param name="offsetY">The vertical shadow offset.</param>
    /// <param name="blur">The shadow blur radius.</param>
    /// <returns>The display text with the shadow applied.</returns>
    public static DisplayText Shadow(this DisplayText lbl, Color? color = null, float offsetX = 1.5f, float offsetY = 1.5f, float blur = 3f)
    {
        lbl.Text.TextShadow = new TextShadow
        {
            color = color ?? new Color(0f, 0f, 0f, 0.7f),
            offset = new Vector2(offsetX, offsetY),
            blurRadius = blur
        };

        return lbl;
    }

    /// <summary>
    /// Creates a progress bar with a full-width track and fill.
    /// </summary>
    /// <remarks>The fill has full width initially.</remarks>
    /// <param name="parent">The display element to contain the progress bar.</param>
    /// <param name="height">The height of the progress bar.</param>
    /// <param name="trackColor">The track background color; defaults to a translucent white.</param>
    /// <param name="fillColor">The fill background color; defaults to green.</param>
    /// <param name="radius">The corner radius for the track and fill.</param>
    /// <returns>A tuple containing the track and fill display elements.</returns>
    public static (DisplayElement Track, DisplayElement Fill) ProgressBar(this IDisplayElement parent, float height = 6f, Color? trackColor = null, Color? fillColor = null, float radius = 3f)
    {
        var track = parent.AddChild();

        track.Size.Height = height;
        track.Size.Width = Length.Percent(100f);

        track.Background.Color = trackColor ?? new Color(1f, 1f, 1f, 0.1f);
        track.Border.Radius = radius;

        track.Display.Overflow = Overflow.Hidden;

        var fill = track.AddElement();

        fill.Size.Height = Length.Percent(100f);
        fill.Size.Width = Length.Percent(100f);

        fill.Background.Color = fillColor ?? new Color(0.18f, 0.8f, 0.44f);
        fill.Border.Radius = radius;

        return (track, fill);
    }

    /// <summary>
    /// Creates a divider display element.
    /// </summary>
    /// <param name="parent">The parent display element.</param>
    /// <param name="color">The divider color. Uses a semi-transparent white when omitted.</param>
    /// <param name="thickness">The divider thickness.</param>
    /// <param name="marginVertical">The margin between the divider and surrounding elements. Applied vertically or horizontally based on
    /// orientation.</param>
    /// <param name="vertical"><see langword="true"/> to create a vertical divider; otherwise, creates a horizontal divider.</param>
    /// <returns>The created divider display element.</returns>
    public static DisplayElement Divider(this IDisplayElement parent, Color? color = null, float thickness = 1f, float marginVertical = 6f, bool vertical = false)
    {
        var div = AddChild(parent);

        div.Background.Color = color ?? new Color(1f, 1f, 1f, 0.12f);

        if (vertical)
        {
            div.Size.Width = thickness;
            div.Size.Height = Length.Percent(100f);

            div.Spacing.MarginLeft = marginVertical;
            div.Spacing.MarginRight = marginVertical;
        }
        else
        {
            div.Size.Height = thickness;
            div.Size.Width = Length.Percent(100f);

            div.Spacing.MarginTop = marginVertical;
            div.Spacing.MarginBottom = marginVertical;
        }

        return div;
    }

    /// <summary>
    /// Sets the padding on all sides of a display element.
    /// </summary>
    /// <typeparam name="T">The display element type.</typeparam>
    /// <param name="el">The display element on which to set padding.</param>
    /// <param name="all">The padding applied to the top, bottom, left, and right sides.</param>
    /// <returns>The display element with the padding applied.</returns>
    public static T Padding<T>(this T el, float all) where T : IDisplayElement
    {
        el.Spacing.PaddingTop = all;
        el.Spacing.PaddingBottom = all;
        el.Spacing.PaddingLeft = all;
        el.Spacing.PaddingRight = all;
        return el;
    }

    /// <summary>
    /// Sets the top, bottom, left, and right padding for an display element.
    /// </summary>
    /// <typeparam name="T">The type of display element.</typeparam>
    /// <param name="el">The display element whose padding to set.</param>
    /// <param name="vertical">The padding applied to the top and bottom.</param>
    /// <param name="horizontal">The padding applied to the left and right.</param>
    /// <returns>The display element with the updated padding.</returns>
    public static T Padding<T>(this T el, float vertical, float horizontal) where T : IDisplayElement
    {
        el.Spacing.PaddingTop = vertical;
        el.Spacing.PaddingBottom = vertical;
        el.Spacing.PaddingLeft = horizontal;
        el.Spacing.PaddingRight = horizontal;

        return el;
    }

    /// <summary>
    /// Sets the top, right, bottom, and left margins of a display element.
    /// </summary>
    /// <typeparam name="T">The display element type.</typeparam>
    /// <param name="el">The display element whose margins are set.</param>
    /// <param name="top">The top margin.</param>
    /// <param name="right">The right margin.</param>
    /// <param name="bottom">The bottom margin.</param>
    /// <param name="left">The left margin.</param>
    /// <returns>The display element with the updated margins.</returns>
    public static T Margin<T>(this T el, float top = 0f, float right = 0f, float bottom = 0f, float left = 0f) where T : IDisplayElement
    {
        el.Spacing.MarginTop = top;
        el.Spacing.MarginRight = right;
        el.Spacing.MarginBottom = bottom;
        el.Spacing.MarginLeft = left;

        return el;
    }

    /// <summary>
    /// Positions a display element absolutely and optionally sets its offset values.
    /// </summary>
    /// <typeparam name="T">The display element type.</typeparam>
    /// <param name="el">The display element to position.</param>
    /// <param name="top">The top offset, or null to leave it unchanged.</param>
    /// <param name="right">The right offset, or null to leave it unchanged.</param>
    /// <param name="bottom">The bottom offset, or null to leave it unchanged.</param>
    /// <param name="left">The left offset, or null to leave it unchanged.</param>
    /// <returns>The positioned display element.</returns>
    public static T Absolute<T>(this T el, float? top = null, float? right = null, float? bottom = null, float? left = null) where T : IDisplayElement
    {
        el.Position.Position = Position.Absolute;

        if (top.HasValue) 
            el.Position.Top = top.Value;

        if (right.HasValue)
            el.Position.Right = right.Value;

        if (bottom.HasValue) 
            el.Position.Bottom = bottom.Value;

        if (left.HasValue) 
            el.Position.Left = left.Value;

        return el;
    }

    /// <summary>
    /// Sets the width and height of a display element in pixels.
    /// </summary>
    /// <typeparam name="T">The type of the display element.</typeparam>
    /// <param name="el">The display element to resize.</param>
    /// <param name="width">The width in pixels, or null to leave the width unchanged.</param>
    /// <param name="height">The height in pixels, or null to leave the height unchanged.</param>
    /// <returns>The display element.</returns>
    public static T SizePx<T>(this T el, float? width = null, float? height = null) where T : IDisplayElement
    {
        if (width.HasValue)
            el.Size.Width = width.Value;

        if (height.HasValue)
            el.Size.Height = height.Value;

        return el;
    }

    /// <summary>
    /// Sets the element's width and height to 100 percent.
    /// </summary>
    /// <typeparam name="T">The type of the display element.</typeparam>
    /// <param name="el">The display element to resize.</param>
    /// <returns>The specified display element.</returns>
    public static T FillParent<T>(this T el) where T : IDisplayElement
    {
        el.Size.Width = Length.Percent(100f);
        el.Size.Height = Length.Percent(100f);

        return el;
    }

    /// <summary>
    /// Centers the children of a display element.
    /// </summary>
    /// <typeparam name="T">The type of display element.</typeparam>
    /// <param name="el">The display element whose children are centered.</param>
    /// <returns>The display element.</returns>
    public static T CenterChildren<T>(this T el) where T : IDisplayElement
    {
        el.Align.AlignItems = Align.Center;
        el.Align.JustifyContent = Justify.Center;

        return el;
    }

    /// <summary>
    /// Sets the flex grow and shrink factors.
    /// </summary>
    /// <typeparam name="T">The display element type.</typeparam>
    /// <param name="el">The display element whose flex factors are set.</param>
    /// <param name="grow">The flex grow factor.</param>
    /// <param name="shrink">The flex shrink factor.</param>
    /// <returns>The display element.</returns>
    public static T Grow<T>(this T el, float grow = 1f, float shrink = 1f) where T : IDisplayElement
    {
        el.Flex.Grow = grow;
        el.Flex.Shrink = shrink;

        return el;
    }

    /// <summary>
    /// Applies an accent border color and width to the selected sides of a display element.
    /// </summary>
    /// <typeparam name="T">The display element type.</typeparam>
    /// <param name="el">The display element to modify.</param>
    /// <param name="color">The border accent color.</param>
    /// <param name="width">The border width.</param>
    /// <param name="left">Whether to apply the accent to the left border.</param>
    /// <param name="top">Whether to apply the accent to the top border.</param>
    /// <param name="bottom">Whether to apply the accent to the bottom border.</param>
    /// <param name="right">Whether to apply the accent to the right border.</param>
    /// <returns>The display element with the selected border accents applied.</returns>
    public static T AccentBorder<T>(this T el, Color color, float width = 3f, bool left = false, bool top = false, bool bottom = false, bool right = false) where T : IDisplayElement
    {
        if (left)
        {
            el.Border.LeftWidth = width; 
            el.Border.LeftColor = color;
        }

        if (top)
        {
            el.Border.TopWidth = width;
            el.Border.TopColor = color;
        }

        if (bottom) 
        { 
            el.Border.BottomWidth = width;
            el.Border.BottomColor = color;
        }

        if (right) 
        { 
            el.Border.RightWidth = width;
            el.Border.RightColor = color;
        }

        return el;
    }

    /// <summary>
    /// Sets the visibility of a display element.
    /// </summary>
    /// <typeparam name="T">The display element type.</typeparam>
    /// <param name="el">The display element to update.</param>
    /// <param name="visible"><see langword="true" /> to display the element; otherwise, <see langword="false" />.</param>
    /// <returns>The display element.</returns>
    public static T SetVisible<T>(this T el, bool visible) where T : IDisplayElement
    {
        var target = visible ? DisplayStyle.Flex : DisplayStyle.None;

        if (el.Display.Display.value != target)
            el.Display.Display = target;

        return el;
    }

    /// <summary>
    /// Adds a child display element to the specified parent.
    /// </summary>
    /// <param name="parent">The display element to which the child is added.</param>
    /// <returns>The newly added child display element.</returns>
    /// <exception cref="NotSupportedException">The parent element type does not support adding a child.</exception>
    public static DisplayElement AddChild(this IDisplayElement parent) => parent switch
    {
        DisplayCanvas c => c.AddElement(),
        DisplayElement e => e.AddElement(),
        DisplayText t => t.AddElement(),

        _ => throw new NotSupportedException($"Cannot add child element to {parent.GetType().Name}")
    };

    /// <summary>
    /// Adds a text child element to the specified display element.
    /// </summary>
    /// <param name="parent">The display element that receives the text child.</param>
    /// <param name="text">The text content of the child element.</param>
    /// <returns>The newly added display text element.</returns>
    /// <exception cref="NotSupportedException">The parent element type does not support text child elements.</exception>
    public static DisplayText AddTextChild(this IDisplayElement parent, string text) => parent switch
    {
        DisplayCanvas c => c.AddText(text),
        DisplayElement e => e.AddText(text),
        DisplayText t => t.AddText(text),

        _ => throw new NotSupportedException($"Cannot add text element to {parent.GetType().Name}")
    };
}