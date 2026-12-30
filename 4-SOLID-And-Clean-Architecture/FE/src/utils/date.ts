import dayjs from 'dayjs';
import 'dayjs/locale/ko';

dayjs.locale('ko');

export const toMs = (value: string) => dayjs(value).valueOf();

/** 오후 3:05 */
export const formatTime = (value: string) => dayjs(value).format('A h:mm');

/** 2026년 12월 18일 금요일 */
export const formatDay = (value: string) => dayjs(value).format('YYYY년 M월 D일 dddd');

/** 2026-12-18 */
export const formatDate = (value: string | null) =>
	value ? dayjs(value).format('YYYY-MM-DD') : '';

/** 목록용: 오늘이면 시각, 올해면 월·일, 그 전이면 연-월-일 */
export const formatRecent = (value: string) => {
	const date = dayjs(value);
	if (date.isSame(dayjs(), 'day')) return date.format('A h:mm');
	if (date.isSame(dayjs(), 'year')) return date.format('M월 D일');
	return date.format('YYYY-MM-DD');
};

export const isSameDay = (a: string, b: string) => dayjs(a).isSame(b, 'day');

export const isFutureDate = (value: string) => dayjs(value).isAfter(dayjs());
