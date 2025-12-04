using System;

namespace tumakov14_
{
    // Применение пользовательского атрибута к классу
    [DeveloperInfo("Рамзес", "22.02.2022")]
    [DeveloperInfo("Дина Сергеевна", "11.11.2022")]
    public class RationalNumber
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public RationalNumber(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен 0");

            Numerator = numerator;
            Denominator = denominator;
            Simplify();
        }

        public RationalNumber(int number) : this(number, 1) { }

        private void Simplify()
        {
            if (Numerator == 0)
            {
                Denominator = 1;
                return;
            }

            int gcd = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= gcd;
            Denominator /= gcd;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Операторы сравнения
        public static bool operator ==(RationalNumber a, RationalNumber b)
        {
            if (ReferenceEquals(a, b)) 
                return true;
            if (a is null || b is null) 
                return false;
            return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
        }

        public static bool operator !=(RationalNumber a, RationalNumber b)
        {
            return !(a == b);
        }

        public static bool operator <(RationalNumber a, RationalNumber b)
        {
            return (double)a < (double)b;
        }

        public static bool operator >(RationalNumber a, RationalNumber b)
        {
            return (double)a > (double)b;
        }

        public static bool operator <=(RationalNumber a, RationalNumber b)
        {
            return (double)a <= (double)b;
        }

        public static bool operator >=(RationalNumber a, RationalNumber b)
        {
            return (double)a >= (double)b;
        }

        // Арифметические операторы
        public static RationalNumber operator +(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }

        public static RationalNumber operator -(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }

        public static RationalNumber operator *(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        }

        public static RationalNumber operator /(RationalNumber a, RationalNumber b)
        {
            if (b.Numerator == 0) throw new DivideByZeroException("Деление на ноль невозможно");
            return new RationalNumber(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }

        public static RationalNumber operator %(RationalNumber a, RationalNumber b)
        {
            if (b.Numerator == 0) throw new DivideByZeroException("Деление на ноль в операции %");
            return new RationalNumber((a.Numerator * b.Denominator) % (b.Numerator * a.Denominator), a.Denominator * b.Denominator);
        }

        // Инкремент и декремент
        public static RationalNumber operator ++(RationalNumber a)
        {
            return new RationalNumber(a.Numerator + a.Denominator, a.Denominator);
        }

        public static RationalNumber operator --(RationalNumber a)
        {
            return new RationalNumber(a.Numerator - a.Denominator, a.Denominator);
        }

        // Операторы преобразования
        public static implicit operator float(RationalNumber a)
        {
            return (float)a.Numerator / a.Denominator;
        }

        public static implicit operator int(RationalNumber a)
        {
            return a.Numerator / a.Denominator;
        }

        public static implicit operator RationalNumber(int a)
        {
            return new RationalNumber(a);
        }

        // Переопределение методов
        public override bool Equals(object obj)
        {
            return this == (obj as RationalNumber);
        }

        public override int GetHashCode()
        {
            return (Numerator, Denominator).GetHashCode();
        }

        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            return Numerator + "/" + Denominator;
        }
    }
}