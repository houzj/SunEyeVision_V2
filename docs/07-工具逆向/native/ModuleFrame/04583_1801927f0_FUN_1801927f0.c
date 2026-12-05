
void FUN_1801927f0(longlong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar1 = (undefined8 *)param_1[1];
  if ((param_2 < puVar1) && (puVar2 = (undefined8 *)*param_1, puVar2 <= param_2)) {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18008d700(param_1,1);
    }
    param_2 = (undefined8 *)
              (((longlong)param_2 - (longlong)puVar2 & 0xffffffffffffffe0U) + *param_1);
  }
  else if (puVar1 == (undefined8 *)param_1[2]) {
    FUN_18008d700(param_1,1);
  }
  puVar1 = (undefined8 *)param_1[1];
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    if ((ulonglong)param_2[3] < 0x10) {
      if (param_2[2] + 1 != 0) {
        memmove(puVar1,param_2,param_2[2] + 1);
      }
    }
    else {
      *puVar1 = *param_2;
      *param_2 = 0;
    }
    puVar1[2] = param_2[2];
    puVar1[3] = param_2[3];
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
  }
  param_1[1] = param_1[1] + 0x20;
  return;
}

