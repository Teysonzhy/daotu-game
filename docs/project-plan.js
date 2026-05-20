const { Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell,
        Header, Footer, AlignmentType, PageOrientation, LevelFormat,
        HeadingLevel, BorderStyle, WidthType, ShadingType,
        VerticalAlign, PageNumber, PageBreak } = require('docx');
const fs = require('fs');

// 定义边框样式
const border = { style: BorderStyle.SINGLE, size: 1, color: "CCCCCC" };
const borders = { top: border, bottom: border, left: border, right: border };

// 创建表格单元格的辅助函数
function createCell(text, options = {}) {
    const { bold = false, shading = null, colSpan = 1, width = null, fontSize = 21 } = options;
    const cellConfig = {
        borders,
        shading: shading ? { fill: shading, type: ShadingType.CLEAR } : undefined,
        margins: { top: 80, bottom: 80, left: 120, right: 120 },
        children: [new Paragraph({
            children: [new TextRun({
                text: text,
                bold: bold,
                size: fontSize,
                font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
            })]
        })]
    };
    if (colSpan > 1) cellConfig.columnSpan = colSpan;
    if (width) cellConfig.width = { size: width, type: WidthType.DXA };
    return new TableCell(cellConfig);
}

// 创建文档
const doc = new Document({
    styles: {
        default: {
            document: {
                run: {
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" },
                    size: 24
                }
            }
        },
        paragraphStyles: [
            {
                id: "Heading1",
                name: "Heading 1",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    size: 36,
                    bold: true,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                },
                paragraph: { spacing: { before: 400, after: 300 }, outlineLevel: 0, keepNext: false, keepLines: false }
            },
            {
                id: "Heading2",
                name: "Heading 2",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    size: 30,
                    bold: true,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                },
                paragraph: { spacing: { before: 300, after: 200 }, outlineLevel: 1, keepNext: false, keepLines: false }
            },
            {
                id: "Heading3",
                name: "Heading 3",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    size: 26,
                    bold: true,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                },
                paragraph: { spacing: { before: 200, after: 150 }, outlineLevel: 2, keepNext: false, keepLines: false }
            }
        ]
    },
    numbering: {
        config: [
            {
                reference: "bullets",
                levels: [{
                    level: 0,
                    format: LevelFormat.BULLET,
                    text: "•",
                    alignment: AlignmentType.LEFT,
                    style: { paragraph: { indent: { left: 720, hanging: 360 } } }
                }]
            },
            {
                reference: "numbers",
                levels: [{
                    level: 0,
                    format: LevelFormat.DECIMAL,
                    text: "%1.",
                    alignment: AlignmentType.LEFT,
                    style: { paragraph: { indent: { left: 720, hanging: 360 } } }
                }]
            }
        ]
    },
    sections: [{
        properties: {
            page: {
                size: { width: 12240, height: 15840 },
                margin: { top: 1440, right: 1440, bottom: 1440, left: 1440 }
            }
        },
        headers: {
            default: new Header({
                children: [new Paragraph({
                    alignment: AlignmentType.CENTER,
                    children: [new TextRun({
                        text: "道途 - 首期项目计划",
                        size: 20,
                        font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                    })]
                })]
            })
        },
        footers: {
            default: new Footer({
                children: [new Paragraph({
                    alignment: AlignmentType.CENTER,
                    children: [
                        new TextRun({
                            text: "第 ",
                            size: 20,
                            font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                        }),
                        new TextRun({
                            children: [PageNumber.CURRENT],
                            size: 20,
                            font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                        }),
                        new TextRun({
                            text: " 页",
                            size: 20,
                            font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                        })
                    ]
                })]
            })
        },
        children: [
            // 标题
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                alignment: AlignmentType.CENTER,
                children: [new TextRun({
                    text: "道途",
                    size: 48,
                    bold: true,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                alignment: AlignmentType.CENTER,
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "首期项目计划文档",
                    size: 32,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                alignment: AlignmentType.CENTER,
                spacing: { after: 400 },
                children: [new TextRun({
                    text: "小说编撰 + 道途-盘古纪游戏开发",
                    size: 28,
                    bold: true,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                alignment: AlignmentType.CENTER,
                spacing: { after: 600 },
                children: [new TextRun({
                    text: "版本 1.1 | 2026年5月",
                    size: 22,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 1. 项目概述
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("一、项目概述")]
            }),
            new Paragraph({
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "《道途》是一款融合东方蛮荒神话与洪荒史诗的跨媒体IP项目。首期聚焦两大核心任务：小说编撰与「道途-盘古纪」游戏开发。项目以鸿蒙初开至盘古开天的蛮荒纪元为背景，构建一个跨越多个纪元的宏大世界观。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 1.1 项目背景
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("1.1 项目背景")]
            }),
            new Paragraph({
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "东方蛮荒神话体系拥有深厚的文化积淀和庞大的受众基础。从鸿蒙初开到现代文明，这一时间跨度涵盖了无数可挖掘的故事素材。《道途》项目将重新勾勒这一史诗脉络，以小说为叙事核心，以游戏为体验载体，打造独特的东方神话IP。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 1.2 首期目标
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("1.2 首期目标")]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "完成《道途》小说首部「盘古纪」的编撰与连载",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "开发「道途-盘古纪」游戏，呈现蛮荒纪元体验",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "建立可扩展的世界观框架，支撑后续纪元开发",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "积累核心粉丝社群，为后续纪元内容奠定基础",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 2. 世界观设定
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("二、世界观设定")]
            }),
            new Paragraph({
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "《道途》世界观融合东方蛮荒神话精髓，以「道」的演化为主线，跨越从鸿蒙到现代的漫长纪元。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 2.1 纪元脉络
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("2.1 纪元脉络")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "世界发展遵循以下纪元顺序，每个纪元对应不同的世界状态和核心事件：",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 2340, 2340, 2340],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("纪元", { bold: true, shading: "D5E8F0" }),
                            createCell("核心事件", { bold: true, shading: "D5E8F0" }),
                            createCell("世界状态", { bold: true, shading: "D5E8F0" }),
                            createCell("开发优先级", { bold: true, shading: "D5E8F0" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("鸿蒙纪"),
                            createCell("混沌初开，大道孕育"),
                            createCell("虚无混沌"),
                            createCell("背景设定")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("盘古纪", { bold: true, shading: "E8F5D5" }),
                            createCell("盘古开天，清浊分离", { bold: true, shading: "E8F5D5" }),
                            createCell("天地初成", { bold: true, shading: "E8F5D5" }),
                            createCell("首期重点", { bold: true, shading: "E8F5D5" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("万物纪"),
                            createCell("万物初生，先天神魔"),
                            createCell("蛮荒初诞"),
                            createCell("二期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("龙凤纪"),
                            createCell("龙凤大劫，百族争霸"),
                            createCell("争霸时代"),
                            createCell("二期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("传道纪"),
                            createCell("鸿钧传道，圣位确立"),
                            createCell("道法体系"),
                            createCell("三期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("巫妖纪"),
                            createCell("巫妖大劫，天地破碎"),
                            createCell("洪荒破碎"),
                            createCell("三期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("人皇纪"),
                            createCell("三皇五帝，人道兴起"),
                            createCell("人族崛起"),
                            createCell("远期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("封神纪"),
                            createCell("封神大劫，天庭建立"),
                            createCell("神道秩序"),
                            createCell("远期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("西游纪"),
                            createCell("西游大劫，佛道相争"),
                            createCell("三教并立"),
                            createCell("远期规划")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("现代纪"),
                            createCell("末法时代，道统隐世"),
                            createCell("现代文明"),
                            createCell("远期规划")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 2.2 首期核心：盘古纪
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("2.2 首期核心：盘古纪")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "盘古纪是《道途》首期重点打造的纪元，涵盖从鸿蒙初开到天地初成的完整过程。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("纪元特色")]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "混沌环境：玩家/读者置身于未分化的混沌之中，体验原始状态",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "开天史诗：见证或参与盘古开天的宏大叙事",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "先天神魔：混沌中孕育的先天生命，拥有独特能力",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "法则演化：大道法则从混沌到有序的演化过程",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("关键角色")]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 3510, 3510],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("角色", { bold: true, shading: "F5E8D5" }),
                            createCell("身份", { bold: true, shading: "F5E8D5" }),
                            createCell("定位", { bold: true, shading: "F5E8D5" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("盘古"),
                            createCell("开天辟地者"),
                            createCell("纪元核心，创世神")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("三千神魔"),
                            createCell("混沌中孕育的先天生命"),
                            createCell("盟友或对手")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("鸿钧"),
                            createCell("混沌蛐蟮，日后道祖"),
                            createCell("神秘引导者")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("主角（待定）"),
                            createCell("穿越/重生/本土生灵"),
                            createCell("玩家/读者代入角色")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 3. 首期制作计划
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("三、首期制作计划")]
            }),

            // 3.1 小说编撰
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("3.1 小说编撰")]
            }),
            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("内容规划")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "小说以盘古纪为核心，讲述主角在混沌中觉醒，见证盘古开天，参与天地初成的史诗历程。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 4680, 2340],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("卷数", { bold: true, shading: "E8F5D5" }),
                            createCell("主要内容", { bold: true, shading: "E8F5D5" }),
                            createCell("预计字数", { bold: true, shading: "E8F5D5" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("第一卷·混沌觉醒"),
                            createCell("主角于混沌中诞生/觉醒，探索混沌环境，结识先天神魔"),
                            createCell("50万字")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("第二卷·开天前夕"),
                            createCell("盘古出世，各方势力博弈，开天征兆显现"),
                            createCell("50万字")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("第三卷·开天辟地"),
                            createCell("盘古开天，混沌破碎，清浊分离，天地初成"),
                            createCell("50万字")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("第四卷·洪荒初定"),
                            createCell("天地稳固，法则成形，主角选择未来道路"),
                            createCell("50万字")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 100 }, children: [] }),

            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("发布计划")]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "首发平台：起点中文网、纵横中文网",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "更新频率：每日2更，每章3000字",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "连载周期：预计18-24个月完成200万字",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "实体出版：连载完成后出版精装版",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 3.2 游戏开发
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("3.2 游戏开发：道途-盘古纪")]
            }),
            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("游戏定位")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "《道途-盘古纪》是一款以混沌开天为背景的开放世界生存建造+角色扮演游戏。玩家将扮演混沌中觉醒的生灵，在盘古开天的史诗进程中求生、成长、抉择。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("核心玩法")]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "混沌生存：在混沌环境中采集资源、抵御混沌侵蚀、维持生存",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "法则感悟：通过修炼感悟大道法则，获得独特能力",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "势力博弈：与先天神魔互动，选择阵营，影响开天进程",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "世界演化：游戏世界随盘古开天进程动态变化",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "多结局设计：玩家的选择将影响开天结果和自身命运",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("技术规格")]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [3510, 5850],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("项目", { bold: true, shading: "F5D5E8" }),
                            createCell("规格", { bold: true, shading: "F5D5E8" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏类型"),
                            createCell("开放世界生存建造+角色扮演")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("目标平台"),
                            createCell("PC（Steam/Epic）、PlayStation 5、Xbox Series X|S")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏引擎"),
                            createCell("虚幻引擎5")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏时长"),
                            createCell("主线40-60小时，全内容100+小时")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("联机模式"),
                            createCell("单人剧情+4人合作生存")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 100 }, children: [] }),

            new Paragraph({
                heading: HeadingLevel.HEADING_3,
                children: [new TextRun("开发里程碑")]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 2340, 4680],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("阶段", { bold: true, shading: "F5E8D5" }),
                            createCell("时间", { bold: true, shading: "F5E8D5" }),
                            createCell("目标", { bold: true, shading: "F5E8D5" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("预制作期"),
                            createCell("2026 Q3"),
                            createCell("核心玩法原型、技术验证、世界观细化")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("垂直切片"),
                            createCell("2026 Q4"),
                            createCell("可玩Demo，展示核心体验")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("Alpha版本"),
                            createCell("2027 Q2"),
                            createCell("完整新手流程、核心系统、首章内容")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("Beta测试"),
                            createCell("2027 Q4"),
                            createCell("封闭测试、内容填充、性能优化")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("正式上线", { bold: true, shading: "E8F5D5" }),
                            createCell("2028 Q2", { bold: true, shading: "E8F5D5" }),
                            createCell("全球同步发行", { bold: true, shading: "E8F5D5" })
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 3.3 动漫板块（首期规划）
            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("3.3 动漫板块（首期规划）")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "动漫板块首期以前期筹备为主，待小说和游戏积累足够人气后启动制作。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "概念设计：完成主要角色和场景的概念设计",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "剧本储备：根据小说进度储备动画剧本",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "制作筹备：确定制作团队、技术路线、发行渠道",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 4. 协同制作机制
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("四、协同制作机制")]
            }),

            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("4.1 内容协同")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "小说与游戏在盘古纪内容中紧密联动：",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "小说先行：小说提前3-6个月发布关键剧情，为游戏提供叙事基础",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "素材共享：美术资产、角色设定、场景原画双向共享",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                children: [new TextRun({
                    text: "剧情互补：游戏支线补充小说细节，探索小说未涉及的区域",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "bullets", level: 0 },
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "设定统一：世界观设定由IP总监部统一管理，确保一致性",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            new Paragraph({
                heading: HeadingLevel.HEADING_2,
                children: [new TextRun("4.2 时间协同")]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [1872, 2808, 2808, 1872],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("时间", { bold: true, shading: "D5D5F0" }),
                            createCell("小说", { bold: true, shading: "D5D5F0" }),
                            createCell("游戏", { bold: true, shading: "D5D5F0" }),
                            createCell("动漫", { bold: true, shading: "D5D5F0" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("2026 Q3"),
                            createCell("《盘古纪》开载，第一卷启动"),
                            createCell("预制作期，核心玩法验证"),
                            createCell("概念设计启动")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("2026 Q4"),
                            createCell("第一卷连载中"),
                            createCell("垂直切片Demo"),
                            createCell("角色设计")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("2027 Q2"),
                            createCell("第二卷开载"),
                            createCell("Alpha版本"),
                            createCell("场景设计")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("2027 Q4"),
                            createCell("第三卷开载"),
                            createCell("Beta测试"),
                            createCell("制作筹备")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("2028 Q2"),
                            createCell("第四卷连载中"),
                            createCell("游戏正式上线", { bold: true, shading: "E8F5D5" }),
                            createCell("筹备完成")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 5. 团队架构
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("五、团队架构")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "首期团队聚焦小说和游戏两大核心板块，动漫板块以外包+筹备形式推进。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 3510, 3510],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("部门", { bold: true, shading: "F0D5D5" }),
                            createCell("核心职能", { bold: true, shading: "F0D5D5" }),
                            createCell("人员规模", { bold: true, shading: "F0D5D5" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("IP总监部"),
                            createCell("世界观管理、内容审核、跨部门协调"),
                            createCell("5人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("小说团队"),
                            createCell("主笔、设定、编辑、运营"),
                            createCell("8人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏策划组"),
                            createCell("系统、关卡、数值、剧情策划"),
                            createCell("15人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏程序组"),
                            createCell("客户端、服务端、引擎、工具开发"),
                            createCell("25人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏美术组"),
                            createCell("角色、场景、特效、UI、技术美术"),
                            createCell("30人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("美术中台"),
                            createCell("概念设计、原画、资产规范"),
                            createCell("8人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("市场运营"),
                            createCell("品牌、社区、发行、商务"),
                            createCell("10人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("管理支持"),
                            createCell("人力、行政、财务、法务"),
                            createCell("5人")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("合计", { bold: true }),
                            createCell("-"),
                            createCell("约106人", { bold: true })
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 6. 预算规划
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("六、预算规划")]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 2340, 2340, 2340],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("板块", { bold: true, shading: "E8E8E8" }),
                            createCell("首年预算", { bold: true, shading: "E8E8E8" }),
                            createCell("三年总预算", { bold: true, shading: "E8E8E8" }),
                            createCell("主要用途", { bold: true, shading: "E8E8E8" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("小说"),
                            createCell("200万"),
                            createCell("400万"),
                            createCell("稿酬、运营、推广")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏-盘古纪"),
                            createCell("3500万"),
                            createCell("8000万"),
                            createCell("研发、美术、发行")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("动漫筹备"),
                            createCell("100万"),
                            createCell("300万"),
                            createCell("概念设计、剧本储备")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("市场运营"),
                            createCell("600万"),
                            createCell("1500万"),
                            createCell("品牌、活动、社区")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("管理支持"),
                            createCell("400万"),
                            createCell("1000万"),
                            createCell("人力、行政、办公")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("合计", { bold: true }),
                            createCell("4800万", { bold: true }),
                            createCell("1.12亿", { bold: true }),
                            createCell("-")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 7. 风险管控
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("七、风险管控")]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 3510, 3510],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("风险类型", { bold: true, shading: "FFF0D5" }),
                            createCell("风险描述", { bold: true, shading: "FFF0D5" }),
                            createCell("应对措施", { bold: true, shading: "FFF0D5" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("内容风险"),
                            createCell("小说剧情争议、游戏内容违规"),
                            createCell("建立内容审核机制、法律顾问把关")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("进度风险"),
                            createCell("开发延期、上线推迟"),
                            createCell("里程碑管理、预留缓冲时间")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("市场风险"),
                            createCell("竞品冲击、用户流失"),
                            createCell("差异化定位、持续内容更新")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("技术风险"),
                            createCell("引擎问题、性能不达标"),
                            createCell("技术预研、性能基准测试")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("资金风险"),
                            createCell("超预算、现金流断裂"),
                            createCell("分阶段投入、融资计划")
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 8. 预期收益
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("八、预期收益")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "首期项目预期三年内实现盈亏平衡，为后续纪元开发奠定基础。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Table({
                width: { size: 100, type: WidthType.PERCENTAGE },
                columnWidths: [2340, 2340, 2340, 2340],
                rows: [
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("收益来源", { bold: true, shading: "D5F0E8" }),
                            createCell("第1年", { bold: true, shading: "D5F0E8" }),
                            createCell("第2年", { bold: true, shading: "D5F0E8" }),
                            createCell("第3年", { bold: true, shading: "D5F0E8" })
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("小说收入"),
                            createCell("50万"),
                            createCell("150万"),
                            createCell("300万")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("游戏收入"),
                            createCell("0"),
                            createCell("2000万"),
                            createCell("8000万")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("版权授权"),
                            createCell("0"),
                            createCell("200万"),
                            createCell("800万")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("周边商品"),
                            createCell("0"),
                            createCell("100万"),
                            createCell("500万")
                        ]
                    }),
                    new TableRow({
                        cantSplit: true,
                        children: [
                            createCell("合计", { bold: true }),
                            createCell("50万", { bold: true }),
                            createCell("2450万", { bold: true }),
                            createCell("9600万", { bold: true })
                        ]
                    })
                ]
            }),
            new Paragraph({ spacing: { after: 200 }, children: [] }),

            // 9. 后续规划
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("九、后续纪元规划")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "盘古纪成功后，将按纪元顺序逐步开发后续内容：",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "二期（2028-2030）：万物纪、龙凤纪 - 蛮荒争霸时代",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "三期（2030-2032）：传道纪、巫妖纪 - 圣人与大劫",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "远期（2032+）：人皇纪、封神纪、西游纪、现代纪",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "每个纪元可独立成篇，也可作为游戏DLC或新作推出",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),

            // 10. 总结
            new Paragraph({
                heading: HeadingLevel.HEADING_1,
                children: [new TextRun("十、总结")]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "《道途》首期项目以盘古纪为核心，聚焦小说编撰与游戏开发两大任务。通过精心构建的东方蛮荒世界观，我们有信心打造出一个具有独特魅力的IP。",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "项目的成功关键在于：",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "深耕内容，打造精品小说与游戏",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "尊重原著精神，创新演绎东方神话",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "建立可扩展的世界观框架",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                children: [new TextRun({
                    text: "培育核心粉丝社群",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                numbering: { reference: "numbers", level: 0 },
                spacing: { after: 100 },
                children: [new TextRun({
                    text: "为后续纪元开发奠定坚实基础",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            }),
            new Paragraph({
                spacing: { after: 200 },
                children: [new TextRun({
                    text: "让我们共同开启这段从鸿蒙到永恒的道途之旅！",
                    size: 24,
                    font: { ascii: "Arial", hAnsi: "Arial", eastAsia: "Microsoft YaHei" }
                })]
            })
        ]
    }]
});

// 生成文档
Packer.toBuffer(doc).then(buffer => {
    fs.writeFileSync("/sessions/6a0953a7433dd47c952f4384/workspace/daotu-game/docs/项目计划.docx", buffer);
    console.log("文档生成成功！");
});
