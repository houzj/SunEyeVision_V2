
void FUN_1801d85a0(longlong param_1)

{
  uint uVar1;
  
  if (*(char *)(param_1 + 0x80) == '\n') {
    *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
    *(undefined4 *)(param_1 + 0xa0) = 0;
  }
  else if (*(char *)(param_1 + 0x80) == '\t') {
    uVar1 = *(uint *)(param_1 + 0xa0) & 0x80000007;
    if ((int)uVar1 < 0) {
      uVar1 = (uVar1 - 1 | 0xfffffff8) + 1;
    }
    *(uint *)(param_1 + 0xa0) = (*(uint *)(param_1 + 0xa0) - uVar1) + 8;
  }
  else {
    *(int *)(param_1 + 0xa0) = *(int *)(param_1 + 0xa0) + 1;
  }
  *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
  if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
    *(undefined1 *)(param_1 + 0x80) =
         *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
    return;
  }
  FUN_1801d8cb0(param_1);
  return;
}

