using BioTrace.KingDee.Abp.KingDee.Parsing;
using Shouldly;
using Xunit;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeePushResultParser_Tests
{
    [Fact]
    public void TryParseFirstBillNo_should_read_success_entity()
    {
        const string json = """
            {"Result":{"ResponseStatus":{"IsSuccess":true,"SuccessEntitys":[{"Id":"100","Number":"DN0001"}]}}}
            """;

        var ok = KingDeePushResultParser.TryParseFirstBillNo(json, out var no, out var id);
        ok.ShouldBeTrue();
        no.ShouldBe("DN0001");
        id.ShouldBe("100");
    }

    [Fact]
    public void TryParseConvertSuccessFirstBillRef_should_read_convert_branch()
    {
        const string json = """
            {"Result":{
              "ResponseStatus":{"IsSuccess":false,"Errors":[{"Message":"FStockID必填"}]},
              "ConvertResponseStatus":{"IsSuccess":true,"SuccessEntitys":[{"Id":352911,"Number":null,"DIndex":0}]}
            }}
            """;

        var ok = KingDeePushResultParser.TryParseConvertSuccessFirstBillRef(json, out var id, out var no);
        ok.ShouldBeTrue();
        id.ShouldBe("352911");
        no.ShouldBeNull();
    }

    [Fact]
    public void TryParseAllPushMappings_should_map_source_to_target()
    {
        const string json = """
            {"Result":{"ResponseStatus":{"IsSuccess":true,"SuccessEntitys":[
              {"Id":"10","Number":"DN0001","SourceBillNumber":"SO0001"},
              {"Id":"11","Number":"DN0002","SourceBillNumber":"SO0002"}
            ]}}}
            """;

        var src = new[] { "SO0001", "SO0002" };
        var ok = KingDeePushResultParser.TryParseAllPushMappings(json, src, out var maps, out var err);
        ok.ShouldBeTrue();
        err.ShouldBeNull();
        maps.Count.ShouldBe(2);
        maps.ShouldContain(m => m.SourceBillNumber == "SO0001" && m.TargetBillNumber == "DN0001");
        maps.ShouldContain(m => m.SourceBillNumber == "SO0002" && m.TargetBillNumber == "DN0002");
    }
}
