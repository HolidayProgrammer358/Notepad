namespace Notepad.Core.Tests;

[TestClass]
public sealed class EditorStateTests
{
    [TestMethod]
    public void Text_初期状態_空文字()
    {
        var editor = new EditorState();

        Assert.AreEqual(string.Empty, editor.Text);
    }

    [TestMethod]
    public void Text_nullを設定_ArgumentNullExceptionが発生する()
    {
        var editor = new EditorState();

        // null! は「null を渡すのはわざと」とコンパイラに伝える書き方
        // null を渡し時の動きを確かめるため
        Assert.ThrowsExactly<ArgumentNullException>(() => editor.Text = null!);
    }

    [TestMethod]
    public void Text_値を変更_TextChangedが発生する()
    {
        var editor = new EditorState();
        int count = 0;
        editor.TextChanged += (_, _) => count++;

        editor.Text = "abc";

        Assert.AreEqual(1, count);
    }

    [TestMethod]
    public void Text_同じ値を設定_TextChangedが発生しない()
    {
        var editor = new EditorState { Text = "abc" };
        int count = 0;
        editor.TextChanged += (_, _) => count++;

        editor.Text = "abc";

        Assert.AreEqual(0, count);
    }

    [TestMethod]
    public void Text_値を変更_PropertyChangedが発生する()
    {
        var editor = new EditorState();
        string? changedName = null;
        editor.PropertyChanged += (_, e) => changedName = e.PropertyName;

        editor.Text = "abc";

        Assert.AreEqual(nameof(EditorState.Text), changedName);
    }
}
