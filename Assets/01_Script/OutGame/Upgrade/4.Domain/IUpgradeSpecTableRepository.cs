using System.Collections.Generic;
using System.Threading.Tasks;

// 업그레이드 기획 값 표를 읽어 오는 약속. 어디서 어떻게 읽는지는 구현이 정한다.
// 받지 못했거나 데이터가 깨졌으면 예외 대신 null을 돌려준다.
public interface IUpgradeSpecTableRepository
{
    // 업그레이드 기획 값 목록을 돌려준다. 받지 못했으면 null이다.
    Task<IReadOnlyList<UpgradeSpec>> LoadSpecsAsync();
}
