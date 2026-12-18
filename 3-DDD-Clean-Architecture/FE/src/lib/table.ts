import { rowPaginationFeature, rowSortingFeature, tableFeatures } from '@tanstack/react-table';

/** 서버 페이징·정렬 표가 쓰는 기능. Table 9 는 쓸 기능을 직접 등록한다 */
export const serverTableFeatures = tableFeatures({ rowPaginationFeature, rowSortingFeature });

export type TServerTableFeatures = typeof serverTableFeatures;
