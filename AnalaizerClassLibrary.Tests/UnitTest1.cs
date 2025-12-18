using Microsoft.VisualStudio.TestTools.UnitTesting;
using AnalaizerClassLibrary;
using System.Reflection;

namespace AnalaizerClassLibrary.Tests
{
    [TestClass]
    public class FormatTests
    {
        private const string ERROR_START_SYMBOL = "&";
        private const int MAX_DEPTH_BRACKET = 3; 
        private const int MAX_COUNT_OPERANDS = 30; 
        private const int MAX_LENGHT_EXPRESSION = 65535; 

        private void SetExpression(string expression)
        {
            FieldInfo expressionField = typeof(AnalaizerClass).GetField("expression", BindingFlags.Public | BindingFlags.Static);

            if (expressionField != null)
            {
                expressionField.SetValue(null, expression);
            }
            else
            {
                Assert.Fail("Поле AnalaizerClass.expression не знайдено. Перевірте клас AnalaizerClass.");
            }
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_1")]
        public void Estimate_TestMaxOperands_Error08()
        {
            SetExpression("1+1+1+1+1+1+1+1+1+1+1+1+1+1+1+1");
            
            AnalaizerClass.expression = AnalaizerClass.ReplaceUnaryPlusMinus(AnalaizerClass.expression);
            string formatted = AnalaizerClass.Format(); 
            
            string actualErrorResult = AnalaizerClass.RunEstimate();
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 08"; 

            Assert.IsTrue(actualErrorResult.StartsWith(expectedErrorStart),
                $"Очікувана помилка {expectedErrorStart} для {MAX_COUNT_OPERANDS + 1} токенів, отримано: {actualErrorResult}");
        }


        [TestMethod]
        [TestCategory("Requirement_4_3_2")]
        public void CheckCurrency_TestMaxDepth_Correct()
        {
            SetExpression("(((1+2)+3)+4)");
            bool result = AnalaizerClass.CheckCurrency(); 
            Assert.IsTrue(result, $"Вираз з глибиною {MAX_DEPTH_BRACKET} має бути коректним (CheckCurrency).");
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_2")]
        public void CheckCurrency_TestMaxDepth_Error01()
        {

            SetExpression("((((1+2)+3)+4)+5)");
            bool result = AnalaizerClass.CheckCurrency();

            Assert.IsFalse(result, $"Вираз з глибиною {MAX_DEPTH_BRACKET + 1} має бути некоректним (CheckCurrency).");
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_3")]
        public void ReplaceUnaryPlusMinus_TestCorrectConversion()
        {
            string rawExpression = "-1+(-2)++3";
            string expected = "m1+(m2)+p3";

            string actual = AnalaizerClass.ReplaceUnaryPlusMinus(rawExpression);

            Assert.AreEqual(expected, actual, "Унарні оператори мають бути замінені на 'p' та 'm'.");
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_4")]
        public void Format_TestModulusConversion_Correct()
        {

            SetExpression("10 mod 3 / 2");

            string expectedResult = "10%3/2"; 
       
            AnalaizerClass.expression = AnalaizerClass.expression.Replace("mod", "%"); 

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult, "Оператор 'mod' повинен бути замінений на '%'.");
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_5")]
        public void Format_TestSpaces_Removed_Complex()
        {

            SetExpression(" ( 1 + 2 ) * ( 3 mod 1 ) ");
            string expectedResult = "(1+2)*(3%1)";

            AnalaizerClass.expression = AnalaizerClass.expression.Replace("mod", "%"); 

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult, "Всі пропуски мають бути видалені, 'mod' замінений.");
        }
        
        [TestMethod]
        [TestCategory("Requirement_4_3_6")]
        public void Format_TestSquareBrackets_Error02()
        {
            SetExpression("[1+2]");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 02";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Недозволені символи (наприклад, [) мають викликати {expectedErrorStart}.");
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_7")]
        public void Format_TestExpressionMaxLenght_Pass()
        {
            SetExpression(new string('1', MAX_LENGHT_EXPRESSION));
            string actualResult = AnalaizerClass.Format();

            Assert.IsFalse(actualResult.StartsWith(ERROR_START_SYMBOL),
                $"Вираз довжиною {MAX_LENGHT_EXPRESSION} має пройти перевірку.");
        }

        [TestMethod]
        [TestCategory("Requirement_4_3_7")]
        public void Format_TestExpressionTooLong_Error07_Corrected()
        {
            SetExpression(new string('1', MAX_LENGHT_EXPRESSION + 1));
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 07";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікувана помилка {expectedErrorStart} для довжини {MAX_LENGHT_EXPRESSION + 1}.");
        }


        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestUnrecognizedSymbol_Error02()
        {
            SetExpression("1+a");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 02";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestUnrecognizedSymbolWithSpace_Error02()
        {
            SetExpression("1 + a");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 02";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestInvalidStartSymbol_Error03()
        {
            SetExpression("*1+2");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 03";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestInvalidStartSymbol_Error03_Modulus()
        {

            SetExpression("%1+2"); 
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 03";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestTwoOperatorsInRow_Error04()
        {
            SetExpression("1+*2");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 04";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestTwoOperatorsInRow_Error04_Division()
        {
            SetExpression("1//2");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 04";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestInvalidEndSymbol_Error05()
        {
            SetExpression("1+2*");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 05";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestInvalidEndSymbol_Error05_Unary()
        {

            SetExpression("1+2+");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 05";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікуваний початок помилки {expectedErrorStart}, отримано: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestExpressionTooLong_Error07()
        {
            SetExpression(new string('1', 65537));
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 07";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікувана помилка {expectedErrorStart}, отримана: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestDigitBeforeOpenBracket_Error01()
        {
            SetExpression("1(2+3)");
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 01";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікувана помилка {expectedErrorStart}, отримана: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Syntax_Errors_Format")]
        public void Format_TestDigitBeforeUnaryOperator_Error01()
        {
    
            AnalaizerClass.expression = "1m2"; 
            string expectedErrorStart = ERROR_START_SYMBOL + "Error 01";

            string actualResult = AnalaizerClass.Format();

            Assert.IsTrue(actualResult.StartsWith(expectedErrorStart),
                $"Очікувана помилка {expectedErrorStart}, отримана: {actualResult}");
        }

        [TestMethod]
        [TestCategory("Correct_Format")]
        public void Format_TestCorrectExpression()
        {

            SetExpression("2 * (3 + 1) + 10 % 3");
            string expectedResult = "2*(3+1)+10%3";

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        [TestCategory("Correct_Format")]
        public void Format_TestEmptyExpression()
        {
            SetExpression("");
            string expectedResult = "";

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        [TestCategory("Correct_Format")]
        public void Format_TestSingleNumber()
        {
            SetExpression("123");
            string expectedResult = "123";

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        [TestCategory("Correct_Format")]
        public void Format_TestUnaryOperators_AfterOpenBracket()
        {
            AnalaizerClass.expression = "(p10+m5)"; 
            string expectedResult = "(p10+m5)";

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        [TestCategory("Correct_Format")]
        public void Format_TestWithBrackets()
        {
            SetExpression(" ( 1 + 2 ) * 3 ");
            string expectedResult = "(1+2)*3";

            string actualResult = AnalaizerClass.Format();

            Assert.AreEqual(expectedResult, actualResult);
        }
    }
}