using Microsoft.VisualStudio.TestTools.UnitTesting;
using MarkUnit;
using MarkUnit.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Castle.DynamicProxy.Generators.Emitters;
using MarkUnit.Assemblies;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass()]
    public class ClassSourceFixture
    {

        [TestMethod()]
        public void GetClasses_Should_AnalyzeAllClassesFromAssemblies()
        {
            var assemblyFilter=new Mock<IItemSet<IAssemblyInfo>>().Object; 
            var classLoaderMock = new Mock<IClassLoader>();
            var c1 = new Mock<IClassInfo>().Object;
            var c2 = new Mock<IClassInfo>().Object;
            var classes=new IClassInfo[]{c1,c2};
            classLoaderMock.Setup(c => c.LoadFromAssemblies(assemblyFilter)).Returns(classes);
            var dependencyAnalyzerMock = new Mock<IClassDependencyAnalyzer>();
            var analyzedClasses = new List<IClassInfo>();
            dependencyAnalyzerMock.Setup(c => c.Analyze(It.IsAny<IClassInfo>())).Callback<IClassInfo>(c => analyzedClasses.Add(c));
            

            var sut=new ClassSource(classLoaderMock.Object,dependencyAnalyzerMock.Object);
            sut.Assemblies=assemblyFilter;

            var actualClasses=sut.GetClasses().ToArray();
            Assert.IsTrue(analyzedClasses.Count==2);
            Assert.IsTrue(analyzedClasses.Contains(c1));
            Assert.IsTrue(analyzedClasses.Contains(c2));

            Assert.IsTrue(actualClasses.Length==2);
            Assert.IsTrue(actualClasses.Contains(c1));
            Assert.IsTrue(actualClasses.Contains(c2));

        }
    }
}