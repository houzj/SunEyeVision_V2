
void FUN_18072ff40(longlong *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if ((*(byte *)((longlong)param_1 + 10) & 0xf) == 0) {
      if (*(int *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 9) {
        puVar3 = (undefined8 *)*param_1;
        puVar3[2] = 0;
        if (0xf < (ulonglong)puVar3[3]) {
          puVar3 = (undefined8 *)*puVar3;
        }
        *(undefined1 *)puVar3 = 0;
      }
      else if (*(int *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 10) {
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
    switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 1) * 4)) {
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
      lVar2 = *param_1;
      lVar4 = 0;
      iVar1 = *(int *)(lVar2 + 8);
      if (0 < iVar1) {
        lVar5 = *(longlong *)(lVar2 + 0x10);
        do {
          puVar3 = *(undefined8 **)(lVar5 + 8 + lVar4 * 8);
          puVar3[2] = 0;
          if (0xf < (ulonglong)puVar3[3]) {
            puVar3 = (undefined8 *)*puVar3;
          }
          lVar4 = lVar4 + 1;
          *(undefined1 *)puVar3 = 0;
        } while (lVar4 < iVar1);
        *(undefined4 *)(lVar2 + 8) = 0;
      }
      return;
    case 10:
      lVar2 = *param_1;
      iVar1 = *(int *)(lVar2 + 8);
      if (0 < iVar1) {
        lVar4 = *(longlong *)(lVar2 + 0x10);
        lVar5 = 0;
        do {
          (**(code **)(**(longlong **)(lVar4 + 8 + lVar5 * 8) + 0x30))();
          lVar5 = lVar5 + 1;
        } while (lVar5 < iVar1);
        *(undefined4 *)(lVar2 + 8) = 0;
      }
      return;
    }
  }
  return;
}

