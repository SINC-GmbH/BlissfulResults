using BlissfulResults.CanThrow;

using AwesomeAssertions;

namespace BlissfulResults.Tests.Failures;

/// <summary>
///     The extension point: a typed slot is written and read by naming its type, never a string key.
/// </summary>
public class FailurePropertyTests
{
    private sealed record ObjectIdProperty(string Value) : IFailureProperty<ObjectIdProperty, string>
    {
        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }

    private sealed record RetryCountProperty(int Value) : IFailureProperty<RetryCountProperty, int>
    {
        public static Func<IEnumerable<int>, int> Aggregator => Aggregators.MaxOrDefault<int>();
    }

    private sealed record UniqueTenantProperty(string Value)
        : IFailureProperty<UniqueTenantProperty, string>
    {
        public static Func<IEnumerable<string>, string?> Aggregator
            => Aggregators.SingleOrDefault<string>("Several tenants present");
    }

    private sealed record NoteProperty(string? Value) : IFailureProperty<NoteProperty, string?>
    {
        public static Func<IEnumerable<string?>, string?> Aggregator => Aggregators.FirstOrDefault<string?>();
    }

    private sealed record CustomerNumberProperty(string Value) : IFailureProperty<CustomerNumberProperty, string>
    {
        public static string Label => "Customer";

        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }

    private sealed record Region(string Value) : IFailureProperty<Region, string>
    {
        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }

    private sealed record RegionProperty(string Value) : IFailureProperty<RegionProperty, string>
    {
        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }

    private sealed record InvalidFieldsProperty(IReadOnlyCollection<string> Value)
        : IFailureProperty<InvalidFieldsProperty, IReadOnlyCollection<string>>
    {
        public static Func<IEnumerable<IReadOnlyCollection<string>>, IReadOnlyCollection<string>?> Aggregator
            => Aggregators.Concat<string>();
    }

    private static Failure WithInvalidFields(params string[] fields)
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .WithProperty<InvalidFieldsProperty, IReadOnlyCollection<string>>(
                new InvalidFieldsProperty(fields.ToList()))
            .BuildFailure();

