
void FUN_18019ab50(longlong param_1,longlong param_2,longlong param_3,undefined1 param_4)

{
  undefined1 local_38 [8];
  undefined4 local_30;
  
  local_30 = 0;
  local_38[0] = param_4;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"SetBool","Field does not match message type.")
    ;
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"SetBool",
                  "Field is repeated; the method requires a singular field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 7) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"SetBool",7);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801e1d90(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),param_4,param_3);
    return;
  }
  FUN_180195230(param_1,param_2,param_3,local_38);
  return;
}

