import { readdirSync } from 'node:fs';
import { defineConfig, type OxlintOverride } from 'oxlint';

const FEATURES = readdirSync(new URL('./src/features', import.meta.url));

const DAYJS = {
	name: 'dayjs',
	message: '날짜 처리는 @/utils/date 를 사용하세요.',
	allowTypeImports: true,
};

interface IBan {
	group: string[];
	message: string;
}

const NO_ROUTES: IBan = {
	group: ['@/routes/**', '@/router'],
	message: 'routes 는 가장 위 계층이라 다른 곳에서 import 할 수 없습니다.',
};
const NO_FEATURES: IBan = {
	group: ['@/features/**'],
	message: '아래 계층은 특정 기능을 import 할 수 없습니다.',
};
const NO_SERVICES: IBan = {
	group: ['@/services/**'],
	message: '공용 코드와 repositories 는 services 를 import 할 수 없습니다.',
};
const NO_REPOSITORIES: IBan = {
	group: ['@/repositories/**'],
	message: 'Repository 는 Service 만 씁니다. xxxService 의 옵션을 사용하세요.',
};
const NO_HTTP_CLIENT: IBan = {
	group: ['@/network/httpClient'],
	message: 'httpClient 는 Repository 만 씁니다.',
};

// import 방향: 공용 → repositories → services → features → routes
const restrictImports = (files: string, patterns: IBan[]): OxlintOverride => ({
	files: [files],
	rules: { 'no-restricted-imports': ['error', { paths: [DAYJS], patterns }] },
});

export default defineConfig({
	plugins: ['typescript', 'react', 'oxc', 'unicorn', 'import'],
	jsPlugins: [
		'eslint-plugin-no-relative-import-paths',
		{ name: 'eslint-js', specifier: 'oxlint-plugin-eslint' },
		{ name: 'query', specifier: '@tanstack/eslint-plugin-query' },
		{ name: 'router', specifier: '@tanstack/eslint-plugin-router' },
	],
	categories: { correctness: 'error' },
	env: { builtin: true, browser: true },
	ignorePatterns: ['src/routeTree.gen.ts', 'dist'],
	rules: {
		'import/no-cycle': ['error', { ignoreTypes: true }],
		'no-unused-vars': [
			'error',
			{
				argsIgnorePattern: '^_',
				varsIgnorePattern: '^_',
				caughtErrorsIgnorePattern: '^_',
				fix: { imports: 'safe-fix' },
			},
		],
		'no-restricted-imports': ['error', { paths: [DAYJS] }],
		'typescript/ban-ts-comment': 'error',
		'typescript/no-explicit-any': 'error',
		'typescript/consistent-type-imports': [
			'error',
			{ prefer: 'type-imports', fixStyle: 'inline-type-imports' },
		],
		'react/rules-of-hooks': 'error',
		'react/exhaustive-deps': 'error',
		// Vite 에서는 index.ts 로 다시 내보내면 개발 서버와 tree shaking 이 느려진다
		'oxc/no-barrel-file': ['error', { threshold: 0 }],
		'no-relative-import-paths/no-relative-import-paths': [
			'error',
			{ allowSameFolder: false, rootDir: 'src', prefix: '@' },
		],
		'eslint-js/no-restricted-syntax': [
			'error',
			{
				selector: 'MemberExpression[object.type="MetaProperty"][property.name="env"]',
				message: 'import.meta.env 대신 @/constants/env 의 ENV_* 상수를 사용하세요.',
			},
		],
		'query/exhaustive-deps': 'error',
		'query/stable-query-client': 'error',
		'query/no-rest-destructuring': 'error',
		'query/no-unstable-deps': 'error',
		'query/infinite-query-property-order': 'error',
		'query/mutation-property-order': 'error',
		'router/create-route-property-order': 'error',
	},
	overrides: [
		restrictImports('src/{components,contexts,network,stores,utils,constants,hooks,types}/**', [
			NO_ROUTES,
			NO_FEATURES,
			NO_SERVICES,
			NO_REPOSITORIES,
		]),
		restrictImports('src/repositories/**', [NO_ROUTES, NO_FEATURES, NO_SERVICES]),
		restrictImports('src/services/**', [NO_ROUTES, NO_FEATURES, NO_HTTP_CLIENT]),
		restrictImports('src/routes/**', [NO_REPOSITORIES, NO_HTTP_CLIENT]),
		...FEATURES.map(feature =>
			restrictImports(`src/features/${feature}/**`, [
				NO_ROUTES,
				NO_REPOSITORIES,
				NO_HTTP_CLIENT,
				{
					group: FEATURES.filter(other => other !== feature).map(
						other => `@/features/${other}/**`,
					),
					message:
						'기능끼리는 import 하지 않습니다. routes 에서 조합하거나 공용으로 옮기세요.',
				},
			]),
		),
		{ files: ['src/constants/env.ts'], rules: { 'eslint-js/no-restricted-syntax': 'off' } },
		{ files: ['src/utils/date.ts'], rules: { 'no-restricted-imports': 'off' } },
		// 테스트는 httpClient 에 가짜 인증을 연결한다
		{ files: ['src/**/*.test.{ts,tsx}'], rules: { 'no-restricted-imports': 'off' } },
		// shadcn 이 생성한 파일
		{
			files: ['src/components/ui/**', 'src/utils/cn.ts'],
			rules: { 'oxc/no-barrel-file': 'off' },
		},
	],
});
