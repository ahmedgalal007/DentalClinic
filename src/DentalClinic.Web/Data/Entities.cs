namespace DentalClinic.Web.Data;

/// <summary>A heading with its text: a step, a question with its answer, or a problem with its solution.</summary>
public record Line(string Title, string Text);

public record CompareRow(string Label, string Implant, string Bridge, string PartialDenture);

public record WorkingDay(DayOfWeek Day, TimeOnly Opens, TimeOnly Closes);

/// <summary>What the clinic's staff can change about the clinic. There is one row.</summary>
public class ClinicSettings
{
  public int Id { get; set; }

  public string? AddressAr { get; set; }
  public string? AddressEn { get; set; }

  /// <summary>What people look for in the street, such as "next to the hotel".</summary>
  public string? LandmarkAr { get; set; }
  public string? LandmarkEn { get; set; }
  public double? Latitude { get; set; }
  public double? Longitude { get; set; }

  /// <summary>As the visitor sees it.</summary>
  public string? Phone { get; set; }
  public string? SecondPhone { get; set; }
  public string? WhatsApp { get; set; }

  public string? GoogleProfileUrl { get; set; }
  public string? FacebookUrl { get; set; }
  public string? InstagramUrl { get; set; }

  public string? DegreesAr { get; set; }
  public string? DegreesEn { get; set; }
  public int? YearsOfExperience { get; set; }
  public string? SyndicateNumber { get; set; }

  public Guid? DoctorPhotoId { get; set; }
  public Guid? EntrancePhotoId { get; set; }

  public List<WorkingDay> WorkingDays { get; set; } = [];
  public List<DateOnly> DaysOff { get; set; } = [];

  public bool OnlineBooking { get; set; }

  /// <summary>Visitors pick a free time. Without it, they send a request and staff agree on a time with them.</summary>
  public bool RealAppointments { get; set; }
  public int SlotMinutes { get; set; } = 30;

  public HomeText HomeAr { get; set; } = new();
  public HomeText HomeEn { get; set; } = new();

  public bool TakesAppointments => OnlineBooking && RealAppointments && WorkingDays.Count > 0;
}

public class HomeText
{
  public List<Line> Needs { get; set; } = [];
  public List<Line> Faqs { get; set; } = [];
}

public class Treatment
{
  public int Id { get; set; }

  /// <summary>The address without the language, such as "dentures/complete".</summary>
  public required string Slug { get; set; }
  public int Order { get; set; }
  public required TreatmentText Ar { get; set; }
  public required TreatmentText En { get; set; }

  /// <summary>When the doctor approved the text. Until then, search engines are asked not to list the page.</summary>
  public DateOnly? ReviewedOn { get; set; }
}

public class TreatmentText
{
  public string Name { get; set; } = "";
  public string Heading { get; set; } = "";
  public string Summary { get; set; } = "";

  /// <summary>The text under the page's title in search results.</summary>
  public string SearchDescription { get; set; } = "";
  public List<Line> Steps { get; set; } = [];
  public List<string> GoodFor { get; set; } = [];
  public List<string> TellFirst { get; set; } = [];
  public List<CompareRow> Compare { get; set; } = [];
  public List<Line> Faqs { get; set; } = [];
}

public class Case
{
  public int Id { get; set; }
  public required string TreatmentSlug { get; set; }
  public string? NoteAr { get; set; }
  public string? NoteEn { get; set; }
  public Guid BeforePhotoId { get; set; }
  public Guid AfterPhotoId { get; set; }
  public bool IsPublished { get; set; }
  public DateTime CreatedAt { get; set; }
}

/// <summary>A film of a patient's treatment. YouTube keeps the film itself, and shows it at any speed of connection.</summary>
public class CaseVideo
{
  public int Id { get; set; }
  public string YouTubeId { get; set; } = "";
  public string TreatmentSlug { get; set; } = "";
  public string TitleAr { get; set; } = "";
  public string SummaryAr { get; set; } = "";

  /// <summary>Without an English title, the video is only on the Arabic pages.</summary>
  public string? TitleEn { get; set; }
  public string? SummaryEn { get; set; }

  /// <summary>The picture before the video starts.</summary>
  public Guid CoverPhotoId { get; set; }

  /// <summary>Filmed with the phone upright.</summary>
  public bool IsUpright { get; set; }

  /// <summary>The large one at the top of the home page.</summary>
  public bool IsMain { get; set; }
  public bool IsPublished { get; set; }

  /// <summary>In UTC.</summary>
  public DateTime CreatedAt { get; set; }

  public bool HasEnglish => !string.IsNullOrWhiteSpace(TitleEn) && !string.IsNullOrWhiteSpace(SummaryEn);
}

public class Article
{
  public int Id { get; set; }
  public string Slug { get; set; } = "";
  public string TitleAr { get; set; } = "";
  public string SummaryAr { get; set; } = "";
  public string BodyAr { get; set; } = "";

  /// <summary>The English version is optional. Without a title, the article is only in Arabic.</summary>
  public string? TitleEn { get; set; }
  public string? SummaryEn { get; set; }
  public string? BodyEn { get; set; }

  public Guid? PhotoId { get; set; }

  /// <summary>In UTC. An article without it is a draft.</summary>
  public DateTime? PublishedAt { get; set; }
  public DateTime UpdatedAt { get; set; }

  public bool HasEnglish => !string.IsNullOrWhiteSpace(TitleEn) && !string.IsNullOrWhiteSpace(BodyEn);
}

public class Photo
{
  public Guid Id { get; set; }
  public required byte[] Large { get; set; }
  public required byte[] Small { get; set; }
}

public enum BookingStatus
{
  New,
  Confirmed,
  Cancelled
}

public class Booking
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public required string Phone { get; set; }
  public string? TreatmentSlug { get; set; }
  public string? Note { get; set; }

  /// <summary>The clinic's own time, so a change of daylight saving never moves an appointment. Null for a request.</summary>
  public DateTime? StartsAt { get; set; }
  public BookingStatus Status { get; set; }

  /// <summary>In UTC.</summary>
  public DateTime CreatedAt { get; set; }
}
