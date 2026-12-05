
void FUN_18014c4c0(longlong *param_1,uint param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  ulonglong uVar3;
  uint uVar4;
  int iVar5;
  
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  iVar5 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar5 == 0; iVar5 = iVar5 + -1) {
    }
  }
  uVar4 = (uint)((iVar5 + 1) * 0x4d1) >> 0xc;
  iVar5 = (uVar4 - (param_2 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar4 * 4))) + 1;
  uVar3 = iVar5 + lVar2;
  if ((ulonglong)puVar1[3] < uVar3) {
    (**(code **)*puVar1)(puVar1,uVar3);
  }
  puVar1[2] = uVar3;
  FUN_18014e000(puVar1[1] + lVar2 * 2,param_2,iVar5,0);
  return;
}

