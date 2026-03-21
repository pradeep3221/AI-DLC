/// Domain entity representing a feature.
class Feature {
  final String id;
  final String name;
  final String description;

  const Feature({
    required this.id,
    required this.name,
    required this.description,
  });

  factory Feature.fromJson(Map<String, dynamic> json) {
    return Feature(
      id: json['id'] as String,
      name: json['name'] as String,
      description: json['description'] as String,
    );
  }
}
