
void FUN_18014daf0(longlong *param_1,uint param_2)

{
  undefined2 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined2 *puVar4;
  uint uVar5;
  int iVar6;
  ulonglong uVar7;
  bool bVar8;
  
  bVar8 = (int)param_2 < 0;
  if (bVar8) {
    param_2 = -param_2;
  }
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  iVar6 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar6 == 0; iVar6 = iVar6 + -1) {
    }
  }
  uVar5 = (uint)((iVar6 + 1) * 0x4d1) >> 0xc;
  iVar6 = (uVar5 - (param_2 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar5 * 4))) + 1;
  uVar7 = (longlong)iVar6 + lVar3 + (ulonglong)bVar8;
  if ((ulonglong)puVar2[3] < uVar7) {
    (**(code **)*puVar2)(puVar2,uVar7);
  }
  puVar2[2] = uVar7;
  puVar1 = (undefined2 *)(puVar2[1] + lVar3 * 2);
  puVar4 = puVar1;
  if (bVar8) {
    puVar4 = puVar1 + 1;
    *puVar1 = 0x2d;
  }
  FUN_18014e000(puVar4,param_2,iVar6,0);
  return;
}

