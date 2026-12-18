import { Button } from '@/components/ui/button';
import {
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from '@/components/ui/table';
import { serverTableFeatures, type TServerTableFeatures } from '@/lib/table';
import {
	useTable,
	type ColumnDef,
	type OnChangeFn,
	type PaginationState,
	type SortingState,
} from '@tanstack/react-table';
import { cn } from 'cn';
import { ArrowDownIcon, ArrowUpIcon, ChevronLeftIcon, ChevronRightIcon } from 'lucide-react';

interface IProps<T extends object> {
	/** 모듈 최상위에 두거나 memo 한 값 (매번 새로 만들면 행을 다시 계산한다) */
	columns: ColumnDef<TServerTableFeatures, T, unknown>[];
	data: T[];
	rowCount: number;
	getRowId: (row: T) => string;
	pagination: PaginationState;
	onPaginationChange: OnChangeFn<PaginationState>;
	sorting: SortingState;
	onSortingChange: OnChangeFn<SortingState>;
	isFetching: boolean;
	emptyText: string;
}

const ARIA_SORT = { asc: 'ascending', desc: 'descending' } as const;

/** 정렬·페이징을 서버가 하는 표. 상태는 부르는 쪽(URL)이 가진다 */
const DataTable = <T extends object>({
	columns,
	data,
	rowCount,
	getRowId,
	pagination,
	onPaginationChange,
	sorting,
	onSortingChange,
	isFetching,
	emptyText,
}: IProps<T>) => {
	'use no memo'; // table 인스턴스의 메서드로 상태를 읽으므로 React Compiler 의 memo 를 끈다

	const table = useTable({
		features: serverTableFeatures,
		columns,
		data,
		rowCount,
		getRowId,
		state: { pagination, sorting },
		onPaginationChange,
		onSortingChange,
		manualPagination: true,
		manualSorting: true,
		enableMultiSort: false,
	});
	const { rows } = table.getRowModel();
	const pageCount = Math.max(1, table.getPageCount());

	return (
		<div className='flex min-h-0 flex-col gap-3'>
			<div className='min-h-0 overflow-auto rounded-lg border'>
				<Table className={cn({ 'opacity-60': isFetching })} aria-busy={isFetching}>
					<TableHeader>
						{table.getHeaderGroups().map(group => (
							<TableRow key={group.id}>
								{group.headers.map(header => {
									const sorted = header.column.getIsSorted();

									return (
										<TableHead
											key={header.id}
											aria-sort={sorted ? ARIA_SORT[sorted] : undefined}
										>
											{header.column.getCanSort() ? (
												<button
													type='button'
													className='hover:text-foreground inline-flex items-center gap-1'
													onClick={header.column.getToggleSortingHandler()}
												>
													<table.FlexRender header={header} />
													{sorted === 'asc' && (
														<ArrowUpIcon className='size-3.5' />
													)}
													{sorted === 'desc' && (
														<ArrowDownIcon className='size-3.5' />
													)}
												</button>
											) : (
												<table.FlexRender header={header} />
											)}
										</TableHead>
									);
								})}
							</TableRow>
						))}
					</TableHeader>
					<TableBody>
						{rows.map(row => (
							<TableRow key={row.id}>
								{row.getAllCells().map(cell => (
									<TableCell key={cell.id}>
										<table.FlexRender cell={cell} />
									</TableCell>
								))}
							</TableRow>
						))}
						{rows.length === 0 && (
							<TableRow>
								<TableCell
									colSpan={columns.length}
									className='text-muted-foreground h-32 text-center'
								>
									{emptyText}
								</TableCell>
							</TableRow>
						)}
					</TableBody>
				</Table>
			</div>

			<div className='text-muted-foreground flex items-center justify-between text-sm'>
				<span>전체 {rowCount.toLocaleString()}건</span>
				<div className='flex items-center gap-2'>
					<Button
						variant='outline'
						size='icon'
						aria-label='이전 페이지'
						disabled={!table.getCanPreviousPage()}
						onClick={() => table.previousPage()}
					>
						<ChevronLeftIcon />
					</Button>
					<span className='tabular-nums'>
						{pagination.pageIndex + 1} / {pageCount}
					</span>
					<Button
						variant='outline'
						size='icon'
						aria-label='다음 페이지'
						disabled={!table.getCanNextPage()}
						onClick={() => table.nextPage()}
					>
						<ChevronRightIcon />
					</Button>
				</div>
			</div>
		</div>
	);
};

export default DataTable;
