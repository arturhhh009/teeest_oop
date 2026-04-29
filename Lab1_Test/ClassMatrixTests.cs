using Lab1_App;

namespace Lab1_Test
{
    public class ClassMatrixTests
    {
        [Fact]
        public void FillMatrix_CorrectSum_ReturnsValidMatrix()
        {
            ClassMatrix C = new ClassMatrix(3, 2);
            short[,] A = {{ 5, 1 }, { 2, 25 }, { 15, 5 }};
            short[,] B = {{ 5, 1 }, { 3, 25 }, { 15, 5 }};
            short[,] expected = {{ 10, 2 }, { 5, 50 }, { 30, 10 }};

            C.FillMatrix(A, B);

            Assert.Equal(expected, C.GetMatrix);
        }

        [Fact]
        public void FillMatrix_IncorrectSize_ThrowsArgumentException()
        {
            ClassMatrix C = new ClassMatrix(2, 2);
            short[,] A = { { 1, 1 } };
            short[,] B = { { 1, 1 }, { 1, 1 } };

            Assert.Throws<ArgumentException>(() => C.FillMatrix(A, B));
        }

        [Fact]
        public void GetSumMaxCol_ReturnsCorrectRes()
        {
            ClassMatrix C = new ClassMatrix(3, 2);
            short[,] A = { { 5, 1 }, { 2, 25 }, { 15, 5 } };
            short[,] B = { { 5, 1 }, { 3, 25 }, { 15, 5 } };

            C.FillMatrix(A, B);

            int result = C.GetSumMaxCol();

            Assert.Equal(80, result);
        }

        [Fact]
        public void GetSumMaxCol_WithNegativeValues_ReturnsCorrectSum()
        {
            ClassMatrix C = new ClassMatrix(2, 2);
            short[,] A = { { -10, -5 }, { -20, -30 } };
            short[,] B = { { 0, 0 }, { 0, 0 } };
            C.FillMatrix(A, B);

            int result = C.GetSumMaxCol();

            Assert.Equal(-15, result);
        }
    }
}
