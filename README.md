# Martian Robots

A small .NET console application that calculates the final position of robots moving on a bounded rectangular grid. Robots are processed sequentially, so a robot lost at an edge can leave a scent that affects robots processed later.

## Requirements

Choose either:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Docker

## Running locally

From the repository root, run the included sample file:

```bash
dotnet run --project src/MartianRobots -- samples/sample_input.txt
```

The application can also read redirected standard input:

```bash
dotnet run --project src/MartianRobots < samples/sample_input.txt
```

Expected sample output:

```text
1 1 E
3 3 N LOST
2 3 S
```

## Running with Docker

Build the image from the repository root:

```bash
docker build -t martian-robots .
```

The image build runs the complete test suite and stops if any test fails.

Pass input to the container through standard input:

```bash
docker run --rm -i martian-robots < samples/sample_input.txt
```

The Dockerfile uses separate SDK and runtime stages. This keeps build tooling out of the final image.

## Running the tests

Run the complete test suite from the repository root:

```bash
dotnet test MartianRobots.sln
```

Run the tests inside Docker without producing the final runtime image:

```bash
docker build --target test -t martian-robots-tests .
```

The tests cover rotations, movement, inclusive grid boundaries, lost robots, shared scents, parsing failures, unknown commands, and the supplied sample scenario.


## Technical choices

- **C# and .NET 8:** C# provides enums, records, tuples, and collection types that express the domain without additional dependencies. .NET 8 is a long-term-support runtime.
- **Console application:** The problem is based on text input and output, so a console interface keeps the solution small and easy to automate.
- **Direction enum and extension methods:** The four directions form a fixed set. Extension methods keep rotation and movement-vector calculations close to that domain concept.
- **Command registry:** Instruction characters map to command delegates. This avoids a large conditional block and allows another command to be registered without changing the instruction-processing loop.
- **Hash set for scents:** Scents only need uniqueness and membership checks. A `HashSet<(int X, int Y)>` represents that directly and provides efficient lookups.
- **Shared grid state:** Bounds and scents belong to the world rather than an individual robot. Keeping them together ensures that later robots can observe earlier scents.
- **xUnit:** Unit tests are separated from application code and can run consistently through the .NET CLI.
- **Multi-stage Docker build:** Restore, test, and publish are separate stages. Every final image must pass the tests, while execution uses the smaller runtime-only image.


## Approach

I broke the problem into three main parts: the grid, the robot, and the commands.

The `Grid` is responsible for the world boundaries and stores the positions where robots have previously been lost. The `Robot` stores its current coordinates, direction, and lost state.

I represented the robot's direction as an enum because there are only four valid directions. Extension methods handle turning left, turning right, and converting a direction into the coordinate change required for forward movement.

Commands are stored in a dictionary that maps `L`, `R`, and `F` to their corresponding methods. This keeps instruction processing simple and makes it easier to add new command types in the future.

The input is parsed into one grid and an ordered list of robot jobs. Each robot is processed completely before the next robot starts. This is important because all robots share the same grid, allowing scents left by earlier robots to affect later robots.

Before moving forward, the program calculates the proposed position and checks whether it is inside the grid. If it is outside, the program checks for a scent at the robot's current position. When a scent exists, the instruction is ignored. Otherwise, a scent is recorded and the robot is marked as lost.

I used unit tests to verify direction changes, movement, grid boundaries, lost robots, scent behavior, invalid input, and the supplied sample. I also added a multi-stage Docker build that runs the tests before publishing the runtime image.