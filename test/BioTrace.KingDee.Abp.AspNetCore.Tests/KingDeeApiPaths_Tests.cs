using BioTrace.KingDee.Abp.KingDee;
using Shouldly;
using Xunit;

namespace BioTrace.KingDee.Abp;

public class KingDeeApiPaths_Tests
{
    [Fact]
    public void ExecuteBillQuery_path_should_end_with_common_kdsvc()
    {
        KingDeeApiPaths.ExecuteBillQuery.ShouldEndWith(".common.kdsvc");
    }

    [Fact]
    public void Save_path_should_contain_DynamicFormService()
    {
        KingDeeApiPaths.Save.ShouldContain("DynamicFormService.Save");
    }
}
