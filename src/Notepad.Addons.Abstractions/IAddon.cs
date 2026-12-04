namespace Notepad.Addons.Abstractions;

/// <summary>
/// アドオンを表すインターフェース
/// </summary>
/// <remarks>
/// <para>
/// アドオンを作るには、このインタフェースを実装したクラスを 1 つ用意する。
/// 本体起動時にそのクラスのインスタンスを作り、<see cref="Initialize"/> を呼び出す。
/// </para>
/// <para>
/// 実装するくらすにｈ、引数のない public なコンストラクタが必要
/// </para>
/// </remarks>
public interface IAddon
{
    /// <summary>
    /// アドオンを識別する文字列を取得する。
    /// </summary>
    /// <value>
    /// 英数字だけで書いた、ほかのアドオンと重複しない文字列（例：<c>WordCount</c>）。
    /// コマンドのIDの先頭部分にも使う。
    /// </value>
    public string Id { get; }

    /// <summary>
    /// 画面に表示するアドオンの名前を取得する。
    /// </summary>
    /// <value>アドオンの名前（例：<c>文字数カウント</c>）。</value>
    public string Name { get; }

    /// <summary>
    /// アドオンを初期化する。
    /// </summary>
    /// <param name="context">本体が提供する機能の窓口</param>
    /// <remarks>
    /// <para>
    /// コマンドの登録やステータスバー項目の追加など、アドオンの準備はここで行う。
    /// 本体はこのメソッドを、アプリの起動中に1回だけ呼び出す。
    /// </para>
    /// <para>
    /// このメソッドで例外が発生した場合、本体はそのアドオンを無効にしてログに記録し、起動を続ける。
    /// </para>
    /// </remarks>
    public void Initialize(IAddonContext context);


}
