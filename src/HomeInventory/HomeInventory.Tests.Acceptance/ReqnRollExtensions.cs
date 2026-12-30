namespace HomeInventory.Tests.Acceptance;

internal static class ReqnRollExtensions
{
    extension(IReqnrollOutputHelper outputHelper)
    {
        internal void AddAttachmentAsLink(string path) => outputHelper.WriteLine($"[Attachment: {path}]");
    }
}

