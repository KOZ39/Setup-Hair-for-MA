# Setup Hair for MA

English | [한국어](README_KO.md) | [日本語](README_JA.md)

> Unofficial Modular Avatar menus that set up hair, outfits and MA Mesh Settings on VRChat avatars.

## Requirements

- Unity 2022.3.22f1
- [Modular Avatar](https://modular-avatar.nadena.dev/)

## Installation

Click "Add to VCC" on the [VPM listing](https://koz39.github.io/vpm-listing/) to add the repository, then open your project's Manage page in VCC or ALCOM and add the Setup Hair for MA package.

## How to Use

### Setup Hair or Outfit

1. Place the hair or outfit prefab inside your avatar.
2. Right-click the prefab in the Hierarchy and select Modular Avatar > Setup Hair or Outfit.
3. MA Bone Proxy is added to the Head or Hair bone inside the hair prefab, and the hair follows the avatar's head.
   - If there is no Head or Hair bone, the only object directly under the Armature other than PhysBone colliders is used.
   - On avatars with a scaled-down Neck or Head bone, "Match scale" is enabled.
   - The hair's PhysBones get the torso and upper-arm colliders within their reach.
   - PhysBone colliders directly under the Armature follow the avatar's nearest bone.
   - Hair that already follows the head through MA Bone Proxy on a bone deeper than directly under the Armature keeps that MA Bone Proxy, and only its "Match scale" is enabled as above.
4. Outfit prefabs are set up with Modular Avatar's Setup Outfit.
5. A window lists any hair that can't be set up and any objects that won't follow the head. Outfit errors appear in the Setup Outfit window.

### Setup Mesh Settings

1. Right-click the avatar root in the Hierarchy and select Modular Avatar > Setup Mesh Settings.
2. MA Mesh Settings is added to the avatar root, with both Anchor Override Mode and Bounds Override Mode set to "Set".
   - Anchor Override and Root Bone take the values of the Body mesh directly under the avatar root. Hips is used if there is no Body mesh or a value is empty.
   - Bounds take the Body mesh's value when Root Bone comes from Body and all of the Body mesh's extents are at least 1, and otherwise keep the default extents of 1.
   - Avatars that already have MA Mesh Settings are skipped.

## Notes

- This is an unofficial tool that adds items to the Modular Avatar right-click menu.
- Objects with a Humanoid Animator or a Hips bone directly under the Armature are set up as outfits.
- Of the objects directly under the Armature, only the Head or Hair bone and PhysBone colliders follow the avatar's bones.
- Auto-adding colliders is experimental.
  - Colliders are picked by PhysBone length, so check the result and adjust them yourself if needed.
  - PhysBones that already have colliders are skipped.
  - Only the avatar's existing colliders are used and none are created, so nothing is added for avatars without torso or upper-arm colliders.
  - You can enable or disable it with Tools > Setup Hair for MA > Auto-Add PhysBone Colliders (Experimental) in the top menu.
  - It is turned off when Collider Fitter is in the project, because Collider Fitter connects the colliders.
