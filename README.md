# Setup Hair for MA

English | [한국어](README_KO.md) | [日本語](README_JA.md)

> Unofficial Modular Avatar menus that set up hair, outfits and MA Mesh Settings on VRChat avatars.

## Features

- Attaches hair to the avatar's head with MA Bone Proxy
- Enables "Match scale" on avatars with a scaled-down Neck or Head bone
- Sets up outfits with Modular Avatar's Setup Outfit
- Automatically adds the torso and upper-arm colliders within reach to the hair's PhysBones (experimental)
- Adds MA Mesh Settings based on the Body mesh

## Requirements

- Unity 2022.3.22f1
- [Modular Avatar](https://modular-avatar.nadena.dev/) 1.17.0+

## Installation

Click "Add to VCC" on the [VPM listing](https://koz39.github.io/vpm-listing/) to add the repository, then open your project's Manage page in VCC or ALCOM and add the Setup Hair for MA package.

## How to Use

### Setup Hair or Outfit

1. Place the hair or outfit prefab inside your avatar.
2. Right-click the prefab in the Hierarchy and select Modular Avatar > Setup Hair or Outfit.
3. A window lists any hair that can't be set up and any objects that won't follow the head. Outfit errors appear in the Setup Outfit window.

### Setup Mesh Settings

1. Right-click the avatar root in the Hierarchy and select Modular Avatar > Setup Mesh Settings.
2. MA Mesh Settings is added to the avatar root. Avatars that already have it are skipped.

## Notes

### Hair and Outfits

- Objects with a Humanoid Animator or a Hips bone directly under the Armature are set up as outfits.
- For hair, MA Bone Proxy is added to the Head or Hair bone directly under the Armature. If there is neither, the only object other than PhysBone colliders is used.
- PhysBone colliders directly under the Armature follow the avatar's nearest bone. Other objects there do not follow the avatar's bones.
- Hair that already follows the head through MA Bone Proxy on a bone deeper than directly under the Armature keeps that MA Bone Proxy.

### Auto-Adding Colliders

- Colliders are picked by PhysBone length, so check the result and adjust them yourself if needed.
- Only colliders already on the avatar are used, and PhysBones that already have colliders are skipped.
- You can enable or disable it with Tools > Setup Hair for MA > Auto-Add PhysBone Colliders (Experimental) in the top menu.
- It is turned off in projects that have Collider Fitter. Run Setup Hair or Outfit again to remove colliders that were auto-added earlier.

### Mesh Settings

- Anchor Override and Root Bone take the values of the Body mesh directly under the avatar root. Hips is used if there is no Body mesh or a value is empty.
- Bounds take the Body mesh's value when it has a Root Bone and all of its extents are at least 1, and otherwise use the default extents of 1.
