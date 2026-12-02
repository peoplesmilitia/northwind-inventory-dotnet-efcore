namespace NorthwindTraders.Web.Models;

/// <summary>One line of a return: how many of a product on the order came back.</summary>
public record ReturnLine(int ProductId, int Quantity);
