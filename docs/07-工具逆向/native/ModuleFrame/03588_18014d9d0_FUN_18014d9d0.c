
void FUN_18014d9d0(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  ulonglong uVar4;
  uint uVar5;
  int iVar6;
  
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  lVar3 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar3 == 0; lVar3 = lVar3 + -1) {
    }
  }
  uVar5 = (uint)(((int)lVar3 + 1) * 0x4d1) >> 0xc;
  iVar6 = (uVar5 - (param_2 < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar5 * 8))) + 1;
  uVar4 = iVar6 + lVar2;
  if ((ulonglong)puVar1[3] < uVar4) {
    (**(code **)*puVar1)(puVar1,uVar4);
  }
  puVar1[2] = uVar4;
  FUN_18014f200(puVar1[1] + lVar2 * 2,param_2,iVar6,0);
  return;
}

