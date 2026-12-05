
void FUN_18019ba60(longlong param_1,longlong param_2,longlong param_3,int param_4,undefined8 param_5
                  )

{
  longlong lVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"SetRepeatedUInt64",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"SetRepeatedUInt64",
                  "Field is singular; the method requires a repeated field.",uVar2);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 4) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"SetRepeatedUInt64",4);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801e28c0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4,param_5
                 );
    return;
  }
  lVar1 = FUN_180194e30(param_1,param_2,param_3);
  *(undefined8 *)(*(longlong *)(lVar1 + 8) + 8 + (longlong)param_4 * 8) = param_5;
  return;
}

