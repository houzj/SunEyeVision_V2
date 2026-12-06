
undefined4 FUN_1801604c0(longlong param_1)

{
  undefined8 *_Memory;
  undefined4 uVar1;
  
  uVar1 = 0;
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  _Memory = *(undefined8 **)(param_1 + 0x110);
  if (_Memory == (undefined8 *)0x0) {
    return 0xffffff9a;
  }
  if (((_Memory[0x14] == 0) && (*(int *)(_Memory + 0x23) == 0)) &&
     (uVar1 = 0, *(int *)(_Memory + 0x12) != *(int *)((longlong)_Memory + 0x94))) {
    uVar1 = 0xffffff97;
  }
  if ((void *)*_Memory != (void *)0x0) {
    free((void *)*_Memory);
  }
  *_Memory = 0;
  if (*(int *)(_Memory + 0xd) == 8) {
    FUN_1801655f0(_Memory + 1);
  }
  *(undefined4 *)(_Memory + 0xd) = 0;
  free(_Memory);
  *(undefined8 *)(param_1 + 0x110) = 0;
  return uVar1;
}

