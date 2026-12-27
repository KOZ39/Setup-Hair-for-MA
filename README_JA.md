# Setup Hair for MA

[English](README.md) | [한국어](README_KO.md) | 日本語

> VRChatアバターの髪型と衣装、MA Mesh Settingsを設定する、非公式のModular Avatarメニューです。

## 主な機能

- MA Bone Proxyで髪型をアバターの頭に取り付け
- NeckまたはHeadボーンを縮小したアバターでは「スケールを合わせる」を有効化
- Modular AvatarのSetup Outfitで衣装を設定
- 髪型のPhysBoneに、届く範囲の胴体・上腕のコライダーを自動追加（実験的）
- Bodyメッシュを基準にMA Mesh Settingsを追加

## 動作環境

- Unity 2022.3.22f1
- [Modular Avatar](https://modular-avatar.nadena.dev/) 1.17.0+

## インストール

[VPMリポジトリ](https://koz39.github.io/vpm-listing/)で「Add to VCC」を押してリポジトリを追加した後、VCCまたはALCOMのプロジェクトの管理画面でSetup Hair for MAパッケージを追加します。

## 使い方

### Setup Hair or Outfit

1. 髪型または衣装のプレハブをアバターの中に配置します。
2. ヒエラルキーでプレハブを右クリックし、Modular Avatar > Setup Hair or Outfit を選択します。
3. 設定できない髪型や頭に追従しないオブジェクトがある場合は、ウィンドウに表示されます。衣装のエラーはSetup Outfitのウィンドウに表示されます。

### Setup Mesh Settings

1. ヒエラルキーでアバターのルートを右クリックし、Modular Avatar > Setup Mesh Settings を選択します。
2. アバターのルートにMA Mesh Settingsが追加されます。すでにあるアバターはスキップします。

## 注意事項

### 髪型と衣装

- Humanoid Animatorがあるか、Armature直下にHipsボーンがあるオブジェクトは衣装として設定されます。
- 髪型は、Armature直下のHeadまたはHairボーンにMA Bone Proxyが追加されます。どちらもない場合は、PhysBoneコライダー以外のオブジェクトが1つだけであれば、そのオブジェクトを使用します。
- Armature直下のPhysBoneコライダーは、最も近いアバターのボーンに追従します。それ以外のオブジェクトはアバターのボーンに追従しません。
- Armature直下より深いボーンのMA Bone Proxyですでに頭に追従する髪型は、そのMA Bone Proxyをそのまま使用します。

### コライダーの自動追加

- PhysBoneの長さを基準にコライダーを選ぶため、結果を確認し、必要に応じて手動で調整してください。
- アバターにすでにあるコライダーのみを使用し、コライダーが設定されているPhysBoneはスキップします。
- 上部メニューの Tools > Setup Hair for MA > Auto-Add PhysBone Colliders (Experimental) で有効・無効を切り替えられます。
- Collider Fitterがあるプロジェクトでは無効になります。以前に自動追加したコライダーは、Setup Hair or Outfitをもう一度実行すると削除されます。

### Mesh Settings

- Anchor Overrideとルートボーンは、アバターのルート直下にあるBodyメッシュの値を使用します。Bodyメッシュがないか値が空の場合はHipsを使用します。
- Boundsは、Bodyメッシュにルートボーンがあり、Extentsがすべて1以上の場合はBodyメッシュの値を使用し、それ以外ではExtentsが1のデフォルト値を使用します。
