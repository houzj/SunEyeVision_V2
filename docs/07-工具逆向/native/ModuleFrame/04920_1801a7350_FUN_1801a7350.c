
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a7350(longlong param_1,ulonglong param_2)

{
  undefined8 uVar1;
  byte bVar2;
  int iVar3;
  byte *pbVar4;
  undefined1 auStack_48 [32];
  byte local_28 [16];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  if (9 < *(int *)(param_1 + 0x10)) {
    uVar1 = *(undefined8 *)(param_1 + 8);
    iVar3 = FUN_1801a7420(param_2,uVar1);
    iVar3 = iVar3 - (int)uVar1;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)iVar3;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) - iVar3;
    return;
  }
  iVar3 = 0;
  if (0x7f < param_2) {
    pbVar4 = local_28;
    do {
      bVar2 = (byte)param_2;
      param_2 = param_2 >> 7;
      iVar3 = iVar3 + 1;
      *pbVar4 = bVar2 | 0x80;
      pbVar4 = pbVar4 + 1;
    } while (0x7f < param_2);
  }
  local_28[iVar3] = (byte)param_2 & 0x7f;
  FUN_1801a71c0(param_1,local_28,iVar3 + 1);
  return;
}

