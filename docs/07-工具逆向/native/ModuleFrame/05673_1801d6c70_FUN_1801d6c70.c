
void FUN_1801d6c70(longlong param_1)

{
  byte bVar1;
  uint uVar2;
  
  while ((bVar1 = *(byte *)(param_1 + 0x80), (byte)(bVar1 + 0x9f) < 0x1a ||
         (((byte)(bVar1 - 0x30) < 0x30 &&
          ((0x87fffffe03ffU >> ((ulonglong)(bVar1 - 0x30) & 0x3f) & 1) != 0))))) {
    if (bVar1 == 10) {
      *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
      *(undefined4 *)(param_1 + 0xa0) = 0;
    }
    else if (bVar1 == 9) {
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
      FUN_1801d8cb0(param_1);
    }
  }
  return;
}

