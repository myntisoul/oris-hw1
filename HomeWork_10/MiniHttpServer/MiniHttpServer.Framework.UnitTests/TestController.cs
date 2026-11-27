using oris_hw1.framework.core;

public class TestController
{
    [Authorize]
    public void ProtectedMethod() { }

    public void PublicMethod() { }
}
