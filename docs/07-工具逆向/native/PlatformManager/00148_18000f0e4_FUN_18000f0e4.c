
undefined8 FUN_18000f0e4(longlong param_1,uint param_2)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  uint uVar5;
  
  if (*(int *)(param_1 + 4) < (int)param_2) {
    uVar5 = param_2 & 0x8000001f;
    if ((int)uVar5 < 0) {
      uVar5 = (uVar5 - 1 | 0xffffffe0) + 1;
    }
    iVar4 = param_2 + (0x40 - uVar5);
    lVar2 = func_0x00018074609a(*(undefined8 *)(param_1 + 0x10),(longlong)iVar4 << 2);
    if (lVar2 == 0) {
      return 0xfffffffe;
    }
    iVar1 = *(int *)(param_1 + 4);
    uVar3 = (ulonglong)iVar1;
    *(longlong *)(param_1 + 0x10) = lVar2;
    *(int *)(param_1 + 4) = iVar4;
    if (iVar1 < iVar4) {
      lVar2 = uVar3 << 2;
      do {
        uVar5 = (int)uVar3 + 1;
        uVar3 = (ulonglong)uVar5;
        *(undefined4 *)(lVar2 + *(longlong *)(param_1 + 0x10)) = 0;
        lVar2 = lVar2 + 4;
      } while ((int)uVar5 < *(int *)(param_1 + 4));
    }
  }
  return 0;
}

