using System;
namespace Tumakov12.Exercise_12._1_12._2
{
    internal class Rational
    {
        public int Numerator;
        public int Denominator;
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                Console.WriteLine("Знаменатель не может быть 0. Установлен в 1.");
                denominator = 1;
            }
            Numerator = numerator;
            Denominator = denominator;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
        // Операторы
        public static Rational operator +(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Denominator + b.Numerator * a.Denominator,a.Denominator * b.Denominator);
        }
        public static Rational operator -(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Denominator - b.Numerator * a.Denominator,a.Denominator * b.Denominator);
        }
        public static Rational operator *(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        }
        public static Rational operator /(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }
        public static Rational operator ++(Rational a)
        {
            return new Rational(a.Numerator + a.Denominator, a.Denominator);
        }
        public static Rational operator --(Rational a)
        {
            return new Rational(a.Numerator - a.Denominator, a.Denominator);
        }
        // Сравнение
        public static bool operator ==(Rational a, Rational b)
        {
            return a.Numerator * b.Denominator == b.Numerator * a.Denominator;
        }
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }
        public static bool operator <(Rational a, Rational b)
        {
            return a.Numerator * b.Denominator < b.Numerator * a.Denominator;
        }
        public static bool operator >(Rational a, Rational b)
        {
            return a.Numerator * b.Denominator > b.Numerator * a.Denominator;
        }
        public static bool operator <=(Rational a, Rational b)
        {
            return a < b || a == b;
        }
        public static bool operator >=(Rational a, Rational b)
        {
            return a > b || a == b;
        }
        public override bool Equals(object obj)
        {
            //Проверяем, что obj является дробью (Rational)
            if (obj is Rational other)
            {
                //Сравниваем эту дробь с другой дробью
                return this == other;
            }
            //Если obj не дробь - возвращаем false
            return false;
        }
    }
}
