
void FUN_1806ec4e0(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  undefined4 auStack_38 [6];
  
  auStack_38[0] = 0;
  if (*(longlong *)(param_4 + 0x18) != *(longlong *)(param_3 + 0x70)) {
    FUN_1806ebe30(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d60);
  }
  auStack_38[0] = *(undefined4 *)(param_4 + 0x10);
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_180734220(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),auStack_38[0],param_3);
    return;
  }
  FUN_1806e6950(param_1,param_2,param_3,auStack_38);
  return;
}

