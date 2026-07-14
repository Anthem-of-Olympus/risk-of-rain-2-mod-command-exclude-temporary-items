using System;
using System.Reflection;
using RoR2;
using UnityEngine;
using CreatePickupInfo = RoR2.GenericPickupController.CreatePickupInfo;

namespace CommandExcludeTemporaryItems
{
    internal static class Hooks
    {
        private static int _suppressCommandChestSpawnDepth;
        private static FieldInfo _createPickupInfoPickupIndexField;
        private static FieldInfo _createPickupInfoUniquePickupField;
        private static FieldInfo _createPickupInfoCommandBoolField;
        private static bool _createPickupInfoFieldsInitialized;

        internal static void Init()
        {
            On.RoR2.PickupDropletController.IfCommandChestSpawned += PickupDropletController_IfCommandChestSpawned;
            On.RoR2.PickupDropletController.CreateCommandCube += PickupDropletController_CreateCommandCube;
            On.RoR2.GenericPickupController.CreatePickup += GenericPickupController_CreatePickup;
            On.RoR2.PickupPickerController.SetOptionsFromPickupForCommandArtifact_UniquePickup += PickupPickerController_SetOptionsFromPickupForCommandArtifact_UniquePickup;
        }

        private static void PickupPickerController_SetOptionsFromPickupForCommandArtifact_UniquePickup(On.RoR2.PickupPickerController.orig_SetOptionsFromPickupForCommandArtifact_UniquePickup orig, PickupPickerController self, UniquePickup pickup)
        {
            if (!ShouldApplyCommandTemporaryExclusion() || !IsTemporaryPickup(pickup))
            {
                orig(self, pickup);
                return;
            }

            self.CreatePickup(pickup);
            if (self != null)
            {
                UnityEngine.Object.Destroy(self.gameObject);
            }
        }

        private static void PickupDropletController_CreateCommandCube(On.RoR2.PickupDropletController.orig_CreateCommandCube orig, PickupDropletController self)
        {
            if (_suppressCommandChestSpawnDepth > 0)
            {
                orig(self);
                return;
            }

            if (!ShouldApplyCommandTemporaryExclusion() || !IsTemporaryPickup(self.pickupState))
            {
                orig(self);
                return;
            }

            _suppressCommandChestSpawnDepth++;
            try
            {
                self.CreatePickup();
            }
            finally
            {
                _suppressCommandChestSpawnDepth--;
            }
        }

        private static GenericPickupController GenericPickupController_CreatePickup(On.RoR2.GenericPickupController.orig_CreatePickup orig, ref CreatePickupInfo createPickupInfo)
        {
            if (!ShouldApplyCommandTemporaryExclusion() || !IsTemporaryCreatePickup(ref createPickupInfo))
            {
                return orig(ref createPickupInfo);
            }

            TryDisableCommandForCreatePickup(ref createPickupInfo);
            _suppressCommandChestSpawnDepth++;
            try
            {
                return orig(ref createPickupInfo);
            }
            finally
            {
                _suppressCommandChestSpawnDepth--;
            }
        }

        private static void PickupDropletController_IfCommandChestSpawned(On.RoR2.PickupDropletController.orig_IfCommandChestSpawned orig, bool value, PickupIndex pickupIndex, Vector3 position, Vector3 velocity)
        {
            if (!value)
            {
                orig(value, pickupIndex, position, velocity);
                return;
            }

            if (_suppressCommandChestSpawnDepth > 0)
            {
                orig(false, pickupIndex, position, velocity);
                return;
            }

            if (!ShouldApplyCommandTemporaryExclusion())
            {
                orig(value, pickupIndex, position, velocity);
                return;
            }

            if (IsTemporaryPickup(pickupIndex))
            {
                value = false;
            }

            orig(value, pickupIndex, position, velocity);
        }

        private static bool ShouldApplyCommandTemporaryExclusion()
        {
            var runArtifactManager = RunArtifactManager.instance;
            if (runArtifactManager == null)
            {
                return false;
            }

            var excludeTemporaryItemsArtifact = ArtifactRegistration.ExcludeTemporaryItemsArtifact;
            if (excludeTemporaryItemsArtifact == null)
            {
                return false;
            }

            return runArtifactManager.IsArtifactEnabled(RoR2Content.Artifacts.Command)
                && runArtifactManager.IsArtifactEnabled(excludeTemporaryItemsArtifact);
        }

        private static bool TryGetItemDef(PickupIndex pickupIndex, out ItemDef itemDef)
        {
            itemDef = null;

            var pickupDef = PickupCatalog.GetPickupDef(pickupIndex);
            if (pickupDef == null || pickupDef.itemIndex == ItemIndex.None)
            {
                return false;
            }

            itemDef = ItemCatalog.GetItemDef(pickupDef.itemIndex);
            return itemDef != null;
        }

        private static bool IsTemporaryPickup(PickupIndex pickupIndex)
        {
            if (pickupIndex == PickupIndex.none)
            {
                return false;
            }

            return TryGetItemDef(pickupIndex, out var itemDef) && Utilities.IsTemporaryItem(itemDef);
        }

        private static bool IsTemporaryPickup(UniquePickup pickupState)
        {
            if (!pickupState.isValid)
            {
                return false;
            }

            if (pickupState.isTempItem)
            {
                return true;
            }

            return IsTemporaryPickup(pickupState.pickupIndex);
        }

        private static bool IsTemporaryCreatePickup(ref CreatePickupInfo createPickupInfo)
        {
            EnsureCreatePickupInfoFields();

            var boxed = (object)createPickupInfo;

            if (_createPickupInfoUniquePickupField != null)
            {
                var uniquePickup = (UniquePickup)_createPickupInfoUniquePickupField.GetValue(boxed);
                if (IsTemporaryPickup(uniquePickup))
                {
                    return true;
                }
            }

            if (_createPickupInfoPickupIndexField != null)
            {
                var pickupIndex = (PickupIndex)_createPickupInfoPickupIndexField.GetValue(boxed);
                return IsTemporaryPickup(pickupIndex);
            }

            return false;
        }

        private static void TryDisableCommandForCreatePickup(ref CreatePickupInfo createPickupInfo)
        {
            EnsureCreatePickupInfoFields();
            if (_createPickupInfoCommandBoolField == null)
            {
                return;
            }

            var boxed = (object)createPickupInfo;
            _createPickupInfoCommandBoolField.SetValue(boxed, false);
            createPickupInfo = (CreatePickupInfo)boxed;
        }

        private static void EnsureCreatePickupInfoFields()
        {
            if (_createPickupInfoFieldsInitialized)
            {
                return;
            }

            _createPickupInfoFieldsInitialized = true;

            var fields = typeof(CreatePickupInfo).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var field in fields)
            {
                if (_createPickupInfoUniquePickupField == null && field.FieldType == typeof(UniquePickup))
                {
                    _createPickupInfoUniquePickupField = field;
                    continue;
                }

                if (_createPickupInfoPickupIndexField == null && field.FieldType == typeof(PickupIndex) && field.Name.IndexOf("pickup", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _createPickupInfoPickupIndexField = field;
                    continue;
                }

                if (_createPickupInfoCommandBoolField == null && field.FieldType == typeof(bool) && field.Name.IndexOf("command", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    _createPickupInfoCommandBoolField = field;
                }
            }
        }

    }
}
