
void FUN_1801de0e0(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if (*(int *)(&DAT_180210640 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 9) {
      puVar2 = (undefined8 *)*param_1;
      if (puVar2 != (undefined8 *)0x0) {
        if (0xf < (ulonglong)puVar2[3]) {
          operator_delete((void *)*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
        goto LAB_1801de1cb;
      }
    }
    else if ((*(int *)(&DAT_180210640 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 10) &&
            (puVar2 = (undefined8 *)*param_1, puVar2 != (undefined8 *)0x0)) {
      (**(code **)*puVar2)(puVar2,1,0,param_4,0,0xfffffffffffffffe);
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
      puVar2 = (undefined8 *)*param_1;
      if (puVar2 != (undefined8 *)0x0) {
        plVar1 = (longlong *)puVar2[1];
        if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
          operator_delete__(plVar1);
        }
LAB_1801de1cb:
        operator_delete(puVar2);
        return;
      }
      break;
    case 9:
      puVar2 = (undefined8 *)*param_1;
      if (puVar2 != (undefined8 *)0x0) {
        FUN_18000ecd0(puVar2);
        goto LAB_1801de1cb;
      }
      break;
    case 10:
      puVar2 = (undefined8 *)*param_1;
      if (puVar2 != (undefined8 *)0x0) {
        FUN_1801b3dc0(puVar2);
        goto LAB_1801de1cb;
      }
    }
  }
  return;
}

