using DScratch.Nodes;
using DScratch.Rendering;
using DScratch.Tests.Helpers;
using DScratch.Tests.Helpers.TestNodes;
using DScratch.Transactions;

namespace DScratch.Tests.DScratchTests.Rendering;

[TestFixture]
public class NodeRenderExtensionsTests
{
    private class ToInsert
    {
        [Test]
        public void WhenParentIsNull_FallbackToRoot()
        {
            // Arrange
            var node = new TreeBuilder().Paragraph();

            // Act
            var result = node.ToInsertSteps();
            
            // Assert
            Assert.That(result, Has.Length.EqualTo(2));
            Assert.That(result[0], Is.TypeOf<StepDiff.InsertElementDiff>());
            
            var insert = (StepDiff.InsertElementDiff)result[0];
            using (Assert.EnterMultipleScope())
            {
                Assert.That(insert.ParentId, Is.EqualTo("Root"));
                Assert.That(insert.PreviousSiblingId, Is.Null);
            }
        }
        
        [Test]
        public void WhenParentIsNull_OriginIsFirstActiveElement()
        {
            // Arrange - Single node, manual setup is fine
            var builder = new TreeBuilder();

            var origin = builder.Paragraph();
            builder.Paragraph().Delete();
            var node = builder.Paragraph();

            // Act
            var result = node.ToInsertSteps();
            
            // Assert
            Assert.That(result, Has.Length.EqualTo(2));
            Assert.That(result[0], Is.TypeOf<StepDiff.InsertElementDiff>());
            
            var step = (StepDiff.InsertElementDiff)result[0];
            Assert.That(step.PreviousSiblingId, Is.EqualTo(origin.Id.Value));
        }
        
        [Test]
        public void Element_ReturnsInsertElementDiff()
        {
            // Arrange
            var builder = new TreeBuilder();
            ParagraphNode paragraph = null!;

            // 0: Parent Element
            builder.TestBlockElementNode(t =>
            {
                t.TestNode(); // 1: Empty node sibling
                
                // 2: ParagraphNode
                paragraph = t.Paragraph(p =>
                {
                    p.Text("a"); // 3: TextNode
                });
            });
            
            // Act
            var result = paragraph.ToInsertSteps();
            
            // Assert
            Assert.That(result, Has.Length.EqualTo(5));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result[0], Is.TypeOf<StepDiff.InsertElementDiff>());
                Assert.That(result[1], Is.TypeOf<StepDiff.UpdateMarksDiff>());
                Assert.That(result[2], Is.TypeOf<StepDiff.InsertElementDiff>());
                Assert.That(result[3], Is.TypeOf<StepDiff.InsertTextDiff>());
                Assert.That(result[4], Is.TypeOf<StepDiff.UpdateMarksDiff>());
            }
            
