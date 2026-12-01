using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     An if/else over the success track: exactly one branch runs, and a failed input takes neither.
/// </summary>
public class ChooseExtensionTests
{
    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = MockResults
            .GenericThatWorked()
            .Choose(_ => false, value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = MockResults
            .GenericSomethingBroke()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => false, value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => false, value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => false, value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => false, value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => false, value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => true, value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => false, value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => false, value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => true, value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Result.Ok(value.Length), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Result.Ok(value.Length), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Result.Fail<int>(TestFailures.SideEffectBroke()), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Task.FromResult(Result.Ok(value.Length)), value => Result.Ok(0));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Ok(0));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_binds_to_the_true_branch_when_the_condition_holds()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_binds_to_the_false_branch_when_the_condition_does_not_hold()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(false), value => Task.FromResult(Result.Ok(value.Length)), value => Task.FromResult(Result.Ok(0)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_fails_when_the_chosen_branch_fails()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Ok(0)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_takes_neither_branch_when_the_input_failed()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Choose(_ => Task.FromResult(true), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())), value => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }
}
