# コーディングルール

このプロジェクトでコードを書くときの決まりです。
機械でチェックできる部分は `.editorconfig` に設定してあり、Visual Studio が警告や自動整形で教えてくれます。
コードの整形は、保存時に ReSharper の Full Cleanup で行います。

基本方針は **Microsoft 公式の C# の慣習に合わせる** ことです。
公式ドキュメントやサンプルと同じ書き方になるので、覚えることが少なく、調べたコードとの違いで迷いません。

## ファイルの形式

| 項目 | 決まり |
|---|---|
| 文字コード | UTF-8 |
| 改行コード | LF |
| インデント | 半角スペース4つ（XML、JSON、XAML は2つ） |
| ファイルの最後 | 改行で終える |
| 行末の空白 | 削除する |

## 名前の付け方

| 対象 | 形 | 例 |
|---|---|---|
| クラス・構造体・列挙体 | PascalCase | `EditorState` |
| インターフェース | `I` + PascalCase | `IAddon` |
| メソッド・プロパティ・イベント | PascalCase | `Save()`、`FilePath` |
| 列挙体の項目 | PascalCase | `Modified` |
| 非同期メソッド | 末尾に `Async` | `LoadAsync()` |
| 定数 | PascalCase | `MaxLength` |
| private フィールド | `_` + camelCase | `_filePath` |
| 引数・ローカル変数 | camelCase | `fileName` |

## 書き方

### ファイルと namespace

- 1つのファイルに型は1つだけ書き、ファイル名と型名をそろえる。
- namespace はファイルスコープで書く。

```csharp
namespace Notepad.Core;

public class EditorState
{
}
```

### using

- ファイルの先頭（namespace の外）に書く。
- `System` 系を先頭に並べる。
- 使っていない using は消す。

### 波括弧

- `if`、`for`、`foreach`、`while` などは、中身が1行でも `{ }` を付ける。
- `{` は常に次の行に置く。

```csharp
// ○
if (text is null)
{
    return;
}

// ×
if (text is null) return;
```

### var

右辺を見て型が分かるときだけ `var` を使います。
「型名を1回だけ書く」「型が見えない書き方はしない」の両方を満たすためです。

```csharp
// ○ 右辺に型名が見えるので var
var notes = new List<string>();
var editor = (EditorState)sender;

// ○ 右辺から型が分からないので、型を明示する
string title = document.Title;
Note note = Load();

// ○ 基本の型（int、string、bool など）は var を使わない
int count = 0;
for (int i = 0; i < lines.Count; i++)
{
}

// ○ foreach の変数は型を明示する
foreach (string line in lines)
{
}

// ○ フィールドは var が使えないので new() で型名を省略する
private readonly List<string> _notes = new();
```

### その他

- `this.` は付けない（フィールドは `_` で始まるので区別できる）。
- `Int32` や `String` ではなく、`int` や `string` と書く。
- `private` などのアクセス修飾子は省略しない。
- クラスのメンバーは、フィールド → イベント → コンストラクター → プロパティ → メソッドの順に並べる。

## コメント

- 文体は「である調」で統一する。
- 句点「。」の付け方
  - 名詞で終わる場合は付けない（例：「テキスト本文」「値が null の場合」）。
  - 述語で終わる場合は付ける（例：「〜を取得する。」「〜ことはない。」）。
  - 2文以上ある場合は、名詞で終わる文も含めてすべてに付ける。

### XML コメント

- **すべてのメンバーに付ける**（public だけでなく private も）。
- 書く内容
  - `<summary>`：何をするものか
  - `<param>`：各引数の意味
  - `<returns>`：戻り値の意味
  - `<exception>`：発生することが明らかな例外と、その条件
  - `<remarks>`：使い方の注意など、追加の説明が必要なとき
- 列挙体は、各項目にも `<summary>` を付ける。
- `<inheritdoc/>` は、自作のインターフェースや基底クラスから説明を引き継ぐときだけ使う。
  .NET 標準の型から引き継ぐと、説明が英語で表示されて分かりにくくなるため、日本語で書く。

public なメンバーにコメントがないとビルドエラーになります（`Directory.Build.props` の設定）。
private はコンパイラがチェックしないので、このルールとして守ります。

XML コメントは DocFX でドキュメントを生成するときの元になります。

### 普通のコメント（`//`）

- 見て分からない箇所にだけ書く。
  - 書く：なぜこうしているのか、意外な動き、回避策
  - 書かない：コードを読めば分かること
- コメントは日本語で書く。

```csharp
// ○ 理由が書いてある
// 保存中に本文が変わることがあるので、先に内容を確定させておく
string snapshot = _editor.Text;

// × 見れば分かる
// カウントを1増やす
count++;
```

## スレッド

- 画面に表示される状態（EditorState など）は、UI スレッドからだけ変更する。
- 重い処理は `await Task.Run(...)` で別スレッドに出し、結果を受け取ってから UI スレッドで状態を変更する。
- 状態のクラスは、スレッドセーフにしない（lock は使わない）。

## テスト

- テストのメソッド名は日本語で、`対象_条件_結果` の形にする（例：`Text_nullを設定_ArgumentNullExceptionが発生する`）。
- テストのコードには XML コメントを付けない。メソッド名で内容が分かるようにし、DocFX のドキュメントにも載せない。
- 名前が長くなりすぎる場合は、1つのテストで確かめる内容を減らし、テストを分ける。

## アドオンとの約束事（Notepad.Addons.Abstractions）

- メンバーは追加だけにする。変更・削除はしない。
- `IAddon` はアドオンが実装するため、メンバーを追加するときは既定の実装（何もしない中身）を必ず書く。
  書かないと、既存のアドオンがすべてビルドできなくなる。

## Git

- ビルドが通る状態でだけコミットする。
- 意味のまとまりを1つ終えたらコミットする。
- メッセージは日本語で、何をしたかを1行で書く。
