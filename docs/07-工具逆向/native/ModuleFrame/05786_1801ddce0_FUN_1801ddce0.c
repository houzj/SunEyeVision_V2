
void FUN_1801ddce0(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if ((*(byte *)((longlong)param_1 + 10) & 0xf) == 0) {
      if (*(int *)(&DAT_180210640 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 9) {
        puVar1 = (undefined8 *)*param_1;
        puVar1[2] = 0;
        if (0xf < (ulonglong)puVar1[3]) {
          puVar1 = (undefined8 *)*puVar1;
        }
        *(undefined1 *)puVar1 = 0;
      }
      else if (*(int *)(&DAT_180210640 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 10) {
        if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
          (**(code **)(*(longlong *)*param_1 + 0x30))();
          *(byte *)((longlong)param_1 + 10) = *(byte *)((longlong)param_1 + 10) & 0xf1;
          *(byte *)((longlong)param_1 + 10) = *(byte *)((longlong)param_1 + 10) | 1;
          return;
        }
        (**(code **)(*(longlong *)*param_1 + 0x60))();
        *(byte *)((longlong)param_1 + 10) = *(byte *)((longlong)param_1 + 10) & 0xf1;
        *(byte *)((longlong)param_1 + 10) = *(byte *)((longlong)param_1 + 10) | 1;
        return;
      }
      *(byte *)((longlong)param_1 + 10) = *(byte *)((longlong)param_1 + 10) & 0xf1;
      *(byte *)((longlong)param_1 + 10) = *(byte *)((longlong)param_1 + 10) | 1;
    }
  }
  else {
    switch(*(undefined4 *)(&DAT_180210640 + (ulonglong)*(byte *)(param_1 + 1) * 4)) {
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
    case 6:
    case 7:
    case 8:
      *(undefined4 *)*param_1 = 0;
      return;
    case 9:
      FUN_18000ded0(*param_1);
      return;
    case 10:
      FUN_180194970(*param_1);
      return;
    }
  }
  return;
}

