
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180177980(undefined8 param_1,longlong param_2,int param_3)

{
  undefined8 uVar1;
  undefined1 auStack_98 [32];
  undefined8 local_78;
  undefined4 local_68;
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_60 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_68 = 0;
  uVar1 = FUN_18016e4c0(local_38,"Import \"",
                        *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + (longlong)param_3 * 8));
  local_78 = FUN_18001f730(&local_58,uVar1,"\" was listed twice.");
  FUN_180176450(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  if (0xf < local_20) {
    operator_delete(local_38[0]);
  }
  return;
}

