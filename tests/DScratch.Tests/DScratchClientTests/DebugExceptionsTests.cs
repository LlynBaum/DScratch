using DScratch.Client.Pages.Editor.Debugging;
using DScratch.Client.Services;
using DScratch.Interactions;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Transactions;
using DScratch.Transactions.Steps;

namespace DScratch.Tests.DScratchClientTests;

public class DebugExceptionsTests
{
    [Test]
    public void ReportException_StoresExceptionAndKeyPressInfoAndRaisesEvent()
    {
        var service = new EditorDebugService();
        var eventCount = 0;
        service.ExceptionReported += () => eventCount++;

        var keyPressInfo = new KeyPressInfo
        {
            InputType = "insertText",
            Data = "a",
            Selection = new SelectionInfo
            {
                AnchorId = "client-1",
                AnchorOffset = 2,
                FocusId = "client-1",
                FocusOffset = 5,
                Direction = SelectionDirection.Forward
            }
        };
        var exception = new InvalidOperationException("Test failure");

        service.ReportException(exception, keyPressInfo);

        Assert.That(eventCount, Is.EqualTo(1));
        Assert.That(service.Exceptions, Has.Count.EqualTo(1));
        Assert.That(service.Exceptions[0].Exception, Is.SameAs(exception));
        Assert.That(service.Exceptions[0].KeyPressInfo, Is.SameAs(keyPressInfo));
    }

    [Test]
    public void ClearExceptions_ClearsListAndRaisesEvent()
    {
        var service = new EditorDebugService();
        service.ReportException(new Exception("Boom"), null);

        var eventCount = 0;
        service.ExceptionReported += () => eventCount++;

        service.ClearExceptions();

        Assert.That(eventCount, Is.EqualTo(1));
        Assert.That(service.Exceptions, Is.Empty);
    }

    [Test]
    public void StepsReflectionHelper_ExtractsStepNameAndPrimaryConstructorFields()
    {
        var parent = new ParagraphNode(new NodeId("c", 1), null, null);
        var textNode = new TextNode(new NodeId("c", 2), null, null, "Hello");
        var step = new InsertStep(textNode, parent);

        var data = StepsReflectionHelper.GetStepData(step);

        Assert.That(data.Name, Is.EqualTo(nameof(InsertStep)));
        Assert.That(data.Fields, Does.ContainKey("node"));
        Assert.That(data.Fields, Does.ContainKey("parent"));
        Assert.That(data.Fields["node"], Is.EqualTo(textNode.ToString()));
        Assert.That(data.Fields["parent"], Is.EqualTo(parent.ToString()));
    }

    [Test]
    public void StepsReflectionHelper_HandlesNullableAndEnumFields()
    {
        var startId = new NodeId("c", 3);
        var step = new UpdateMarkStep(startId, null, MarkKey.FontWeight, "bold");

        var data = StepsReflectionHelper.GetStepData(step);

        Assert.That(data.Name, Is.EqualTo(nameof(UpdateMarkStep)));
        Assert.That(data.Fields["start"], Is.EqualTo("c-3"));
        Assert.That(data.Fields["end"], Is.Null);
        Assert.That(data.Fields["key"], Is.EqualTo("FontWeight"));
        Assert.That(data.Fields["value"], Is.EqualTo("bold"));
    }
}
