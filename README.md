# Unity-UtilityAI

A utility AI for Unity. An agent asks a **reasoner** what to do; the reasoner answers with a **decision** (one
action, perhaps with what it acts on) and the reasons for it, and changes nothing. The game carries the action out
and **commits** it to the agent's memory. It fits an NPC's day, a real-time enemy, an opponent taking turns or a
companion with goals.

- **Requires:**
  - Unity 6;
  - [Unity-Extensions](https://github.com/Privnoval016/Unity-Extensions), for conditions, the type picker and menu
    paths.
- **Optional:** Odin Inspector.
- **Namespace:** `UtilityAI` (editor tools: `UtilityAI.EditorTools`).

## Assemblies

| Assembly | Folder | What it holds |
|---|---|---|
| `UtilityAI` | `Runtime/` | Reasoners, options, considerations, memory, records |
| `UtilityAI.Editor` | `Editor/` | Drawers, validation and the decision window (editor only) |
| `UtilityAI.Samples` | `Samples/` | Four small agents built in code |
| `UtilityAI.Tests`, `UtilityAI.Editor.Tests`, `UtilityAI.Isolation.Tests` | `Tests/` | EditMode tests, compiled only when tests are included |

None is auto-referenced. A game assembly lists `UtilityAI`.

## Quick start

A context is whatever the game passes a decision; an action is the game's own class.

```csharp
public sealed class Guard { public bool SeesIntruder; }

[Serializable]
public sealed class GuardAction { public string Animation; }

[Serializable]
public sealed class SeesIntruder : ICondition<Guard>
{
    public bool Evaluate(Guard context) => context.SeesIntruder;
}

var reasoner = new Reasoner<Guard, GuardAction>();
reasoner.Options.Add(new Option<Guard, GuardAction, NoSubject>("chase", new GuardAction())
    { Gate = new SeesIntruder(), Tier = 1 });
reasoner.Options.Add(new Option<Guard, GuardAction, NoSubject>("patrol", new GuardAction()));

var memory = new AgentMemory();                       // one per agent
var random = new SeededRandom(seed);                  // keep the seed to replay a run

var decision = reasoner.Decide(context, memory, random);
if (decision.Action != null) Play(decision.Action);
memory.Commit(decision);                              // or Begin now and End later, for an action that lasts
```

To author reasoners in the Inspector, close the asset type in one line:

```csharp
[CreateAssetMenu]
public sealed class GuardReasonerAsset : ReasonerAsset<Guard, GuardAction, NoSubject> { }
```

## How a decision is made

1. **Candidates** are gathered: the reasoner's options, then any offered by its option sources. An option that acts on
   something becomes one candidate per subject. Its subjects come from its own `Subjects` source; without one, from
   the reasoner's Action Subjects, which answers for its action.
2. A candidate is **dropped** if it can't be used now: a gate is false, a limit is hit, its weight ends at 0, it has
   no subject, or its nested choice has nothing inside. The record keeps why.
3. The highest **tier** with anything left is taken. An option's tier is its base plus the boosts whose conditions hold.
4. Within that tier the reasoner rolls **in proportion to weight**, or among only the best (Selection settings).
5. With nothing left, the **fallback** option answers; without one, the decision is nothing.

## The rules

- **A value through a curve** in your own code: `curve.At(value, min, max)`.
- **Weight** is base x every consideration x modifiers x inertia. A value that is not a number drops the candidate;
  negatives count as 0; 0 is never chosen. Many factors shrink a weight.
- **Draws** happen only between two or more, in a fixed order: subject, option, then the nested choice. The same
  context, memory, settings and draws give the same decision. Option and subject sources must list in a stable order.
- **Within Tier:** All, Best Share (weights of at least a share of the best) or Top N (ties at the cut all kept).
  These and inertia work on an option's whole weight, not on its subjects.
- **Order**, for options with subjects: Option First rolls the option, then takes its best subject or rolls among
  them; Subject First rolls a subject by worth, then an option that reaches it (no reroll); Together gives the same
  odds as Option First with every subject step Proportional, and records the subject table. Adding a subject no better
  than the best never changes the odds between options.
- **Action Subjects** (reasoner, Advanced) is asked only for an option with an action, no `Subjects` of its own and no
  child, and never under Option First (a nested reasoner goes by its own order). False: the option takes no subject. True with none listed: it is dropped. Its `Worth` is the row's worth for a
  subject unless the option has a subject weight; the Subject First roll still uses the reasoner's.
- **Limits** (uses per memory, cooldown in commits or seconds, most in a row, only after, never after) are judged
  against what was committed. Every commit advances the counter, doing nothing too. The running action is exempt.
- **Lasting actions:** `Begin` makes a decision's action the running one and `End` closes it. Its commit time holds it
  against its own tier, not a higher one. Memory keeps the option, not its subject.
- **Nesting:** an option's child is another reasoner, inline or an asset. The parent is usable only if the child is.
  Ids join as `parent/child`; at most `ReasonerLimits.MaxDepth` deep; a reasoner reaching itself is dropped and reported.
- **The fallback** ignores gates, limits and weight. A modifier that disables it is obeyed.
- **Ids** are how memory and limits know an option. The Inspector assigns them and gives a copy a new one. Code sets
  its own; renaming a label changes nothing, changing an id forgets its history.

## Adding a piece

Each is one class. Mark it `[Serializable]` with a parameterless constructor and the Inspector's type menus offer it.

| To add | Implement | Notes |
|---|---|---|
| A condition | `ICondition<TContext>` (Extensions) | Gates, boosts, condition considerations. Add `IOptionSummary` to name it where it is shown |
| A number to judge | `IReading<TContext>` | A unit and a usual range for the preview; `OptionHistory` gives the option's own past |
| A curve | `IResponseCurve` | Position 0 to 1 in, factor out |
| A factor | `IConsideration<TContext>` | When a curve or a condition won't do |
| What an option can act on | `ISubjectSource<TContext, TSubject>` | A context that implements `ISubjectContext<TSubject>` sees the subject being judged |
| What a subject is worth | `ISubjectWeight<TContext, TSubject>` | On the reasoner, overridable per option |
| Subjects that depend on the action | `IActionSubjects<TContext, TAction, TSubject>` | On the reasoner: what each action can act on, and its worth for each |
| Options at run time | `IOptionSource<TContext, TAction, TSubject>` | Make each option once and reuse it |
| A change for one call | `IOptionModifier<TContext, TAction>` | Difficulty, personality, debug forcing: passed in `DecisionSettings` |
| A short line for an action | `IOptionSummary` | Shown where the option is folded |
| A clock or rolls | `IClock`, `IRandom` | Injected; the default clock stops with the time scale |

A choice made outside a reasoner (a scripted move) can be logged beside the others with
`memory.Log.RecordExternal(label, reason)`.

## Serialized generic types and renaming

Options, gates and the other pieces are stored with `[SerializeReference]`, which saves each instance's type by
assembly, namespace and class name. Renaming or moving a class, a namespace or an assembly loses the instances
(they read as empty, and validation says so) unless the class says where it came from:

```csharp
[MovedFrom(true, sourceNamespace: "Game.Old", sourceAssembly: "Game.Old", sourceClassName: "SeesIntruder")]
public sealed class SeesIntruder : ICondition<Guard> { }
```

The context, action and subject types are part of a generic piece's stored name too, so renaming one of them
affects every generic consideration and reading closed over it: rename with care, and run the validation menu after.

## The editor

- **Options** fold to one line (name, action, tier, weight, gate). Unfolded: When, Weight and considerations, Limits,
  Advanced. Add, duplicate (with a new id), move and remove are on each entry. A field that does nothing under the
  current settings, or a picker with no type to offer, is hidden, and a section holding something set starts open.
- **A host's own drawer** derives from `AuthoringDrawer` and lays rows on its `Painter`; `painter.Reasoner(property,
  form)` draws a reasoner under a `ReasonerForm` that hides and renames fields, filters the type menus (`Offers`)
  and gives a new option its action (`NewAction`).
- **Considerations** preview their curve over the reading's range.
- **Validation** shows inline, and *Tools > Privnoval > Utility AI > Validate Reasoner Assets* logs one line per
  finding in every reasoner asset. `ReasonerValidation.Validate` does the same for a test.
- **Decision window** (*Tools > Privnoval > Utility AI > Decisions Window*): register an agent to see it.

```csharp
public sealed class GuardBrain : IDecisionLogSource
{
    public string Name => "Guard";
    public DecisionLog Log => _memory.Log;
    public UnityEngine.Object Target => _body;          // for the ping button; may be null
    public string Description => "Seed " + _seed;       // optional
}

