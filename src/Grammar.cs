using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace JSharp;

sealed class Grammar(SemanticModel model) : CSharpSyntaxWalker(SyntaxWalkerDepth.Token)
{
    static bool Has(SyntaxToken token, string particle) =>
        token.TrailingTrivia.Any(t => t.ToString() == $"/*{particle}*/");

    static LanguageError Error(SyntaxToken token, string message) =>
        new(token.GetLocation().GetMappedLineSpan().StartLinePosition.Line + 1, message);

    static void Declaration(SyntaxToken name)
    {
        if (!Has(name.GetPreviousToken(), "の"))
            throw Error(name, Messages.MissingNo(name.Text));
        if (Has(name, "さん")) throw Error(name, Messages.DeclarationHonorific);
    }

    public override void VisitToken(SyntaxToken token)
    {
        if (Has(token, "英") && token.Parent is SimpleNameSyntax name)
            Vocabulary.CheckOriginal(name, model);
        if (Has(token, "さん") && token.Parent is not IdentifierNameSyntax)
            throw Error(token, Messages.HonorificPosition);
        if (Has(token, "の") && token.GetNextToken().Parent is not
            (VariableDeclaratorSyntax or ClassDeclarationSyntax or MethodDeclarationSyntax
                or LocalFunctionStatementSyntax or ParameterSyntax or CatchDeclarationSyntax
                or BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or PropertyDeclarationSyntax
                or ForEachStatementSyntax or EventDeclarationSyntax or IndexerDeclarationSyntax
                or SingleVariableDesignationSyntax or TupleElementSyntax or FromClauseSyntax or JoinClauseSyntax))
            throw Error(token, Messages.DeclarationParticle);
        if (Has(token, "初期化") && token.Parent is not ConstructorDeclarationSyntax)
            throw Error(token, Messages.ConstructorOnly);
    }

    public override void Visit(SyntaxNode? node)
    {
        switch (node)
        {
            case ClassDeclarationSyntax c:
                if (c.Identifier.Text.StartsWith("__js", StringComparison.Ordinal)) return;
                Declaration(c.Identifier);
                break;
            case BaseTypeDeclarationSyntax b: Declaration(b.Identifier); break;
            case PropertyDeclarationSyntax p: Declaration(p.Identifier); break;
            case DelegateDeclarationSyntax d: Declaration(d.Identifier); break;
            case MethodDeclarationSyntax m: Declaration(m.Identifier); break;
            case LocalFunctionStatementSyntax f: Declaration(f.Identifier); break;
            case ParameterSyntax { Type: not null } p: Declaration(p.Identifier); break;
            case CatchDeclarationSyntax c when !c.Identifier.IsKind(SyntaxKind.None):
                Declaration(c.Identifier);
                break;
            case ConstructorDeclarationSyntax c when !Has(c.Identifier, "初期化"):
                throw Error(c.Identifier, Messages.ConstructorDeclaration);
            case VariableDeclaratorSyntax v when !v.Identifier.Text.StartsWith("__js", StringComparison.Ordinal):
                Declaration(v.Identifier);
                break;
            case VariableDeclaratorSyntax v when v.Identifier.Text.StartsWith("__jsExit", StringComparison.Ordinal):
                if (v.Initializer?.Value is not ObjectCreationExpressionSyntax
                    { ArgumentList.Arguments: [{ Expression: ParenthesizedLambdaExpressionSyntax lambda }] }
                    || lambda.Body is not (InvocationExpressionSyntax or ConditionalAccessExpressionSyntax))
                    throw Error(v.Identifier, Messages.DeferredMethod);
                break;
            case StatementSyntax s:
                var last = s.GetLastToken();
                if (Has(last, "ます") || Has(last, "です"))
                {
                    bool call = s is ExpressionStatementSyntax
                    {
                        Expression: InvocationExpressionSyntax or AwaitExpressionSyntax
                            or ConditionalAccessExpressionSyntax or ObjectCreationExpressionSyntax
                    };
                    if (call != Has(last, "ます"))
                        throw Error(last, call ? Messages.CallEnding : Messages.DesuEnding);
                }
                break;
            case FieldDeclarationSyntax field when Has(field.SemicolonToken, "ます"):
                throw Error(field.SemicolonToken, Messages.FieldEnding);
            case IdentifierNameSyntax name:
                CheckReference(name);
                break;
        }
        base.Visit(node);
    }

    void CheckReference(IdentifierNameSyntax name)
    {
        var id = name.Identifier;
        var symbol = model.GetSymbolInfo(name).Symbol;
        bool variable = symbol is ILocalSymbol or IParameterSymbol or IFieldSymbol or IRangeVariableSymbol;
        if (Has(id, "さん"))
        {
            if (symbol != null && !variable && symbol is not IPropertySymbol)
                throw Error(id, Messages.NotVariable(id.Text));
        }
        else if (variable && !(name.Parent is MemberAccessExpressionSyntax access && access.Name == name))
        {
            throw Error(id, Messages.MissingHonorific(id.Text));
        }
    }
}
