import { readdirSync } from 'node:fs';
import { defineConfig, type OxlintOverride } from 'oxlint';

const FEATURES = readdirSync(new URL('./src/features', import.meta.url));

const DAYJS = {
	name: 'dayjs',
	message: '날짜 처리는 @/lib/date 를 사용하세요.',
	allowTypeImports: true,
};

// import 방향: 공용(components·hooks·lib·types·config) → features → routes
const restrictImports = (files: string, group: string[], message: string): OxlintOverride => ({
	files: [files],
	rules: {
		'no-restricted-imports': [
			'error',
			{
				paths: [DAYJS],
				patterns: [
					{
						group: ['@/routes/**', '@/router'],
						message: 'routes 는 가장 위 계층이라 다른 곳에서 import 할 수 없습니다.',
					},
					{ group, message },
				],
			},
		],
	},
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
				message: 'import.meta.env 대신 @/config/env 의 ENV_* 상수를 사용하세요.',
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
		restrictImports(
			'src/{components,hooks,lib,types,config}/**',
			['@/features/**'],
			'공용 코드는 특정 기능을 import 할 수 없습니다.',
		),
		...FEATURES.map(feature =>
			restrictImports(
				`src/features/${feature}/**`,
				FEATURES.filter(other => other !== feature).map(other => `@/features/${other}/**`),
				'기능끼리는 import 하지 않습니다. routes 에서 조합하거나 공용으로 옮기세요.',
			),
		),
		{ files: ['src/config/env.ts'], rules: { 'eslint-js/no-restricted-syntax': 'off' } },
		{ files: ['src/lib/date.ts'], rules: { 'no-restricted-imports': 'off' } },
		// shadcn 이 생성한 파일
		{
			files: ['src/components/ui/**', 'src/lib/utils.ts'],
			rules: { 'oxc/no-barrel-file': 'off' },
		},
	],
});
