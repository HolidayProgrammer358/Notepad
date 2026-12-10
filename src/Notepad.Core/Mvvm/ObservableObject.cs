using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Notepad.Core.Mvvm;

/// <summary>
/// プロパティの値が変わったことを通知できるオブジェクトの基底クラス
/// </summary>
/// <remarks>
/// 画面はデータバインドで、このクラスを継承したオブジェクトのプロパティを表示する。
/// プロパティの値を <see cref="SetProperty{T}(ref T, T, string?)" /> で更新すると、
/// <see cref="PropertyChanged" /> イベントが発生し、画面が自動で更新される。
/// </remarks>
public abstract class ObservableObject : INotifyPropertyChanged
{
    /// <summary>
    /// プロパティの値が変わったときに発生します。
    /// </summary>
    /// <remarks>
    /// 画面のデータバインドは、このイベントを受け取って表示を更新します。
    /// イベント引数の <see cref="PropertyChangedEventArgs.PropertyName" /> に、変わったプロパティの名前が入る。
    /// </remarks>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// フィールドの値を更新し、値が変わった場合は変更を通知する。
    /// </summary>
    /// <typeparam name="T">プロパティの型</typeparam>
    /// <param name="field">値を保持しているフィールド</param>
    /// <param name="value">新しい値</param>
    /// <param name="propertyName">
    /// 変更されたプロパティの名前。
    /// 省略すると、呼び出し元のプロパティの名前がコンパイラによって自動で渡される。
    /// </param>
    /// <returns>
    /// 値が変わった場合は <see langword="true" />。
    /// 新しい値が今の値と同じだったため、何もしなかった場合は <see langword="false" />。
    /// </returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>
    /// <see cref="PropertyChanged" /> イベントを発生させる。
    /// </summary>
    /// <param name="propertyName">
    /// 変更されたプロパティの名前。
    /// 省略すると、呼び出し元のプロパティの名前がコンパイラによって自動で渡される。
    /// </param>
    /// <remarks>
    /// ほかのプロパティから計算される値など、<see cref="SetProperty{T}(ref T, T, string?)" /> を通らずに
    /// 値が変わるプロパティの変更を知らせるときに使う。
    /// </remarks>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
