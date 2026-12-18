using System;
using System.Collections.Generic;
using System.Text;

namespace BPI_lab3
{

    public interface IFileFactory
    {
        IFileLoader CreateLoader();
        IFileSaver CreateSaver();
    }

    public class HTMLFactory : IFileFactory
    {
        public IFileLoader CreateLoader()
        {
            return new HTMLLoader();
        }

        public IFileSaver CreateSaver()
        {
            return new HTMLSaver();
        }
    }

    public class TXTFactory : IFileFactory
    {
        public IFileLoader CreateLoader()
        {
            return new TXTLoader();
        }

        public IFileSaver CreateSaver()
        {
            return new TXTSaver();
        }
    }

    public class BINFactory : IFileFactory
    {
        public IFileLoader CreateLoader()
        {
            return new BINLoader();
        }

        public IFileSaver CreateSaver()
        {
            return new BINSaver();
        }
    }
}
