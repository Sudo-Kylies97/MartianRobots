# Martian Robots

## Run with Docker

Build the image from the repository root:

```bash
docker build -t martian-robots .
```

Run it using the sample input:

```bash
docker run --rm -i martian-robots < sample_input.txt
```

## Run the tests

```bash
dotnet test tests/MartianRobots.Tests/MartianRobots.Tests.csproj
```

The tests cover rotations, movement, inclusive grid boundaries, lost robots,
shared scents, parsing failures, unknown commands, and the supplied sample.
