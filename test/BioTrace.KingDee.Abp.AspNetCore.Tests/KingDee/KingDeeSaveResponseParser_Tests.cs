using BioTrace.KingDee.Abp.KingDee.Parsing;
using Shouldly;
using Xunit;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeSaveResponseParser_Tests
{
    [Fact]
    public void TryParse_should_read_success_bill_ref()
    {
        const string json = """
            {"Result":{"ResponseStatus":{"IsSuccess":true,"SuccessEntitys":[{"Id":"99","Number":"SO0001"}]}}}
            """;

        var ok = KingDeeSaveResponseParser.TryParse(json, out var result);
        ok.ShouldBeTrue();
        result.IsSuccess.ShouldBeTrue();
        result.BillId.ShouldBe("99");
        result.BillNo.ShouldBe("SO0001");
    }

    [Fact]
    public void TryParse_should_read_failure_errors()
    {
        const string json = """
            {"Result":{"ResponseStatus":{"IsSuccess":false,"Errors":[{"Message":"校验失败"}]}}}
            """;

        var ok = KingDeeSaveResponseParser.TryParse(json, out var result);
        ok.ShouldBeTrue();
        result.IsSuccess.ShouldBeFalse();
        result.ErrorsJson.ShouldNotBeNullOrWhiteSpace();
    }
}
