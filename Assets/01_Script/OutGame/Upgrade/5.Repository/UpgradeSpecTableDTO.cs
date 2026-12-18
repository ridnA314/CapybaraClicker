using System;
using System.Collections.Generic;

// 서버가 보내는 업그레이드 기획 값 표 전체의 JSON 모양. 필드 이름은 JSON 키와 같아야 한다.
[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> specs;
}
