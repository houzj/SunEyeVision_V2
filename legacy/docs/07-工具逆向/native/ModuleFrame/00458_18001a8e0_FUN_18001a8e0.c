
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001a8e0(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined1 *_Dst;
  uint uVar5;
  int iVar6;
  bool bVar7;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined1 local_50 [32];
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  bVar7 = (longlong)param_2 < 0;
  if (bVar7) {
    param_2 = -param_2;
  }
  puVar1 = (undefined8 *)*param_1;
  lVar3 = puVar1[2];
  lVar2 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar2 == 0; lVar2 = lVar2 + -1) {
    }
  }
  local_58 = 0;
  uVar5 = (uint)(((int)lVar2 + 1) * 0x4d1) >> 0xc;
  iVar6 = (uVar5 - (param_2 < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar5 * 8))) + 1;
  uVar4 = (longlong)iVar6 + lVar3 + (ulonglong)bVar7;
  if ((ulonglong)puVar1[3] < uVar4) {
    (**(code **)*puVar1)(puVar1,uVar4);
  }
  puVar1[2] = uVar4;
  _Dst = (undefined1 *)(puVar1[1] + lVar3);
  if (bVar7) {
    *_Dst = 0x2d;
    _Dst = _Dst + 1;
  }
  lVar3 = FUN_18001c3b0(local_50,param_2,iVar6,0);
  memmove(_Dst,local_50,lVar3 - (longlong)local_50);
  return;
}

