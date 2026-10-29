namespace Whatever.Entities.Items
{
    public class Material : ItemBase
    {
        public MaterialDefinitionData MaterialDef;

        public Material(ItemDefinitionData item, MaterialDefinitionData materialDef) : base(item)
        {
            MaterialDef = materialDef;
        }

        public override bool CanUse()
        {
            // TODO : 1 회 사용 가능한가?

            return true;
        }

        public override bool TryUse(UseRequest request)
        {
            return true;
            // TODO : 1회 사용치 만큼 제거
        }
    }
}
