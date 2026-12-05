
void FUN_18019bdd0(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  undefined8 local_30 [2];
  
  local_30[0] = param_4;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"SetUInt64",
                  "Field does not match message type.");
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"SetUInt64",
                  "Field is repeated; the method requires a singular field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 4) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"SetUInt64",4);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801e29f0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),param_4,param_3);
    return;
  }
  FUN_1801950c0(param_1,param_2,param_3,local_30);
  return;
}

