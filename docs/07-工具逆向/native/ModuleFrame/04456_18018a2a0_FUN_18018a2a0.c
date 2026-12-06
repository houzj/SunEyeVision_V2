
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18018a2a0(longlong param_1,longlong param_2,undefined4 param_3)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  ulonglong uVar4;
  undefined1 auStack_148 [32];
  longlong local_128;
  undefined8 *local_120;
  undefined8 local_118;
  undefined1 local_108 [24];
  undefined8 *local_f0;
  ulonglong local_28;
  
  local_118 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  if (*(longlong *)(param_1 + 8) == 0) {
    return local_28 & 0xffffffffffffff00;
  }
  FUN_1801b5240(local_108);
  cVar1 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))
                    (*(longlong **)(param_1 + 8),*(undefined8 *)(param_2 + 8),param_3,local_108);
  if (cVar1 != '\0') {
    if (0xf < (ulonglong)local_f0[3]) {
      local_f0 = (undefined8 *)*local_f0;
    }
    plVar3 = (longlong *)(*(longlong *)(param_1 + 0x20) + 0x178);
    local_120 = local_f0;
    FUN_180191ed0(plVar3,&local_128,&local_120);
    if (((local_128 == *plVar3) || (*(longlong *)(local_128 + 0x18) == 0)) &&
       (lVar2 = FUN_180179a00(param_1,local_108), lVar2 != 0)) {
      uVar4 = 1;
      goto LAB_18018a35c;
    }
  }
  uVar4 = 0;
LAB_18018a35c:
  FUN_1801b5680(local_108);
  return uVar4;
}

