
undefined1 *
FUN_180198a50(longlong param_1,undefined1 *param_2,longlong param_3,longlong param_4,int param_5)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_4 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_4,"GetRepeatedString",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_4 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_4,"GetRepeatedString",
                  "Field is singular; the method requires a repeated field.",uVar3);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4) != 9) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_4,"GetRepeatedString",9);
  }
  if (*(char *)(param_4 + 0x44) == '\0') {
    lVar2 = FUN_180194b60(param_1,param_3,param_4);
    uVar1 = *(undefined8 *)(*(longlong *)(lVar2 + 0x10) + 8 + (longlong)param_5 * 8);
  }
  else {
    uVar1 = FUN_1801deb50(*(int *)(param_1 + 0x34) + param_3,*(undefined4 *)(param_4 + 0x38),param_5
                         );
  }
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006470(param_2,uVar1,0,0xffffffffffffffff);
  return param_2;
}

