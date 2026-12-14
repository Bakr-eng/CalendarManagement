export type Section =
  | "overview"
  | "schedule"
  | "hotel"
  | "travel"
  | "technical"
  | "contact"
  | "venue"
  | "attachments"
  | "other"
  | "customer-submissions";

export type SectionStatuses = Record<string, { status: string; itemCount: number }>;


export const sections: { id: Section; label: string; checklistTitle?: string }[] = [
  { id: "overview", label: "Översikt" },
  { id: "schedule", label: "Dagschema", checklistTitle: "Dagsschema" },
  { id: "hotel", label: "Hotell", checklistTitle: "Hotell" },
  { id: "travel", label: "Resa", checklistTitle: "Resa" },
  { id: "technical", label: "Teknik", checklistTitle: "Teknik" },
  { id: "contact", label: "Kontakt", checklistTitle: "Kontakt" },
  { id: "venue", label: "Plats", checklistTitle: "Plats" },
  { id: "attachments", label: "Bilagor" },
  { id: "other", label: "Övrigt"},
  { id: "customer-submissions", label: "Information till arrangören", checklistTitle: "Information till arrangören" },
];