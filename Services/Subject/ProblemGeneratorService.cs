using SmartEduApp.Models.Domain.Subject;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 题目生成服务实现
/// 使用算法动态生成各类数学题目
/// </summary>
public class ProblemGeneratorService : IProblemGeneratorService
{
    private readonly Random _random = new();

    /// <summary>
    /// 生成加法题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateAdditionProblemsAsync(int difficulty, int count)
    {
        var config = GetConfigByDifficulty(difficulty);
        var problems = new List<MathProblem>();

        for (int i = 0; i < count; i++)
        {
            int num1, num2;
            
            if (config.OperationSteps == 1)
            {
                // 单步加法
                num1 = _random.Next(config.MinValue, config.MaxValue);
                num2 = _random.Next(config.MinValue, config.MaxValue);
                
                var answer = num1 + num2;
                var question = $"{num1} + {num2} = ?";
                
                problems.Add(CreateProblem(question, answer.ToString(), "加法运算", difficulty));
            }
            else
            {
                // 多步加法
                var numbers = new List<int>();
                for (int j = 0; j < config.OperationSteps; j++)
                {
                    numbers.Add(_random.Next(config.MinValue, config.MaxValue));
                }
                
                var question = string.Join(" + ", numbers) + " = ?";
                var answer = numbers.Sum();
                
                problems.Add(CreateProblem(question, answer.ToString(), "连加运算", difficulty));
            }
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成减法题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateSubtractionProblemsAsync(int difficulty, int count)
    {
        var config = GetConfigByDifficulty(difficulty);
        var problems = new List<MathProblem>();

        for (int i = 0; i < count; i++)
        {
            int num1, num2;
            
            // 确保结果不为负数（除非允许）
            num1 = _random.Next(config.MinValue, config.MaxValue);
            num2 = config.AllowNegative 
                ? _random.Next(config.MinValue, config.MaxValue)
                : _random.Next(config.MinValue, num1 + 1);
            
            var answer = num1 - num2;
            var question = $"{num1} - {num2} = ?";
            
            problems.Add(CreateProblem(question, answer.ToString(), "减法运算", difficulty));
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成乘法题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateMultiplicationProblemsAsync(int difficulty, int count)
    {
        var config = GetConfigByDifficulty(difficulty);
        var problems = new List<MathProblem>();

        for (int i = 0; i < count; i++)
        {
            // 乘法的数值范围通常较小
            var maxFactor = Math.Min(config.MaxValue, difficulty <= 2 ? 10 : 20);
            
            var num1 = _random.Next(1, maxFactor);
            var num2 = _random.Next(1, maxFactor);
            
            var answer = num1 * num2;
            var question = $"{num1} × {num2} = ?";
            
            problems.Add(CreateProblem(question, answer.ToString(), "乘法运算", difficulty));
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成除法题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateDivisionProblemsAsync(int difficulty, int count)
    {
        var config = GetConfigByDifficulty(difficulty);
        var problems = new List<MathProblem>();

        for (int i = 0; i < count; i++)
        {
            // 先生成商和除数，再计算被除数，确保能整除
            var maxDivisor = Math.Min(config.MaxValue, difficulty <= 2 ? 10 : 20);
            
            var divisor = _random.Next(2, maxDivisor); // 除数不能为0或1
            var quotient = _random.Next(1, difficulty <= 2 ? 10 : 50);
            var dividend = divisor * quotient;
            
            var question = $"{dividend} ÷ {divisor} = ?";
            
            problems.Add(CreateProblem(question, quotient.ToString(), "除法运算", difficulty));
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成混合运算题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateMixedProblemsAsync(int difficulty, int count)
    {
        var config = GetConfigByDifficulty(difficulty);
        var problems = new List<MathProblem>();
        var operators = new[] { "+", "-", "×", "÷" };

        for (int i = 0; i < count; i++)
        {
            var operatorCount = config.OperationSteps;
            var expression = "";
            var numbers = new List<int>();
            var ops = new List<string>();

            // 生成表达式
            for (int j = 0; j <= operatorCount; j++)
            {
                var num = _random.Next(1, difficulty <= 2 ? 10 : 50);
                numbers.Add(num);
                
                if (j < operatorCount)
                {
                    var op = operators[_random.Next(operators.Length)];
                    ops.Add(op);
                }
            }

            // 构建表达式
            expression = numbers[0].ToString();
            for (int j = 0; j < ops.Count; j++)
            {
                expression += $" {ops[j]} {numbers[j + 1]}";
            }

            // 如果使用括号，添加括号
            if (config.UseBrackets && operatorCount >= 2)
            {
                expression = $"({numbers[0]} {ops[0]} {numbers[1]}) {ops[1]} {numbers[2]}";
            }

            expression += " = ?";

            // 计算答案（简化实现，实际应使用表达式解析器）
            var answer = EvaluateExpression(numbers, ops, config.UseBrackets);
            
            problems.Add(CreateProblem(expression, answer.ToString(), "混合运算", difficulty));
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成比较大小题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateComparisonProblemsAsync(int difficulty, int count)
    {
        var config = GetConfigByDifficulty(difficulty);
        var problems = new List<MathProblem>();

        for (int i = 0; i < count; i++)
        {
            var num1 = _random.Next(config.MinValue, config.MaxValue);
            var num2 = _random.Next(config.MinValue, config.MaxValue);
            
            var question = $"{num1} __ {num2}  (填入 >、< 或 =)";
            var answer = num1 > num2 ? ">" : (num1 < num2 ? "<" : "=");
            
            problems.Add(CreateProblem(question, answer, "比较大小", difficulty));
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成应用题
    /// </summary>
    public async Task<List<MathProblem>> GenerateWordProblemsAsync(
        int difficulty,
        string scenario,
        int count)
    {
        var problems = new List<MathProblem>();
        var config = GetConfigByDifficulty(difficulty);

        for (int i = 0; i < count; i++)
        {
            var problem = scenario switch
            {
                "购物" => GenerateShoppingProblem(config),
                "时间" => GenerateTimeProblem(config),
                "长度" => GenerateLengthProblem(config),
                "重量" => GenerateWeightProblem(config),
                _ => GenerateShoppingProblem(config)
            };

            problem.Difficulty = difficulty;
            problems.Add(problem);
        }

        return await Task.FromResult(problems);
    }

    /// <summary>
    /// 生成自定义题目
    /// </summary>
    public async Task<List<MathProblem>> GenerateCustomProblemsAsync(
        string type,
        int difficulty,
        Dictionary<string, object> constraints,
        int count)
    {
        // 根据约束条件生成题目
        var config = GetConfigByDifficulty(difficulty);
        
        // 应用自定义约束
        if (constraints.ContainsKey("minValue"))
            config.MinValue = (int)constraints["minValue"];
        
        if (constraints.ContainsKey("maxValue"))
            config.MaxValue = (int)constraints["maxValue"];

        // 根据题型生成
        return type switch
        {
            "加法" => await GenerateAdditionProblemsAsync(difficulty, count),
            "减法" => await GenerateSubtractionProblemsAsync(difficulty, count),
            "乘法" => await GenerateMultiplicationProblemsAsync(difficulty, count),
            "除法" => await GenerateDivisionProblemsAsync(difficulty, count),
            "混合" => await GenerateMixedProblemsAsync(difficulty, count),
            _ => await GenerateAdditionProblemsAsync(difficulty, count)
        };
    }

    #region 私有辅助方法

    /// <summary>
    /// 根据难度获取配置
    /// </summary>
    private ProblemGenerationConfig GetConfigByDifficulty(int difficulty)
    {
        return difficulty switch
        {
            1 => new ProblemGenerationConfig 
            { 
                MinValue = 0, 
                MaxValue = 10, 
                OperationSteps = 1,
                AllowNegative = false
            },
            2 => new ProblemGenerationConfig 
            { 
                MinValue = 0, 
                MaxValue = 20, 
                OperationSteps = 1,
                AllowNegative = false
            },
            3 => new ProblemGenerationConfig 
            { 
                MinValue = 0, 
                MaxValue = 100, 
                OperationSteps = 2,
                AllowNegative = false,
                UseBrackets = true
            },
            4 => new ProblemGenerationConfig 
            { 
                MinValue = -50, 
                MaxValue = 100, 
                OperationSteps = 2,
                AllowNegative = true,
                UseBrackets = true
            },
            5 => new ProblemGenerationConfig 
            { 
                MinValue = -100, 
                MaxValue = 1000, 
                OperationSteps = 3,
                AllowNegative = true,
                UseBrackets = true,
                AllowDecimal = true
            },
            _ => new ProblemGenerationConfig()
        };
    }

    /// <summary>
    /// 创建题目对象
    /// </summary>
    private MathProblem CreateProblem(string question, string answer, string knowledgePoint, int difficulty)
    {
        return new MathProblem
        {
            Question = question,
            Answer = answer,
            KnowledgePoint = knowledgePoint,
            Difficulty = difficulty,
            Type = "计算题",
            CreatedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 计算表达式的值（简化实现）
    /// </summary>
    private int EvaluateExpression(List<int> numbers, List<string> operators, bool hasBrackets)
    {
        if (hasBrackets && numbers.Count >= 3)
        {
            // 先计算括号内的
            var bracketResult = ApplyOperator(numbers[0], numbers[1], operators[0]);
            return ApplyOperator(bracketResult, numbers[2], operators[1]);
        }

        // 按顺序计算（简化，未考虑运算符优先级）
        var result = numbers[0];
        for (int i = 0; i < operators.Count; i++)
        {
            result = ApplyOperator(result, numbers[i + 1], operators[i]);
        }
        return result;
    }

    /// <summary>
    /// 应用运算符
    /// </summary>
    private int ApplyOperator(int a, int b, string op)
    {
        return op switch
        {
            "+" => a + b,
            "-" => a - b,
            "×" => a * b,
            "÷" => b != 0 ? a / b : 0,
            _ => 0
        };
    }

    /// <summary>
    /// 生成购物应用题
    /// </summary>
    private MathProblem GenerateShoppingProblem(ProblemGenerationConfig config)
    {
        var items = new[] { "苹果", "橘子", "铅笔", "本子", "面包", "牛奶" };
        var item = items[_random.Next(items.Length)];
        
        var price = _random.Next(1, 20);
        var quantity = _random.Next(2, 10);
        var total = price * quantity;

        var question = $"小明买了{quantity}个{item}，每个{price}元，一共需要多少元？";
        
        return CreateProblem(question, total.ToString(), "购物问题", config.OperationSteps);
    }

    /// <summary>
    /// 生成时间应用题
    /// </summary>
    private MathProblem GenerateTimeProblem(ProblemGenerationConfig config)
    {
        var startHour = _random.Next(8, 12);
        var duration = _random.Next(1, 4);
        var endHour = startHour + duration;

        var question = $"小红从{startHour}点开始学习，学习了{duration}小时，现在是几点？";
        
        return CreateProblem(question, endHour.ToString(), "时间问题", config.OperationSteps);
    }

    /// <summary>
    /// 生成长度应用题
    /// </summary>
    private MathProblem GenerateLengthProblem(ProblemGenerationConfig config)
    {
        var length1 = _random.Next(10, 100);
        var length2 = _random.Next(10, 100);
        var total = length1 + length2;

        var question = $"一根绳子长{length1}厘米，另一根绳子长{length2}厘米，两根绳子一共长多少厘米？";
        
        return CreateProblem(question, total.ToString(), "长度问题", config.OperationSteps);
    }

    /// <summary>
    /// 生成重量应用题
    /// </summary>
    private MathProblem GenerateWeightProblem(ProblemGenerationConfig config)
    {
        var weight = _random.Next(20, 100);
        var count = _random.Next(2, 10);
        var total = weight * count;

        var question = $"一个西瓜重{weight}克，{count}个西瓜一共重多少克？";
        
        return CreateProblem(question, total.ToString(), "重量问题", config.OperationSteps);
    }

    #endregion
}
