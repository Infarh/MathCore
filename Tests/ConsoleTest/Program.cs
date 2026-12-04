
using MathCore.Extensions.Reflection;

var type = typeof(TestClass);
var method = type.GetMethod(nameof(TestClass.TestMethod));

var info = await type.GetXmlDocumentationAsync();


Console.WriteLine("End.");
return;

/// <summary>Тестовый комментарий</summary>
/// <remarks>Тестовый remarks</remarks>
/// <example>
/// <code>
/// <![CDATA[
/// var tc = new TestClass();
/// var y = tc.TestMethod(42, "123");
/// ]]>
/// </code>
/// </example>
internal class TestClass
{
    /// <summary>Тестовые даныне</summary>
    private readonly int _Data1;

    /// <summary>Тестовое событие</summary>
    public EventHandler TestEvent;

    /// <summary>Тестовый конструктор</summary>
    /// <param name="TestData">Тестовый параметр</param>
    public TestClass(int TestData) => _Data1 = TestData;

    /// <summary>Тестовый метод</summary>
    /// <param name="a">Параметр 1</param>
    /// <param name="b">Параметр 2</param>
    /// <returns>Возвращаемое значение</returns>
    /// <exception cref="ArgumentNullException">Тестовое исключение</exception>
    public int TestMethod(int a, string b)
    {
        if (b is null) throw new ArgumentNullException(nameof(b));
        return a + b.Length;
    }
}