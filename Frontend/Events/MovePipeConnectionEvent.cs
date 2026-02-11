using Backend.Parts;

namespace Frontend.Events;

public record MovePipeConnectionEvent
(
   ConnectionPort OldPort,
   ConnectionPort NewPort
);