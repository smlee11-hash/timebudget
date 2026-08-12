namespace TimeBudget.Models;

/// <summary>
/// 프로그램에서 사용하는 세 가지 카테고리 종류입니다.
/// DB에는 PERSONAL, WORK, OTHER 문자열로 저장됩니다.
/// </summary>
public enum CategoryCode
{
    /// <summary>개인 일정입니다. DB의 PERSONAL 값과 대응합니다.</summary>
    Personal,

    /// <summary>업무 일정입니다. DB의 WORK 값과 대응합니다.</summary>
    Work,

    /// <summary>사용자가 표시 이름을 변경할 수 있는 기타 일정입니다. DB의 OTHER 값과 대응합니다.</summary>
    Other
}
