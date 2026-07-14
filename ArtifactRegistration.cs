using R2API;
using RoR2;
using UnityEngine;

namespace CommandExcludeTemporaryItems
{
    internal static class ArtifactRegistration
    {
        internal static ArtifactDef ExcludeTemporaryItemsArtifact { get; private set; }
        internal static UnlockableDef ExcludeTemporaryItemsUnlockable { get; private set; }
        private static Sprite _fallbackArtifactIcon;

        private const string ArtifactNameToken = "COMMANDEXCLUDETEMPORARYITEMS_ARTIFACT_COMMAND_EXCLUDE_TEMP_NAME";
        private const string ArtifactDescriptionToken = "COMMANDEXCLUDETEMPORARYITEMS_ARTIFACT_COMMAND_EXCLUDE_TEMP_DESC";
        private const string UnlockableNameToken = "COMMANDEXCLUDETEMPORARYITEMS_UNLOCKABLE_COMMAND_EXCLUDE_TEMP_NAME";

        internal static void Register()
        {
            ExcludeTemporaryItemsUnlockable = ScriptableObject.CreateInstance<UnlockableDef>();
            ExcludeTemporaryItemsUnlockable.cachedName = "UNLOCKABLE_COMMAND_EXCLUDE_TEMPORARY_ITEMS";
            ExcludeTemporaryItemsUnlockable.nameToken = UnlockableNameToken;
            ExcludeTemporaryItemsUnlockable.hidden = false;

            ContentAddition.AddUnlockableDef(ExcludeTemporaryItemsUnlockable);

            ExcludeTemporaryItemsArtifact = ScriptableObject.CreateInstance<ArtifactDef>();
            ExcludeTemporaryItemsArtifact.cachedName = "COMMAND_EXCLUDE_TEMPORARY_ITEMS";
            ExcludeTemporaryItemsArtifact.nameToken = ArtifactNameToken;
            ExcludeTemporaryItemsArtifact.descriptionToken = ArtifactDescriptionToken;
            ExcludeTemporaryItemsArtifact.unlockableDef = ExcludeTemporaryItemsUnlockable;

            var commandArtifact = RoR2Content.Artifacts.Command;
            var commandDeselectedIcon = commandArtifact?.smallIconDeselectedSprite;
            var commandSelectedIcon = commandArtifact?.smallIconSelectedSprite;
            var fallbackIcon = commandSelectedIcon ?? commandDeselectedIcon ?? GetFallbackArtifactIcon();

            ExcludeTemporaryItemsArtifact.smallIconDeselectedSprite = commandDeselectedIcon ?? fallbackIcon;
            ExcludeTemporaryItemsArtifact.smallIconSelectedSprite = commandSelectedIcon ?? fallbackIcon;

            LanguageAPI.Add(ArtifactNameToken, "Command: Exclude Temporary Items");
            LanguageAPI.Add(ArtifactDescriptionToken, "While Artifact of Command is active, temporary item drops spawn as normal pickups instead of command choices.");
            LanguageAPI.Add(UnlockableNameToken, "Command: Exclude Temporary Items");

            ContentAddition.AddArtifactDef(ExcludeTemporaryItemsArtifact);
            LocalUserManager.onUserSignIn += LocalUserManager_onUserSignIn;
            GrantUnlockableToExistingLocalUsers();

            Log.Info("Registered artifact: Command: Exclude Temporary Items");
        }

        private static void LocalUserManager_onUserSignIn(LocalUser localUser)
        {
            GrantUnlockable(localUser);
        }

        private static void GrantUnlockableToExistingLocalUsers()
        {
            var localUsers = LocalUserManager.readOnlyLocalUsersList;
            if (localUsers == null)
            {
                return;
            }

            foreach (var localUser in localUsers)
            {
                GrantUnlockable(localUser);
            }
        }

        private static void GrantUnlockable(LocalUser localUser)
        {
            if (localUser == null || localUser.userProfile == null || ExcludeTemporaryItemsUnlockable == null)
            {
                return;
            }

            if (!localUser.userProfile.HasUnlockable(ExcludeTemporaryItemsUnlockable))
            {
                localUser.userProfile.GrantUnlockable(ExcludeTemporaryItemsUnlockable);
            }
        }

        private static Sprite GetFallbackArtifactIcon()
        {
            if (_fallbackArtifactIcon != null)
            {
                return _fallbackArtifactIcon;
            }

            _fallbackArtifactIcon = LegacyResourcesAPI.Load<Sprite>("Textures/MiscIcons/texMysteryIcon");
            if (_fallbackArtifactIcon != null)
            {
                return _fallbackArtifactIcon;
            }

            _fallbackArtifactIcon = LegacyResourcesAPI.Load<Sprite>("textures/miscicons/texMysteryIcon");
            if (_fallbackArtifactIcon != null)
            {
                return _fallbackArtifactIcon;
            }

            const int size = 1;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "CommandExcludeTemporaryItems_FallbackArtifactIcon"
            };
            texture.SetPixel(0, 0, new Color32(255, 0, 255, 255));
            texture.Apply();

            _fallbackArtifactIcon = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 1f);
            return _fallbackArtifactIcon;
        }
    }
}
