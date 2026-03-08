using System;
using System.Collections.Generic;
using System.Text;

namespace FindUniqueBinString
{
    public class FindUniqueBinStringSolution
    {
        /**Given an array of strings nums containing n unique binary strings each of length n, return a binary string of length n that does not appear in nums. If there are multiple answers, you may return any of them.

            Example 1:

            Input: nums = ["01","10"]
            Output: "11"
            Explanation: "11" does not appear in nums. "00" would also be correct.
            Example 2:

            Input: nums = ["00","01"]
            Output: "11"
            Explanation: "11" does not appear in nums. "10" would also be correct.
            Example 3:

            Input: nums = ["111","011","001"]
            Output: "101"
            Explanation: "101" does not appear in nums. "000", "010", "100", and "110" would also be correct.
        */

        public string FindDifferentBinaryString(string[] nums)
        {
            string result = "";
            string binaryFormat = new string('0', nums.Length);
            result = binaryFormat;
            if (!nums.Contains(binaryFormat))
            {
                result = binaryFormat;
                return result;
            }

            while (binaryFormat.Contains("0")) {


                for (int i = binaryFormat.Length; i > 0; i--)
                {
                    if (binaryFormat[i - 1] == '0')
                    {
                        string part1 = binaryFormat.Substring(0, i - 1);
                        string part3 = "";
                        part3 = new string('0', binaryFormat.Length-i);
                        
                        string fullBin = part1 + "1" + part3;
                        binaryFormat = fullBin;

                        if (!nums.Contains(binaryFormat))
                        {
                            result = binaryFormat;
                            return result;
                        }
                        break;
                    }

                }


            }
            return result;
        }
    }
}
