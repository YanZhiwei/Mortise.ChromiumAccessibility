
const { clear } = require('console')
const { resolve } = require('path')

module.exports = {
    entry: './src/index.js',
    // 输出
    output: {
        filename: 'mortise_plugin.js',
        path: resolve(__dirname, 'build'),
        clean: false
    },
    // loader的配置
    module: {
        // 详细的loader配置
        rules: [

        ]

    },
    // plugins的配置
    plugins: [
        // 详细的plugins的配置
    ],
    // 模式  默认是生产环境 production
    mode: 'development'
}
