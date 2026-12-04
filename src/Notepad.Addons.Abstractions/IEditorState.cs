namespace Notepad.Addons.Abstractions;

/// <summary>
/// エディタで編集中の文章の状態を表すインターフェース
/// </summary>
/// <remarks>
/// <para>
/// アドオンは、このインタフェースを通してだけ本文を読み書きする。
/// 実装は本体が提供するので、アドオン側で実装する必要はない。
/// </para>
/// <para>
/// メンバーには UI スレッドからアクセスする。
/// <see cref="TextChanged"/> イベントも UI スレッドで発生する。
/// </para>
/// </remarks>
public interface IEditorState
{
    /// <summary>
    /// 編集中の本文を取得または設定する。
    /// </summary>
    /// <value>
    /// 本文の文字列。文章が空のときは空文字で、<see langword="null"/> になることはない。
    /// </value>
    /// <exception cref="ArgumentNullException">
    /// 設定する値が <see langword="null"/> の場合
    /// </exception>
    public string Text { get; set; }

    /// <summary>
    /// <see cref="Text"/> が変更されたときに発生するイベント
    /// </summary>
    /// <remarks>
    /// ユーザー入力による変更と、<see cref="Text"/> への設定による変更のどちらでも発生する。
    /// </remarks>
    public event EventHandler? TextChanged;
}
