public class PhoneScore
{
    public string Name;
    public double[] Criteria;
    public double Score;

    public PhoneScore() { }

    public PhoneScore(string name, double[] criteria)
    {
        Name = name;
        Criteria = criteria;
    }
}