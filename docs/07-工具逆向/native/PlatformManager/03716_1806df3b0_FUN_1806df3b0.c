
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806df3b0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  ulonglong uVar4;
  float fVar5;
  float fVar6;
  longlong lStackX_8;
  undefined1 auStackX_10 [8];
  undefined1 auStack_18 [16];
  
  uVar4 = param_1[6];
  fVar5 = (float)param_1[1];
  if (param_1[1] < 0) {
    fVar5 = fVar5 + _UNK_180762c00;
  }
  fVar6 = (float)(longlong)uVar4;
  if ((longlong)uVar4 < 0) {
    fVar6 = fVar6 + _UNK_180762c00;
  }
  if (*(float *)(param_1 + 7) <= fVar5 / fVar6 && fVar5 / fVar6 != *(float *)(param_1 + 7)) {
    if (uVar4 < 0x200) {
      uVar4 = uVar4 * 8;
    }
    else if (uVar4 < 0xfffffffffffffff) {
      uVar4 = uVar4 * 2;
    }
    lStackX_8 = *param_1;
    param_1[3] = param_1[2];
    FUN_1806dfb20(param_1 + 2,auStackX_10,param_1[2],uVar4 * 2,&lStackX_8);
    plVar1 = (longlong *)*param_1;
    param_1[5] = uVar4 - 1;
    param_1[6] = uVar4;
    if ((longlong *)*plVar1 != plVar1) {
      lVar2 = plVar1[1];
      do {
        lVar3 = *(longlong *)*param_1;
        FUN_1806c4280(param_1,auStack_18,lVar3 + 0x10,lVar3);
      } while (lVar3 != lVar2);
    }
  }
  return;
}

