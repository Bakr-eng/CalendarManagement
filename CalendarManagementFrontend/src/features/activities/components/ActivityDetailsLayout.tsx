import { Link } from "react-router-dom";
import type { ReactNode } from "react";
import { sections, type Section, type SectionStatuses } from "../activitySections";
import "./ActivityDetailsLayout.css";

type Props = {
  children: ReactNode;
  activeSection: Section;
  onSectionChange: (section: Section) => void;
  sectionStatuses: SectionStatuses;
};

function getStatusIcon(status?: string) {
  switch (status) {
    case "Complete":
      return "🟢";
    case "InProgress":
      return "🟠";
    default:
      return "🔴";
  }
}

export default function ActivityDetailsLayout({
  children,
  activeSection,
  onSectionChange,
  sectionStatuses,
}: Props) {
  return (
    <>
      <header className="activity-topbar">
        <Link to="/calendar" className="activity-back">
          ← Tillbaka till kalendern
        </Link>
      </header>

      <div className="activity-layout">
        <aside className="activity-sidebar">
          <h2>Aktivitet</h2>

          <nav aria-label="Aktivitetsmeny">
            {sections.map((section) => (
              <button
                key={section.id}
                type="button"
                className={
                  activeSection === section.id ? "activity-nav-item active" : "activity-nav-item"
                }
                aria-current={activeSection === section.id ? "page" : undefined}
                onClick={() => onSectionChange(section.id)}
              >
                {/* Bara sektioner med checklista har en statusprick */}
                {section.checklistTitle &&
                  `${getStatusIcon(sectionStatuses[section.checklistTitle]?.status)} `}
                {section.label}
              </button>
            ))}
          </nav>
        </aside>

        <main className="activity-main">{children}</main>
      </div>
    </>
  );
}