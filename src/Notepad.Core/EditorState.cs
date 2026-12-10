using Notepad.Addons.Abstractions;
using Notepad.Core.Mvvm;

namespace Notepad.Core;

/// <summary>
/// エディタで編集中の文章の状態を保持するクラス
/// </summary>
/// <remarks>
/// <para>
/// 画面はこのクラスの <see cref="Text" /> をデータバインドで表示・更新する。
/// アドオンには <see cref="IEditorState" /> として渡す。
/// </para>
/// <para>
/// 本文が変わると、画面向けの <see cref="ObservableObject.PropertyChanged" /> と、
/// アドオン向けの <see cref="TextChanged" /> の両方が発生する。
/// </para>
/// <para>
/// スレッドセーフではないため、UI スレッドからだけアクセスすること。
/// </para>
/// </remarks>
public sealed class EditorState : ObservableObject, IEditorState
{
    /// <summary>
    /// テキスト本文
    /// </summary>
    private string _text = string.Empty;

    /// <summary>
    /// <see cref="Text" /> が変更されたときに発生するイベント
    /// </summary>
    /// <remarks>
    /// 今と同じ値を <see cref="Text" /> に設定した場合は発生しない。
    /// </remarks>
    public event EventHandler? TextChanged;

    /// <summary>
    /// 編集中の本文を取得または設定する。
    /// </summary>
    /// <value>
    /// 本文の文字列。初期値は空文字で、<see langword="null" /> になることはない。
    /// </value>
    /// <exception cref="ArgumentNullException">
    /// 設定する値が <see langword="null" /> の場合
    /// </exception>
    public string Text
    {
        get => _text;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            if (SetProperty(ref _text, value))
            {
                TextChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
