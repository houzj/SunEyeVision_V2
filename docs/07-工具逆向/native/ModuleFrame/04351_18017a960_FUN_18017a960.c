
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017a960(longlong *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  lVar5 = 0;
  local_48 = 0;
  iVar1 = *(int *)(param_1[1] + 0x20);
  if (0 < (longlong)iVar1) {
    do {
      lVar2 = *(longlong *)(*(longlong *)(param_1[1] + 0x28) + 8 + lVar5 * 8);
      uVar3 = FUN_180170310(local_38,lVar2 + 0x18,&DAT_18022549c);
      plVar4 = (longlong *)FUN_180176030(*param_1 + 0x188,uVar3);
      *plVar4 = lVar2;
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
  }
  return;
}

