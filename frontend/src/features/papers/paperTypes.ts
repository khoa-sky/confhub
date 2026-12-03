export interface Conference {
  id: string;
  acronym: string;
  name: string;
  description: string;
  submissionDeadlineUtc: string;
}

export interface Paper {
  id: string;
  conferenceId: string;
  authorId: string;
  authorName: string;
  title: string;
  abstract: string;
  keywords: string;
  manuscriptUrl: string;
  status: "Submitted" | "UnderReview" | "Accepted" | "Rejected";
  submittedAtUtc: string;
}

export interface PaperPage {
  items: Paper[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface AnonymousReview {
  id: string;
  reviewerIndex: number;
  score: number;
  recommendation: string;
  commentsForAuthor: string;
}
