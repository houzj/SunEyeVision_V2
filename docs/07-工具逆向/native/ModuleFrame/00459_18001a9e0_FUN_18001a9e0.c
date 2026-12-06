
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001a9e0(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  uint uVar5;
  int iVar6;
  ulonglong uVar7;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined1 local_40 [32];
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  lVar3 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar3 == 0; lVar3 = lVar3 + -1) {
    }
  }
  local_48 = 0;
  uVar5 = (uint)(((int)lVar3 + 1) * 0x4d1) >> 0xc;
  iVar6 = (uVar5 - (param_2 < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar5 * 8))) + 1;
  uVar7 = iVar6 + lVar2;
  if ((ulonglong)puVar1[3] < uVar7) {
    (**(code **)*puVar1)(puVar1,uVar7);
  }
  puVar1[2] = uVar7;
  lVar3 = puVar1[1];
  lVar4 = FUN_18001c3b0(local_40,param_2,iVar6,0);
  memmove((void *)(lVar3 + lVar2),local_40,lVar4 - (longlong)local_40);
  return;
}

