using Xunit;
using Ch06Equipment;

namespace Ch06Equipment.Tests;

public class ExerciseTests
{
    [Theory]
    [InlineData(-1, 0, 0, 0)]
    [InlineData(0, 0, 0, 0)]
    [InlineData(1, 5, 12, 40)]
    [InlineData(2, 10, 18, 40)]
    [InlineData(3, 15, 24, 60)]
    [InlineData(4, 20, 30, 80)]
    public void RentalCosts_DispatchesEachTariffThroughParent(int days, int ordinary, int camera, int projector)
    {
        Equipment[] equipment = { new Equipment("E"), new Camera("C", 24), new Projector("P", 3500) };
        Assert.Equal(new[] { (decimal)ordinary, camera, projector }, equipment.Select(item => item.GetRentalCost(days)));
        Assert.Equal(new[] { 5m, 12m, 20m }, equipment.Select(item => item.DailyRate));
    }
    [Theory]
    [InlineData(-1, false)]
    [InlineData(23, false)]
    [InlineData(24, true)]
    [InlineData(25, true)]
    public void CameraThreshold(int pixels, bool poster)
    {
        var camera = new Camera("C", pixels);
        Assert.Equal(Math.Max(0, pixels), camera.Megapixels);
        Assert.Equal(poster, camera.CanPrintPoster());
    }
    [Theory]
    [InlineData(-1, false)]
    [InlineData(2999, false)]
    [InlineData(3000, true)]
    [InlineData(3500, true)]
    public void ProjectorThreshold(int lumens, bool hall)
    {
        var projector = new Projector("P", lumens);
        Assert.Equal(Math.Max(0, lumens), projector.Lumens);
        Assert.Equal(hall, projector.IsSuitableForHall());
    }
    [Fact]
    public void DescriptionsDispatchThroughParentReferences()
    {
        Equipment[] equipment = { new Camera("C1", 24), new Projector("P1", 3500), new Equipment("E1") };
        Assert.Equal(new[] { "Equipment C1, camera 24 MP", "Equipment P1, projector 3500 lm", "Equipment E1" }, equipment.Select(item => item.GetDescription()));
        Assert.Equal(new[] { 12m, 20m, 5m }, equipment.Select(item => item.DailyRate));
    }

}
