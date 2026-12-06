
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180001580(void)

{
  void *pvVar1;
  undefined8 *puVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58;
  undefined1 local_57 [15];
  undefined1 *local_48;
  undefined8 uStack_40;
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_48 = &DAT_18021cf35;
  uStack_40 = 0;
  puVar2 = (undefined8 *)FUN_180194150(&local_48,local_30);
  if (puVar2 != &DAT_1802a61c8) {
    if (0xf < DAT_1802a61e0) {
      pvVar1 = (void *)CONCAT71(DAT_1802a61c8._1_7_,(undefined1)DAT_1802a61c8);
      FUN_180006880(&local_58);
      FUN_1800016e0(&local_58,&DAT_1802a61c8);
      FUN_180006880(&local_58);
      operator_delete(pvVar1);
    }
    DAT_1802a61e0 = 0xf;
    _DAT_1802a61d8 = 0;
    DAT_1802a61c8._0_1_ = 0;
    FUN_180006880(&local_58);
    FUN_180006880(local_57);
    FUN_18001f540(&DAT_1802a61c8,puVar2);
  }
  if (0xf < local_18) {
    FUN_180006880(&local_58);
    FUN_1800016e0(&local_58,local_30);
    FUN_180006880(local_57);
    operator_delete(local_30[0]);
  }
  atexit(FUN_180203980);
  return;
}

