
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180082970(longlong param_1,longlong param_2,undefined1 param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined1 auStack_98 [32];
  undefined1 local_78;
  longlong *local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined8 local_50;
  longlong local_48 [3];
  longlong *local_30;
  ulonglong local_28;
  
  local_60 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_58 = *(undefined8 *)(param_2 + -0x30);
  local_50 = *(undefined8 *)(param_2 + -0x28);
  local_68 = local_48;
  local_30 = (longlong *)0x0;
  puVar1 = *(undefined8 **)(param_2 + -8);
  if (puVar1 == (undefined8 *)0x0) {
    local_30 = (longlong *)0x0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_2 + -0x20)) {
      plVar3 = local_48;
    }
    else {
      plVar3 = (longlong *)0x0;
    }
    local_30 = (longlong *)(**(code **)*puVar1)(puVar1,plVar3);
  }
  FUN_1800808f0(param_2 + -0x30,param_1);
  lVar4 = (param_2 - param_1) + -0x30;
  lVar2 = lVar4 >> 0x3f;
  lVar4 = lVar4 / 0x30 + lVar2;
  local_78 = param_3;
  FUN_180082d00(param_1,lVar4,lVar4 - lVar2,&local_58);
  if (local_30 != (longlong *)0x0) {
    (**(code **)(*local_30 + 0x20))
              (local_30,CONCAT71((int7)((ulonglong)local_48 >> 8),local_30 != local_48));
  }
  return;
}

