public class ParameterDemo
{
    public void Increase(ref int value) => value += 10;

    public void GetFullName(out string fullName) => fullName = "Rupen Magar";

    public int SumAll(params int[] nums)
    {
        int result = 0;
        foreach (int n in nums)
            result += n;

        return result;
    }
}