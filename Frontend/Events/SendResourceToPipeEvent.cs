using Backend.Constants;
using Backend.Parts;
using Backend.Resources;

namespace Frontend.Events;

public record SendResourceToPipeEvent(
   ConnectionPort SourcePort,
   ResourceConfiguration Resource
);