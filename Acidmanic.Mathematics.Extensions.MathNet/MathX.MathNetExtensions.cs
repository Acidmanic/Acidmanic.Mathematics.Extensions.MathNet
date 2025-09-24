using Acidmanic.Mathematics.Models;
using MathNet.Numerics.LinearAlgebra;

namespace Acidmanic.Mathematics.Extensions.MathNet;

public static class MathXMathNetExtensions
{
    public static PcaResult Pca(Matrix data,
        DataMatrix2dForms form = DataMatrix2dForms.RowsAreSamplesColumnsAreFeatures)
    {
        data.CheckIf2D("Performing Pca");

        var pcaResult = new PcaResult();

        pcaResult.SampleCovariance = data.Covariance(form);

        var mnCov = pcaResult.SampleCovariance.ToMathNetMatrix();

        var evd = mnCov.Evd();

        pcaResult.EigenValues = evd.EigenValues.Real().ToAcidmanicMathematicsMatrix();

        var eigenVectors = new Matrix[evd.EigenVectors.RowCount];

        for (int r = 0; r < eigenVectors.Length; r++)
        {
            eigenVectors[r] = new Matrix(evd.EigenVectors.ColumnCount);

            for (int c = 0; c < eigenVectors[r].Length; c++)
            {
                eigenVectors[r][c] = evd.EigenVectors[r, c];
            }
        }

        pcaResult.EigenVectors = eigenVectors;

        return pcaResult;
    }


}