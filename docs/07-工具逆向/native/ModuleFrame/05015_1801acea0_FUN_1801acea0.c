
void FUN_1801acea0(undefined8 *param_1)

{
  ulonglong uVar1;
  float fVar2;
  float fVar3;
  undefined8 local_res8;
  undefined1 local_res10 [8];
  
  uVar1 = param_1[8];
  fVar2 = (float)(longlong)param_1[1];
  if ((longlong)param_1[1] < 0) {
    fVar2 = fVar2 + DAT_18023a760;
  }
  fVar3 = (float)(longlong)uVar1;
  if ((longlong)uVar1 < 0) {
    fVar3 = fVar3 + DAT_18023a760;
  }
  if (*(float *)(param_1 + 9) <= fVar2 / fVar3 && fVar2 / fVar3 != *(float *)(param_1 + 9)) {
    if (uVar1 < 0x200) {
      uVar1 = uVar1 * 8;
    }
    else if (uVar1 < 0x7fffffffffffffff) {
      uVar1 = uVar1 * 2;
    }
    local_res8 = *param_1;
    param_1[4] = param_1[3];
    FUN_1801ad050(param_1 + 3,local_res10,param_1[3],uVar1 * 2,&local_res8);
    param_1[7] = uVar1 - 1;
    param_1[8] = uVar1;
    FUN_1801ad380(param_1);
  }
  return;
}

