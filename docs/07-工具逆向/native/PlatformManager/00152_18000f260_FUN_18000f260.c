
undefined8 FUN_18000f260(undefined4 *param_1,uint param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  int iVar4;
  uint uVar5;
  
  uVar5 = param_2 & 0x8000001f;
  if ((int)uVar5 < 0) {
    uVar5 = (uVar5 - 1 | 0xffffffe0) + 1;
  }
  iVar4 = param_2 + (0x40 - uVar5);
  lVar1 = func_0x000180746094((longlong)iVar4 << 2);
  lVar3 = 0;
  *(longlong *)(param_1 + 4) = lVar1;
  if (lVar1 == 0) {
    uVar2 = 0xfffffffe;
  }
  else {
    *param_1 = 0;
    param_1[1] = iVar4;
    param_1[2] = 0;
    if (0 < iVar4) {
      do {
        *(undefined4 *)(*(longlong *)(param_1 + 4) + lVar3 * 4) = 0;
        lVar3 = lVar3 + 1;
      } while (lVar3 < iVar4);
    }
    uVar2 = 0;
  }
  return uVar2;
}

