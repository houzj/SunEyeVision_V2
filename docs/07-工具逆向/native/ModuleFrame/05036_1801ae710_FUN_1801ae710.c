
void FUN_1801ae710(longlong *param_1,ulonglong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  code *pcVar4;
  ulonglong uVar5;
  float fVar6;
  float fVar7;
  longlong local_res10;
  undefined1 local_res18 [8];
  undefined1 local_18 [16];
  
  uVar5 = 8;
  if (8 < param_2) {
    do {
      if (0x3ffffffffffffffe < uVar5) {
        if (uVar5 < param_2) {
          std::_Xout_of_range("invalid hash bucket count");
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
    fVar7 = fVar7 + DAT_18023a760;
  }
  fVar6 = (float)(longlong)uVar5;
  if ((longlong)uVar5 < 0) {
    fVar6 = fVar6 + DAT_18023a760;
  }
  while ((*(float *)(param_1 + 9) < fVar7 / fVar6 && (uVar5 < 0x3fffffffffffffff))) {
    uVar5 = uVar5 * 2;
    fVar6 = (float)(longlong)uVar5;
    if ((longlong)uVar5 < 0) {
      fVar6 = fVar6 + DAT_18023a760;
    }
  }
  local_res10 = *param_1;
  param_1[4] = param_1[3];
  FUN_1801ad050(param_1 + 3,local_res18,param_1[3],uVar5 * 2,&local_res10);
  plVar1 = (longlong *)*param_1;
  param_1[7] = uVar5 - 1;
  param_1[8] = uVar5;
  if ((longlong *)*plVar1 != plVar1) {
    lVar2 = plVar1[1];
    do {
      lVar3 = *(longlong *)*param_1;
      FUN_1801a7a00(param_1,local_18,lVar3 + 0x10,lVar3);
    } while (lVar3 != lVar2);
  }
  return;
}

