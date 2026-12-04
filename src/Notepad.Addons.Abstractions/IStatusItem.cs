namespace Notepad.Addons.Abstractions;

/// <summary>
/// ステータスバーに表示される1つの項目を表すインターフェス
/// </summary>
/// <remarks>
/// <para>
/// インスタンスは本体が作成し、<see cref="IAddonContext.AddStatusItem"/> の戻り値としてアドオンに渡します。
/// アドオンは表示したい文字列を <see cref="Text"/> に設定するだけで、画面への反映は本体が行います。
/// </para>
/// <para>
/// メンバーには UI スレッドからアクセスする。
/// </para>
/// </remarks>
public interface IStatusItem
{
    /// <summary>
    /// ステータスバーに表示する文字列を取得または設定する。
    /// </summary>
    /// <value>
    /// 表示する文字列。初期値は空文字列で、空のときは何も表示されない。
    /// <see langword="null"/> になることはない。
    /// </value>
    /// <exception cref="ArgumentNullException">
    /// 設定する値が <see langword="null"/> の場合
    /// </exception>
    public string Text { get; set; }
}
