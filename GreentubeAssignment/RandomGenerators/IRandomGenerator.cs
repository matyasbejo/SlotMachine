namespace GreentubeAssignment.RandomProviders
{
    public interface IRandomGenerator
    {
        int GetRandomInt(int minValueInclusive, int maxValueExclusive);
    }
}