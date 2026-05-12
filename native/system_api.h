#ifndef SYSTEM_API_H
#define SYSTEM_API_H

#ifdef _WIN32
    #define EXPORT __declspec(dllexport)
#else
    #define EXPORT __attribute__((visibility("default")))
#endif

EXPORT int get_current_user_id();
EXPORT int get_cpu_count();
EXPORT long get_disk_free_space(const char* path);
EXPORT void get_hostname(char* buffer, int max_len);

#endif
