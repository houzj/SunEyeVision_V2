
ulonglong FUN_180198620(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"GetRepeatedEnumValue",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"GetRepeatedEnumValue",
                  "Field is singular; the method requires a repeated field.",uVar3);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"GetRepeatedEnumValue",8);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar1 = FUN_1801de5d0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
    return uVar1;
  }
  lVar2 = FUN_180194b60(param_1,param_2,param_3);
  return (ulonglong)*(uint *)(*(longlong *)(lVar2 + 8) + 8 + (longlong)param_4 * 4);
}

