using System;
using System.Collections.Generic;
using Xunit;
using Namava.Internship.Core.Factory;
using Namava.Internship.Core.Interface;

namespace Namava.Internship.Test
{
    public class SolverFactoryTests
    {
        // A simple mock solver to test the factory
        private class MockSolver : ISolver
        {
            public string Name => "MockSolver";
            
            public List<int[]> TwoSum(int[] nums, int target)
            {
                return new List<int[]>(); 
            }
        }

        [Fact]
        public void GetAvailableSolvers_ReturnsAllSolverNames()
        {
            // Arrange
            var solvers = new List<ISolver> { new MockSolver() };
            var factory = new SolverFactory(solvers);

            // Act
            var result = factory.GetAvailableSolvers();

            // Assert
            Assert.Contains("MockSolver", result);
        }

        [Fact]
        public void GetSolver_ValidName_ReturnsSolver()
        {
            // Arrange
            var solver = new MockSolver();
            var factory = new SolverFactory(new List<ISolver> { solver });

            // Act
            var result = factory.GetSolver("MockSolver");

            // Assert
            Assert.Equal(solver, result);
        }

        [Fact]
        public void GetSolver_InvalidName_ThrowsException()
        {
            // Arrange
            var factory = new SolverFactory(new List<ISolver>());

            // Act & Assert
            Assert.Throws<ArgumentException>(() => factory.GetSolver("NotExist"));
        }
    }
}