DecisionLogRegistry.Register(brain);                    // and Unregister when it goes
```

The window lists each agent's last 16 decisions with odds, drop reasons and factors; Pause holds the view; the last
records stay after Play ends. Records are reused by the log, so copy one (`DecisionRecord.Copy`) to keep it.
Recording is on in the Editor and development builds, and off elsewhere (`Log.Recording`).

### With Odin

The package draws with IMGUI property drawers, which Odin uses too, so reasoners look the same with and without it.
Odin takes a reasoner asset over the package's inspector for an open generic type, but its `reasoner` field is still
drawn by the package, warnings included. Type menus inside the package's drawers are its own
(`SubclassMenu` from Extensions), since neither picker reaches a field drawn inside a drawer.

## Samples

| Sample | Shows |
|---|---|
| `Samples/Day` | Needs and the hour, a tier boost when starving, option sources for a fridge and a bed, a reasoner asset |
| `Samples/Skirmish` | Lasting actions: Top N 1, inertia, a commit time, a cooldown in seconds, a higher tier that interrupts |
| `Samples/Duel` | An opener, Subject First over rivals, a gate on the subject, a seed shown in the window |
| `Samples/Companion` | Nested goals |

## Not included

No node editor or scripting language, behaviour trees, planners, navigation or animation, and no actions on several
subjects at once. A reasoner is called from any loop and sits beside the game's own state machines.

## Tests

The package's tests are EditMode tests. They reference `Extensions.Testing`, part of Extensions.
`UtilityAI.Isolation.Tests` references only the package and Extensions, so it shows nothing else is needed.
