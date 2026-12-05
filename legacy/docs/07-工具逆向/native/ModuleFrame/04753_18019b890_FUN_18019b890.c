
void FUN_18019b890(longlong param_1,longlong param_2,longlong param_3,int param_4,longlong param_5)

{
  longlong lVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"SetRepeatedString",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"SetRepeatedString",
                  "Field is singular; the method requires a repeated field.",uVar2);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"SetRepeatedString",9);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    lVar1 = FUN_180194e30(param_1,param_2,param_3);
    lVar1 = *(longlong *)(*(longlong *)(lVar1 + 0x10) + 8 + (longlong)param_4 * 8);
    if (lVar1 == param_5) {
      return;
    }
  }
  else {
    lVar1 = FUN_1801dfb90(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
  }
  FUN_180006470(lVar1,param_5,0,0xffffffffffffffff);
  return;
}

