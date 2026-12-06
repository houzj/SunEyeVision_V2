
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180648ca0(ulonglong param_1,uint param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined1 *puVar2;
  uint uVar3;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  undefined1 auStack_23 [3];
  longlong lStack_20;
  ulonglong uStack_18;
  
  lVar1 = 0x3f;
  if ((param_1 | 1) != 0) {
    for (; (param_1 | 1) >> lVar1 == 0; lVar1 = lVar1 + -1) {
    }
  }
  uVar3 = (uint)(((int)lVar1 + 1) * 0x4d1) >> 0xc;
  uVar3 = (uVar3 - (param_1 < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar3 * 8))) + 1;
  if (uVar3 < param_2) {
    puStack_30 = &UNK_180648d05;
    FUN_180647f00(param_3,&UNK_1807e4350,&UNK_1807e4350 + ((ulonglong)param_2 - (ulonglong)uVar3));
  }
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar1 = FUN_18063c5a0(auStack_38,param_1);
  puVar2 = auStack_23 + (param_3[2] - lVar1);
  lStack_20 = lVar1;
  if ((undefined1 *)param_3[3] < puVar2) {
    (**(code **)*param_3)(param_3,puVar2);
  }
  memmove(param_3[1] + param_3[2],lVar1,auStack_23 + -lVar1);
  param_3[2] = puVar2;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

