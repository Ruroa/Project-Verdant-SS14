using Content.Client._CD.Records.UI;
using Content.Shared._CD.Records;
using Content.Shared.CCVar;
using Content.Shared._Starlight.CCVar;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;

namespace Content.Client._Starlight.Lobby.UI;

public sealed partial class HumanoidProfileEditor
{
    private bool _allowFlavorText;
    private bool _allowCharacterSecrets;
    private bool _allowExploitables;
    private bool _allowRPNotes;

    private readonly RecordEditorGui _recordsTab;

    private void SetupTabs()
    {
        TabContainer.SetTabTitle(0, Loc.GetString("humanoid-profile-editor-appearance-tab"));
        TabContainer.SetTabTitle(1, Loc.GetString("humanoid-profile-editor-jobs-tab"));
        // Starlight: the rest by control, so adding a tab doesn't shift the titles
        TabContainer.SetTabTitle(LoadoutTab, Loc.GetString("loadout-tab-title"));
        TabContainer.SetTabTitle(Antags, Loc.GetString("humanoid-profile-editor-antags-tab"));
        TabContainer.SetTabTitle(Traits, Loc.GetString("humanoid-profile-editor-traits-tab"));
        TabContainer.SetTabTitle(BodyTab, Loc.GetString("humanoid-profile-editor-body-tab"));
        TabContainer.SetTabTitle(VoiceTab, Loc.GetString("humanoid-profile-editor-voice-tab"));
        TabContainer.SetTabTitle(BackgroundTab, Loc.GetString("humanoid-profile-editor-background-tab"));
        TabContainer.SetTabTitle(ICInfoTab, Loc.GetString("humanoid-profile-editor-ic-info-tab"));
        TabContainer.SetTabTitle(OOCInfoTab, Loc.GetString("humanoid-profile-editor-ooc-info-tab"));
    }

    private RecordEditorGui CreateRecordEditorTab()
    {
        var recordEditor = new RecordEditorGui(UpdateProfileRecords)
        {
            HorizontalExpand = true,
            VerticalExpand = true,
        };

        TabContainer.AddChild(recordEditor);
        TabContainer.SetTabTitle(
            TabContainer.ChildCount - 1,
            Loc.GetString("humanoid-profile-editor-cd-records-tab"));
        recordEditor.Update(Profile);
        return recordEditor;
    }

    private void SetupInfoEditors()
    {
        BackgroundEditor.NameInput.OnTextChanged += args =>
        {
            if (Profile is null)
                return;
            Profile = Profile.WithBackgroundName(args.Text.Trim());
            IsDirty = true;
        };
        BackgroundEditor.DescriptionInput.OnTextChanged += args =>
        {
            if (Profile is null)
                return;
            Profile = Profile.WithBackgroundDescription(Rope.Collapse(args.TextRope).Trim());
            IsDirty = true;
        };

        ICInfoEditor.PhysicalDescInput.OnTextChanged += OnPhysicalDescChanged;
        ICInfoEditor.PersonalityDescInput.OnTextChanged += OnPersonalityDescChanged;
        ICInfoEditor.ExploitableInput.OnTextChanged += OnExploitablesChanged;
        ICInfoEditor.SecretsInput.OnTextChanged += OnSecretsChanged;

        OOCInfoEditor.PersonalNotesInput.OnTextChanged += OnPersonalNotesChanged;
        OOCInfoEditor.OOCNotesInput.OnTextChanged += OnOOCNotesChanged;
    }

    public void RefreshCharacterInfo()
    {
        // Refresh live settings as Project Verdant may change these while the editor is open.
        _allowFlavorText = _cfgManager.GetCVar(CCVars.FlavorText);
        _allowCharacterSecrets = _cfgManager.GetCVar(StarlightCCVars.ICSecrets);
        _allowExploitables = _cfgManager.GetCVar(StarlightCCVars.ExploitableSecrets);
        _allowRPNotes = _cfgManager.GetCVar(StarlightCCVars.OOCNotes);

        TabContainer.SetTabVisible(ICInfoTab, _allowFlavorText || _allowExploitables || _allowCharacterSecrets);
        TabContainer.SetTabVisible(OOCInfoTab, _allowRPNotes);

        ICInfoEditor.Physical.Visible = _allowFlavorText;
        ICInfoEditor.Personality.Visible = _allowFlavorText;
        ICInfoEditor.Secrets.Visible = _allowCharacterSecrets;
        ICInfoEditor.Exploitable.Visible = _allowExploitables;

        OOCInfoEditor.OOCNotes.Visible = _allowRPNotes;
        OOCInfoEditor.PersonalNotes.Visible = _allowRPNotes;
    }

    private void UpdateCharacterInfoEditorText()
    {
        BackgroundEditor.NameInput.Text = Profile?.BackgroundName ?? string.Empty;
        BackgroundEditor.DescriptionInput.TextRope = new Rope.Leaf(Profile?.BackgroundDescription ?? string.Empty);
        ICInfoEditor.PhysicalDescInput.TextRope = new Rope.Leaf(Profile?.PhysicalDescription ?? "");
        ICInfoEditor.PersonalityDescInput.TextRope = new Rope.Leaf(Profile?.PersonalityDescription ?? "");
        ICInfoEditor.ExploitableInput.TextRope = new Rope.Leaf(Profile?.ExploitableInfo ?? "");
        ICInfoEditor.SecretsInput.TextRope = new Rope.Leaf(Profile?.Secrets ?? "");

        OOCInfoEditor.PersonalNotesInput.TextRope = new Rope.Leaf(Profile?.PersonalNotes ?? "");
        OOCInfoEditor.OOCNotesInput.TextRope = new Rope.Leaf(Profile?.OOCNotes ?? "");

        ICInfoEditor.UpdateCounts();
        OOCInfoEditor.UpdateCounts();
    }

    private void OnPhysicalDescChanged(TextEdit.TextEditEventArgs args)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithPhysicalDesc(Rope.Collapse(args.TextRope).Trim());
        IsDirty = true;
    }

    private void OnPersonalityDescChanged(TextEdit.TextEditEventArgs args)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithPersonalityDesc(Rope.Collapse(args.TextRope).Trim());
        IsDirty = true;
    }

    private void OnExploitablesChanged(TextEdit.TextEditEventArgs args)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithExploitable(Rope.Collapse(args.TextRope).Trim());
        IsDirty = true;
    }

    private void OnSecretsChanged(TextEdit.TextEditEventArgs args)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithSecrets(Rope.Collapse(args.TextRope).Trim());
        IsDirty = true;
    }

    private void OnPersonalNotesChanged(TextEdit.TextEditEventArgs args)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithPersonalNotes(Rope.Collapse(args.TextRope).Trim());
        IsDirty = true;
    }

    private void OnOOCNotesChanged(TextEdit.TextEditEventArgs args)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithOOCNotes(Rope.Collapse(args.TextRope).Trim());
        IsDirty = true;
    }

    private void UpdateProfileRecords(PlayerProvidedCharacterRecords records)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithCDCharacterRecords(records);
        SetDirty();
    }
}
