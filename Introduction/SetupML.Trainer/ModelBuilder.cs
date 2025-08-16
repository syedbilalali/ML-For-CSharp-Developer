using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SetupML.Trainer
{
    internal static class ModelBuilder
    {
        #region Properties
        private static MLContext context = new MLContext();
        #endregion

        #region Methods
        /// <summary>
        /// This method create the model file from input data file.
        /// </summary>
        /// <param name="inputDataFileName"></param>
        /// <param name="outputModelFileName"></param>
        private static void CreateModel(string inputDataFileName,string outputModelFileName)
        {
            //TODO Load Data
            

            //TODO Build Training Pipeline

            //TODO Train Model

            //QUICK save evaluation model

            //Save the output model

        }
        #endregion
    }
}
