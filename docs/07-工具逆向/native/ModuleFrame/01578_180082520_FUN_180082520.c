
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180082520(longlong param_1,undefined8 *param_2,undefined1 param_3)

{
  undefined8 *puVar1;
  longlong *plVar2;
  longlong lVar3;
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
  lVar3 = ((longlong)param_2 - param_1) / 6 + ((longlong)param_2 - param_1 >> 0x3f);
  lVar3 = (lVar3 >> 3) - (lVar3 >> 0x3f);
  if (0 < lVar3) {
    local_58 = *param_2;
    local_50 = param_2[1];
    local_68 = local_48;
    plVar2 = (longlong *)0x0;
    local_30 = (longlong *)0x0;
    puVar1 = (undefined8 *)param_2[5];
    if (puVar1 != (undefined8 *)0x0) {
      if (puVar1 == param_2 + 2) {
        plVar2 = local_48;
      }
      else {
        plVar2 = (longlong *)0x0;
      }
      plVar2 = (longlong *)(**(code **)*puVar1)(puVar1,plVar2);
    }
    local_78 = param_3;
    local_30 = plVar2;
    FUN_1800827c0(param_1,lVar3);
    if (local_30 != (longlong *)0x0) {
      (**(code **)(*local_30 + 0x20))
                (local_30,CONCAT71((int7)((ulonglong)local_48 >> 8),local_30 != local_48));
    }
  }
  return;
}

