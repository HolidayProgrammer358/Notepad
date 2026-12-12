# 設計メモ

このプロジェクトの目的、決めたこととその理由、現在の進み具合をまとめたもの。
コードの書き方の決まりは [coding-rules.md](coding-rules.md) を参照。

新しく作業を始めるときは、このファイルと coding-rules.md を読めば続きから再開できるようにしておく。
大きな決定をしたら、このファイルも更新する。

## 目的

- シンプルなメモ帳を土台に、便利ツールを「アドオン」として追加していけるアプリを作る。
- 自分で使うためのアプリ。ただし、長く使い続けられるものにする。
- 自分一人でメンテナンスを続けられるように、仕組みを理解しながら作る。

## 方針

- **依存は最小限にする。** 根幹（言語・UI フレームワーク・DB アクセス）以外は自作する。
- **後から変えにくいことだけを先に決める。** 後から変えられることは、必要になったときに決める。
- **画面ではなくデータ（状態）を主役にする。** WinForms のように画面の部品を直接書き換えず、状態を変えると画面がついてくる作りにする（データバインド・MVVM）。
- **一歩ずつ進める。** 一度に大量のコードを書かず、理解してから次に進む。

## 技術の選定

| 項目 | 選んだもの | 理由 |
|---|---|---|
| 言語・ランタイム | C# / .NET 11 | .NET 11 は STS だが、サポート終了は 2028年11月14日で LTS の .NET 10 と同じ日。毎年11月にメジャーバージョンを上げる。 |
| UI | WPF | Windows だけで使うため。日本語の情報が多く、データバインド・MVVM を学びやすい。最初は Avalonia を検討したが、ライセンスの体系が分かりにくいため WPF に変更した。 |
| DB アクセス（予定） | Microsoft.Data.Sqlite | Microsoft 製の軽量なライブラリ。ORM（EF Core）は使わず、SQL は手書きする。 |
| テスト | MSTest | Microsoft 製で、.NET SDK にテンプレートが入っている。テストのプロジェクトでしか使わない。 |
| 整形 | ReSharper の Full Cleanup | 保存時に実行する。`.editorconfig` の設定を読んで整形する。 |
| ドキュメント（予定） | DocFX | XML コメントからドキュメントを生成する。 |

自作するもの：変更通知の基底クラス（`ObservableObject`）、コマンドの仕組み、アドオンの仕組み、設定の保存、ログなど。
CommunityToolkit.Mvvm のようなライブラリは使わない。

## プロジェクトの構成

```
Notepad.slnx
├─ src/
│  ├─ Notepad.Addons.Abstractions/   アドオンとの約束事（インターフェースだけ）
│  ├─ Notepad.Core/                  状態とロジック（UI を一切知らない）
│  └─ Notepad.App/                   WPF の画面・起動処理
├─ addons/
│  └─ Notepad.Addons.WordCount/      サンプルのアドオン（未作成）
├─ tests/
│  └─ Notepad.Core.Tests/            Core のテスト
└─ docs/
   ├─ coding-rules.md
   └─ design-notes.md
```

### 依存の向き

```
App → Core → Abstractions ← Addons
Tests → Core
```

- 依存は一方通行にする。逆向きの参照は作らない。
- アドオンは Abstractions だけを参照する。本体の中身を変えても、アドオンは壊れない。
- Core と Abstractions は `net11.0`、App は `net11.0-windows` にする。Core を `windows` にしないことで、Core から WPF を使おうとするとビルドエラーになり、「Core は UI を知らない」ことが保証される。将来 UI を替える場合も Core はそのまま使える。
- addons の下のフォルダ分けは、アドオンが増えてから考える。ただし、アドオンは最初から本体とは別のプロジェクトにする。

## アドオンの仕組み

### 約束事（Notepad.Addons.Abstractions）

| インターフェース | 実装する側 | 役割 |
|---|---|---|
| `IAddon` | アドオン | アドオン本体。`Id`、`Name`、`Initialize(IAddonContext)` を持つ。 |
| `IAddonContext` | 本体 | 本体がアドオンに渡す窓口。本文の読み書き、ステータスバー項目の追加、コマンドの登録ができる。 |
| `IEditorState` | 本体 | 編集中の本文（`Text`）と、その変更通知（`TextChanged`）。 |
| `IStatusItem` | 本体 | ステータスバーの1項目。アドオンは `Text` に代入するだけでよい。 |

### 決めたこと

