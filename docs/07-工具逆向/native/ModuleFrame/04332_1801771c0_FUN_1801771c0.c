
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801771c0(char *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  if (*param_1 != '\0') {
    uVar2 = 0;
    uVar4 = uVar2;
    if (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 5 != 0) {
      do {
        uVar1 = FUN_180184070(param_1,local_30,uVar2 * 0x20 + *(longlong *)(param_1 + 0x58));
        FUN_18001f7a0(param_2,uVar1,0,0xffffffffffffffff);
        if (0xf < local_18) {
          operator_delete(local_30[0]);
        }
        FUN_18001f5e0(param_2,&DAT_180229030,1);
        uVar3 = (int)uVar4 + 1;
        uVar2 = (ulonglong)(int)uVar3;
        uVar4 = (ulonglong)uVar3;
      } while (uVar2 < (ulonglong)
                       (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 5));
    }
    if (*(longlong *)(param_1 + 0x28) != 0) {
      uVar1 = FUN_180184070(param_1,local_30,param_1 + 0x18);
      FUN_18001f7a0(param_2,uVar1,0,0xffffffffffffffff);
      if (0xf < local_18) {
        operator_delete(local_30[0]);
      }
    }
  }
  return;
}

