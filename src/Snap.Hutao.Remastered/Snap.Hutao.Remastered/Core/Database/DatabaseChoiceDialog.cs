// Licensed under the MIT license.

using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Snap.Hutao.Remastered.Core.Database;

/// <summary>Runs before the service container, background jobs and first DbContext.</summary>
internal static unsafe partial class DatabaseChoiceDialog
{
    private const int PageSize = 4;
    private const int FirstId = 100;
    private const int NextId = 200;
    private const int CancelId = 2;

    public static string? Choose(IReadOnlyList<LegacyDataSource> choices)
    {
        int start = 0;
        while (true)
        {
            int size = Math.Min(choices.Count - start, PageSize);
            int picked = Show(choices, start, size);
            if (picked == NextId)
            {
                start = start + size == choices.Count ? 0 : start + size;
                continue;
            }

            int index = picked - FirstId;
            return (uint)index < (uint)size ? choices[start + index].Folder : null;
        }
    }

    private static int Show(IReadOnlyList<LegacyDataSource> choices, int start, int size)
    {
        List<nint> labels = [];
        try
        {
            Button* buttons = stackalloc Button[PageSize + 1];
            for (int i = 0; i < size; i++)
            {
                buttons[i] = new() { Id = FirstId + i, Text = Text(FormatLabel(choices[start + i])) };
            }

            if (choices.Count > PageSize)
            {
                int next = start + size;
                string label = next == choices.Count ? SH.DatabaseChoiceFirst : SH.DatabaseChoiceMore;
                buttons[size++] = new() { Id = NextId, Text = Text(label) };
            }

            DialogConfig config = new()
            {
                Size = (uint)sizeof(DialogConfig),
                Flags = 0x0010 | 0x0008, // TDF_USE_COMMAND_LINKS | TDF_ALLOW_DIALOG_CANCELLATION
                CommonButtons = 0x0008, // TDCBF_CANCEL_BUTTON
                Title = Text(SH.AppName),
                Instruction = Text(SH.DatabaseChoiceTitle),
                Content = Text($"{SH.ViewGuideImportUserDatabaseDescription}\n{SH.ViewGuideStepDataFolderHint} {SH.DatabaseChoiceCancel}"),
                Count = (uint)size,
                Buttons = buttons,
                DefaultButton = CancelId,
                Width = 380,
            };

            int selected;
            Marshal.ThrowExceptionForHR(TaskDialogIndirect(&config, &selected, null, null));
            return selected;
        }
        finally
        {
            foreach (nint label in labels)
            {
                Marshal.FreeCoTaskMem(label);
            }
        }

        nint Text(string value)
        {
            nint pointer = Marshal.StringToCoTaskMemUni(value);
            labels.Add(pointer);
            return pointer;
        }
    }

    private static string FormatLabel(LegacyDataSource source)
    {
        // Command-link notes clip long unbroken paths. Split the display only,
        // keeping the original database path intact for the selected index.
        string label = source.Edition == "Snap.Hutao.Extended"
            ? (source with { Edition = SH.AppName }).Description
            : source.Description;
        int offset = label.IndexOf('\n') + 1;
        StringBuilder result = new(label[..(offset - 1)]);
        if (source.WasSelected)
        {
            result.Append(" · ").Append(SH.DatabaseChoiceLast);
        }

        result.Append('\n');
        const int maxWidth = 80;
        int width = 0;
        int boundary = 0;
        int widthAtBoundary = 0;
        foreach (Rune rune in label.AsSpan(offset).EnumerateRunes())
        {
            int units = rune.IsAscii && rune.Value is not ('M' or 'W') ? 1 : 2;
            if (width + units > maxWidth)
            {
                if (boundary > 0)
                {
                    result.Insert(boundary, '\n');
                    width -= widthAtBoundary;
                    boundary = 0;
                }
                else
                {
                    result.Append('\n');
                    width = 0;
                }
            }

            result.Append(rune.ToString());
            width += units;
            if (rune.Value == Path.DirectorySeparatorChar)
            {
                boundary = result.Length;
                widthAtBoundary = width;
            }
        }

        return result.Replace("&", "&&").ToString();
    }

    [LibraryImport("comctl32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int TaskDialogIndirect(DialogConfig* config, int* button, int* radio, int* verified);

    // CommCtrl.h packs TASKDIALOG_BUTTON and TASKDIALOGCONFIG at one byte.
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct Button
    {
        public int Id;
        public nint Text;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct DialogConfig
    {
        public uint Size;
        public nint Parent;
        public nint Instance;
        public uint Flags;
        public uint CommonButtons;
        public nint Title;
        public nint Icon;
        public nint Instruction;
        public nint Content;
        public uint Count;
        public Button* Buttons;
        public int DefaultButton;
        public uint RadioCount;
        public nint RadioButtons;
        public int DefaultRadio;
        public nint VerificationText;
        public nint ExpandedInformation;
        public nint ExpandedControlText;
        public nint CollapsedControlText;
        public nint FooterIcon;
        public nint Footer;
        public nint Callback;
        public nint CallbackData;
        public uint Width;
    }
}