- **約束事は小さく始め、追加だけにする。** 変更・削除はしない。選択範囲やショートカットキーなどは、必要になったときに追加する。
- **`IAddon` にメンバーを追加するときは、既定の実装を必ず書く。** アドオンが実装するインターフェースなので、書かないと既存のアドオンがすべてビルドできなくなる。
- **アドオンに実装させる部分はできるだけ少なくする。** ステータスバー項目は、アドオンが実装するのではなく、本体が作って渡す形にした。
- **アドオンの失敗で本体を落とさない。** `Initialize` やコマンドの処理で例外が発生したら、本体が受け止めてログに記録し、起動を続ける。
- **コマンドの ID は `アドオンのID.コマンド名` の形にする**（例：`WordCount.Show`）。アプリ全体で重複させない。
- **アドオンの読み込みは、最初は同じソリューション内のプロジェクトとして行う。** 外部の DLL を動的に読み込む仕組み（`AssemblyLoadContext`）は、必要になったら作る。

## 状態と画面

- `ObservableObject`（`Notepad.Core.Mvvm`）：`INotifyPropertyChanged` を実装した自作の基底クラス。`SetProperty` で値を更新すると、変わったときだけ変更を通知する。
- `EditorState`（`Notepad.Core`）：`IEditorState` の実装。本文が変わると、画面向けの `PropertyChanged` とアドオン向けの `TextChanged` の両方を発生させる。アドオンに `PropertyChanged` を使わせないのは、プロパティ名の判定をさせずに済むようにするため。
- 状態のクラスはスレッドセーフにしない。UI スレッドからだけ変更し、重い処理は `await Task.Run(...)` で別スレッドに出してから、UI スレッドで状態を変更する。
- `MainWindow`（`Notepad.App`）：`EditorState` を `DataContext` に設定し、本文の入力欄とステータスバーをデータバインドでつなぐ。部品どうしは直接つながず、`EditorState` を通してつながる。
  - `EditorState` は今は `MainWindow` の中で作っている。アドオンにも渡す必要が出たら（ステップ6）、作る場所を `App` に移す。
  - ステータスバーの文字数（`Text.Length`）は仮の表示。ステップ6で文字数カウントのアドオンに置き換える。

## データの保存（予定）

- メモの本文は、ただのテキストファイル（.md）として保存する。アプリが壊れても中身が残り、Git や同期サービスでそのまま扱える。
- 設定は JSON ファイルに保存する（`System.Text.Json`）。
- DB（SQLite）を使う場合は、消しても作り直せるもの（検索用の索引やアドオンのデータなど）だけを置く。

## 開発の進め方

- 手順が決まっている作業は `main` に直接コミットする。
- うまくいくか分からないことを試すときや、大きめの機能を作るときは、ブランチを作り、終わったら `main` に取り込む。
- ビルドが通る状態でだけコミットし、意味のまとまりごとにコミットを分ける。区切りで GitHub（Private リポジトリ）に push する。
- 改行コードは `.gitattributes` で LF に統一している。

### 共通の設定（Directory.Build.props）

- `Nullable`、`ImplicitUsings` を有効にする。
- `GenerateDocumentationFile`：XML コメントを出力する（DocFX が使う）。テストのプロジェクトでは無効にしている。
- `WarningsAsErrors`：`CS1591`（公開メンバーの XML コメントがない）と `nullable` をエラーにする。
- `EnforceCodeStyleInBuild`：`.editorconfig` のスタイルのルールをビルド時にもチェックする。

## 道のりと現在地

- [x] ステップ1：ソリューションと共通設定、Git の準備、GitHub との連携
- [x] ステップ1.5：コーディングルール（`.editorconfig`、`coding-rules.md`、`.gitattributes`）
- [x] ステップ2：アドオンとの約束事（`IEditorState`、`IStatusItem`、`IAddonContext`、`IAddon`）
- [x] ステップ3：Core（`ObservableObject`、`EditorState`、テストのプロジェクトと `EditorState` のテスト）
- [x] ステップ4：App（WPF の画面を作り、`EditorState` とデータバインドでつなぐ。初めてブランチを使う）
- [ ] ステップ5：ファイルの保存・読み込み
- [ ] ステップ6：サンプルアドオン（文字数カウント）
- [ ] ステップ7：DocFX でドキュメントを生成

## 後で決めること

- `IAddonContext` の実装と、アドオンを読み込む仕組みの詳細（ステップ4〜6）
- コマンドの仕組みの詳細（メニュー・ショートカットキーとのつなぎ方）
- ログの出力先と形式
- 設定ファイルの置き場所
- DocFX の構成（API ドキュメントと docs フォルダの記事の載せ方）
- 改行コードの扱い（WPF の `TextBox` は改行を CRLF で入れる。保存するときに LF にそろえる方法）（ステップ5）
- 「文字数」の数え方（`string.Length` は UTF-16 の単位で数えるため、改行は2、絵文字は2になる）（ステップ6）
