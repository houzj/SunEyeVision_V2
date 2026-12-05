
void FUN_180157bb0(undefined8 *param_1,uint param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  int iVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  undefined8 *local_28;
  undefined8 local_20;
  void *local_18;
  ulonglong uStack_10;
  
  uVar4 = 8;
  param_1[2] = 0;
  uVar6 = param_2;
  if ((int)param_2 < 0) {
    uVar6 = -param_2;
    uVar4 = 9;
  }
  local_20 = 0;
  iVar3 = 0x1f;
  if ((uVar6 | 1) != 0) {
    for (; (uVar6 | 1) >> iVar3 == 0; iVar3 = iVar3 + -1) {
    }
  }
  uVar5 = (uint)((iVar3 + 1) * 0x4d1) >> 0xc;
  local_28 = param_1;
  if ((ulonglong)param_3[1] <=
      (500 - (ulonglong)((uVar5 - (uVar6 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar5 * 4))) + 1))
      - (ulonglong)uVar4) {
    local_18 = (void *)*param_3;
    uVar1 = param_3[1];
    uStack_10 = uVar1;
    if ((ulonglong)param_1[3] < uVar1) {
      (**(code **)*param_1)(param_1,uVar1);
    }
    param_1[2] = uVar1;
    memmove((void *)param_1[1],local_18,uVar1);
    lVar2 = param_1[2];
    uVar1 = lVar2 + 2;
    if ((ulonglong)param_1[3] < uVar1) {
      (**(code **)*param_1)(param_1,uVar1);
    }
    param_1[2] = uVar1;
    memmove((void *)(param_1[1] + lVar2),&DAT_18022ff24,2);
  }
  lVar2 = param_1[2];
  uVar1 = lVar2 + 6;
  if ((ulonglong)param_1[3] < uVar1) {
    (**(code **)*param_1)(param_1,uVar1);
  }
  param_1[2] = uVar1;
  memmove((void *)(param_1[1] + lVar2),"error ",6);
  FUN_18001ab30(&local_28,param_2);
  return;
}

