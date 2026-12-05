
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806def30(undefined8 *param_1)

{
  ulonglong uVar1;
  float fVar2;
  float fVar3;
  undefined8 uStackX_8;
  undefined1 auStackX_10 [8];
  
  uVar1 = param_1[6];
  fVar2 = (float)(longlong)param_1[1];
  if ((longlong)param_1[1] < 0) {
    fVar2 = fVar2 + _UNK_180762c00;
  }
  fVar3 = (float)(longlong)uVar1;
  if ((longlong)uVar1 < 0) {
    fVar3 = fVar3 + _UNK_180762c00;
  }
  if (*(float *)(param_1 + 7) <= fVar2 / fVar3 && fVar2 / fVar3 != *(float *)(param_1 + 7)) {
    if (uVar1 < 0x200) {
      uVar1 = uVar1 * 8;
    }
    else if (uVar1 < 0xfffffffffffffff) {
      uVar1 = uVar1 * 2;
    }
    uStackX_8 = *param_1;
    param_1[3] = param_1[2];
    FUN_1806e1250(param_1 + 2,auStackX_10,param_1[2],uVar1 * 2,&uStackX_8);
    param_1[5] = uVar1 - 1;
    param_1[6] = uVar1;
    FUN_1806e1f50(param_1);
  }
  return;
}

