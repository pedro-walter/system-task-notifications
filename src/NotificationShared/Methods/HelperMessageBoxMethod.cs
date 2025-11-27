namespace NotificationShared.Methods;

public class HelperMessageBoxMethod : HelperProcessMethodBase
{
    public override string MethodName => "helper-msgbox";
    public override string Description => "MessageBox via CreateProcessAsUser helper";
    protected override string HelperArguments => "--mode msgbox";
}

public class HelperWinFormsMethod : HelperProcessMethodBase
{
    public override string MethodName => "helper-winforms";
    public override string Description => "WinForms dialog via CreateProcessAsUser helper";
    protected override string HelperArguments => "--mode winforms";
}

public class HelperWpfMethod : HelperProcessMethodBase
{
    public override string MethodName => "helper-wpf";
    public override string Description => "WPF window via CreateProcessAsUser helper";
    protected override string HelperArguments => "--mode wpf";
}

public class HelperToastMethod : HelperProcessMethodBase
{
    public override string MethodName => "helper-toast";
    public override string Description => "Toast notification via CreateProcessAsUser helper";
    protected override string HelperArguments => "--mode toast";
}
