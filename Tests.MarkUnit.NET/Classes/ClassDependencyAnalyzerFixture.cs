using Microsoft.VisualStudio.TestTools.UnitTesting;
using MarkUnit.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MarkUnit.Assemblies;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass]
    public class ClassDependencyAnalyzerFixture
    {
        private MarkUnitClass _classInfo;
        private ClassDependencyAnalyzer _sut;

        [TestInitialize]
        public void Setup()
        {
            var assemblyLoaderMock = new Mock<IAssemblyLoader>();
             _sut=new ClassDependencyAnalyzer(assemblyLoaderMock.Object);

            var classToExamine = typeof(TestClass);
            IAssemblyInfo assembly=new MarkUnitAssembly(classToExamine.Assembly);
            _classInfo=new MarkUnitClass(assembly, classToExamine);

        }
        [TestMethod]
        public void Analyze_Should_ExtractTypeInfoFromConstructors()
        {
         
            _sut.Analyze(_classInfo);
            AssertReferencedClass<string>();
            AssertReferencedClass<int>();
        }

        private void AssertReferencedClass<T>()
        {
            Assert.IsTrue(_classInfo.ReferencedClasses.Any(c=>c.ClassType==typeof(T)));
        }

        [TestMethod]
        public void Analyze_Should_ExtractTypeTypeInfoFromConstructorMethodBody()
        {
            _sut.Analyze(_classInfo);
            AssertReferencedClass<char>();
        }
     
        [TestMethod]
        public void Analyze_Should_ExtractTypeTypeInfoFromPrivateFields()
        {
            _sut.Analyze(_classInfo);
            AssertReferencedClass<double>();
        }
 
        [TestMethod]
        public void Analyze_Should_ExtractTypeTypeInfoFromPublicMethodParameters()
        {
            _sut.Analyze(_classInfo);
            AssertReferencedClass<float>();
        }

        [TestMethod]
        public void Analyze_Should_ExtractTypeTypeInfoFromPublicMethodReturnTypes()
        {
            _sut.Analyze(_classInfo);
            AssertReferencedClass<byte>();
        }

        [TestMethod]
        public void Analyze_Should_ExtractTypeTypeInfoFromNonPublicMethodParameters()
        {
            _sut.Analyze(_classInfo);
            AssertReferencedClass<float[]>();
        }

        [TestMethod]
        public void Analyze_Should_ExtractTypeTypeInfoFromNonMethodReturnTypes()
        {
            _sut.Analyze(_classInfo);
            AssertReferencedClass<byte[]>();
        }

        class TestClass
        {
            private double _field;
            public TestClass(int p)
            {
                char c = p.ToString().First();
                _field = p.ToString().IndexOf(c);
            }

            private TestClass(string p) { }

            public byte PublicMethod(float f)
            {
                return 0;
            }

            protected byte[] NonPublicMethod(float[] f)
            {
                return new byte[0];
            }

        }
    }
}