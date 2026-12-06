
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806469e0(uint param_1,undefined8 *param_2)

{
  int iVar1;
  longlong lVar2;
  undefined1 *puVar3;
  uint uVar4;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  undefined1 auStack_23 [3];
  longlong lStack_20;
  ulonglong uStack_18;
  
  iVar1 = 0x1f;
  if ((param_1 | 1) != 0) {
    for (; (param_1 | 1) >> iVar1 == 0; iVar1 = iVar1 + -1) {
    }
  }
  uVar4 = (uint)((iVar1 + 1) * 0x4d1) >> 0xc;
  uVar4 = (uVar4 - (param_1 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar4 * 4))) + 1;
  if (uVar4 < 3) {
    puStack_30 = &UNK_180646a43;
    FUN_180647f00(param_2,&UNK_1807e4350,(longlong)&UNK_1807e4353 - (ulonglong)uVar4);
  }
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar2 = FUN_18063c5a0(auStack_38,param_1);
  puVar3 = auStack_23 + (param_2[2] - lVar2);
  lStack_20 = lVar2;
  if ((undefined1 *)param_2[3] < puVar3) {
    (**(code **)*param_2)(param_2,puVar3);
  }
  memmove(param_2[1] + param_2[2],lVar2,auStack_23 + -lVar2);
  param_2[2] = puVar3;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

