using System;
namespace Oficina {
    public static class LegacyChecks {
        // Partida sintética de integração com a luminária de Nina.
        internal const string Sample="3fDWPRS8Bbp0xGROtG7LLr9AnnhR+YUMfyccD+2Mp9V4nO1YMWwkNRR1snuXSw64QwoFSoRWoqLkGq6AJJtkc5zIopBEqSjwznh3TbzjxZ7ZJNeQJgUVSAgJKBDhitMViUQFDRQ3BSAdDU1aDgqKa6AGCfw9412PZyKh3GlZiYxkzcyz/f38/L/9Z2YQQs+qUlZlQpUeEZLyAI2r57EUL6nS5RJNIrj253+8f//lZvPigqnbwzv6jtL2F6A9Db12Wr/+9WffltM6SQJZUpb/uvvHT/VGd97gHpZtGPP3qeQdnttdlNr9ftG0a3LuQ//f/lQG/t7qc2jgFppR99fSdhdh3PjQpzyxVba4LeLA4yiPL2G6ix0c7GzGh40IZ3Eo67SLXWyLtrDbfw3TgLBsf+BcX17JYFPAgXe6SiLsO7xhbdZJiFmb53hU4zvcxmCdqizqxEcBLZwnbwhSMM9VHMa3C/RaIUK4dqDcDPhuXlshXA2hbEYN7o63EXk4xAXjcdZ2bUxo2yERFGu8ZOm4WlvOYJc1N9VWRN2Qi0zdJa2jpFJV2DiMW+fQOs9nmXLfnT/YWYlkfNQjzMWXeEC81L5tZ41hz53XpMbjQxnSnE+CrUWu9PTaOZ+qyW7UKdBui/q5tQI7NyVnWGni+tuy8gXs0/hOgX/XVReX67rCOiQIi/yhRne5a78WtAQJcIt08lzXOKOuHjoGFFElIRUF81sTpGXGnrbmt4YFbkaS23gyhuhrbnDwpapyDsJwBgdfWKFJfF212tZkiIM07mzbmzQIXdtQVtU24mJLqZY25xojoVCu5XLbgHgLSWYPntT+ppYqkSVTB33qWISE8QyuY72Ne8Rpr7nDqjj4ZMq9aAy9j9HAM/uYwZ/UWnq84pOKJKKQW012VNyyDA7z3+DMVxudcNtXGVUbQ3b+T6F0H9IDQcfsOBDz9YiF8VEHRM3UXR3oA71VNCX7ts0FfDEU9FZuzgJ2Y5TjrnyCquUjNn4lXTtcISy+q6x5iX8hSyu9HsCiwb0i/Ze4CEETU4esMetqm/CUn7truRr1sCzQPf7Qi5g6t3P69lQAY5bDYU9UkarPURN37vl3yWpftB/rs19pDXxm0OAsH0vfL6NBTNCQdFxbJg7tfKP61sE8svpJeotA3dTJ7bkX3rwyd3wDz5l+KnDQ02k/lLny78aex2WY5BmfVw3f7RbYG0OffgLXD/22kST+jLUuMF+GG/rcsHMgmNM7EVZOtZdZRyhtgkM3X2pzRswaovQ+nmr2RIFm7hnn6nbw8Mv596r7p+r2/r3olcen288Lo6LbM+mzSmG1z42l7yV0uv/ZOYGr49TJr0PUcWFkdDTxf5pmJu9y9Xr1wdTC8PTaHxm9+rZpsA34rKXfRPoMvuju+XBvoEG8mzHDvS6xcxIzzy7OjqmxBspxNvO2v+FMbjNmtQMt7f25iOs4ynMtoX/P1Yw3DK4llOdaRqPJtYzyXG0bZ+Fq9z8LV4MFZFdjF2w+nDPj5yZ/NHU7BAs7zqC0FDZrYZBLwMdGJE3sfbxo7HmMe9soieGvnjt4+MaDdxdMXSeS1EOD/dzYkm2VKe0kmD3u27whZ535vE4DbOyptF1/I9n2dN6ivpBM3mLnt2luUvll/4vKi2iQ1/T7PdZ8Z3AV7Z/n+U5xvjN9/N0cOnn+m9N0+7/lO2c5uz+499H88DQcnbP7UfLD6eMbQ9RsdPLDvu3zfOc/zSHO851Hz3fAj5tUyNDhBHhAiG/OdpMLuf8+7H9Q7n9nm4v5T23/R7L/RRfxLltcPM50HMM75D/Xrr3kX7+enAGA9SjZMbnQP0fD1Cc=";
        public static void Run(){
            var s=Legacy.Decode(Sample);
            if(s==null||s.Pos.Z>=0||s.Parts.Count!=4||s.Plans.Count!=1||!s.Jobs.Contains("N1")||s.Links.Count!=4||s.Cash!=2800)
                throw new Exception("Transferência da versão 0.5.0");
            if(Legacy.Decode(Sample.Substring(4))!=null||Legacy.Decode("invalido")!=null)
                throw new Exception("Código inválido aceito");
        }
    }
}
