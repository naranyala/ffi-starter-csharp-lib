#ifndef MY_LIB_H
#define MY_LIB_H

#ifdef _WIN32
    #define EXPORT __declspec(dllexport)
#else
    #define EXPORT __attribute__((visibility("default")))
#endif

typedef struct {
    int x;
    int y;
} Point;

typedef struct {
    int id;
    float value;
} Data;

typedef void (*NotificationCallback)(const char* message);

EXPORT const char* get_version();
EXPORT int add(int a, int b);
EXPORT void hello();
EXPORT void print_message(const char* msg);
EXPORT void move_point(Point* p, int dx, int dy);
EXPORT Data* create_data(int id, float value);
EXPORT void destroy_data(Data* d);

EXPORT void register_callback(NotificationCallback cb);
EXPORT void trigger_native_event(const char* event_msg);

#endif
