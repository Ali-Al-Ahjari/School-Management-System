using System;
using System.Buffers;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة
{
    public static class Theme
    {
        private static readonly ConditionalWeakTable<Control, object> HookedControls = new();
        private static readonly ConditionalWeakTable<Button, ButtonState> ButtonStates = new();
        private static readonly Dictionary<string, Bitmap> ButtonIconCache = new(StringComparer.Ordinal);
        private static readonly string[] IconFontCandidates = { "Segoe Fluent Icons", "Segoe MDL2 Assets", "Segoe UI Symbol" };
        private const string DefaultButtonGlyph = "\uE8A5";
        private static readonly (string Keyword, string Glyph)[] ButtonIconRules =
        {
            ("ترفيع", "\uE74A"),
            ("تسجيل/قبول طالب", "\uE710"),
            ("حفظ القبول", "\uE105"),
            ("إدارة ملف الطالب", "\uE8A5"),
            ("ملف الطالب", "\uE8A5"),
            ("إرفاق وثيقة", "\uE8A5"),
            ("حذف المحدد", "\uE74D"),
            ("حذف المادة المحددة", "\uE74D"),
            ("حذف التوزيع المحدد", "\uE74D"),
            ("توليد الجدول", "\uE945"),
            ("تفريغ", "\uE74D"),
            ("إعداد الاختبارات", "\uE7BE"),
            ("رصد الدرجات", "\uE70B"),
            ("إصدار الشهادات", "\uE8A5"),
            ("إصدار الشهادة", "\uE8A5"),
            ("تحصيل قسط", "\uE8EF"),
            ("تحديد قسط", "\uE10B"),
            ("إصدار سند", "\uE8A5"),
            ("احتساب الرواتب", "\uE8EF"),
            ("تنفيذ الاحتساب", "\uE8EF"),
            ("تسجيل إجازة", "\uE787"),
            ("تسجيل الحضور", "\uE823"),
            ("حفظ الحضور", "\uE105"),
            ("تحديد الكل حاضر", "\uE10B"),
            ("تحديد الكل غائب", "\uE711"),
            ("تحديد الكل كمقروء", "\uE10B"),
            ("تحديد المحدد كمقروء", "\uE10B"),
            ("حفظ التعديلات", "\uE105"),
            ("إصدار الفاتورة", "\uE8A5"),
            ("الرئيسية", "\uE80F"),
            ("شؤون الطلاب", "\uE716"),
            ("الإدارة الأكاديمية", "\uE7BE"),
            ("الموارد البشرية", "\uE716"),
            ("الإدارة المالية", "\uE8EF"),
            ("طلاب", "\uE716"),
            ("طالب", "\uE716"),
            ("موظف", "\uE716"),
            ("الموارد", "\uE716"),
            ("أكاديمية", "\uE7BE"),
            ("أكاديمي", "\uE7BE"),
            ("المالية", "\uE8EF"),
            ("طباعة", "\uE749"),
            ("حذف", "\uE74D"),
            ("إغلاق", "\uE8BB"),
            ("إلغاء", "\uE711"),
            ("حفظ", "\uE105"),
            ("تحديث", "\uE72C"),
            ("فتح", "\uE8E5"),
            ("اختيار", "\uE8E5"),
            ("اختبار", "\uE7BE"),
            ("الدرجات", "\uE70B"),
            ("رصد", "\uE70B"),
            ("شهادة", "\uE8A5"),
            ("إشعار", "\uE7F4"),
            ("راتب", "\uE8EF"),
            ("احتساب", "\uE8EF"),
            ("فاتورة", "\uE8A5"),
            ("سند", "\uE8A5"),
            ("قسط", "\uE8EF"),
            ("تحصيل", "\uE8EF"),
            ("إجازة", "\uE787"),
            ("حضور", "\uE823"),
            ("غياب", "\uE711"),
            ("تسجيل", "\uE710"),
            ("إضافة", "\uE710"),
            ("تحديد", "\uE10B"),
            ("توليد", "\uE945"),
            ("إعداد", "\uE713")
        };

        // Modern Premium Colors 2026

        // Deep rich primary backdrop (Luxurious Dark Blue)
        public static readonly Color SidebarColor = Color.FromArgb(10, 25, 47);
        // Bright eye-catching active state (Electric Blue/Cyan)
        public static readonly Color SidebarActiveColor = Color.FromArgb(2, 132, 199);
        // Soft gradient base for app background
        public static readonly Color BackgroundColor = Color.FromArgb(243, 244, 246);
        // Pure clean white for containers and cards
        public static readonly Color SurfaceColor = Color.FromArgb(255, 255, 255);
        // Main action color (Vibrant Indigo)
        public static readonly Color PrimaryColor = Color.FromArgb(79, 70, 229);
        
        // Text Colors (High Contrast, Legible)
        public static readonly Color TextDark = Color.FromArgb(17, 24, 39);
        public static readonly Color TextLight = Color.FromArgb(107, 114, 128);
        public static readonly Color TextMuted = Color.FromArgb(156, 163, 175);
        
        // Borders and Dividers
        public static readonly Color CardBorderColor = Color.FromArgb(229, 231, 235);

        private sealed class ButtonState
        {
            public bool IsHooked { get; set; }
            public bool SuppressTextRefresh { get; set; }
        }

        public static Font CreateFont(float size, FontStyle style = FontStyle.Regular)
        {
            try
            {
                // Prefer modern "Segoe UI Variable" if available in Windows 11, fallback to Segoe UI
                Font font = new Font("Segoe UI Variable Display", size, style, GraphicsUnit.Point);
                if (font.Name == "Segoe UI Variable Display") return font;
                return new Font("Segoe UI", size, style, GraphicsUnit.Point);
            }
            catch
            {
                return new Font(FontFamily.GenericSansSerif, size, style, GraphicsUnit.Point);
            }
        }

        public static void ApplyModernTheme(Control root)
        {
            if (root is null)
            {
                return;
            }

            StyleControlTree(root);
        }

        private static void StyleControlTree(Control control)
        {
            StyleControl(control);
            HookControl(control);

            foreach (Control child in control.Controls)
            {
                StyleControlTree(child);
            }
        }

        private static void HookControl(Control control)
        {
            if (HookedControls.TryGetValue(control, out _))
            {
                return;
            }

            HookedControls.Add(control, new object());
            control.ControlAdded += (_, args) =>
            {
                if (args.Control is null)
                {
                    return;
                }

                StyleControlTree(args.Control);
            };
        }

        private static void StyleControl(Control control)
        {
            switch (control)
            {
                case Form form:
                    StyleForm(form);
                    break;
                case RoundedPanel panel:
                    StyleRoundedPanel(panel);
                    break;
                case Panel panel:
                    StylePanel(panel);
                    break;
                case Label label:
                    StyleLabel(label);
                    break;
                case Button button:
                    StyleButton(button);
                    break;
                case DataGridView grid:
                    StyleGrid(grid);
                    break;
                case TextBox textBox:
                    StyleTextBox(textBox);
                    break;
                case ComboBox comboBox:
                    StyleComboBox(comboBox);
                    break;
                case NumericUpDown numericUpDown:
                    StyleNumeric(numericUpDown);
                    break;
                case DateTimePicker picker:
                    StyleDatePicker(picker);
                    break;
                case GroupBox groupBox:
                    StyleGroupBox(groupBox);
                    break;
                case ListBox listBox:
                    StyleListBox(listBox);
                    break;
                case TabControl tabControl:
                    StyleTabControl(tabControl);
                    break;
            }
        }

        private static void StyleForm(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = TextDark;
            form.Font = CreateFont(10.5F); // Slightly larger base font for modern feel
        }

        private static void StylePanel(Panel panel)
        {
            if (panel.BackColor == Color.Empty)
            {
                panel.BackColor = Color.Transparent;
            }
        }

        private static void StyleRoundedPanel(RoundedPanel panel)
        {
            if (panel.BackColor == Color.Empty || panel.BackColor == SystemColors.Control)
            {
                panel.BackColor = SurfaceColor;
            }

            if (panel.BorderThickness <= 0)
            {
                panel.BorderThickness = 1;
            }

            if (panel.BorderColor == Color.Empty || panel.BorderColor == SystemColors.ControlDark)
            {
                panel.BorderColor = CardBorderColor;
            }
        }

        private static void StyleLabel(Label label)
        {
            if (label.Font == null || label.Font.Size < 10.5F)
            {
                label.Font = CreateFont(10.5F);
            }

            if (IsDefaultTextColor(label.ForeColor))
            {
                label.ForeColor = label.Font.Bold || label.Font.Size >= 12F ? TextDark : TextLight;
            }
        }

        private static void StyleButton(Button button)
        {
            ButtonState state = ButtonStates.GetOrCreateValue(button);
            HookButtonEvents(button, state);
            bool isSidebarMenuButton = IsSidebarMenuButton(button);

            string normalizedText = NormalizeButtonText(button.Text);
            if (!string.Equals(normalizedText, button.Text, StringComparison.Ordinal))
            {
                state.SuppressTextRefresh = true;
                button.Text = normalizedText;
                state.SuppressTextRefresh = false;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.TextAlign = isSidebarMenuButton ? button.TextAlign : ContentAlignment.MiddleCenter;
            button.Padding = isSidebarMenuButton
                ? button.Padding
                : new Padding(Math.Max(button.Padding.Left, 12), button.Padding.Top, Math.Max(button.Padding.Right, 12), button.Padding.Bottom);
            
            if (button.Cursor == Cursors.Default)
            {
                button.Cursor = Cursors.Hand;
            }

            float targetFontSize = Math.Max(button.Font.Size, 10.5F);
            button.Font = CreateFont(targetFontSize, FontStyle.Bold);

            if (button.Height > 0 && button.Height < 44 && button.Dock != DockStyle.Fill)
            {
                button.Height = 44;
            }

            if (isSidebarMenuButton)
            {
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = Color.Transparent;
                button.FlatAppearance.MouseDownBackColor = Color.Transparent;
                ApplyButtonIcon(button);
                return;
            }

            if (IsSystemColor(button.BackColor))
            {
                button.BackColor = PrimaryColor;
            }

            if (button.BackColor == Color.Transparent || button.BackColor.A < 10)
            {
                button.BackColor = PrimaryColor;
            }

            if (IsDefaultTextColor(button.ForeColor))
            {
                button.ForeColor = IsDark(button.BackColor) ? Color.White : TextDark;
            }
            button.FlatAppearance.MouseOverBackColor = ShiftColor(button.BackColor, -14);
            button.FlatAppearance.MouseDownBackColor = ShiftColor(button.BackColor, -26);

            ApplyButtonIcon(button);
        }

        private static void HookButtonEvents(Button button, ButtonState state)
        {
            if (state.IsHooked)
            {
                return;
            }

            state.IsHooked = true;

            button.TextChanged += (_, _) =>
            {
                ButtonState currentState = ButtonStates.GetOrCreateValue(button);
                if (currentState.SuppressTextRefresh)
                {
                    return;
                }

                string normalizedText = NormalizeButtonText(button.Text);
                if (!string.Equals(normalizedText, button.Text, StringComparison.Ordinal))
                {
                    currentState.SuppressTextRefresh = true;
                    button.Text = normalizedText;
                    currentState.SuppressTextRefresh = false;
                }

                ApplyButtonIcon(button);
            };

            button.EnabledChanged += (_, _) => ApplyButtonIcon(button);
            button.ForeColorChanged += (_, _) => ApplyButtonIcon(button);
            button.FontChanged += (_, _) => ApplyButtonIcon(button);
            button.RightToLeftChanged += (_, _) => ApplyButtonIcon(button);
        }

        private static void ApplyButtonIcon(Button button)
        {
            string glyph = ResolveButtonGlyph(button.Text);
            if (string.IsNullOrEmpty(glyph))
            {
                button.Image = null;
                button.TextImageRelation = TextImageRelation.Overlay;
                return;
            }

            int iconSize = Math.Clamp((int)Math.Round(button.Font.Size + 4F), 14, 18);
            Color iconColor = button.Enabled ? button.ForeColor : Color.FromArgb(148, 163, 184);

            button.Image = GetButtonIcon(glyph, iconColor, iconSize);
            bool isSidebarMenuButton = IsSidebarMenuButton(button);
            bool isRtl = button.RightToLeft == RightToLeft.Yes;
            button.ImageAlign = isSidebarMenuButton
                ? (isRtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft)
                : ContentAlignment.MiddleLeft;
            button.TextImageRelation = isSidebarMenuButton && isRtl
                ? TextImageRelation.TextBeforeImage
                : TextImageRelation.ImageBeforeText;
        }

        private static Bitmap GetButtonIcon(string glyph, Color color, int size)
        {
            string key = $"{glyph}|{color.ToArgb()}|{size}";
            lock (ButtonIconCache)
            {
                if (ButtonIconCache.TryGetValue(key, out Bitmap? icon))
                {
                    return icon;
                }

                Bitmap generated = CreateIconBitmap(glyph, color, size);
                ButtonIconCache[key] = generated;
                return generated;
            }
        }

        private static Bitmap CreateIconBitmap(string glyph, Color color, int size)
        {
            int canvas = size + 8;
            Bitmap bitmap = new(canvas, canvas);

            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Transparent);
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            using Font iconFont = CreatePreferredIconFont(size);
            TextRenderer.DrawText(
                graphics,
                glyph,
                iconFont,
                new Rectangle(0, 0, canvas, canvas),
                color,
                Color.Transparent,
                TextFormatFlags.HorizontalCenter
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.NoPadding
                | TextFormatFlags.NoPrefix);

            return bitmap;
        }

        public static Font CreateIconFont(float size)
        {
            return CreatePreferredIconFont(size);
        }

        private static Font CreatePreferredIconFont(float size)
        {
            foreach (string iconFontName in IconFontCandidates)
            {
                try
                {
                    Font iconFont = new(iconFontName, size, FontStyle.Regular, GraphicsUnit.Point);
                    if (string.Equals(iconFont.Name, iconFontName, StringComparison.OrdinalIgnoreCase))
                    {
                        return iconFont;
                    }

                    iconFont.Dispose();
                }
                catch
                {
                    // Ignore and try next fallback.
                }
            }

            return new Font("Segoe UI Symbol", size, FontStyle.Regular, GraphicsUnit.Point);
        }

        private static string ResolveButtonGlyph(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            foreach ((string keyword, string glyph) in ButtonIconRules)
            {
                if (text.IndexOf(keyword, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    return glyph;
                }
            }

            return DefaultButtonGlyph;
        }

        private static void StyleGrid(DataGridView grid)
        {
            Color headerBackColor = Color.FromArgb(233, 236, 242);
            Color headerTextColor = Color.FromArgb(71, 85, 105);
            Color rowBackColor = Color.FromArgb(242, 244, 248);
            Color alternateRowBackColor = Color.FromArgb(237, 240, 246);
            Color selectionBackColor = Color.FromArgb(211, 219, 233);
            Color dividerColor = Color.FromArgb(226, 232, 240);

            grid.BackgroundColor = rowBackColor;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersVisible = true;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = Math.Max(grid.ColumnHeadersHeight, 50);
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ApplySafeGridAutoSizeMode(grid);
            grid.GridColor = dividerColor;
            grid.ShowCellToolTips = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = headerBackColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = headerTextColor;
            grid.ColumnHeadersDefaultCellStyle.Font = CreateFont(10.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 10, 12, 10);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = grid.ColumnHeadersDefaultCellStyle.ForeColor;

            grid.DefaultCellStyle.BackColor = rowBackColor;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.SelectionBackColor = selectionBackColor;
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.DefaultCellStyle.Font = CreateFont(10.5F);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Padding = new Padding(10, 8, 10, 8);

            grid.RowsDefaultCellStyle.BackColor = rowBackColor;
            grid.RowsDefaultCellStyle.SelectionBackColor = selectionBackColor;
            grid.RowsDefaultCellStyle.SelectionForeColor = TextDark;

            grid.AlternatingRowsDefaultCellStyle.BackColor = alternateRowBackColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = selectionBackColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextDark;

            const int targetRowHeight = 60;
            if (grid.RowTemplate.MinimumHeight < targetRowHeight)
            {
                grid.RowTemplate.MinimumHeight = targetRowHeight;
            }

            if (grid.RowTemplate.Height < targetRowHeight)
            {
                grid.RowTemplate.Height = targetRowHeight;
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Height < targetRowHeight)
                {
                    row.Height = targetRowHeight;
                }
            }
        }

        private static void ApplySafeGridAutoSizeMode(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible || !column.Frozen)
                {
                    continue;
                }

                // Fill mode is invalid for frozen columns that inherit NotSet.
                if (column.AutoSizeMode == DataGridViewAutoSizeColumnMode.NotSet)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }
            }

            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (InvalidOperationException)
            {
                // Retry after forcing explicit autosize mode for all frozen columns.
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (column.Frozen && column.AutoSizeMode == DataGridViewAutoSizeColumnMode.NotSet)
                    {
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    }
                }

                try
                {
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (InvalidOperationException)
                {
                    // Last resort: avoid crashing UI thread if external code mutates columns unexpectedly.
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                }
            }
        }

        private static void StyleTextBox(TextBox textBox)
        {
            if (IsDefaultTextColor(textBox.ForeColor))
            {
                textBox.ForeColor = TextDark;
            }

            if (textBox.BorderStyle != BorderStyle.FixedSingle)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }

            if (textBox.ReadOnly)
            {
                textBox.BackColor = Color.FromArgb(243, 244, 246);
                textBox.ForeColor = TextLight;
            }
            else if (IsSystemColor(textBox.BackColor))
            {
                textBox.BackColor = SurfaceColor;
            }

            if (textBox.Font.Size < 11F)
            {
                textBox.Font = CreateFont(11F);
            }
            
            // We can't easily change BorderColor of default TextBox in WinForms, 
            // but we can ensure the font is large and padded.
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            if (IsDefaultTextColor(comboBox.ForeColor))
            {
                comboBox.ForeColor = TextDark;
            }

            if (IsSystemColor(comboBox.BackColor))
            {
                comboBox.BackColor = SurfaceColor;
            }

            if (comboBox.FlatStyle == FlatStyle.Standard)
            {
                comboBox.FlatStyle = FlatStyle.Flat;
            }

            if (comboBox.Font.Size < 11F)
            {
                comboBox.Font = CreateFont(11F);
            }
            // Enhance drop down appearance
            comboBox.DrawMode = DrawMode.Normal;
        }

        private static void StyleNumeric(NumericUpDown numeric)
        {
            if (IsDefaultTextColor(numeric.ForeColor))
            {
                numeric.ForeColor = TextDark;
            }

            if (IsSystemColor(numeric.BackColor))
            {
                numeric.BackColor = SurfaceColor;
            }

            numeric.BorderStyle = BorderStyle.FixedSingle;
            if (numeric.Font.Size < 11F)
            {
                numeric.Font = CreateFont(11F);
            }
        }

        private static void StyleDatePicker(DateTimePicker picker)
        {
            picker.CalendarForeColor = TextDark;
            picker.CalendarMonthBackground = SurfaceColor;
            picker.CalendarTitleBackColor = PrimaryColor;
            picker.CalendarTitleForeColor = Color.White;
            picker.CalendarTrailingForeColor = TextMuted;

            if (picker.Font.Size < 11F)
            {
                picker.Font = CreateFont(11F);
            }
        }

        private static void StyleGroupBox(GroupBox groupBox)
        {
            groupBox.ForeColor = PrimaryColor;
            groupBox.Font = CreateFont(Math.Max(11F, groupBox.Font.Size), FontStyle.Bold);
        }

        private static void StyleListBox(ListBox listBox)
        {
            listBox.BorderStyle = BorderStyle.FixedSingle;
            listBox.ForeColor = TextDark;

            if (IsSystemColor(listBox.BackColor))
            {
                listBox.BackColor = SurfaceColor;
            }

            if (listBox.Font.Size < 10F)
            {
                listBox.Font = CreateFont(10F);
            }
        }

        private static void StyleTabControl(TabControl tabs)
        {
            tabs.Font = CreateFont(Math.Max(10F, tabs.Font.Size), FontStyle.Bold);
            foreach (TabPage page in tabs.TabPages)
            {
                if (IsSystemColor(page.BackColor))
                {
                    page.BackColor = SurfaceColor;
                }
            }

            tabs.DrawItem -= TabControl_DrawItem;

            // In RTL layouts, owner-drawn tabs can desync visual header position from hit-testing.
            // Keep native drawing to guarantee header text and click area stay aligned.
            bool rtlTabs = tabs.RightToLeft == RightToLeft.Yes && tabs.RightToLeftLayout;
            tabs.DrawMode = rtlTabs ? TabDrawMode.Normal : TabDrawMode.OwnerDrawFixed;
            if (!rtlTabs)
            {
                tabs.DrawItem += TabControl_DrawItem;
            }
        }

        private static void TabControl_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tabControl) return;
            if (e.Index < 0 || e.Index >= tabControl.TabPages.Count) return;

            TabPage page = tabControl.TabPages[e.Index];
            Rectangle bounds = GetLogicalTabBounds(tabControl, e.Index);
            if (bounds == Rectangle.Empty)
            {
                bounds = e.Bounds;
            }
            
            // Adjust bounds slightly to look cleaner
            Rectangle fillRect = new Rectangle(bounds.X - 2, bounds.Y - 2, bounds.Width + 4, bounds.Height + 4);

            bool isSelected = tabControl.SelectedIndex == e.Index;
            
            // Draw background. When not selected, we draw it flat to remove hover effect.
            using (SolidBrush backBrush = new SolidBrush(SurfaceColor)) 
            {
                e.Graphics.FillRectangle(backBrush, fillRect);
            }

            // Draw a subtle border for each tab
            using (Pen borderPen = new Pen(CardBorderColor))
            {
                e.Graphics.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
            }

            // Draw text
            Color textColor = isSelected ? PrimaryColor : TextDark;
            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = tabControl.RightToLeft == RightToLeft.Yes ? StringFormatFlags.DirectionRightToLeft : 0
                };
                
                Font font = isSelected ? CreateFont(tabControl.Font.Size, FontStyle.Bold) : tabControl.Font;
                e.Graphics.DrawString(page.Text, font, textBrush, bounds, sf);
            }
        }

        private static Rectangle GetLogicalTabBounds(TabControl tabControl, int logicalIndex)
        {
            if (logicalIndex < 0 || logicalIndex >= tabControl.TabPages.Count)
            {
                return Rectangle.Empty;
            }

            int visualIndex = logicalIndex;
            if (tabControl.RightToLeft == RightToLeft.Yes && tabControl.RightToLeftLayout)
            {
                // Owner-drawn TabControl does not always mirror bounds correctly in RTL,
                // so map logical page index to mirrored visual slot.
                visualIndex = tabControl.TabPages.Count - 1 - logicalIndex;
            }

            return tabControl.GetTabRect(visualIndex);
        }

        private static string NormalizeButtonText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            string collapsed = CollapseWhitespace(text.AsSpan().Trim());
            string withoutLeadingIcon = StripLeadingIconToken(collapsed);
            return CollapseWhitespace(withoutLeadingIcon.AsSpan().Trim());
        }

        private static string StripLeadingIconToken(string text)
        {
            ReadOnlySpan<char> span = text.AsSpan().TrimStart();
            if (span.Length == 0)
            {
                return string.Empty;
            }

            Rune firstRune = ReadRune(span, 0);
            if (!IsIconRune(firstRune))
            {
                return span.ToString();
            }

            int index = firstRune.Utf16SequenceLength;
            while (index < span.Length)
            {
                Rune nextRune = ReadRune(span, index);
                bool isJoinChar = nextRune.Value == 0x200D || nextRune.Value == 0xFE0F;
                bool isToneModifier = nextRune.Value >= 0x1F3FB && nextRune.Value <= 0x1F3FF;
                if (!isJoinChar && !isToneModifier && !IsIconRune(nextRune))
                {
                    break;
                }

                index += nextRune.Utf16SequenceLength;
            }

            while (index < span.Length && char.IsWhiteSpace(span[index]))
            {
                index++;
            }

            return span[index..].ToString();
        }

        private static string CollapseWhitespace(ReadOnlySpan<char> source)
        {
            StringBuilder builder = new(source.Length);
            bool previousWasWhitespace = false;

            foreach (char ch in source)
            {
                if (char.IsWhiteSpace(ch))
                {
                    if (previousWasWhitespace)
                    {
                        continue;
                    }

                    builder.Append(' ');
                    previousWasWhitespace = true;
                    continue;
                }

                builder.Append(ch);
                previousWasWhitespace = false;
            }

            return builder.ToString();
        }

        private static bool IsIconRune(Rune rune)
        {
            UnicodeCategory category = Rune.GetUnicodeCategory(rune);
            if (category is UnicodeCategory.OtherSymbol
                or UnicodeCategory.MathSymbol
                or UnicodeCategory.CurrencySymbol
                or UnicodeCategory.ModifierSymbol
                or UnicodeCategory.PrivateUse)
            {
                return true;
            }

            return rune.Value >= 0xE700 && rune.Value <= 0xF8FF;
        }

        private static Rune ReadRune(ReadOnlySpan<char> span, int index)
        {
            if (Rune.DecodeFromUtf16(span[index..], out Rune rune, out _) == OperationStatus.Done)
            {
                return rune;
            }

            return new Rune(span[index]);
        }

        private static bool IsSystemColor(Color color)
        {
            return color == Color.Empty || color.ToArgb() == SystemColors.Control.ToArgb();
        }

        private static bool IsDefaultTextColor(Color color)
        {
            return color.ToArgb() == SystemColors.ControlText.ToArgb() || color.ToArgb() == Color.Black.ToArgb();
        }

        private static bool IsDark(Color color)
        {
            double brightness = (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) / 255d;
            return brightness < 0.56;
        }

        private static bool IsSidebarMenuButton(Button button)
        {
            for (Control? current = button.Parent; current is not null; current = current.Parent)
            {
                if (string.Equals(current.Name, "menuPanel", StringComparison.Ordinal)
                    || string.Equals(current.Name, "_sidebar", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static Color ShiftColor(Color color, int delta)
        {
            int a = color.A;
            int r = Math.Clamp(color.R + delta, 0, 255);
            int g = Math.Clamp(color.G + delta, 0, 255);
            int b = Math.Clamp(color.B + delta, 0, 255);
            return Color.FromArgb(a, r, g, b);
        }

        public static void PaintStatusBadge(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);

            string status = (e.Value.ToString() ?? string.Empty).Trim();
            if (status.Length == 0) return;

            (Color bgColor, Color textColor) = status switch
            {
                // Admission Statuses
                "مقبول" => (Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61)),
                "مرفوض" => (Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
                "قيد المراجعة" => (Color.FromArgb(254, 249, 195), Color.FromArgb(161, 98, 7)),

                // Attendance Statuses
                "حاضر" => (Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61)),
                "غائب" => (Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
                "غير مسجل" => (Color.FromArgb(243, 244, 246), Color.FromArgb(107, 114, 128)),

                // Default
                _ => (Color.FromArgb(243, 244, 246), Color.FromArgb(107, 114, 128))
            };

            using Font badgeFont = CreateFont(9F, FontStyle.Bold);
            Size textSize = TextRenderer.MeasureText(status, badgeFont);
            int badgeWidth = Math.Min(e.CellBounds.Width - 10, Math.Max(70, textSize.Width + 20));
            int badgeHeight = 26;
            int x = e.CellBounds.Left + (e.CellBounds.Width - badgeWidth) / 2;
            int y = e.CellBounds.Top + (e.CellBounds.Height - badgeHeight) / 2;
            Rectangle rect = new Rectangle(x, y, badgeWidth, badgeHeight);

            using GraphicsPath path = CreateRoundedPath(rect, badgeHeight / 2);
            Graphics? graphics = e.Graphics;
            if (graphics == null) return;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brush = new(bgColor))
            {
                graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(
                graphics,
                status,
                badgeFont,
                rect,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            int diameter = Math.Max(1, radius * 2);
            GraphicsPath path = new();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * ملف يضم إعدادات النمط الموحد للتطبيق (Theme). يحتوي على الألوان الأساسية، خطوط النصوص، وأدوات تطبيقها على النوافذ.
 * ==========================================================
 */

