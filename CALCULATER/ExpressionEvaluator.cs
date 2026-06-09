using NCalc;
using System;

namespace CALCULATER
{
    public static class ExpressionEvaluator
    {
        public static double Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Пустое выражение");

            var exp = new Expression(expression);
            try
            {
                object result = exp.Evaluate();
                return Convert.ToDouble(result);
            }
            catch (EvaluationException ex)   
            {
                throw new InvalidOperationException($"Ошибка: {ex.Message}");
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("Результат не является числом");
            }
        }
    }
}