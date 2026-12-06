
void FUN_18019ad10(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  undefined4 local_38 [6];
  
  local_38[0] = 0;
  if (*(longlong *)(param_4 + 0x18) != *(longlong *)(param_3 + 0x70)) {
    FUN_18019a660(*(undefined8 *)(param_1 + 8),param_3,"SetEnum");
  }
  local_38[0] = *(undefined4 *)(param_4 + 0x10);
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801e1fc0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),local_38[0],param_3);
    return;
  }
  FUN_180194f50(param_1,param_2,param_3,local_38);
  return;
}

