using Microsoft.VisualStudio.TestTools.UnitTesting;
using CPW211_UnitTestStarterCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPW211_UnitTestStarterCode.Tests;

[TestClass()]
public class SimpleMathTests
{
    [TestMethod]
    [DataRow(5, 10)]
    [DataRow(0, 100)]
    [DataRow(-1, -10)]
    [DataRow(0, -0)]
    public void Add_TwoNumbers_ReturnsSum(double num1, double num2)
    {
        double expected = num1 + num2;
        double actual = SimpleMath.Add(num1, num2);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        Assert.AreEqual(6, SimpleMath.Multiply(2, 3));
        Assert.AreEqual(0, SimpleMath.Multiply(0, 100));
        Assert.AreEqual(-15, SimpleMath.Multiply(-3, 5));
    }

    [TestMethod]
    public void Divide_DenominatorZero_ThrowsArgumentException()
    {
        Assert.ThrowsException<DivideByZeroException>(() => SimpleMath.Divide(10, 0));
    }

    [TestMethod]
    [DataRow(10, 2)]
    [DataRow(-10, 2)]
    [DataRow(0, 1)]
    public void Divide_ValidNumbers_ReturnsQuotient(double numerator, double denominator)
    {
        double expected = numerator / denominator;
        double actual = SimpleMath.Divide(numerator, denominator);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [DataRow(10, 5)]
    [DataRow(-10, -5)]
    [DataRow(0, 0)]
    public void Subtract_TwoNumbers_ReturnsDifference(double num1, double num2)
    {
        double expected = num1 - num2;
        double actual = SimpleMath.Subtract(num1, num2);
        Assert.AreEqual(expected, actual);
    }
}