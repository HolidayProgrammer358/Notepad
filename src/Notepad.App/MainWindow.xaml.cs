using System.Windows;
using Notepad.Core;

namespace Notepad.App;

/// <summary>
/// メモ帳のメインウィンドウ
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// 編集中の本文の状態
    /// </summary>
    private readonly EditorState _editorState = new();

    /// <summary>
    /// メインウィンドウを初期化する。
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        DataContext = _editorState;
    }
}
