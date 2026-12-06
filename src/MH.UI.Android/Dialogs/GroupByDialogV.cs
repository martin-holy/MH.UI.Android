using Android.Content;
using Android.Views;
using Android.Widget;
using MH.UI.Android.Binding;
using MH.UI.Android.Controls;
using MH.UI.Android.Controls.Hosts.TreeViewHost;
using MH.UI.Android.Extensions;
using MH.UI.Android.Utils;
using MH.UI.Controls;
using MH.UI.Dialogs;
using MH.Utils.Disposables;

namespace MH.UI.Android.Dialogs;

public sealed class GroupByDialogV : LinearLayout {
  public GroupByDialogV(Context context, GroupByDialog dataContext, BindingScope bindings) : base(context) {
    Orientation = Orientation.Vertical;
    SetPadding(0, 0, 0, DisplayU.DpToPx(10));
    SetGravity(GravityFlags.CenterVertical);

    var tree = new TreeViewHost(context, dataContext.TreeView, null);

    var groupMode = new RadioGroup(context) { Orientation = Orientation.Horizontal };
    groupMode.SetPadding(DimensU.Spacing);
    groupMode.AddView(new RadioButton(context) { Text = dataContext.TxtIsGroupBy });
    groupMode.AddView(new RadioButton(context) { Text = dataContext.TxtIsThenBy });
    groupMode.BindChecked(dataContext, nameof(GroupByDialog.GroupMode), x => x.GroupMode,
      (s, v) => s.GroupMode = v, [GroupMode.GroupBy, GroupMode.ThenBy], bindings);

    var recursive = new CheckBox(context) { Text = dataContext.TxtIsRecursive }
      .BindChecked(dataContext, nameof(GroupByDialog.IsRecursive), x => x.IsRecursive, (s, v) => s.IsRecursive = v, bindings);

    AddView(tree, LPU.Linear(LPU.Match, DisplayU.DpToPx(300), 1f));
    AddView(groupMode, LPU.LinearWrap());
    AddView(recursive, LPU.LinearWrap());
  }
}