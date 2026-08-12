namespace TimeBudget.Models;

/// <summary>
/// categories 테이블의 한 행을 표현하는 Model입니다.
/// 개인, 업무, 기타 카테고리의 이름과 색상을 한 객체에 담습니다.
/// 담당자 A의 CategoryRepository가 이 객체를 조회하고 수정합니다.
/// </summary>
public sealed class Category
{
    /// <summary>DB의 category_id입니다. 카테고리 한 행을 구분하는 고유 번호입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>DB의 user_id입니다. 이 카테고리를 소유한 사용자 번호입니다.</summary>
    public int UserId { get; set; }

    /// <summary>
    /// DB의 category_code입니다.
    /// 화면 이름이 바뀌어도 Personal, Work, Other라는 내부 종류는 바뀌지 않습니다.
    /// </summary>
    public CategoryCode CategoryCode { get; set; }

    /// <summary>
    /// DB의 name입니다. 화면에 표시할 이름입니다.
    /// Other 카테고리만 사용자가 이름을 변경할 수 있습니다.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>DB의 color_key입니다. #7E57C2처럼 #RRGGBB 형식의 색상값입니다.</summary>
    public string ColorKey { get; set; } = string.Empty;

    /// <summary>DB의 is_editable입니다. 카테고리 이름을 수정할 수 있는지 나타냅니다.</summary>
    public bool IsEditable { get; set; }

    /// <summary>DB의 is_active입니다. 현재 프로그램에서 사용하는 카테고리인지 나타냅니다.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>DB의 sort_order입니다. 화면에서 카테고리를 보여 줄 순서입니다.</summary>
    public int SortOrder { get; set; }

    /// <summary>DB의 created_at입니다. 카테고리 행이 처음 만들어진 시각입니다.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>DB의 updated_at입니다. 카테고리 행이 마지막으로 수정된 시각입니다.</summary>
    public DateTime UpdatedAt { get; set; }
}
