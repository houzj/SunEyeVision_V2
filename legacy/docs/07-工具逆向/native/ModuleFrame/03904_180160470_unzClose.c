
/* Library Function - Single Match
    unzClose
   
   Library: Visual Studio 2019 Release */

undefined4 unzClose(void *param_1)

{
  if (param_1 == (void *)0x0) {
    return 0xffffff9a;
  }
  if (*(longlong *)((longlong)param_1 + 0x110) != 0) {
    FUN_1801604c0();
  }
  (**(code **)((longlong)param_1 + 0x28))
            (*(undefined8 *)((longlong)param_1 + 0x38),*(undefined8 *)((longlong)param_1 + 0x60));
  free(param_1);
  return 0;
}

