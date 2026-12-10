export const activityTypeLabels: Record<string, string> = {
  Gig: "Spelning",
  Rehearsal: "Repetition",
  Private: "Privat",
  Vacation: "Semester",
  "Travel Day": "Resdag",
  "Pre-production": "Förproduktion",
  "Individual Work": "Eget arbete",
};

export function getActivityTypeLabel(type: string): string {
  return activityTypeLabels[type] ?? type;
}