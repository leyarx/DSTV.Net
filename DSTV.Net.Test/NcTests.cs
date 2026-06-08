using DSTV.Net.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace DSTV.Net.Test
{
    public class NcTests
    {
        [Theory]
        [InlineData("../../../Data/holes.NC1")]
        public async Task TestGenerateProduct2(string file)
        {
            using var streamReader = new StreamReader(file);
            var dstvReader = new DstvReader();
            var dstv = await dstvReader.ParseAsync(streamReader);
            var nc = dstv.ToNc();
            //var svgFile = Path.ChangeExtension(file, ".svg");
            //Assert.Equal(await File.ReadAllTextAsync(svgFile), svg);
        }
    }
}
