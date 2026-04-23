class ApiResponse<T> {
  final bool success;
  final int statusCode;
  final String message;
  final T? data;
  final List<ApiError>? errors;
  final String? traceId;

  ApiResponse({
    required this.success,
    required this.statusCode,
    required this.message,
    this.data,
    this.errors,
    this.traceId,
  });

  factory ApiResponse.fromJson(Map<String, dynamic> json, T Function(dynamic) fromJsonT) {
    return ApiResponse<T>(
      success: json['success'] ?? false,
      statusCode: json['statusCode'] ?? 0,
      message: json['message'] ?? '',
      data: json['data'] != null ? fromJsonT(json['data']) : null,
      errors: json['errors'] != null
          ? (json['errors'] as List).map((e) => ApiError.fromJson(e)).toList()
          : null,
      traceId: json['traceId'],
    );
  }
}

class ApiError {
  final String field;
  final String message;

  ApiError({required this.field, required this.message});

  factory ApiError.fromJson(Map<String, dynamic> json) {
    return ApiError(
      field: json['field'] ?? '',
      message: json['message'] ?? '',
    );
  }
}
