
void FUN_18019bb40(longlong *param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  ulonglong uVar4;
  undefined4 uVar5;
  
  uVar4 = 0;
  uVar5 = 0;
  if (*(longlong *)(param_3 + 0x50) != param_1[1]) {
    FUN_18019a780(param_1[1],param_3,"SetString","Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(param_1[1],param_3,"SetString",
                  "Field is repeated; the method requires a singular field.",uVar5);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_18019a870(param_1[1],param_3,"SetString",9);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    plVar3 = (longlong *)FUN_1801949f0(param_1,param_3);
    lVar2 = *(longlong *)(param_3 + 0x58);
    lVar1 = *plVar3;
    if ((lVar2 != 0) &&
       (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
                (longlong)(int)((lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40)) / 0x30)
                * 4) != *(int *)(param_3 + 0x38))) {
      (**(code **)(*param_1 + 0x40))(param_1,param_2);
      plVar3 = (longlong *)FUN_180194d30(param_1,param_2,param_3);
      *plVar3 = lVar1;
    }
    lVar2 = (longlong)(int)param_1[7];
    if ((int)param_1[7] != -1) {
      if ((int)param_1[6] == -1) {
        if ((*(byte *)(lVar2 + param_2) & 1) == 0) {
          uVar4 = *(ulonglong *)(lVar2 + param_2) & 0xfffffffffffffffe;
        }
        else {
          uVar4 = *(ulonglong *)((*(ulonglong *)(lVar2 + param_2) & 0xfffffffffffffffe) + 8);
        }
      }
      else {
        uVar4 = *(ulonglong *)(lVar2 + param_2);
      }
    }
    plVar3 = (longlong *)FUN_180194d30(param_1,param_2,param_3);
    lVar2 = *plVar3;
    if (lVar2 == lVar1) {
      FUN_180197630(plVar3,uVar4,param_4);
      return;
    }
    if (lVar2 == param_4) {
      return;
    }
  }
  else {
    lVar2 = FUN_1801dfcb0(*(int *)((longlong)param_1 + 0x34) + param_2,
                          *(undefined4 *)(param_3 + 0x38),*(undefined1 *)(param_3 + 0x3c),param_3);
  }
  FUN_180006470(lVar2,param_4,0,0xffffffffffffffff);
  return;
}

