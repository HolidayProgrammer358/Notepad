namespace Notepad.Addons.Abstractions;

/// <summary>
/// 本体がアドオンに提供する機能の窓口を表すインターフェース
/// </summary>
/// <remarks>
/// <para>
/// インスタンスは本体が作成し、<see cref="IAddon.Initialize"/> の引数としてアドオンに渡す。
/// アドオンは受け取ったインスタンスを保持して、初期化後も使い続けることができる。
/// </para>
/// <para>
/// メンバーには UI スレッドからアクセスする。
/// </para>
/// </remarks>
public interface IAddonContext
{
    /// <summary>
    /// 編集中の文章の状態を取得する。
    /// </summary>
    /// <value>
    /// 編集中の文章の状態。アプリ起動中は常に同じインスタンスで、<see langword="null"/> になることはない。
    /// </value>
    public IEditorState Editor { get; }

    /// <summary>
    /// ステータスバーに新しい項目を追加する。
    /// </summary>
    /// <returns>
    /// 追加された項目
    /// <see cref="IStatusItem.Text"/> に文字列を追加すると、ステータスバーに表示される。
    /// </returns>
    public IStatusItem AddStatusItem();

    /// <summary>
    /// メニューなどから実行できるコマンドを登録する。
    /// </summary>
    /// <param name="id">
    /// コマンドを識別する文字列。アプリ全体で重複しないように、
    /// <c>アドオンのID.コマンド名</c> の形にする（例：<c>WordCount.Show</c>）。
    /// </param>
    /// <param name="title">メニューなどに表示するコマンドの名前</param>
    /// <param name="execute">コマンドが実行されたときに呼び出される処理</param>
    /// <remarks>
    /// <paramref name="execute"/> の中で例外が発生しても、アプリは終了しない。
    /// 例外は本体が受け止めて、ログに記録する。
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="id"/>、<paramref name="title"/>、<paramref name="execute"/> のいずれかが <see langword="null"/> の場合。
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="id"/> または <paramref name="title"/> が空文字列か、空白文字だけの場合。
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// 同じ <paramref name="id"/> のコマンドが、すでに登録されている場合。
    /// </exception>
    public void RegisterCommand(string id, string title, Action execute);
}
