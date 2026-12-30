export interface IListRequest {
	filter?: string;
	orderBy?: string;
	page?: number;
	pageSize?: number;
}

export interface IPagedResponse<T> {
	count: number;
	data: T[];
}

/** BE 의 오류 응답 (RFC 9457) */
export interface IProblemDetails {
	title?: string;
	detail?: string;
	status?: number;
	errors?: Record<string, string[]>;
}
