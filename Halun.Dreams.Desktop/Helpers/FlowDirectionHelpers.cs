using System.Windows;
using System.Windows.Controls;

namespace Halun.Dreams.Desktop
{
    public static class FlowDirectionHelpers
    {
        public static FlowDirection GetDirection(this TextBlock tb)
        {
            return CultureHelper.IsRtlText(tb.Text) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }
        // TextBlock
        public static FlowDirection ApplyDirection(this TextBlock tb)
        {
            tb.FlowDirection = CultureHelper.IsRtlText(tb.Text) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            return tb.FlowDirection;
        }

        // TextBox
        public static void ApplyDirection(this TextBox tbox)
        {
            tbox.FlowDirection = CultureHelper.IsRtlText(tbox.Text) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        // ContentControl where Content is string or TextBlock
        public static void ApplyDirection(this ContentControl cc)
        {

            if (cc.Content is string s)
            {
                cc.FlowDirection = CultureHelper.IsRtlText(s) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            }
            else if (cc.Content is TextBlock innerTb)
            {
                innerTb.ApplyDirection();
            }
        }

        // Generic FrameworkElement with an optional text provider
        public static void ApplyDirection(this FrameworkElement fe, Func<FrameworkElement, string?>? getText = null)
        {

            string? text = null;
            if (getText != null) text = getText(fe);
            else
            {
                switch (fe)
                {
                    case TextBlock tb: text = tb.Text; break;
                    case TextBox tbox: text = tbox.Text; break;
                    case ContentControl cc when cc.Content is string s: text = s; break;
                }
            }

            if (!string.IsNullOrEmpty(text))
                fe.FlowDirection = CultureHelper.IsRtlText(text) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        // convenience: apply to multiple elements at once
        public static void ApplyDirectionTo(params FrameworkElement[] elements)
        {
            foreach (var e in elements) e.ApplyDirection();
        }
    }


}
