using NUnit.Framework;
using UnityEngine;

public class TargetSetTests
{
    private TargetSet set;

    [SetUp]
    public void SetUp() => set = ScriptableObject.CreateInstance<TargetSet>();

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(set);

    [Test]
    public void NewSet_IsEmpty()
    {
        Assert.That(set.Targets, Is.Empty);
    }

    [Test]
    public void Add_SameTargetTwice_StoredOnce()
    {
        var target = new FakeTargetable();
        set.AddTargets(target);
        set.AddTargets(target);
        Assert.That(set.Targets.Count, Is.EqualTo(1));
    }

    [Test]
    public void Add_TwoTargets_BothStored()
    {
        set.AddTargets(new FakeTargetable());
        set.AddTargets(new FakeTargetable());
        Assert.That(set.Targets.Count, Is.EqualTo(2));
    }

    [Test]
    public void Remove_Target_NoLongerStored()
    {
        var target = new FakeTargetable();
        set.AddTargets(target);
        set.RemoveTargets(target);
        Assert.That(set.Targets, Has.No.Member(target));
    }

    [Test]
    public void Remove_UnknownTarget_DoesNothing()
    {
        set.AddTargets(new FakeTargetable());
        set.RemoveTargets(new FakeTargetable());
        Assert.That(set.Targets.Count, Is.EqualTo(1));
    }

    [Test]
    public void UntargetableTarget_StaysInSet()
    {
        var target = new FakeTargetable { IsTargetable = false };
        set.AddTargets(target);
        Assert.That(set.Targets, Does.Contain(target));   // the set holds existing targets; validity is filtered elsewhere
    }
}