// This will be the entry point for the source generator logic.
// Implementation will follow after attribute setup.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace InjectionSourceGenerator
{
	[Generator]
	public class DependencyInjectionGenerator : ISourceGenerator
	{
		public void Initialize(GeneratorInitializationContext context)
		{
			// No initialization required for now
		}

		public void Execute(GeneratorExecutionContext context)
		{
			var syntaxTrees = context.Compilation.SyntaxTrees;
			var injectAttributeSymbol = context.Compilation.GetTypeByMetadataName("InjectionSourceGenerator.Attributes.InjectAttribute");
			var registerAttributeSymbol = context.Compilation.GetTypeByMetadataName("InjectionSourceGenerator.Attributes.RegisterAttribute");
			if (injectAttributeSymbol == null || registerAttributeSymbol == null)
				return;

			foreach (var tree in syntaxTrees)
			{
				var semanticModel = context.Compilation.GetSemanticModel(tree);
				var classDeclarations = tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>();
				foreach (var classDecl in classDeclarations)
				{
					var classSymbol = semanticModel.GetDeclaredSymbol(classDecl) as INamedTypeSymbol;
					if (classSymbol == null)
						continue;

					var registerAttr = classSymbol.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, registerAttributeSymbol));
					if (registerAttr == null)
						continue;

					var injectFields = classSymbol.GetMembers().OfType<IFieldSymbol>()
						.Where(f => f.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, injectAttributeSymbol)))
						.ToList();

					if (!injectFields.Any())
						continue;

					var ctorParams = injectFields.Select(f => $"{f.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)} {f.Name.TrimStart('_')}");
					var assignments = injectFields.Select(f => $"this.{f.Name} = {f.Name.TrimStart('_')};");

					var ctorSource = $@"
namespace {classSymbol.ContainingNamespace}
{{
	public partial class {classSymbol.Name}
	{{
		public {classSymbol.Name}({string.Join(", ", ctorParams)})
		{{
			{string.Join("\n            ", assignments)}
		}}
	}}
}}
";
					context.AddSource($"{classSymbol.Name}_di_ctor.g.cs", SourceText.From(ctorSource, Encoding.UTF8));
				}
			}
		}
	}
}
