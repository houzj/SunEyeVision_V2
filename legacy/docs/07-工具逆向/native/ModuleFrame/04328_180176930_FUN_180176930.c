
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180176930(longlong *param_1,longlong param_2,int param_3)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  undefined1 auStack_d8 [32];
  undefined1 *local_b8;
  undefined4 local_a8;
  undefined8 local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_a0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  local_a8 = 0;
  local_80 = 0xf;
  local_88 = 0;
  local_98 = 0;
  uVar1 = *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + (longlong)param_3 * 8);
  if (*(longlong *)(*param_1 + 8) == 0) {
    uVar1 = FUN_18016e4c0(local_58,"Import \"",uVar1);
    puVar2 = (undefined1 *)FUN_18001f730(&local_78,uVar1,"\" has not been loaded.");
    if (&local_98 != puVar2) {
      if (0xf < local_80) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
      local_80 = 0xf;
      local_88 = 0;
      local_98 = 0;
      FUN_18001f540(&local_98,puVar2);
    }
    if (0xf < local_60) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
  }
  else {
    uVar1 = FUN_18016e4c0(local_58,"Import \"",uVar1);
    puVar2 = (undefined1 *)FUN_18001f730(&local_78,uVar1,"\" was not found or had errors.");
    if (&local_98 != puVar2) {
      if (0xf < local_80) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
      local_80 = 0xf;
      local_88 = 0;
      local_98 = 0;
      FUN_18001f540(&local_98,puVar2);
    }
    if (0xf < local_60) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
  }
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  if (0xf < local_40) {
    operator_delete(local_58[0]);
  }
  local_b8 = &local_98;
  FUN_180176450(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
  if (0xf < local_80) {
    operator_delete((void *)CONCAT71(uStack_97,local_98));
  }
  return;
}

