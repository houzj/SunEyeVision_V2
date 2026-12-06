
void FUN_180021ec0(longlong param_1)

{
  uint uVar1;
  double dVar2;
  double dVar3;
  uint uVar4;
  longlong lVar5;
  double dVar6;
  
  dVar2 = DAT_18023a6f0;
  dVar6 = pow(DAT_18023a6f0,(double)(int)*(short *)(param_1 + 0x1e));
  dVar3 = DAT_18023a750;
  lVar5 = 0;
  if ((DAT_18023a750 <= dVar6) && (dVar6 = dVar6 - DAT_18023a750, dVar6 < DAT_18023a750)) {
    lVar5 = -0x8000000000000000;
  }
  uVar1 = *(uint *)(param_1 + 0x20);
  *(longlong *)(param_1 + 0x200) = (longlong)dVar6 + lVar5;
  uVar4 = uVar1;
  dVar6 = DAT_18023a6d8;
  if ((int)uVar1 < 0) {
    uVar4 = -uVar1;
  }
  while( true ) {
    if ((uVar4 & 1) != 0) {
      dVar6 = dVar6 * dVar2;
    }
    if (uVar4 >> 1 == 0) break;
    dVar2 = dVar2 * dVar2;
    uVar4 = uVar4 >> 1;
  }
  if ((int)uVar1 < 0) {
    dVar6 = DAT_18023a6d8 / dVar6;
  }
  lVar5 = 0;
  if ((dVar3 <= dVar6) && (dVar6 = dVar6 - dVar3, dVar6 < dVar3)) {
    lVar5 = -0x8000000000000000;
  }
  *(longlong *)(param_1 + 0x208) = (longlong)dVar6 + lVar5;
  return;
}

