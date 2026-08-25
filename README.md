# Martian Robots

## Repository structure

```text
MartianRobots.sln
src/MartianRobots/          Application source
tests/MartianRobots.Tests/  Automated tests
samples/                    Example input files
Dockerfile                  Container build
```

## Run locally

```bash
dotnet run --project src/MartianRobots -- samples/sample_input.txt
```

## Run with Docker

Build the image from the repository root:

```bash
docker build -t martian-robots .
```

Run it using the sample input:

```bash
docker run --rm -i martian-robots < samples/sample_input.txt
```

## Run the tests

```bash
dotnet test MartianRobots.sln
```

The tests cover rotations, movement, inclusive grid boundaries, lost robots,
shared scents, parsing failures, unknown commands, and the supplied sample.
