#include "my_lib.h"
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

const char* get_version() {
    return "1.0.0";
}

int add(int a, int b) {
    return a + b;
}

void hello() {
    printf("Hello from C library!\n");
}

void print_message(const char* msg) {
    if (msg == NULL) {
        printf("C received NULL message\n");
        return;
    }
    printf("C received: %s\n", msg);
}

void move_point(Point* p, int dx, int dy) {
    if (p == NULL) return;
    p->x += dx;
    p->y += dy;
}

Data* create_data(int id, float value) {
    Data* d = (Data*)malloc(sizeof(Data));
    if (d) {
        d->id = id;
        d->value = value;
    }
    return d;
}

void destroy_data(Data* d) {
    free(d);
}

static NotificationCallback global_callback = NULL;

void register_callback(NotificationCallback cb) {
    global_callback = cb;
}

void trigger_native_event(const char* event_msg) {
    if (global_callback) {
        global_callback(event_msg);
    }
}
