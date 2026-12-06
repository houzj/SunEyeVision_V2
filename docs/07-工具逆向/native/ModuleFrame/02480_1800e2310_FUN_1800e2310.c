
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800e2310(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  void *local_30;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  plVar2 = *(longlong **)(param_1 + 0x118);
  plVar4 = (longlong *)*plVar2;
  if (plVar4 != plVar2) {
    lVar1 = param_1 + 0xa8;
    do {
      *(undefined4 *)(plVar4[2] + 0xf0) = *(undefined4 *)(param_1 + 0xe0);
      *(undefined8 *)(plVar4[2] + 0xf8) = *(undefined8 *)(param_1 + 0x198);
      FUN_18001e4e0(plVar4[2],0);
      *(undefined4 *)(plVar4[2] + 0x84) = 1;
      if (*(ulonglong *)(param_1 + 0xb8) < 0x10) {
        if (plVar4[2] + 0x100 != lVar1) {
          FUN_180006470(plVar4[2] + 0x100,lVar1,0,0xffffffffffffffff);
        }
      }
      else {
        lVar3 = FUN_18008d0b0(lVar1);
        if (plVar4[2] + 0x100 != lVar3) {
          FUN_180006470(plVar4[2] + 0x100,lVar3,0,0xffffffffffffffff);
        }
        if (0xf < local_18) {
          operator_delete(local_30);
        }
      }
      plVar4 = (longlong *)*plVar4;
    } while (plVar4 != plVar2);
  }
  return;
}

