
void FUN_1801a8200(longlong *param_1)

{
  undefined8 *puVar1;
  void *_Memory;
  
  FUN_1801ad650();
  if (*param_1 != 0) {
    return;
  }
  puVar1 = (undefined8 *)param_1[2];
  if (*(char *)((longlong)param_1 + 0xc) == '\0') {
    if (puVar1 == (undefined8 *)0x0) {
      return;
    }
    if ((puVar1[4] == 0) || (FUN_1801ad8a0(puVar1), puVar1[5] != 0)) goto LAB_1801a8280;
    _Memory = (void *)puVar1[4];
  }
  else {
    if (puVar1 == (undefined8 *)0x0) {
      return;
    }
    if ((void *)puVar1[3] != (void *)0x0) {
      if (puVar1[6] == 0) {
        free((void *)puVar1[3]);
      }
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
    }
    FUN_1801ad7f0(puVar1);
    if (puVar1[2] != 0) goto LAB_1801a8280;
    _Memory = (void *)*puVar1;
  }
  free(_Memory);
LAB_1801a8280:
  operator_delete(puVar1);
  return;
}