            using (Assert.EnterMultipleScope())
            {
                var insertParagraph = (StepDiff.InsertElementDiff)result[0];
                Assert.That(insertParagraph.ParentId, Is.EqualTo("Test-0"));
                Assert.That(insertParagraph.PreviousSiblingId, Is.EqualTo("Test-1"));
                Assert.That(insertParagraph.NewNodeId, Is.EqualTo("Test-2"));
                Assert.That(insertParagraph.TagName, Is.EqualTo("p"));
                
                var updateMarkParagraph = (StepDiff.UpdateMarksDiff)result[1];
                Assert.That(updateMarkParagraph.NodeId, Is.EqualTo("Test-2"));
                Assert.That(updateMarkParagraph.Marks, Is.Empty);
                
                var textRun = (StepDiff.InsertElementDiff)result[2];
                Assert.That(textRun.ParentId, Is.EqualTo("Test-2"));
                Assert.That(textRun.PreviousSiblingId, Is.Null);
                Assert.That(textRun.NewNodeId, Is.EqualTo("Test-3"));
                Assert.That(textRun.TagName, Is.EqualTo("span"));
                
                var insertText = (StepDiff.InsertTextDiff)result[3];
                Assert.That(insertText.ParentId, Is.EqualTo("Test-3"));
                Assert.That(insertText.Offset, Is.EqualTo(0));
                Assert.That(insertText.Text, Is.EqualTo("a"));
                
                var updateMarkLeftText = (StepDiff.UpdateMarksDiff)result[4];
                Assert.That(updateMarkLeftText.NodeId, Is.EqualTo("Test-3"));
                Assert.That(updateMarkLeftText.Marks, Is.Empty);
            }
        }
        
        [Test]
        public void TextElement_ReturnsExpectedSteps()
        {
            // Arrange
            var builder = new TreeBuilder();
            ParagraphNode paragraph = null!;

            // 0: Parent Element
            builder.TestBlockElementNode(t =>
            {
                t.TestNode(); // 1: Empty node sibling
                
                // 2: ParagraphNode
                paragraph = t.Paragraph(p =>
                {
                    p.Text("a"); // 3: TextNode
                    
                    // 4: TestInlineElementNode
                    p.Link("b", "darki.dev");
                    p.Link("f", "", "").Delete();
                    
                    p.Text("c"); // 7: TextNode
                });
            });
            
            // Act
            var result = paragraph.ToInsertSteps();

            // Assert
            Assert.That(result, Has.Length.EqualTo(12));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result[0], Is.TypeOf<StepDiff.InsertElementDiff>());
                Assert.That(result[1], Is.TypeOf<StepDiff.UpdateMarksDiff>());
                
                Assert.That(result[2], Is.TypeOf<StepDiff.InsertElementDiff>());
                Assert.That(result[3], Is.TypeOf<StepDiff.InsertTextDiff>());
                Assert.That(result[4], Is.TypeOf<StepDiff.UpdateMarksDiff>());
                
                Assert.That(result[5], Is.TypeOf<StepDiff.InsertElementDiff>());
                Assert.That(result[6], Is.TypeOf<StepDiff.InsertTextDiff>());
                Assert.That(result[7], Is.TypeOf<StepDiff.UpdateMarksDiff>());
                Assert.That(result[8], Is.TypeOf<StepDiff.UpdateAttributesDiff>());
                
                Assert.That(result[9], Is.TypeOf<StepDiff.InsertElementDiff>());
                Assert.That(result[10], Is.TypeOf<StepDiff.InsertTextDiff>());
                Assert.That(result[11], Is.TypeOf<StepDiff.UpdateMarksDiff>());
            }
            
            using (Assert.EnterMultipleScope())
            {
                var insertParagraph = (StepDiff.InsertElementDiff)result[0];
                Assert.That(insertParagraph.ParentId, Is.EqualTo("Test-0"));
                Assert.That(insertParagraph.PreviousSiblingId, Is.EqualTo("Test-1"));
                Assert.That(insertParagraph.NewNodeId, Is.EqualTo("Test-2"));
                
                var updateParagraph = (StepDiff.UpdateMarksDiff)result[1];
                Assert.That(updateParagraph.NodeId, Is.EqualTo("Test-2"));
                Assert.That(updateParagraph.Marks, Is.Empty);
                
                var leftTextSpan = (StepDiff.InsertElementDiff)result[2];
                Assert.That(leftTextSpan.ParentId, Is.EqualTo("Test-2"));
                Assert.That(leftTextSpan.PreviousSiblingId, Is.Null);
                Assert.That(leftTextSpan.NewNodeId, Is.EqualTo("Test-3"));
                
                var insertLeftText = (StepDiff.InsertTextDiff)result[3];
                Assert.That(insertLeftText.ParentId, Is.EqualTo("Test-3"));
                Assert.That(insertLeftText.Offset, Is.EqualTo(0));
                Assert.That(insertLeftText.Text, Is.EqualTo("a"));
                
                var updateMarkLeftText = (StepDiff.UpdateMarksDiff)result[4];
                Assert.That(updateMarkLeftText.NodeId, Is.EqualTo("Test-3"));
                Assert.That(updateMarkLeftText.Marks, Is.Empty);

                var insertTestElement = (StepDiff.InsertElementDiff)result[5];
                Assert.That(insertTestElement.ParentId, Is.EqualTo("Test-2"));
                Assert.That(insertTestElement.PreviousSiblingId, Is.EqualTo("Test-3"));
                Assert.That(insertTestElement.NewNodeId, Is.EqualTo("Test-4"));
                
                var insertText = (StepDiff.InsertTextDiff)result[6];
                Assert.That(insertText.ParentId, Is.EqualTo("Test-4"));
                Assert.That(insertText.Offset, Is.EqualTo(0));
                Assert.That(insertText.Text, Is.EqualTo("b"));
                
                var updateMarkTestElement = (StepDiff.UpdateMarksDiff)result[7];
                Assert.That(updateMarkTestElement.NodeId, Is.EqualTo("Test-4"));
                Assert.That(updateMarkTestElement.Marks, Is.Empty);
                
                var updateAttributesDiff = (StepDiff.UpdateAttributesDiff)result[8];
                Assert.That(updateAttributesDiff.NodeId, Is.EqualTo("Test-4"));
                Assert.That(updateAttributesDiff.Attributes, Is.EqualTo(new Dictionary<string, string>
                {
                    { "href", "darki.dev" },
                    { "target", "_self" },
                }));
                
                var insertRightTextSpan = (StepDiff.InsertElementDiff)result[9];
                Assert.That(insertRightTextSpan.ParentId, Is.EqualTo("Test-2"));
                Assert.That(insertRightTextSpan.PreviousSiblingId, Is.EqualTo("Test-4"));
                Assert.That(insertRightTextSpan.NewNodeId, Is.EqualTo("Test-6"));
                
                var insertRightText = (StepDiff.InsertTextDiff)result[10];
                Assert.That(insertRightText.ParentId, Is.EqualTo("Test-6"));
                Assert.That(insertRightText.Offset, Is.EqualTo(0));
                Assert.That(insertRightText.Text, Is.EqualTo("c"));
                
                var updateMarkRightText = (StepDiff.UpdateMarksDiff)result[11];
                Assert.That(updateMarkRightText.NodeId, Is.EqualTo("Test-6"));
                Assert.That(updateMarkRightText.Marks, Is.Empty);
            }
        }
    }
    
    private class ToDelete
    {
        [Test]
        public void Elements_ReturnDeleteElementDiff()
        {
            // Arrange
            var builder = new TreeBuilder();
            TestBlockElementNode testElement = null!;
            
            // 0: Parent Element
            builder.TestBlockElementNode(t =>
            {
                testElement = t.TestBlockElementNode(); // 1: Target Element
            });
            
            // Act
            var result = testElement.ToDeleteSteps();
            
            // Assert
            Assert.That(result, Is.TypeOf<StepDiff.DeleteElementDiff>());
            var step = (StepDiff.DeleteElementDiff)result;
            Assert.That(step.TargetId, Is.EqualTo("Test-1"));
        }
    }
}