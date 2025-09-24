namespace Replicator.ViewModels;

public class TransformedAttributeViewModel<TAttrCode, TAttrValue>
{
    public TAttrCode AttrCode { get; }
    public TAttrValue AttrValue { get; }

    public TransformedAttributeViewModel(TAttrCode attrCode, TAttrValue attrValue)
    {
        AttrCode = attrCode;
        AttrValue = attrValue;
    }
}