    [Fact]
    public void A_slot_round_trips()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("order-7"))
            .BuildFailure();

        failure
            .GetProperty<ObjectIdProperty, string>()
            .Should().Be("order-7");
        failure
            .HasProperty<ObjectIdProperty, string>()
            .Should().BeTrue();
    }

    [Fact]
    public void An_absent_slot_reads_as_default()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();

        failure
            .GetProperty<ObjectIdProperty, string>()
            .Should().BeNull();
        failure
            .GetProperty<RetryCountProperty, int>()
            .Should().Be(0);
        failure
            .HasProperty<ObjectIdProperty, string>()
            .Should().BeFalse();
    }

    [Fact]
    public void A_value_type_slot_works_too()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(3))
            .BuildFailure();

        failure
            .GetProperty<RetryCountProperty, int>()
            .Should().Be(3);
    }

    [Fact]
    public void Reading_a_slot_on_a_result_aggregates_across_failures()
    {
        var result = Result.Fail(
        [
            FailureBuilder
                .For(new ErrorCode("ERR-1"), "One")
                .WithProperty<RetryCountProperty, int>(new RetryCountProperty(2))
                .BuildFailure(),
            FailureBuilder
                .For(new ErrorCode("ERR-2"), "Two")
                .WithProperty<RetryCountProperty, int>(new RetryCountProperty(5))
                .BuildFailure()
        ]);

        result
            .GetProperty<RetryCountProperty, int>()
            .Should().Be(5);
    }

    [Fact]
    public void A_result_tells_whether_any_failure_carries_a_slot()
    {
        var result = Result.Fail(
        [
            FailureBuilder
                .For(new ErrorCode("ERR-1"), "One")
                .BuildFailure(),
            FailureBuilder
                .For(new ErrorCode("ERR-2"), "Two")
                .WithProperty<RetryCountProperty, int>(new RetryCountProperty(0))
                .BuildFailure()
        ]);

        result
            .HasProperty<RetryCountProperty, int>()
            .Should().BeTrue();
        result
            .HasProperty<ObjectIdProperty, string>()
            .Should().BeFalse();
        Result
            .Ok()
            .HasProperty<RetryCountProperty, int>()
            .Should().BeFalse();
    }

    [Fact]
    public void The_first_or_default_aggregator_takes_the_first_value_present()
    {
        var result = Result.Fail(
        [
            FailureBuilder
                .For(new ErrorCode("ERR-1"), "One")
                .BuildFailure(),
            FailureBuilder
                .For(new ErrorCode("ERR-2"), "Two")
                .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("second"))
                .BuildFailure()
        ]);

        result
            .GetProperty<ObjectIdProperty, string>()
            .Should().Be("second");
    }

    [Fact]
    public void The_single_or_default_aggregator_rejects_disagreeing_failures()
    {
        var result = Result.Fail(
        [
            FailureBuilder
                .For(new ErrorCode("ERR-1"), "One")
                .WithProperty<UniqueTenantProperty, string>(new UniqueTenantProperty("a"))
                .BuildFailure(),
            FailureBuilder
                .For(new ErrorCode("ERR-2"), "Two")
                .WithProperty<UniqueTenantProperty, string>(new UniqueTenantProperty("b"))
                .BuildFailure()
        ]);

        var reading = () => result.GetProperty<UniqueTenantProperty, string>();

        reading
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Several tenants present");
    }

    [Fact]
    public void Slots_render_their_values_under_their_keys_after_the_known_properties()
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("order-7"))
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(3))
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-1: Title
                  Severity: Normal
                  ObjectId: order-7
                  RetryCount: 3
                """.ReplaceLineEndings());

    [Fact]
    public void Slots_take_part_in_equality()
    {
        var one = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
            .BuildFailure();
        var same = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
            .BuildFailure();
        var other = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("b"))
            .BuildFailure();

        one.Should().Be(same);
        one.Should().NotBe(other);
    }

    [Fact]
    public void A_collection_slot_compares_by_its_content()
    {
        var one = WithInvalidFields("Name", "Email");
        var same = WithInvalidFields("Name", "Email");

        one.Should().Be(same);
        one
            .GetHashCode()
            .Should().Be(same.GetHashCode());
        one.Should().NotBe(WithInvalidFields("Name"));
    }

    [Fact]
    public void A_collection_slot_ignores_the_order_of_its_elements()
    {
        var one = WithInvalidFields("Name", "Email");
        var reordered = WithInvalidFields("Email", "Name");

        one.Should().Be(reordered);
        one
            .GetHashCode()
            .Should().Be(reordered.GetHashCode());
    }

    [Fact]
    public void A_collection_slot_counts_duplicates()
        => WithInvalidFields("Name", "Name", "Email")
            .Should().NotBe(WithInvalidFields("Name", "Email", "Email"));

    [Fact]
    public void A_collection_slot_renders_its_elements()
        => WithInvalidFields("Name", "Email")
            .ToString()
            .Should().Be(
                """
                ERR-1: Title
                  Severity: Normal
                  InvalidFields: [Name, Email]
                """.ReplaceLineEndings());

    [Fact]
    public void Writing_a_slot_twice_keeps_the_last_value()
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("first"))
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("second"))
            .BuildFailure()
            .GetProperty<ObjectIdProperty, string>()
            .Should().Be("second");

    [Fact]
    public void Slots_render_alongside_every_known_property()
        => FailureBuilder
            .For(new ErrorCode("ERR-42"), "Title")
            .WithDetails("Detail")
            .WithSeverity(FailureSeverity.High)
            .WithTraceId("trace-1")
            .WithOrigin(new FailureOrigin("Asm", "/src/File.cs", 42))
            .WithException(new InvalidOperationException("boom"))
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("order-7"))
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(3))
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-42: Title
                  Details: Detail
                  Severity: High
                  TraceId: trace-1
                  Origin: Asm (/src/File.cs:42)
                  Exception: System.InvalidOperationException: boom
                  ObjectId: order-7
                  RetryCount: 3
                """.ReplaceLineEndings());

    [Fact]
    public void A_slot_without_a_value_is_left_out_of_the_rendering()
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .WithProperty<NoteProperty, string?>(new NoteProperty(null))
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("order-7"))
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-1: Title
                  Severity: Normal
                  ObjectId: order-7
                """.ReplaceLineEndings());

    [Fact]
    public void A_failed_result_renders_the_slots_of_each_failure()
        => Result
            .Fail([
                FailureBuilder
                    .For(new ErrorCode("ERR-1"), "One")
                    .WithOrigin(FailureOrigin.Unknown)
                    .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
                    .BuildFailure(),
                FailureBuilder
                    .For(new ErrorCode("ERR-2"), "Two")
                    .WithOrigin(FailureOrigin.Unknown)
                    .WithProperty<RetryCountProperty, int>(new RetryCountProperty(5))
                    .BuildFailure(),
            ])
            .ToString()
            .Should().Be(
                """
                Failure:
                ERR-1: One
                  Severity: Normal
                  ObjectId: a
                ERR-2: Two
                  Severity: Normal
                  RetryCount: 5
                """.ReplaceLineEndings());

    [Fact]
    public void A_failure_with_a_slot_differs_from_one_without()
    {
        var with = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
            .BuildFailure();
        var without = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();

        with.Should().NotBe(without);
        without.Should().NotBe(with);
    }

    [Fact]
    public void Failures_with_different_slots_differ()
    {
        var one = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
            .BuildFailure();
        var other = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(1))
            .BuildFailure();

        one.Should().NotBe(other);
    }

    [Fact]
    public void The_order_slots_are_written_in_does_not_affect_equality()
    {
        var one = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(1))
            .BuildFailure();
        var same = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(1))
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("a"))
            .BuildFailure();

        one.Should().Be(same);
        one
            .GetHashCode()
            .Should().Be(same.GetHashCode());
    }

    [Fact]
    public void A_value_type_slot_takes_part_in_equality()
    {
        var one = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(1))
            .BuildFailure();
        var same = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(1))
            .BuildFailure();
        var other = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<RetryCountProperty, int>(new RetryCountProperty(2))
            .BuildFailure();

        one.Should().Be(same);
        one.Should().NotBe(other);
    }

    [Fact]
    public void A_slot_is_shown_under_its_type_name_without_the_property_suffix()
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty("order-7"))
            .WithProperty<Region, string>(new Region("north"))
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-1: Title
                  Severity: Normal
                  ObjectId: order-7
                  Region: north
                """.ReplaceLineEndings());

    [Fact]
    public void A_declared_label_replaces_the_default()
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .WithProperty<CustomerNumberProperty, string>(new CustomerNumberProperty("c-42"))
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-1: Title
                  Severity: Normal
                  Customer: c-42
                """.ReplaceLineEndings());

    [Fact]
    public void Two_property_types_are_two_slots_even_under_the_same_label()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithProperty<Region, string>(new Region("north"))
            .WithProperty<RegionProperty, string>(new RegionProperty("south"))
            .BuildFailure();

        failure
            .GetProperty<Region, string>()
            .Should().Be("north");
        failure
            .GetProperty<RegionProperty, string>()
            .Should().Be("south");
    }

}
