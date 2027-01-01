using DScratch.Nodes;
using DScratch.Tests.Helpers;
using DScratch.Tests.Helpers.TestNodes;

namespace DScratch.Tests.DScratchTests;

[TestFixture]
public class TreeWalkerTests
{
    private TreeBuilder builder;

    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
    }
    
    private class MoveNext : TreeWalkerTests
    {
        [Test]
        public void MoveNext_FiltersExpectedNodes()
        {
            // Arrange
            TestBlockElementNode testNode1 = null!;
            TestBlockElementNode child = null!;
            TestBlockElementNode testNode3 = null!;

            var paragraph = builder.Paragraph(p =>
            {
                testNode1 = p.TestBlockElementNode(t =>
                {
                    child = t.TestBlockElementNode(t2 => t2.Text("a"));
                });
                testNode3 = p.TestBlockElementNode();
                p.Text("a"); 
                p.TestBlockElementNode().Delete();
            });
            
            // Act & Assert
            var walker = new TreeWalker<TestBlockElementNode>(paragraph);
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode1));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode1));
            
            Assert.That(walker.NextNode(), Is.EqualTo(child));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(child));
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode3));

            Assert.That(walker.NextNode(), Is.Null);
            Assert.That(walker.Current, Is.Null);
        }
        
        [Test]
        public void MoveNext_FiltersExpectedNodes_IncludesDeleted()
        {
            // Arrange
            TestBlockElementNode testNode1 = null!;
            TestBlockElementNode child = null!;
            TestBlockElementNode testNode3 = null!;
            TestBlockElementNode testNode4 = null!;

            var paragraph = builder.Paragraph(p =>
            {
                testNode1 = p.TestBlockElementNode(t =>
                {
                    child = t.TestBlockElementNode(t2 => t2.Text("a"));
                });
                p.Text("a");
                testNode3 = p.TestBlockElementNode();
                testNode4 = p.TestBlockElementNode();
                testNode4.Delete();
            });
            
            // Act & Assert
            var walker = new TreeWalker<TestBlockElementNode>(paragraph, true);
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode1));
            Assert.That(walker.Current, Is.EqualTo(testNode1));
            
            Assert.That(walker.NextNode(), Is.EqualTo(child));
            Assert.That(walker.Current, Is.EqualTo(child));
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.EqualTo(testNode3));

            Assert.That(walker.NextNode(), Is.EqualTo(testNode4));
            Assert.That(walker.Current, Is.EqualTo(testNode4));
            
            Assert.That(walker.NextNode(), Is.Null);
            Assert.That(walker.Current, Is.Null);
        }
        
        [Test]
        public void DoesOnlySeekWithinParent()
        {
            // Arrange
            var paragraph = builder.Paragraph(p =>
            {
                p.Text("a");
                p.Text("a");
            });
        
            // Act & Assert
            var walker = new TreeWalker<DNode>(paragraph);

            walker.NextNode();
            walker.NextNode();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(walker.NextNode(), Is.Null);
                Assert.That(walker.Current, Is.Null);
            }
        }
    }
    
    private class MovePrevious : TreeWalkerTests
    {
        [Test]
        public void MovePrevious_FiltersExpectedNodes()
        {
            // Arrange
            TestBlockElementNode testNode1 = null!;
            TestBlockElementNode child = null!;
            TestBlockElementNode testNode3 = null!;
            TestBlockElementNode testNode4 = null!;

            var paragraph = builder.Paragraph(p =>
            {
                testNode1 = p.TestBlockElementNode(t =>
                {
                    child = t.TestBlockElementNode(t2 => t2.Text("a"));
                });
                p.Text("a");
                testNode3 = p.TestBlockElementNode();
                testNode4 = p.TestBlockElementNode();
            });
            
            // Act & Assert
            var walker = new TreeWalker<TestBlockElementNode>(paragraph);
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode1));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode1));
            
            Assert.That(walker.NextNode(), Is.EqualTo(child));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(child));
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode3));

            Assert.That(walker.NextNode(), Is.EqualTo(testNode4));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode4));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode3));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(child));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(child));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(testNode1));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode1));
        }
        
        [Test]
        public void MovePrevious_FiltersExpectedNodes_IncludesDeleted()
        {
            // Arrange
            TestBlockElementNode testNode1 = null!;
            TestBlockElementNode child = null!;
            TestBlockElementNode testNode3 = null!;
            TestBlockElementNode testNode4 = null!;

            var paragraph = builder.Paragraph(p =>
            {
                testNode1 = p.TestBlockElementNode(t =>
                {
                    child = t.TestBlockElementNode(t2 => t2.Text("a"));
                });
                p.Text("a");
                testNode3 = p.TestBlockElementNode();
                testNode4 = p.TestBlockElementNode();
                testNode4.Delete();
            });
            
            // Act & Assert
            var walker = new TreeWalker<TestBlockElementNode>(paragraph, true);
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode1));
            Assert.That(walker.Current, Is.EqualTo(testNode1));
            
            Assert.That(walker.NextNode(), Is.EqualTo(child));
            Assert.That(walker.Current, Is.EqualTo(child));
            
            Assert.That(walker.NextNode(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.EqualTo(testNode3));

            Assert.That(walker.NextNode(), Is.EqualTo(testNode4));
            Assert.That(walker.Current, Is.EqualTo(testNode4));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.EqualTo(testNode3));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(child));
            Assert.That(walker.Current, Is.EqualTo(child));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(testNode1));
            Assert.That(walker.Current, Is.EqualTo(testNode1));
        }

        [Test]
        public void MovePrevious_ReturnsExpectedNodes()
        {
            TextNode textNode1 = null!;
            TextNode textNode2 = null!;
            TextNode textNode3 = null!;
            var parent = builder.TestBlockElementNode(t => 
            {
                t.Paragraph(txt =>
                {
                    textNode1 = txt.Text("a");
                    textNode2 = txt.Text("b");
                });
                t.Paragraph(txt => 
                {
                    textNode3 = txt.Text("c");
                });
            });
        
            // Act & Assert
            var walker = new TreeWalker<TextNode>(parent);
            walker.NextNode();
            walker.NextNode();
            walker.NextNode();
            
            Assert.That(walker.Current, Is.EqualTo(textNode3));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(textNode2));
            Assert.That(walker.Current, Is.EqualTo(textNode2));
            
            Assert.That(walker.MovePrevious(), Is.EqualTo(textNode1));
            Assert.That(walker.Current, Is.EqualTo(textNode1));
        }
        
        [Test]
        public void DoesOnlySeekWithinParent()
        {
            // Arrange
            var paragraph = builder.Paragraph(p =>
            {
                p.Text("a");
                p.Text("a");
            });
        
            // Act & Assert
            var walker = new TreeWalker<DNode>(paragraph);

            walker.NextNode();
            walker.MovePrevious();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(walker.MovePrevious(), Is.Null);
                Assert.That(walker.Current, Is.Null);
            }
        }
    }
    
    private class NextSibling : TreeWalkerTests
    {
        [Test]
        public void NextSibling_FiltersExpectedNodes()
        {
            // Arrange
            TextNode testNode1 = null!;
            TextNode testNode3 = null!;

            builder.Paragraph(p =>
            {
                testNode1 = p.Text("a");
                p.TestNode();
                testNode3 = p.Text("a");
            });

            // Act & Assert
            var walker = new TreeWalker<TextNode>(testNode1);

            Assert.That(walker.Current, Is.EqualTo(testNode1));

            Assert.That(walker.NextSibling(), Is.EqualTo(testNode3));
            Assert.That(walker.Current, Is.Not.Null);
            Assert.That(walker.Current, Is.EqualTo(testNode3));

            Assert.That(walker.NextSibling(), Is.Null);
            Assert.That(walker.Current, Is.Null);
        }
    }
    
    private class FirstChild : TreeWalkerTests
    {
        [Test]
        public void FirstChild_FiltersExpectedNodes()
        {
            // Arrange
            TextNode testNode2 = null!;

            var paragraph = builder.Paragraph(p =>
            {
                p.TestNode();
                testNode2 = p.Text("a");
                p.Text("a");
            });

            // Act & Assert
            var walker = new TreeWalker<TextNode>(paragraph);

            Assert.That(walker.FirstChild(), Is.EqualTo(testNode2));
            Assert.That(walker.Current, Is.EqualTo(testNode2));
        }
    }
}