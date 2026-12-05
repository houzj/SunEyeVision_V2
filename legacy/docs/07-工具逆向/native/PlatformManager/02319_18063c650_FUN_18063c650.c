
void FUN_18063c650(undefined8 *param_1,uint param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  int iVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  ulonglong uStack_10;
  
  uVar4 = 8;
  param_1[2] = 0;
  uVar6 = param_2;
  if ((int)param_2 < 0) {
    uVar6 = -param_2;
    uVar4 = 9;
  }
  uStack_20 = 0;
  iVar3 = 0x1f;
  if ((uVar6 | 1) != 0) {
    for (; (uVar6 | 1) >> iVar3 == 0; iVar3 = iVar3 + -1) {
    }
  }
  uVar5 = (uint)((iVar3 + 1) * 0x4d1) >> 0xc;
  puStack_28 = param_1;
  if ((ulonglong)param_3[1] <=
      (500 - (ulonglong)((uVar5 - (uVar6 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar5 * 4))) + 1))
      - (ulonglong)uVar4) {
    uStack_18 = *param_3;
    uVar1 = param_3[1];
    uStack_10 = uVar1;
    if ((ulonglong)param_1[3] < uVar1) {
      (**(code **)*param_1)(param_1,uVar1);
    }
    param_1[2] = uVar1;
    memmove(param_1[1],uStack_18,uVar1);
    lVar2 = param_1[2];
    uVar1 = lVar2 + 2;
    if ((ulonglong)param_1[3] < uVar1) {
      (**(code **)*param_1)(param_1,uVar1);
    }
    param_1[2] = uVar1;
    memmove(param_1[1] + lVar2,&UNK_1807e4830,2);
  }
  lVar2 = param_1[2];
  uVar1 = lVar2 + 6;
  if ((ulonglong)param_1[3] < uVar1) {
    (**(code **)*param_1)(param_1,uVar1);
  }
  param_1[2] = uVar1;
  memmove(param_1[1] + lVar2,&UNK_1807e4958,6);
  FUN_1805838a0(&puStack_28,param_2);
  return;
}

