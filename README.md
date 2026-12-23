# Geodesic Automata

<p align="center">
  <img src=".github/images/geodesic-cellular-automata.gif" width="800">
</p>

`Geodesic Automata` は、正20面体の細分化とその双対（Dual）によって生成される**ジオデシック球（サッカーボール状の五角形・六角形タイル構造）**の上で展開される、3Dセル・オートマトンシミュレーション作品です。

平面のグリッドではなく球体表面を離散空間として扱い、隣接するトポロジー関係に基づいたパターンの遷移や、Pythonのカラーマップ（Matplotlib風）を用いたダイナミックな色彩の変化をリアルタイムに楽しむことができます。

## Play Now

👉 https://ganesha-shiisa.github.io/geodesic-cellular-automata/

## 主な機能 (Features)

- **ジオデシック・デュアルグリッド生成 (Geodesic Grid)**:
  - 正20面体（Icosahedron）の細分化と球面投影、その双対（Dual）幾何から、12個の五角形と多数の六角形からなる滑らかな球面パネルメッシュをプロシージャル生成。
  - 三角形エッジ構造からパネル同士の正確なトポロジー的隣接関係（周りのパネルID）を自動抽出。
- **球面セル・オートマトン (Cellular Automata on Sphere)**:
  - 球面上の各パネルを1つのセルとして扱い、周囲のパネル状態（State）を読み取って周期的に次状態へ遷移。
  - 平面グリッドとは異なり端が存在しない閉じた球面境界ならではの循環パターン。
- **球面オービットカメラ (`SphericalOrbitCamera`)**:
  - クォータニオンによるローカル軸回転を採用し、真上（北極）・真下（南極）を通過してもジンバルロックや角度制限なく全方位に周回可能。
  - マウス右ドラッグ・矢印キーでの周回、マウスホイールでのズーム、撮影用の自動移動 (`isAutoMove`) に対応。

## 操作方法 (Controls)

| 操作                       | 割り当て                             | 説明                                                 |
| :------------------------- | :----------------------------------- | :--------------------------------------------------- |
| **球面カメラ回転 (Orbit)** | マウス右ドラッグ / 矢印キー (`↑↓←→`) | 中心を注視したまま、角度制限なく球面上を周回します。 |
| **カメラズーム (Orbit)**   | マウスホイール                       | 球体中心からのカメラ距離（半径）を調整します。       |

## プロジェクトのセットアップ (Getting Started)

1. **リポジトリのクローン**:
   ```bash
   git clone https://github.com/ganesha-shiisa/geodesic-automata.git
   ```
2. **Unity で開く**:
   - Unity Hub を起動し、`Unity 6` (`6000.6.8f1`, Universal Render Pipeline / URP, Input System `1.20.1`) でプロジェクトを追加して開きます。
3. **メインシーンを開いて再生**:
   - `Assets/Scenes/GeodesicAutomataScene.unity` を開きます。
   - **Play（再生）ボタンを押す**と、スクリプトが自動的にジオデシック球を生成し、セル・オートマトンが開始されます。

> [!NOTE]
> シーンファイル保存時やGitコミット時は、シーン肥大化を防ぐため、`GeodesicGrid` のインスペクターメニューから **`Clear All Panels (For Git Commit / Clean Scene)`** を実行して保存することを推奨します（再生時に自動生成されます）。

---

## ライセンス (License)

[MIT License](LICENSE)

## 作者 (Author)

- **GaneshaShiisa** - [GitHub Profile](https://github.com/ganesha-shiisa)
