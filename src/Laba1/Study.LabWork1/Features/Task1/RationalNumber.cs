using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork1.Features.Task1
{
    public class RationalNumber
    {
        private int Numerator;
        private int Denоmerator;

        public RationalNumber(int numerator, int denomerator)
        {
            
            if (denomerator == 0)
                throw new DivideByZeroException("Знаменатель рационального числа не может равняться 0!");

            if (denomerator < 0)
            {
                numerator = -numerator;
                denomerator = -denomerator;
            }

            int divisor = GetNOD(Math.Abs(numerator), denomerator);
            numerator /= divisor;
            denomerator /= divisor;


            Numerator = numerator;
            Denоmerator = denomerator;
        }

        public static RationalNumber operator +(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denоmerator + b.Numerator * a.Denоmerator, a.Denоmerator * b.Denоmerator);
        }

        public static RationalNumber operator +(RationalNumber a)
        {
            return new RationalNumber(+a.Numerator, a.Denоmerator);
        }

        public static RationalNumber operator -(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Denоmerator - b.Numerator * a.Denоmerator, a.Denоmerator * b.Denоmerator);
        }

        public static RationalNumber operator -(RationalNumber a)
        {
            return new RationalNumber(-a.Numerator, a.Denоmerator);
        }

        public static RationalNumber operator *(RationalNumber a, RationalNumber b)
        {
            return new RationalNumber(a.Numerator * b.Numerator, a.Denоmerator * b.Denоmerator);
        }

        public static bool operator ==(RationalNumber a, RationalNumber b)
        {
            return (a.Numerator == b.Numerator) && (a.Denоmerator == b.Denоmerator);
        }

        public static bool operator !=(RationalNumber a, RationalNumber b)
        {
            return !(a == b);
        }

        public static bool operator <(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоmerator < b.Numerator * a.Denоmerator;
        }

        public static bool operator >(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоmerator > b.Numerator * a.Denоmerator;
        }

        public static bool operator <=(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоmerator <= b.Numerator * a.Denоmerator;
        }

        public static bool operator >=(RationalNumber a, RationalNumber b)
        {
            return a.Numerator * b.Denоmerator >= b.Numerator * a.Denоmerator;
        }

        public override string ToString()
        {
            if (Denоmerator == 1)
                return Numerator.ToString();
            return $"{Numerator}/{Denоmerator}";
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (ReferenceEquals(obj, null))
            {
                return false;
            }

            throw new NotImplementedException();
        }

        private static int GetNOD(int a, int b)
        {
            while (b != 0)
            {
                int tmp = b;
                b = a % b;
                a = tmp;
            }
            return Math.Abs(a);
        }
    }
}
