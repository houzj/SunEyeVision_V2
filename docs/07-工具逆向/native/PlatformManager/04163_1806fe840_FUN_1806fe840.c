
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fe840(undefined8 *param_1)

{
  ulonglong uVar1;
  float fVar2;
  float fVar3;
  undefined8 uStackX_8;
  undefined1 auStackX_10 [8];
  
  uVar1 = param_1[8];
  fVar2 = (float)(longlong)param_1[1];
  if ((longlong)param_1[1] < 0) {
    fVar2 = fVar2 + _UNK_180762c00;
  }
  fVar3 = (float)(longlong)uVar1;
  if ((longlong)uVar1 < 0) {
    fVar3 = fVar3 + _UNK_180762c00;
  }
  if (*(float *)(param_1 + 9) <= fVar2 / fVar3 && fVar2 / fVar3 != *(float *)(param_1 + 9)) {
    if (uVar1 < 0x200) {
      uVar1 = uVar1 * 8;
    }
    else if (uVar1 < 0x7fffffffffffffff) {
      uVar1 = uVar1 * 2;
    }
    uStackX_8 = *param_1;
    param_1[4] = param_1[3];
    FUN_1806fe9f0(param_1 + 3,auStackX_10,param_1[3],uVar1 * 2,&uStackX_8);
    param_1[7] = uVar1 - 1;
    param_1[8] = uVar1;
    FUN_1806fed20(param_1);
  }
  return;
}

