using PharmacyReports;

namespace TP_pharmacy.Tests;

[TestFixture]
public class SalesReportCalculatorTests
{
    [Test]
    public void CalculatesRevenueAndSoldUnits()
    {
        var sales = new[]
        {
            new SaleRecord("Препарат A", "Категория", 2, 200m),
            new SaleRecord("Препарат B", "Категория", 1, 75m)
        };

        Assert.That(SalesReportCalculator.CalculateRevenue(sales), Is.EqualTo(275m));
        Assert.That(SalesReportCalculator.CalculateSoldItems(sales), Is.EqualTo(3));
    }

    [Test]
    public void FindsBestSellingProductAcrossReceipts()
    {
        var sales = new[]
        {
            new SaleRecord("Препарат A", "Категория", 2, 200m),
            new SaleRecord("Препарат A", "Категория", 3, 300m),
            new SaleRecord("Препарат B", "Категория", 4, 300m)
        };

        Assert.That(SalesReportCalculator.FindBestSellingProduct(sales)?.ProductName, Is.EqualTo("Препарат A"));
        Assert.That(SalesReportCalculator.FindBestSellingProduct(sales)?.Quantity, Is.EqualTo(5));
    }

    [Test]
    public void EmptySalesReturnZeroAndNoBestSeller()
    {
        Assert.That(SalesReportCalculator.CalculateRevenue([]), Is.Zero);
        Assert.That(SalesReportCalculator.CalculateSoldItems([]), Is.Zero);
        Assert.That(SalesReportCalculator.CalculateAverageCheck([]), Is.Zero);
        Assert.That(SalesReportCalculator.FindBestSellingProduct([]), Is.Null);
    }
}
