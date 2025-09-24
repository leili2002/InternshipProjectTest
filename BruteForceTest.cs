using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Namava.Internship.Core.Solvers;
using Namava.Internship.Core.Interface;

namespace Namava.Internship.Core.Test
{
    public class BruteForceSolverTests
    {
        private readonly ISolver _solver = new BruteForceSolver();

        
        private void AssertPairsEqual(List<int[]> expected, List<int[]> actual)
        {
            var normalize = new Func<int[], string>(pair =>
            {
                var p = (int[])pair.Clone();
                Array.Sort(p);
                return string.Join(",", p);
            });

            var expectedSet = new HashSet<string>(expected.Select(normalize));
            var actualSet = new HashSet<string>(actual.Select(normalize));

            Assert.Equal(expectedSet, actualSet);
        }

        [Fact]
        public void TwoSum_PositiveNumbers_ReturnsCorrectPairs()
        {
            int[] nums = { 1, 2, 3, 4 };
            int target = 5;
            var expected = new List<int[]> { new[] { 0, 3 }, new[] { 1, 2 } };

            var result = _solver.TwoSum(nums, target);

            AssertPairsEqual(expected, result);
        }

        [Fact]
        public void TwoSum_NegativeNumbers_ReturnsCorrectPairs()
        {
            int[] nums = { -1, -2, -3, -4 };
            int target = -5;
            var expected = new List<int[]> { new[] { 0, 3 }, new[] { 1, 2 } };

            var result = _solver.TwoSum(nums, target);

            AssertPairsEqual(expected, result);
        }
        
        [Fact]
        public void TwoSum_NegativeAndPositive_ReturnsCorrectPairs()
        {
            int[] nums = { -1, 2, 3, -2 };
            int target = 1;
            // ✅ Correct expected pairs
            var expected = new List<int[]> { new[] { 0, 1 }, new[] { 2, 3 } };
            var result = _solver.TwoSum(nums, target);
            AssertPairsEqual(expected, result);
        }


        [Fact]
        public void TwoSum_DuplicateNumbers_ReturnsCorrectPairs()
        {
            int[] nums = { 1, 1, 2, 2 };
            int target = 3;
            var expected = new List<int[]>
            {
                new[] { 0, 2 }, new[] { 0, 3 },
                new[] { 1, 2 }, new[] { 1, 3 }
            };

            var result = _solver.TwoSum(nums, target);

            AssertPairsEqual(expected, result);
        }

        [Fact]
        public void TwoSum_AllZerosTargetZero_ReturnsAllPairs()
        {
            int[] nums = { 0, 0, 0 };
            int target = 0;
            var expected = new List<int[]> { new[] { 0, 1 }, new[] { 0, 2 }, new[] { 1, 2 } };

            var result = _solver.TwoSum(nums, target);

            AssertPairsEqual(expected, result);
        }

        [Fact]
        public void TwoSum_NoPairs_ReturnsEmpty()
        {
            int[] nums = { 1, 2, 3 };
            int target = 7;

            var result = _solver.TwoSum(nums, target);

            Assert.Empty(result);
        }

        [Fact]
        public void TwoSum_SingleElement_ReturnsEmpty()
        {
            int[] nums = { 1 };
            int target = 1;

            var result = _solver.TwoSum(nums, target);

            Assert.Empty(result);
        }

        [Fact]
        public void TwoSum_EmptyArray_ReturnsEmpty()
        {
            int[] nums = { };
            int target = 0;

            var result = _solver.TwoSum(nums, target);

            Assert.Empty(result);
        }

        [Fact]
        public void TwoSum_LargeNumbers_ReturnsCorrectPairs()
        {
            int[] nums = { 1000000, 2000000, 3000000 };
            int target = 5000000;
            var expected = new List<int[]> { new[] { 1, 2 } };

            var result = _solver.TwoSum(nums, target);

            AssertPairsEqual(expected, result);
        }

        [Fact]
        public void TwoSum_MultiplePairsSameSum_ReturnsAllPairs()
        {
            int[] nums = { 1, 2, 3, 4 };
            int target = 5;
            var expected = new List<int[]> { new[] { 0, 3 }, new[] { 1, 2 } };

            var result = _solver.TwoSum(nums, target);

            AssertPairsEqual(expected, result);
        }
    }
}


