using System;

namespace RationalLibrary
{
    public class Rational
    {
        public int Numerator { get; set; } // Числитель
        public int Denominator { get; set; } // Знаменатель

        public Rational(int num, int den)
        {
            if (den == 0) throw new DivideByZeroException("Знаменатель не может быть 0!");
            Numerator = num;
            Denominator = den;
        }

        // Операторы сравнения (==, !=, <, >, <=, >=)
        public static bool operator ==(Rational a, Rational b) => a.Numerator * b.Denominator == b.Numerator * a.Denominator;
        public static bool operator !=(Rational a, Rational b) => !(a == b);
        public static bool operator >(Rational a, Rational b) => a.Numerator * b.Denominator > b.Numerator * a.Denominator;
        public static bool operator <(Rational a, Rational b) => a.Numerator * b.Denominator < b.Numerator * a.Denominator;
        public static bool operator >=(Rational a, Rational b) => a > b || a == b;
        public static bool operator <=(Rational a, Rational b) => a < b || a == b;
        
        public override bool Equals(object obj) => obj is Rational r && this == r;
        public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

        // Арифметические операторы (+, -, ++, --)
        public static Rational operator +(Rational a, Rational b) => new Rational(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        public static Rational operator -(Rational a, Rational b) => new Rational(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        public static Rational operator ++(Rational a) => new Rational(a.Numerator + a.Denominator, a.Denominator);
        public static Rational operator --(Rational a) => new Rational(a.Numerator - a.Denominator, a.Denominator);

        // Умножение, деление, остаток
        public static Rational operator *(Rational a, Rational b) => new Rational(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        public static Rational operator /(Rational a, Rational b) => new Rational(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        public static Rational operator %(Rational a, Rational b) => a - (a / b) * b; // Остаток от деления

        // Преобразование типов (в float и int)
        public static implicit operator float(Rational r) => (float)r.Numerator / r.Denominator;
        public static explicit operator int(Rational r) => r.Numerator / r.Denominator;

        public override string ToString() => $"{Numerator}/{Denominator}";
    }
}