
void FUN_180196be0(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"AddString",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"AddString",
                  "Field is singular; the method requires a repeated field.",uVar3);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"AddString",9);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    uVar2 = FUN_180194e30(param_1,param_2,param_3);
    lVar1 = FUN_18000de60(uVar2);
    if (lVar1 == param_4) {
      return;
    }
  }
  else {
    lVar1 = FUN_1801dd020(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                          *(undefined1 *)(param_3 + 0x3c),param_3);
  }
  FUN_180006470(lVar1,param_4,0,0xffffffffffffffff);
  return;
}

