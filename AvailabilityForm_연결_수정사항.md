# AvailabilityForm 연결 수정사항

## `TimeBudget/Forms/MainForm.cs`

### 필드 추가

```csharp
private readonly CalendarService? calendarService;
private readonly AvailabilityService? availabilityService;
```

### 생성자 교체

```csharp
public MainForm()
    : this(calendarService: null, availabilityService: null)
{
}

public MainForm(CalendarService? calendarService)
    : this(calendarService, availabilityService: null)
{
}

/// <summary>
/// 오늘 일정 조회 서비스와 가용시간 설정 서비스를 선택적으로 받습니다.
/// </summary>
public MainForm(
    CalendarService? calendarService,
    AvailabilityService? availabilityService)
{
    this.calendarService = calendarService;
    this.availabilityService = availabilityService;

    InitializeComponent();
    currentDateLabel.Text =
        $"{DateTime.Today:yyyy년 M월 d일} {GetKoreanDayName(DateTime.Today.DayOfWeek)}요일";

    BuildPages();
    ShowPage(homePagePanel, homeTabButton);
    UpdateSelectedDay(selectedCalendarDate);
}
```

### `AvailabilityButton_Click` 교체

```csharp
private void AvailabilityButton_Click(object? sender, EventArgs e)
{
    using var form = availabilityService is null
        ? new AvailabilityForm()
        : new AvailabilityForm(availabilityService);

    form.ShowDialog(this);
}
```

## `TimeBudget/Program.cs`

### `Application.Run` 교체

```csharp
Application.Run(new MainForm(
    TryCreateCalendarService(),
    TryCreateAvailabilityService()));
```

### `TryCreateAvailabilityService` 추가

```csharp
/// <summary>
/// DB 설정이 준비된 실행 환경에서는 가용시간 설정 Service를 조립합니다.
/// </summary>
private static AvailabilityService? TryCreateAvailabilityService()
{
    try
    {
        MySqlConnectionFactory connectionFactory = new();
        LocalUserContext currentUserContext = new();

        return new AvailabilityService(
            new PlannerSettingsRepository(
                connectionFactory,
                currentUserContext),
            new ExcludedDateRepository(
                connectionFactory,
                currentUserContext));
    }
    catch (IOException)
    {
        return null;
    }
    catch (JsonException)
    {
        return null;
    }
    catch (InvalidOperationException)
    {
        return null;
    }
    catch (KeyNotFoundException)
    {
        return null;
    }
}
```
