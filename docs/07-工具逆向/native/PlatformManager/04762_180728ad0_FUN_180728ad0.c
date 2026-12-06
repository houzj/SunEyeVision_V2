
void FUN_180728ad0(longlong param_1)

{
  char cVar1;
  uint uVar2;
  
  while ((cVar1 = *(char *)(param_1 + 0x80), cVar1 == ' ' || ((byte)(cVar1 - 9U) < 5))) {
    if (cVar1 == '\n') {
      *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
      *(undefined4 *)(param_1 + 0xa0) = 0;
    }
    else if (cVar1 == '\t') {
      uVar2 = *(uint *)(param_1 + 0xa0) & 0x80000007;
      if ((int)uVar2 < 0) {
        uVar2 = (uVar2 - 1 | 0xfffffff8) + 1;
      }
      *(uint *)(param_1 + 0xa0) = (*(uint *)(param_1 + 0xa0) - uVar2) + 8;
    }
    else {
      *(int *)(param_1 + 0xa0) = *(int *)(param_1 + 0xa0) + 1;
    }
    *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
    if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
      *(undefined1 *)(param_1 + 0x80) =
           *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
    }
    else {
      FUN_18072a8e0(param_1);
    }
  }
  return;
}

