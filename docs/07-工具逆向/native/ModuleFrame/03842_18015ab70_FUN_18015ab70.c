
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18015ab70(char *param_1,longlong param_2,char param_3)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  undefined1 auStack_98 [48];
  int local_68 [2];
  undefined1 local_60 [16];
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (param_2 == 0) {
    uVar1 = 0xe0000001;
  }
  else {
    if ((*param_1 == '\0') && (Sleep(1), *param_1 == '\0')) {
      return 0xe0000008;
    }
    if (param_1[1] == '\0') {
      local_20 = 0xf;
      local_28 = 0;
      local_38 = 0;
      FUN_180006300(&local_38,"default_logger",0xe);
      puVar2 = &local_38;
      if (0xf < local_20) {
        puVar2 = (undefined1 *)CONCAT71(uStack_37,local_38);
      }
      local_68[0] = FUN_180154d20(param_1,puVar2,param_2);
      if (local_68[0] != 0) {
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_68,(ThrowInfo *)&DAT_1802a0578);
      }
      LOCK();
      *(undefined4 *)(*(longlong *)(param_1 + 8) + 0x40) = 2;
      UNLOCK();
      local_48 = 0xf;
      local_50 = 0;
      local_60[0] = 0;
      FUN_180006300(local_60,"%Y-%m-%d %H:%M:%S.%e %-5L [%t] %v",0x21);
      FUN_18015aa60(*(undefined8 *)(param_1 + 8),local_60);
      if (param_3 == '\0') {
        LOCK();
        *(undefined4 *)(*(longlong *)(param_1 + 8) + 0x44) = 2;
        UNLOCK();
      }
      if (0xf < local_20) {
        operator_delete((void *)CONCAT71(uStack_37,local_38));
      }
      param_1[1] = '\x01';
    }
    uVar1 = 0;
  }
  return uVar1;
}

