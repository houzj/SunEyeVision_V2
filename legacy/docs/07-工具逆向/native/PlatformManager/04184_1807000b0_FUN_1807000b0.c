
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807000b0(longlong *param_1,ulonglong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  code *pcVar4;
  ulonglong uVar5;
  float fVar6;
  float fVar7;
  longlong lStackX_10;
  undefined1 auStackX_18 [8];
  undefined1 auStack_18 [16];
  
  uVar5 = 8;
  if (8 < param_2) {
    do {
      if (0x3ffffffffffffffe < uVar5) {
        if (uVar5 < param_2) {
          __Xout_of_range_std__YAXPEBD_Z(&UNK_180762b58);
          pcVar4 = (code *)swi(3);
          (*pcVar4)();
          return;
        }
        break;
      }
      uVar5 = uVar5 * 2;
    } while (uVar5 < param_2);
  }
  fVar7 = (float)param_1[1];
  if (param_1[1] < 0) {
    fVar7 = fVar7 + _UNK_180762c00;
  }
  fVar6 = (float)(longlong)uVar5;
  if ((longlong)uVar5 < 0) {
    fVar6 = fVar6 + _UNK_180762c00;
  }
  while ((*(float *)(param_1 + 9) < fVar7 / fVar6 && (uVar5 < 0x3fffffffffffffff))) {
    uVar5 = uVar5 * 2;
    fVar6 = (float)(longlong)uVar5;
    if ((longlong)uVar5 < 0) {
      fVar6 = fVar6 + _UNK_180762c00;
    }
  }
  lStackX_10 = *param_1;
  param_1[4] = param_1[3];
  FUN_1806fe9f0(param_1 + 3,auStackX_18,param_1[3],uVar5 * 2,&lStackX_10);
  plVar1 = (longlong *)*param_1;
  param_1[7] = uVar5 - 1;
  param_1[8] = uVar5;
  if ((longlong *)*plVar1 != plVar1) {
    lVar2 = plVar1[1];
    do {
      lVar3 = *(longlong *)*param_1;
      FUN_1806f93a0(param_1,auStack_18,lVar3 + 0x10,lVar3);
    } while (lVar3 != lVar2);
  }
  return;
}

