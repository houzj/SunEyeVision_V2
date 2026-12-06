
void FUN_18014d900(longlong *param_1,ulonglong param_2)

{
  undefined2 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  undefined2 *puVar5;
  uint uVar6;
  int iVar7;
  ulonglong uVar8;
  bool bVar9;
  
  bVar9 = (longlong)param_2 < 0;
  if (bVar9) {
    param_2 = -param_2;
  }
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  lVar4 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar4 == 0; lVar4 = lVar4 + -1) {
    }
  }
  uVar6 = (uint)(((int)lVar4 + 1) * 0x4d1) >> 0xc;
  iVar7 = (uVar6 - (param_2 < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar6 * 8))) + 1;
  uVar8 = (longlong)iVar7 + lVar3 + (ulonglong)bVar9;
  if ((ulonglong)puVar2[3] < uVar8) {
    (**(code **)*puVar2)(puVar2,uVar8);
  }
  puVar2[2] = uVar8;
  puVar1 = (undefined2 *)(puVar2[1] + lVar3 * 2);
  puVar5 = puVar1;
  if (bVar9) {
    puVar5 = puVar1 + 1;
    *puVar1 = 0x2d;
  }
  FUN_18014f200(puVar5,param_2,iVar7,0);
  return;
}

