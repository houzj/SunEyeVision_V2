
void FUN_18018d0f0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  ulonglong uVar4;
  float fVar5;
  float fVar6;
  longlong local_res8;
  undefined1 local_res10 [8];
  undefined1 local_18 [16];
  
  uVar4 = param_1[6];
  fVar5 = (float)param_1[1];
  if (param_1[1] < 0) {
    fVar5 = fVar5 + DAT_18023a760;
  }
  fVar6 = (float)(longlong)uVar4;
  if ((longlong)uVar4 < 0) {
    fVar6 = fVar6 + DAT_18023a760;
  }
  if (*(float *)(param_1 + 7) <= fVar5 / fVar6 && fVar5 / fVar6 != *(float *)(param_1 + 7)) {
    if (uVar4 < 0x200) {
      uVar4 = uVar4 * 8;
    }
    else if (uVar4 < 0xfffffffffffffff) {
      uVar4 = uVar4 * 2;
    }
    local_res8 = *param_1;
    param_1[3] = param_1[2];
    FUN_1800d0b40(param_1 + 2,local_res10,param_1[2],uVar4 * 2,&local_res8);
    plVar1 = (longlong *)*param_1;
    param_1[5] = uVar4 - 1;
    param_1[6] = uVar4;
    if ((longlong *)*plVar1 != plVar1) {
      lVar2 = plVar1[1];
      do {
        lVar3 = *(longlong *)*param_1;
        FUN_1801723c0(param_1,local_18,lVar3 + 0x10,lVar3);
      } while (lVar3 != lVar2);
    }
  }
  return;
}

