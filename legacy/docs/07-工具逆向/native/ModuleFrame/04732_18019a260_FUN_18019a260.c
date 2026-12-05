
void FUN_18019a260(longlong param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  int *piVar2;
  undefined8 uVar3;
  undefined4 uVar4;
  
  uVar4 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"RemoveLast",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"RemoveLast",
                  "Field is singular; the method requires a repeated field.",uVar4);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
    case 1:
    case 8:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 2:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 3:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 4:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 5:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 6:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 7:
      piVar2 = (int *)FUN_180194e30(param_1,param_2,param_3);
      *piVar2 = *piVar2 + -1;
      return;
    case 9:
      uVar3 = FUN_180194e30(param_1,param_2,param_3);
      FUN_18016b220(uVar3);
      return;
    case 10:
      cVar1 = FUN_180191e60(param_3);
      if (cVar1 != '\0') {
        uVar3 = FUN_180194e30(param_1,param_2,param_3);
        uVar3 = FUN_1801ab400(uVar3);
        FUN_1801e0e70(uVar3);
        return;
      }
      uVar3 = FUN_180194e30(param_1,param_2,param_3);
      FUN_1801e0e70(uVar3);
    }
    return;
  }
  FUN_1801e0ea0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
  return;
}

