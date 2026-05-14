using System.Reflection;
using MyTakeProject.EntityModels;
namespace MyTakeProject.UnitTests;

public class EntityModelTests
{
    [Fact]
    public void DataBaseConnectTest()
    {
        using MyTakeProjectContext db = new();
        Assert.True(db.Database.CanConnect());
    }
    [Fact]
    public void CategoryCountTests()
    {
        using MyTakeProjectContext db = new();
        int expectedCount = 3;
        int actual = db.ProductCategories.Count();
        Assert.Equal(expectedCount, actual);
    }

    [Fact]
    public void ProductId()
    {
        using MyTakeProjectContext db = new();
        int expectedId = 1;
        int actualId = db.Products.First().Id;
        Assert.Equal(expectedId, actualId);
    }
}
