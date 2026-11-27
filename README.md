# Algoritmer og Datastruktur - opgave i aktivitetsplanlægning 

The program reads activities from `data.txt` in the format `event;task;duration` and stores them as `Aktivitet` objects in an `ArrayList` named `tabel`.

Activities with the same event number run simultaneously. Each event must finish before the next begins, so the longest activity in each event determines the critical path. Events must be sorted in ascending order, starting at 1 without gaps.


## Results

For the supplied data:

- Activities: 10
- Average duration: 3.7 days
- Critical path: B → D → E → H → J
- Minimum project duration: 26 days


## Run

Requires the .NET 10 SDK. From the repository root:

```sh
cd aktivitetsplanlægning
dotnet run
```

The original exercise description is included in the PDF.
