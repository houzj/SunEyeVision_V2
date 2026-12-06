
void FUN_18001ab30(longlong *param_1,uint param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 *puVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  bool bVar7;
  
  bVar7 = (int)param_2 < 0;
  if (bVar7) {
    param_2 = -param_2;
  }
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  iVar5 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar5 == 0; iVar5 = iVar5 + -1) {
    }
  }
  uVar4 = (uint)((iVar5 + 1) * 0x4d1) >> 0xc;
  iVar5 = (uVar4 - (param_2 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar4 * 4))) + 1;
  uVar6 = (longlong)iVar5 + lVar2 + (ulonglong)bVar7;
  if ((ulonglong)puVar1[3] < uVar6) {
    (**(code **)*puVar1)(puVar1,uVar6);
  }
  puVar1[2] = uVar6;
  puVar3 = (undefined1 *)(puVar1[1] + lVar2);
  if (bVar7) {
    *puVar3 = 0x2d;
    puVar3 = puVar3 + 1;
  }
  FUN_18001ae10(puVar3,param_2,iVar5,0);
  return;
}

