using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    internal class BigNumber
    {
        private BigNumber Plus(BigNumber other)
        {
            int maxLength = Math.Max(number.Length, other.number.Length);

            int[] result = new int[maxLength + 1];

            int carry = 0;

            for (int i = 0; i < maxLength; i++)
            {
                int firstBlock = 0;
                int secondBlock = 0;

                if (i < number.Length)
                    firstBlock = number[i];

                if (i < other.number.Length)
                    secondBlock = other.number[i];

                int sum = firstBlock + secondBlock + carry;

                result[i] = sum % 1000;

                carry = sum / 1000;
            }

            if (carry > 0)
                result[maxLength] = carry;

            return new BigNumber(result);

        }

        private BigNumber Minus(BigNumber other)
        {
            int maxLength = Math.Max(number.Length, other.number.Length);

            int[] result = new int[maxLength];

            int borrow = 0;

            for (int i = 0; i < maxLength; i++)
            {
                int firstBlock = 0;
                int secondBlock = 0;

                int diff = firstBlock - secondBlock - borrow;

                if (diff < 0)
                {
                    diff += 1000;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }

                result[i] = diff;
            }
            return new BigNumber(result);
        }

        private BigNumber Division(BigNumber other) { 

        }

    }
}